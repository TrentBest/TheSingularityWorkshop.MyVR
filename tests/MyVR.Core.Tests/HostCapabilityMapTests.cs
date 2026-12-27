using TheSingularityWorkshop.MyVR;
using Xunit;

namespace MyVR.Core.Tests;

public sealed class HostCapabilityMapTests
{
    private static readonly DateTimeOffset CapturedAt =
        new(2026, 12, 26, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Snapshot_sorts_observations_and_normalizes_runtime_identity()
    {
        var map = new HostCapabilityMap(
            " test.openxr ",
            [
                Observation("spatial.hand-tracking", HostCapabilityState.Available),
                Observation("display.stereo", HostCapabilityState.Available)
            ]);

        Assert.Equal("test.openxr", map.RuntimeId);
        Assert.Equal(
            new[] { "display.stereo", "spatial.hand-tracking" },
            map.Observations.Select(item => item.CapabilityId));
    }

    [Fact]
    public void Snapshot_does_not_claim_missing_or_unknown_capabilities_are_available()
    {
        var map = new HostCapabilityMap(
            "test.openxr",
            [Observation("display.stereo", HostCapabilityState.Unknown)]);

        Assert.False(map.IsCurrentlyAvailable(
            "display.stereo", CapturedAt, TimeSpan.FromMinutes(1)));
        Assert.False(map.IsCurrentlyAvailable(
            "spatial.hand-tracking", CapturedAt, TimeSpan.FromMinutes(1)));
    }

    [Theory]
    [InlineData(HostCapabilityState.PermissionRequired)]
    [InlineData(HostCapabilityState.Unavailable)]
    [InlineData(HostCapabilityState.Degraded)]
    [InlineData(HostCapabilityState.Revoked)]
    [InlineData(HostCapabilityState.Unknown)]
    public void Only_explicitly_available_capability_passes_closed_check(HostCapabilityState state)
    {
        var map = new HostCapabilityMap(
            "test.openxr",
            [Observation("spatial.hand-tracking", state)]);

        Assert.False(map.IsCurrentlyAvailable(
            "spatial.hand-tracking", CapturedAt, TimeSpan.FromMinutes(1)));
    }

    [Fact]
    public void Available_observation_expires_after_freshness_window()
    {
        var map = new HostCapabilityMap(
            "test.openxr",
            [Observation("display.stereo", HostCapabilityState.Available)]);

        Assert.True(map.IsCurrentlyAvailable(
            "display.stereo", CapturedAt.AddSeconds(30), TimeSpan.FromMinutes(1)));
        Assert.False(map.IsCurrentlyAvailable(
            "display.stereo", CapturedAt.AddMinutes(2), TimeSpan.FromMinutes(1)));
    }

    [Fact]
    public void Future_dated_observation_is_not_treated_as_current()
    {
        var observation = Observation("display.stereo", HostCapabilityState.Available);

        Assert.True(observation.IsStale(
            CapturedAt.AddSeconds(-1), TimeSpan.FromMinutes(1)));
    }

    [Fact]
    public void Observation_preserves_source_and_normalizes_timestamp_to_utc()
    {
        var localOffset = TimeSpan.FromHours(-8);
        var observedAt = new DateTimeOffset(2026, 12, 26, 4, 0, 0, localOffset);
        var observation = new HostCapabilityObservation(
            " display.stereo ",
            HostCapabilityState.Available,
            "openxr.runtime",
            observedAt,
            " Runtime reported primary stereo.");

        Assert.Equal("display.stereo", observation.CapabilityId);
        Assert.Equal("openxr.runtime", observation.SourceId);
        Assert.Equal(TimeSpan.Zero, observation.ObservedAtUtc.Offset);
        Assert.Equal(observedAt.ToUniversalTime(), observation.ObservedAtUtc);
        Assert.Equal("Runtime reported primary stereo.", observation.Detail);
    }

    [Fact]
    public void Snapshot_rejects_duplicate_capability_identifiers()
    {
        Assert.Throws<ArgumentException>(() => new HostCapabilityMap(
            "test.openxr",
            [
                Observation("display.stereo", HostCapabilityState.Available),
                Observation("display.stereo", HostCapabilityState.Revoked)
            ]));
    }

    [Fact]
    public void Snapshot_does_not_expose_mutable_collection_storage()
    {
        var source = new List<HostCapabilityObservation>
        {
            Observation("display.stereo", HostCapabilityState.Available)
        };
        var map = new HostCapabilityMap("test.openxr", source);

        source.Add(Observation("spatial.hand-tracking", HostCapabilityState.Available));

        Assert.Single(map.Observations);
        Assert.Throws<NotSupportedException>(() =>
            ((IList<HostCapabilityObservation>)map.Observations)
                .Add(Observation("audio.output", HostCapabilityState.Available)));
    }

    [Fact]
    public void Staleness_window_must_be_positive()
    {
        var observation = Observation("display.stereo", HostCapabilityState.Available);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            observation.IsStale(CapturedAt, TimeSpan.Zero));
    }

    private static HostCapabilityObservation Observation(
        string capabilityId,
        HostCapabilityState state) =>
        new(capabilityId, state, "openxr.runtime", CapturedAt);
}
