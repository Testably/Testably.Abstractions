// Comments "This is addressed in release ..." on the pull requests and issues of a release and labels them.
//
// Called from .github/workflows/comment-release.yml through actions/github-script. Every request is sent one after
// the other, because sending them in parallel trips GitHub's secondary rate limit on large releases (4.3 had 184
// commits). The skip label makes a re-run safe: an item that already has it is neither commented nor labelled again.
// An item is labelled before it is commented, so a run cancelled between the two leaves it labelled without a comment.

const COMMIT_BATCH_SIZE = 25;
const WRITE_DELAY_MS = 1000;
const CLOSING_KEYWORDS = /\b(?:close[sd]?|fix(?:e[sd])?|resolve[sd]?)(?:\s*:)?\s+#(\d+)\b/gi;
const LABELS_FRAGMENT = "labels(first: 20) { nodes { name } }";

const sleep = (ms) => new Promise((resolve) => setTimeout(resolve, ms));
const hasLabel = (labels, name) => labels.some((l) => (typeof l === "string" ? l : l.name) === name);
const labelNames = (labels) => labels.nodes.map((l) => l.name);
const list = (numbers) => numbers.length ? numbers.map((n) => `#${n}`).join(", ") : "none";
const sequentially = (items, action) =>
	items.reduce((previous, item) => previous.then(() => action(item)), Promise.resolve());

async function getRelease({ github, owner, repo }, core, tag) {
	try {
		const { data } = await github.rest.repos.getReleaseByTag({ owner, repo, tag });
		return data;
	} catch (error) {
		if (error.status === 404) {
			core.setFailed(`There is no GitHub release for ${tag}. Create it, then run the "Comment release" workflow for ${tag}.`);
			return null;
		}
		throw error;
	}
}

async function findPriorRelease({ github, owner, repo }, release) {
	const releases = await github.paginate(github.rest.repos.listReleases, { owner, repo, per_page: 100 });
	return releases
		.filter((r) => !r.draft && !r.prerelease && r.id !== release.id && r.published_at < release.published_at)
		.sort((a, b) => b.published_at.localeCompare(a.published_at))[0];
}

async function fetchCommits({ github, owner, repo }, basehead) {
	const commits = [];
	for (let page = 1; ; page++) {
		const { data } = await github.rest.repos.compareCommitsWithBasehead({
			owner, repo, basehead, per_page: 100, page,
		});
		commits.push(...data.commits);
		if (data.commits.length < 100 || commits.length >= data.total_commits) {
			break;
		}
	}
	return commits;
}

// number -> labels, or null when the labels still have to be read (issue referenced only in a commit message)
function addTarget(targets, number, labels) {
	if (!targets.has(number) || targets.get(number) === null) {
		targets.set(number, labels);
	}
}

function addCommitTargets(targets, commit, node, defaultBranch, repository) {
	for (const pr of node?.associatedPullRequests?.nodes ?? []) {
		// A commit can also belong to open or unrelated pull requests that branched off after it.
		if (!pr.mergedAt || pr.baseRefName !== defaultBranch) {
			continue;
		}
		addTarget(targets, pr.number, labelNames(pr.labels));
		for (const issue of pr.closingIssuesReferences.nodes) {
			if (issue.repository.nameWithOwner.toLowerCase() === repository) {
				addTarget(targets, issue.number, labelNames(issue.labels));
			}
		}
	}
	for (const match of commit.commit.message.matchAll(CLOSING_KEYWORDS)) {
		addTarget(targets, Number(match[1]), null);
	}
}

async function collectTargets({ github, owner, repo }, commits, defaultBranch) {
	const repository = `${owner}/${repo}`.toLowerCase();
	const targets = new Map();
	const batches = [];
	for (let i = 0; i < commits.length; i += COMMIT_BATCH_SIZE) {
		batches.push(commits.slice(i, i + COMMIT_BATCH_SIZE));
	}
	await sequentially(batches, async (batch) => {
		const fields = batch.map((commit, index) => `
			c${index}: object(oid: "${commit.sha}") {
				... on Commit {
					associatedPullRequests(first: 5) {
						nodes {
							number
							mergedAt
							baseRefName
							${LABELS_FRAGMENT}
							closingIssuesReferences(first: 10) {
								nodes { number repository { nameWithOwner } ${LABELS_FRAGMENT} }
							}
						}
					}
				}
			}`).join("\n");
		const result = await github.graphql(
			`query($owner: String!, $repo: String!) { repository(owner: $owner, name: $repo) { ${fields} } }`,
			{ owner, repo });
		batch.forEach((commit, index) =>
			addCommitTargets(targets, commit, result.repository[`c${index}`], defaultBranch, repository));
	});
	return targets;
}

async function readLabels({ github, owner, repo }, number) {
	try {
		const { data: issue } = await github.rest.issues.get({ owner, repo, issue_number: number });
		return issue.labels;
	} catch (error) {
		if (error.status === 404 || error.status === 410) {
			// e.g. "fixes #N" in a commit message that refers to a deleted issue
			return undefined;
		}
		throw error;
	}
}

async function labelAndComment({ github, owner, repo }, label, body, number) {
	// Label first: once the comment is posted, a re-run must skip the item, so it must already be labelled.
	if (label) {
		await github.rest.issues.addLabels({ owner, repo, issue_number: number, labels: [label] });
		await sleep(WRITE_DELAY_MS);
	}
	try {
		await github.rest.issues.createComment({ owner, repo, issue_number: number, body });
	} catch (error) {
		if (label) {
			// Without the comment, a re-run must not skip the item.
			await github.rest.issues.removeLabel({ owner, repo, issue_number: number, name: label }).catch(() => {});
		}
		throw error;
	}
	await sleep(WRITE_DELAY_MS);
}

async function processTarget(api, { label, skipLabel, body }, number, knownLabels) {
	const labels = knownLabels ?? await readLabels(api, number);
	if (labels === undefined) {
		return "notFound";
	}
	if (skipLabel && hasLabel(labels, skipLabel)) {
		return "skipped";
	}
	await labelAndComment(api, label, body, number);
	return "commented";
}

module.exports = async function commentReleasedIssues({ github, context, core, tag, commentTemplate, label, skipLabel }) {
	const { owner, repo } = context.repo;
	const api = { github, owner, repo };

	const release = await getRelease(api, core, tag);
	if (!release) {
		return;
	}
	if (release.draft || release.prerelease) {
		core.info(`Skip ${tag}, as it is a draft or a pre-release.`);
		return;
	}

	const prior = await findPriorRelease(api, release);
	if (!prior) {
		core.info(`Skip ${tag}, as it is the first release.`);
		return;
	}

	const commits = await fetchCommits(api, `${prior.tag_name}...${release.tag_name}`);
	core.info(`Found ${commits.length} commits in ${prior.tag_name}...${release.tag_name}.`);

	const { data: repoInfo } = await github.rest.repos.get({ owner, repo });
	const targets = await collectTargets(api, commits, repoInfo.default_branch);

	const releaseLabel = release.name || release.tag_name;
	const body = commentTemplate.trim()
		.replaceAll("{release_link}", `[${releaseLabel}](${release.html_url})`)
		.replaceAll("{release_name}", releaseLabel)
		.replaceAll("{release_tag}", release.tag_name);

	const outcomes = { commented: [], skipped: [], notFound: [], failed: [] };
	await sequentially([...targets.keys()].sort((a, b) => a - b), async (number) => {
		try {
			const outcome = await processTarget(api, { label, skipLabel, body }, number, targets.get(number));
			outcomes[outcome].push(number);
			if (outcome === "commented") {
				core.info(`Commented on #${number}.`);
			}
		} catch (error) {
			outcomes.failed.push(number);
			core.warning(`Could not comment on #${number}: ${error.message}`);
		}
	});

	const { commented, skipped, notFound, failed } = outcomes;
	await core.summary
		.addHeading(`Release comments for ${release.tag_name}`, 3)
		.addRaw(`Commented: ${list(commented)}<br>Already labelled "${skipLabel}": ${list(skipped)}<br>Not found: ${list(notFound)}<br>Failed: ${list(failed)}`, true)
		.write();
	if (failed.length) {
		core.setFailed(`Could not comment on ${list(failed)}. Run the "Comment release" workflow for ${release.tag_name} again; items that were commented already are skipped.`);
	}
};
