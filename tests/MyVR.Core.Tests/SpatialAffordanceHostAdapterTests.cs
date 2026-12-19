#if WORKSHOP_REPOSITORY_SOURCES
using System.Numerics;
using TheSingularityWorkshop.Gestures;
using TheSingularityWorkshop.MyVR;
using Xunit;

namespace MyVR.Core.Tests;

public sealed class SpatialAffordanceHostAdapterTests
{
    [Fact]
    public void Adapter_maps_host_pose_into_gestures_and_returns_spatial_acceptance()
    {
        var definition = CreateDefinition();
        var observation = CreateObservation(
            timestamp: 150,
            position: new Vector3(0.1f, 0, 0),
            confidence: 0.9f);

        var result = SpatialAffordanceHostAdapter.Evaluate(definition, observation, 160);

        Assert.Equal("workshop.left-hand.arrival", result.AffordanceId);
        Assert.Equal(SpatialAffordanceStatus.Accepted, result.Status);
        Assert.True(result.IsAccepted);
        Assert.Equal(160, result.EvaluatedAtNanoseconds);
        Assert.Equal(150, result.ObservationTimestampNanoseconds);
    }

    [Fact]
    public void Adapter_fails_closed_when_host_reports_tracking_loss()
    {
        var definition = CreateDefinition();
        var observation = CreateObservation(
            timestamp: 150,
            confidence: 0,
            trackingState: SpatialTrackingState.Lost);

        var result = SpatialAffordanceHostAdapter.Evaluate(definition, observation, 160);

        Assert.Equal(SpatialAffordanceStatus.TrackingUnavailable, result.Status);
        Assert.False(result.IsAccepted);
    }

    [Fact]
    public void Adapter_preserves_named_frame_mismatch_instead_of_guessing_a_transform()
    {
        var definition = CreateDefinition();
        var observation = CreateObservation(timestamp: 150, frame: "device-local");

        var result = SpatialAffordanceHostAdapter.Evaluate(definition, observation, 160);

        Assert.Equal(SpatialAffordanceStatus.CoordinateFrameMismatch, result.Status);
        Assert.False(result.IsAccepted);
    }

    [Fact]
    public void Adapter_uses_host_transformed_observation_and_does_not_retransform_it()
    {
        var definition = CreateDefinition();
        var deviceObservation = CreateObservation(
            timestamp: 150,
            frame: "device-local",
            position: Vector3.Zero);
        var transform = new SpatialCoordinateFrameTransform(
            "device-local",
            "experience-local",
            new Vector3(0.1f, 0, 0),
            Quaternion.Identity);

        var experienceObservation = deviceObservation.TransformTo(transform);
        var result = SpatialAffordanceHostAdapter.Evaluate(definition, experienceObservation, 160);

        Assert.Equal(SpatialAffordanceStatus.Accepted, result.Status);
        Assert.Equal("experience-local", experienceObservation.CoordinateFrameId);
    }

    [Fact]
    public void Adapter_preserves_gestures_expiry_and_stale_observation_semantics()
    {
        var definition = CreateDefinition();

        var stale = SpatialAffordanceHostAdapter.Evaluate(
            definition,
            CreateObservation(timestamp: 50),
            160);
        var expired = SpatialAffordanceHostAdapter.Evaluate(
            definition,
            CreateObservation(timestamp: 900),
            1_000);

        Assert.Equal(SpatialAffordanceStatus.ObservationStale, stale.Status);
        Assert.Equal(SpatialAffordanceStatus.Expired, expired.Status);
    }

    private static SpatialAffordanceDefinition CreateDefinition() =>
        new(
            "workshop.left-hand.arrival",
            "left-hand",
            "experience-local",
            SpatialTargetRegion.Sphere(Vector3.Zero, 0.25f),
            toleranceMeters: 0.05f,
            minimumTrackingConfidence: 0.5,
            availableFromNanoseconds: 100,
            expiresAtNanoseconds: 1_000,
            maximumObservationAgeNanoseconds: 100);

    private static SpatialPoseObservation CreateObservation(
        long timestamp,
        Vector3? position = null,
        float confidence = 1,
        SpatialTrackingState trackingState = SpatialTrackingState.Tracked,
        string frame = "experience-local") =>
        new(
            "openxr",
            "left-hand",
            frame,
            timestamp,
            position ?? Vector3.Zero,
            Quaternion.Identity,
            confidence,
            trackingState);
}
#endif
