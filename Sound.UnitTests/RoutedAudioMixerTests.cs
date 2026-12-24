using FluentAssertions;

namespace Depra.Sound.UnitTests;

public sealed class RoutedAudioMixerTests
{
	private static readonly AudioChannelId WORLD = new("World");
	private static readonly AudioChannelId MUSIC = new("Music");

	[Fact]
	public void Pause_PausesEveryRouteOfChannelOnly()
	{
		var mixer = CreateMixer();

		mixer.Pause(WORLD);

		mixer.Operations.Should().Equal("pause sfx", "pause voice");
		mixer.IsPaused(WORLD).Should().BeTrue();
		mixer.IsPaused(MUSIC).Should().BeFalse();
	}

	[Fact]
	public void PauseAndResume_AreIdempotent()
	{
		var mixer = CreateMixer();

		mixer.Resume(MUSIC);
		mixer.Pause(MUSIC);
		mixer.Pause(MUSIC);
		mixer.Resume(MUSIC);
		mixer.Resume(MUSIC);

		mixer.Operations.Should().Equal("pause music", "resume music");
		mixer.IsPaused(MUSIC).Should().BeFalse();
	}

	[Fact]
	public void Stop_StopsEveryRouteAndKeepsPausedState()
	{
		var mixer = CreateMixer();
		mixer.Pause(WORLD);
		mixer.Operations.Clear();

		mixer.Stop(WORLD);

		mixer.Operations.Should().Equal("stop sfx", "stop voice");
		mixer.IsPaused(WORLD).Should().BeTrue();
	}

	[Fact]
	public void UnknownChannel_Throws()
	{
		var mixer = CreateMixer();
		var unknown = new AudioChannelId("Unknown");

		mixer.Invoking(x => x.IsPaused(unknown)).Should().Throw<AudioChannelNotConfigured>();
		mixer.Invoking(x => x.Pause(unknown)).Should().Throw<AudioChannelNotConfigured>();
		mixer.Invoking(x => x.Resume(unknown)).Should().Throw<AudioChannelNotConfigured>();
		mixer.Invoking(x => x.Stop(unknown)).Should().Throw<AudioChannelNotConfigured>();
	}

	[Fact]
	public void Constructor_RouteSharedByChannels_Throws()
	{
		var act = () => new StubMixer(new() { [WORLD] = ["sfx"], [MUSIC] = ["sfx"] });

		act.Should().Throw<AudioRouteAlreadyUsed>().WithMessage("*sfx*");
	}

	[Fact]
	public void Constructor_InvalidRoutes_Throws()
	{
		((Action)(() => new StubMixer(null))).Should().Throw<ArgumentNullException>();
		((Action)(() => new StubMixer(new() { [WORLD] = null }))).Should().Throw<AudioChannelHasNoRoutes>();
		((Action)(() => new StubMixer(new() { [WORLD] = [] }))).Should().Throw<AudioChannelHasNoRoutes>();
		((Action)(() => new StubMixer(new() { [WORLD] = [null] }))).Should().Throw<AudioRouteIsNull>();
	}

	private static StubMixer CreateMixer() => new(new()
	{
		[WORLD] = ["sfx", "voice"],
		[MUSIC] = ["music"],
	});

	private sealed class StubMixer(Dictionary<AudioChannelId, string[]> channels) : RoutedAudioMixer<string>(channels)
	{
		public List<string> Operations { get; } = new();

		protected override void SetRoutePaused(string route, bool paused) =>
			Operations.Add($"{(paused ? "pause" : "resume")} {route}");

		protected override void StopRoute(string route) => Operations.Add($"stop {route}");
	}
}
