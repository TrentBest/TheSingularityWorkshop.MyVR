using System.Numerics;
using TheSingularityWorkshop.MyVR;
using Xunit;

namespace MyVR.Core.Tests;

public sealed class SpatialPoseObservationTests
{
    [Fact]
    public void Observation_normalizes_orientation_and_preserves_tracking_metadata()
    {
        var observation = CreateObservation(
            timestamp: 12,
            orientation: new Quaternion(0, 0, 0, 2),
            confidence: 0.75f,
            state: SpatialTrackingState.Tracked);

        Assert.Equal(Quaternion.Identity, observation.Orientation);
        Assert.Equal(0.75f, observation.TrackingConfidence);
        Assert.Equal(SpatialTrackingState.Tracked, observation.TrackingState);
        Assert.Equal(12, observation.TimestampNanoseconds);
    }

    [Fact]
    public void TransformTo_converts_position_and_orientation_between_named_frames()
    {
        var observation = CreateObservation(
            timestamp: 25,
            position: new Vector3(1, 2, 3));
        var rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathF.PI / 2);
        var transform = new SpatialCoordinateFrameTransform(
            "device-local",
            "experience-local",
            new Vector3(10, 0, -2),
            rotation);

        var converted = observation.TransformTo(transform);
        var expectedPosition = Vector3.Transform(observation.Position, rotation) + transform.Translation;
        var expectedOrientation = Quaternion.Normalize(
            Quaternion.Multiply(rotation, observation.Orientation));

        Assert.Equal("experience-local", converted.CoordinateFrameId);
        Assert.InRange(Vector3.Distance(expectedPosition, converted.Position), 0f, 1e-5f);
        Assert.Equal(expectedOrientation, converted.Orientation);
        Assert.Equal(observation.TimestampNanoseconds, converted.TimestampNanoseconds);
        Assert.Equal(observation.TrackingConfidence, converted.TrackingConfidence);
        Assert.Equal(observation.TrackingState, converted.TrackingState);
    }

    [Fact]
    public void TransformTo_rejects_a_transform_for_an_unrelated_source_frame()
    {
        var observation = CreateObservation();
        var transform = new SpatialCoordinateFrameTransform(
            "world",
            "experience-local",
            Vector3.Zero,
            Quaternion.Identity);

        Assert.Throws<ArgumentException>(() => observation.TransformTo(transform));
    }

    [Fact]
    public void Sequence_rejects_duplicate_and_out_of_order_samples_per_effector()
    {
        var sequence = new SpatialObservationSequence();
        var first = CreateObservation(timestamp: 100);
        var older = CreateObservation(timestamp: 99);
        var duplicate = CreateObservation(timestamp: 100);
        var newer = CreateObservation(timestamp: 101);

        Assert.True(sequence.TryAccept(first));
        Assert.False(sequence.TryAccept(older));
        Assert.False(sequence.TryAccept(duplicate));
        Assert.True(sequence.TryAccept(newer));
        Assert.True(sequence.TryGetLatest("openxr", "left-hand", out var latest));
        Assert.Equal(101, latest.TimestampNanoseconds);
        Assert.True(sequence.TryGetLatest(" openxr ", " left-hand ", out var normalizedLatest));
        Assert.Equal(101, normalizedLatest.TimestampNanoseconds);
    }

    [Fact]
    public void Sequence_keeps_effectors_independent_and_accepts_tracking_loss_as_data()
    {
        var sequence = new SpatialObservationSequence();
        var left = CreateObservation(timestamp: 200, effector: "left-hand");
        var right = CreateObservation(timestamp: 150, effector: "right-hand");
        var lostLeft = CreateObservation(
            timestamp: 201,
            effector: "left-hand",
            confidence: 0,
            state: SpatialTrackingState.Lost);

        Assert.True(sequence.TryAccept(left));
        Assert.True(sequence.TryAccept(right));
        Assert.True(sequence.TryAccept(lostLeft));

        Assert.True(sequence.TryGetLatest("openxr", "left-hand", out var latestLeft));
        Assert.Equal(SpatialTrackingState.Lost, latestLeft.TrackingState);
        Assert.Equal(0, latestLeft.TrackingConfidence);

        Assert.True(sequence.TryGetLatest("openxr", "right-hand", out var latestRight));
        Assert.Equal(150, latestRight.TimestampNanoseconds);
    }

    [Fact]
    public void Observation_rejects_invalid_timestamp_confidence_pose_and_tracking_state()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateObservation(timestamp: -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateObservation(confidence: float.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateObservation(confidence: 1.1f));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CreateObservation(orientation: new Quaternion(0, 0, 0, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CreateObservation(state: (SpatialTrackingState)99));
    }

    private static SpatialPoseObservation CreateObservation(
        long timestamp = 1,
        string effector = "left-hand",
        Vector3? position = null,
        Quaternion? orientation = null,
        float confidence = 1,
        SpatialTrackingState state = SpatialTrackingState.Tracked) =>
        new(
            "openxr",
            effector,
            "device-local",
            timestamp,
            position ?? Vector3.UnitX,
            orientation ?? Quaternion.Identity,
            confidence,
            state);
}
