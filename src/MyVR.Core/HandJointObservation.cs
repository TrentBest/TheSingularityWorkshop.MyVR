namespace TheSingularityWorkshop.MyVR;

/// <summary>
/// Identifies the tracked hand that produced a joint observation.
/// </summary>
public enum TrackedHandSide
{
    Left = 0,
    Right = 1
}

/// <summary>
/// Joint identifiers from the OpenXR EXT hand-joint set, expressed without SDK types.
/// The Android adapter is responsible for mapping runtime joint indices to these values.
/// </summary>
public enum TrackedHandJoint
{
    Palm = 0,
    Wrist = 1,
    ThumbMetacarpal = 2,
    ThumbProximal = 3,
    ThumbDistal = 4,
    ThumbTip = 5,
    IndexMetacarpal = 6,
    IndexProximal = 7,
    IndexIntermediate = 8,
    IndexDistal = 9,
    IndexTip = 10,
    MiddleMetacarpal = 11,
    MiddleProximal = 12,
    MiddleIntermediate = 13,
    MiddleDistal = 14,
    MiddleTip = 15,
    RingMetacarpal = 16,
    RingProximal = 17,
    RingIntermediate = 18,
    RingDistal = 19,
    RingTip = 20,
    LittleMetacarpal = 21,
    LittleProximal = 22,
    LittleIntermediate = 23,
    LittleDistal = 24,
    LittleTip = 25
}

/// <summary>
/// A typed, SDK-neutral observation of one joint in a tracked hand.
/// Pose timestamps, coordinate frames, confidence, and tracking-loss semantics
/// are inherited from <see cref="SpatialPoseObservation"/>.
/// This value does not infer gestures or authorize Experience actions.
/// </summary>
public readonly record struct HandJointObservation
{
    public TrackedHandSide Side { get; }
    public TrackedHandJoint Joint { get; }
    public SpatialPoseObservation Pose { get; }

    public long TimestampNanoseconds => Pose.TimestampNanoseconds;

    public HandJointObservation(
        TrackedHandSide side,
        TrackedHandJoint joint,
        SpatialPoseObservation pose)
    {
        if (!Enum.IsDefined(side))
        {
            throw new ArgumentOutOfRangeException(nameof(side));
        }

        if (!Enum.IsDefined(joint))
        {
            throw new ArgumentOutOfRangeException(nameof(joint));
        }

        var expectedEffectorId = GetEffectorId(side, joint);
        if (!string.Equals(pose.EffectorId, expectedEffectorId, StringComparison.Ordinal))
        {
            throw new ArgumentException(
                $"The pose effector must be '{expectedEffectorId}' for this hand joint.",
                nameof(pose));
        }

        Side = side;
        Joint = joint;
        Pose = pose;
    }

    /// <summary>
    /// Returns the stable effector identifier expected by the portable pose sequence
    /// and shared spatial-observation adapters.
    /// </summary>
    public static string GetEffectorId(TrackedHandSide side, TrackedHandJoint joint)
    {
        if (!Enum.IsDefined(side))
        {
            throw new ArgumentOutOfRangeException(nameof(side));
        }

        if (!Enum.IsDefined(joint))
        {
            throw new ArgumentOutOfRangeException(nameof(joint));
        }

        var sideName = side == TrackedHandSide.Left ? "left" : "right";
        var jointName = ToKebabCase(joint.ToString());
        return $"{sideName}-hand:{jointName}";
    }

    private static string ToKebabCase(string value)
    {
        var result = new System.Text.StringBuilder(value.Length + 4);
        for (var index = 0; index < value.Length; index++)
        {
            var character = value[index];
            if (char.IsUpper(character) && index > 0)
            {
                result.Append('-');
            }

            result.Append(char.ToLowerInvariant(character));
        }

        return result.ToString();
    }
}
