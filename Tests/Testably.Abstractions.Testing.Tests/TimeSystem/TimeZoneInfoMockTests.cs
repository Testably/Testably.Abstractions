namespace Testably.Abstractions.Testing.Tests.TimeSystem;

public class TimeZoneInfoMockTests
{
	[Test]
	public async Task LocalTimeZone_WhenSetOnProvider_ShouldBeReturnedByLocal()
	{
		TimeZoneInfo timeZone = TimeZoneInfo.CreateCustomTimeZone(
			"Custom/Plus02", TimeSpan.FromHours(2), "Custom +02", "Custom +02");
		MockTimeSystem timeSystem = new();

		timeSystem.TimeProvider.LocalTimeZone = timeZone;

		await That(timeSystem.TimeZoneInfo.Local).IsEqualTo(timeZone);
	}

	[Test]
	public async Task Now_WithLocalKindInput_ShouldInterpretAgainstConfiguredZone_NotHostZone()
	{
		DateTime localInput = new(2024, 1, 15, 12, 0, 0, DateTimeKind.Local);
		TimeZoneInfo plus05 = TimeZoneInfo.CreateCustomTimeZone(
			"Custom/Plus05", TimeSpan.FromHours(5), "Custom +05", "Custom +05");
		TimeZoneInfo plus08 = TimeZoneInfo.CreateCustomTimeZone(
			"Custom/Plus08", TimeSpan.FromHours(8), "Custom +08", "Custom +08");
		MockTimeSystem inPlus05 = new(TimeProviderFactory.Use(localInput, plus05));
		MockTimeSystem inPlus08 = new(TimeProviderFactory.Use(localInput, plus08));

		// The local wall-clock time round-trips to the input regardless of the configured (or host) zone.
		await That(inPlus05.DateTime.Now)
			.IsEqualTo(new DateTime(2024, 1, 15, 12, 0, 0, DateTimeKind.Local));
		await That(inPlus08.DateTime.Now)
			.IsEqualTo(new DateTime(2024, 1, 15, 12, 0, 0, DateTimeKind.Local));

		// The underlying UTC instant is derived from the configured zone (12:00 - offset), not the host.
		await That(inPlus05.DateTime.UtcNow)
			.IsEqualTo(new DateTime(2024, 1, 15, 7, 0, 0, DateTimeKind.Utc));
		await That(inPlus08.DateTime.UtcNow)
			.IsEqualTo(new DateTime(2024, 1, 15, 4, 0, 0, DateTimeKind.Utc));
	}

	[Test]
	public async Task Now_ShouldUseConfiguredLocalTimeZoneOffset()
	{
		DateTime utcNow = new(2024, 1, 15, 12, 0, 0, DateTimeKind.Utc);
		TimeZoneInfo timeZone = TimeZoneInfo.CreateCustomTimeZone(
			"Custom/Plus05", TimeSpan.FromHours(5), "Custom +05", "Custom +05");
		MockTimeSystem timeSystem = new(TimeProviderFactory.Use(utcNow, timeZone));

		DateTime now = timeSystem.DateTime.Now;

		await That(now).IsEqualTo(new DateTime(2024, 1, 15, 17, 0, 0, DateTimeKind.Local));
		await That(now.Kind).IsEqualTo(DateTimeKind.Local);
		await That(timeSystem.DateTime.UtcNow).IsEqualTo(utcNow);
	}

	[Test]
	public async Task RegisterTimeZone_ShouldBeResolvableAndEnumerated()
	{
		TimeZoneInfo timeZone = TimeZoneInfo.CreateCustomTimeZone(
			"Custom/Plus03", TimeSpan.FromHours(3), "Custom +03", "Custom +03");
		MockTimeSystem timeSystem = new();

		timeSystem.TimeProvider.RegisterTimeZone(timeZone);

		await That(timeSystem.TimeZoneInfo.FindSystemTimeZoneById("Custom/Plus03"))
			.IsEqualTo(timeZone);
		await That(timeSystem.TimeZoneInfo.GetSystemTimeZones()).Contains(timeZone);
	}

	[Test]
	public async Task TimeSystem_ShouldReturnMockTimeSystem()
	{
		MockTimeSystem timeSystem = new();

		await That(timeSystem.TimeZoneInfo.TimeSystem).IsSameAs(timeSystem);
	}

	[Test]
	public async Task Utc_ShouldReturnUtcTimeZone()
	{
		TimeZoneInfo timeZone = TimeZoneInfo.CreateCustomTimeZone(
			"Custom/Plus06", TimeSpan.FromHours(6), "Custom +06", "Custom +06");
		MockTimeSystem timeSystem = new(TimeProviderFactory.Random(timeZone));

		await That(timeSystem.TimeZoneInfo.Utc).IsSameAs(TimeZoneInfo.Utc)
			.Because("only the local time zone is configurable");
	}

	[Test]
	public async Task SettingLocalTimeZone_ShouldRegisterItForLookup()
	{
		TimeZoneInfo timeZone = TimeZoneInfo.CreateCustomTimeZone(
			"Custom/Plus04", TimeSpan.FromHours(4), "Custom +04", "Custom +04");
		MockTimeSystem timeSystem = new();

		timeSystem.TimeProvider.LocalTimeZone = timeZone;

		await That(timeSystem.TimeZoneInfo.FindSystemTimeZoneById("Custom/Plus04"))
			.IsEqualTo(timeZone);
	}

	[Test]
	public async Task SettingLocalTimeZone_AfterRegistryWasUsed_ShouldRegisterItForLookup()
	{
		TimeZoneInfo timeZone = TimeZoneInfo.CreateCustomTimeZone(
			"Custom/Plus06", TimeSpan.FromHours(6), "Custom +06", "Custom +06");
		MockTimeSystem timeSystem = new();
		_ = timeSystem.TimeZoneInfo.GetSystemTimeZones();

		timeSystem.TimeProvider.LocalTimeZone = timeZone;

		await That(timeSystem.TimeZoneInfo.FindSystemTimeZoneById("Custom/Plus06"))
			.IsEqualTo(timeZone);
		await That(timeSystem.TimeZoneInfo.GetSystemTimeZones()).Contains(timeZone);
	}
}
