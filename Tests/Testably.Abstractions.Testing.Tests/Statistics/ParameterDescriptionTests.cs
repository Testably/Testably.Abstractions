using System.Globalization;
using Testably.Abstractions.Testing.Statistics;

namespace Testably.Abstractions.Testing.Tests.Statistics;

public sealed class ParameterDescriptionTests
{
	[Test]
	[AutoArguments]
	public async Task FromOutParameter_ShouldSetIsOutParameterToTrue(int value)
	{
		ParameterDescription sut = ParameterDescription.FromOutParameter(value);

		await That(sut.IsOutParameter).IsTrue();
	}

	[Test]
	[AutoArguments]
	public async Task FromParameter_ShouldSetIsOutParameterToFalse(int value)
	{
		ParameterDescription sut = ParameterDescription.FromParameter(value);

		await That(sut.IsOutParameter).IsFalse();
	}

#if FEATURE_SPAN
	[Test]
	[AutoArguments]
	public async Task FromParameter_WithReadOnlySpan_ShouldSetIsOutParameterToFalse(string buffer)
	{
		ReadOnlySpan<char> value = buffer.AsSpan();

		ParameterDescription sut = ParameterDescription.FromParameter(value);

		await That(sut.IsOutParameter).IsFalse();
	}
#endif

#if FEATURE_SPAN
	[Test]
	[AutoArguments]
	public async Task FromParameter_WithSpan_ShouldSetIsOutParameterToFalse(int[] buffer)
	{
		Span<int> value = buffer.AsSpan();

		ParameterDescription sut = ParameterDescription.FromParameter(value);

		await That(sut.IsOutParameter).IsFalse();
	}
#endif

	[Test]
	[AutoArguments(true)]
	[AutoArguments(false)]
	public async Task Is_WithComparer_ShouldUseComparerResult(bool comparerResult, string value)
	{
		ParameterDescription sut = ParameterDescription.FromParameter(value);

		bool result = sut.Is<string>(_ => comparerResult);

		await That(result).IsEqualTo(comparerResult);
	}

	[Test]
	[AutoArguments(true)]
	[AutoArguments(false)]
	public async Task Is_WithComparer_WithIncompatibleType_ShouldReturnFalse(bool comparerResult,
		string value)
	{
		ParameterDescription sut = ParameterDescription.FromParameter(value);

		bool result = sut.Is<int>(_ => comparerResult);

		await That(result).IsFalse();
	}

	[Test]
	public async Task Is_WithArray_ShouldCheckForMatchingSequence()
	{
		ParameterDescription sut = ParameterDescription.FromParameter(new[] { 1, 2, 3, });

		await That(sut.Is(new[] { 1, 2, 3, })).IsTrue();
		await That(sut.Is(new[] { 1, 2, 4, })).IsFalse();
		await That(sut.Is(new[] { "1", "2", "3", })).IsFalse();
	}

#if FEATURE_SPAN
	[Test]
	public async Task Is_WithReadOnlySpan_ShouldCheckForMatchingReadOnlySpan()
	{
		int[] buffer = [1, 2, 3,];
		ParameterDescription sut = ParameterDescription.FromParameter((ReadOnlySpan<int>)buffer);

		await That(sut.Is((ReadOnlySpan<int>)[1, 2, 3,])).IsTrue();
		await That(sut.Is((ReadOnlySpan<int>)[1, 2, 4,])).IsFalse();
		await That(sut.Is(buffer.AsSpan())).IsFalse()
			.Because("a read-only span parameter does not match a writable span");
		await That(ParameterDescription.FromParameter(buffer).Is((ReadOnlySpan<int>)buffer))
			.IsFalse().Because("an array parameter does not match a read-only span");
	}
#endif

#if FEATURE_SPAN
	[Test]
	public async Task Is_WithSpan_ShouldCheckForMatchingSpan()
	{
		int[] buffer = [1, 2, 3,];
		ParameterDescription sut = ParameterDescription.FromParameter(buffer.AsSpan());

		await That(sut.Is(new[] { 1, 2, 3, }.AsSpan())).IsTrue();
		await That(sut.Is(new[] { 1, 2, 4, }.AsSpan())).IsFalse();
		await That(sut.Is((ReadOnlySpan<int>)buffer)).IsFalse()
			.Because("a writable span parameter does not match a read-only span");
		await That(ParameterDescription.FromParameter(buffer).Is(buffer.AsSpan()))
			.IsFalse().Because("an array parameter does not match a span");
	}
#endif

#if FEATURE_SPAN
	[Test]
	public async Task Is_WithSpanParameterDescription_ShouldCheckForMatchingKindAndValues()
	{
		int[] buffer = [1, 2, 3,];
		ParameterDescription sut = ParameterDescription.FromParameter(buffer.AsSpan());

		await That(sut.Is(new ParameterDescription.SpanParameterDescription<int>(buffer.AsSpan())))
			.IsTrue();
		await That(sut.Is(new ParameterDescription.SpanParameterDescription<int>(
			(ReadOnlySpan<int>)buffer))).IsFalse();
		await That(ParameterDescription.FromParameter(buffer)
				.Is(new ParameterDescription.SpanParameterDescription<int>(buffer.AsSpan())))
			.IsFalse();
	}
#endif

	[Test]
	[AutoArguments]
	public async Task Is_WithFromOutParameter_ShouldCheckForMatchingValue(int value)
	{
		ParameterDescription sut = ParameterDescription.FromOutParameter(value);

		await That(sut.Is(value)).IsTrue();
		await That(sut.Is(value + 1)).IsFalse();
		await That(sut.Is("foo")).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task Is_WithFromParameter_ShouldCheckForMatchingValue(string value)
	{
		ParameterDescription sut = ParameterDescription.FromParameter(value);

		await That(sut.Is(value)).IsTrue();
		await That(sut.Is($"other_{value}")).IsFalse();
		await That(sut.Is(42)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task ToString_ShouldReturnValue(int value)
	{
		ParameterDescription sut = ParameterDescription.FromParameter(value);

		string? result = sut.ToString();

		await That(result).IsEqualTo(value.ToString(CultureInfo.InvariantCulture));
	}

	[Test]
	public async Task ToString_WithNullValue_ShouldReturnNull()
	{
		object? value = null;
		ParameterDescription sut = ParameterDescription.FromParameter(value);

		string? result = sut.ToString();

		await That(result).IsNull();
	}

#if FEATURE_SPAN
	[Test]
	[AutoArguments]
	public async Task ToString_WithReadOnlySpan_ShouldSetIsOutParameterToFalse(string buffer)
	{
		ReadOnlySpan<char> value = buffer.AsSpan();
		ParameterDescription sut = ParameterDescription.FromParameter(value);
		string expectedString = $"[{string.Join(',', buffer.ToCharArray())}]";

		string? result = sut.ToString();

		await That(result).IsEqualTo(expectedString);
	}
#endif

#if FEATURE_SPAN
	[Test]
	[AutoArguments]
	public async Task ToString_WithSpan_ShouldSetIsOutParameterToFalse(int[] buffer)
	{
		Span<int> value = buffer.AsSpan();
		ParameterDescription sut = ParameterDescription.FromParameter(value);
		string expectedString = $"[{string.Join(',', buffer)}]";

		string? result = sut.ToString();

		await That(result).IsEqualTo(expectedString);
	}
#endif

	[Test]
	[AutoArguments]
	public async Task ToString_WithStringValue_ShouldReturnValueEnclosedInQuotationMarks(
		string value)
	{
		ParameterDescription sut = ParameterDescription.FromOutParameter(value);

		string? result = sut.ToString();

		await That(result).IsEqualTo($"\"{value}\"");
	}
}
