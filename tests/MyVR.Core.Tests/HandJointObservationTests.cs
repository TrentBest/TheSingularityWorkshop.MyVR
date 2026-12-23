using System.Numerics;
using TheSingularityWorkshop.MyVR;
using Xunit;

namespace MyVR.Core.Tests;

public sealed class HandJointObservationTests
{
    [Theory]
    [InlineData(TrackedHandSide.Left, TrackedHandJoint.IndexTip, "left-hand:index-tip")]
    [InlineData(TrackedHandSide.Right, TrackedHandJoint.Palm, "right-hand:palm")]
    [InlineData(TrackedHandSide.Left, TrackedHandJoint.ThumbMetacarpal, "left-hand:thumb-metacarpal")]
    [InlineData(TrackedHandSide.Right, TrackedHandJoint.LittleIntermediate, "right-hand:little-intermediate")]
    public void Effector_identifier_is_stable_and_side_specific(
        TrackedHandSide side,
        TrackedHandJoint joint,
        string expected)
    {
        Assert.Equal(expected, HandJointObservation.GetEffectorId(side, joint));
    }

    [Fact]
    public void Joint_observation_preserves_pose_time_frame_and_tracking_loss()
    {
        var pose = CreatePose(
            TrackedHandSide.Left,
            TrackedHandJoint.IndexTip,
            timestamp: 987654321,
            confidence: 0,
            state: SpatialTrackingState.Lost);

        var observation = new HandJointObservation(
            TrackedHandSide.Left,
            TrackedHandJoint.IndexTip,
            pose);

        Assert.Equal(TrackedHandSide.Left, observation.Side);
        Assert.Equal(TrackedHandJoint.IndexTip, observation.Joint);
        Assert.Equal(987654321, observation.TimestampNanoseconds);
        Assert.Equal("device-local", observation.Pose.CoordinateFrameId);
        Assert.Equal(0, observation.Pose.TrackingConfidence);
        Assert.Equal(SpatialTrackingState.Lost, observation.Pose.TrackingState);
    }

    [Fact]
    public void Joint_observation_rejects_pose_with_another_effector_identity()
    {
        var pose = CreatePose(
            TrackedHandSide.Right,
            TrackedHandJoint.IndexTip);

        Assert.Throws<ArgumentException>(() =>
            new HandJointObservation(TrackedHandSide.Left, TrackedHandJoint.IndexTip, pose));
    }

    [Fact]
    public void Joint_observation_rejects_unknown_side_and_joint_values()
    {
        var pose = CreatePose(TrackedHandSide.Left, TrackedHandJoint.Palm);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new HandJointObservation((TrackedHandSide)99, TrackedHandJoint.Palm, pose));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new HandJointObservation(TrackedHandSide.Left, (TrackedHandJoint)99, pose));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            HandJointObservation.GetEffectorId((TrackedHandSide)99, TrackedHandJoint.Palm));
    }

    [Fact]
    public void Joint_enum_covers_the_twenty_six_primary_hand_joints()
    {
        Assert.Equal(26, Enum.GetValues<TrackedHandJoint>().Length);
    }

    private static SpatialPoseObservation CreatePose(
        TrackedHandSide side,
        TrackedHandJoint joint,
        long timestamp = 1,
        float confidence = 1,
        SpatialTrackingState state = SpatialTrackingState.Tracked) =>
        new(
            "openxr",
            HandJointObservation.GetEffectorId(side, joint),
            "device-local",
            timestamp,
            Vector3.Zero,
            Quaternion.Identity,
            confidence,
            state);
}
