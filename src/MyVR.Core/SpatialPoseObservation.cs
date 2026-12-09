using System.Numerics;

namespace TheSingularityWorkshop.MyVR;

/// <summary>
/// Tracking quality reported by a device adapter. This describes observation quality,
/// not whether an Experience action is authorized or has physically succeeded.
/// </summary>
public enum SpatialTrackingState
{
    Tracked = 0,
    NotTracked = 1,
    Lost = 2
}

/// <summary>
/// A timestamped device-space pose normalized into an explicitly named coordinate frame.
/// Raw vendor/controller types stay in the platform host.
/// </summary>
public readonly record struct SpatialPoseObservation
{
    public string SourceId { get; }
    public string EffectorId { get; }
    public string CoordinateFrameId { get; }
    public long TimestampNanoseconds { get; }
    public Vector3 Position { get; }
    public Quaternion Orientation { get; }
    public float TrackingConfidence { get; }
    public SpatialTrackingState TrackingState { get; }

    public SpatialPoseObservation(
        string sourceId,
        string effectorId,
        string coordinateFrameId,
        long timestampNanoseconds,
        Vector3 position,
        Quaternion orientation,
        float trackingConfidence,
        SpatialTrackingState trackingState)
    {
        SourceId = RequireIdentifier(sourceId, nameof(sourceId));
        EffectorId = RequireIdentifier(effectorId, nameof(effectorId));
        CoordinateFrameId = RequireIdentifier(coordinateFrameId, nameof(coordinateFrameId));

        if (timestampNanoseconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(timestampNanoseconds), "Monotonic timestamps cannot be negative.");
        }

        if (!IsFinite(position))
        {
            throw new ArgumentOutOfRangeException(nameof(position), "Position components must be finite.");
        }

        var lengthSquared = orientation.LengthSquared();
        if (!IsFinite(orientation) || !float.IsFinite(lengthSquared) || lengthSquared < 1e-8f)
        {
            throw new ArgumentOutOfRangeException(nameof(orientation), "Orientation must be finite and non-zero.");
        }

        if (!float.IsFinite(trackingConfidence) || trackingConfidence is < 0f or > 1f)
        {
            throw new ArgumentOutOfRangeException(nameof(trackingConfidence), "Tracking confidence must be finite and between zero and one.");
        }

        if (!Enum.IsDefined(trackingState))
        {
            throw new ArgumentOutOfRangeException(nameof(trackingState));
        }

        TimestampNanoseconds = timestampNanoseconds;
        Position = position;
        Orientation = Quaternion.Normalize(orientation);
        TrackingConfidence = trackingConfidence;
        TrackingState = trackingState;
    }

    /// <summary>
    /// Converts this pose using a host-supplied rigid transform. The transform's source
    /// frame must exactly match this observation's frame; units are metres.
    /// </summary>
    public SpatialPoseObservation TransformTo(SpatialCoordinateFrameTransform transform)
    {
        if (!string.Equals(CoordinateFrameId, transform.SourceFrameId, StringComparison.Ordinal))
        {
            throw new ArgumentException(
                $"Transform source frame '{transform.SourceFrameId}' does not match observation frame '{CoordinateFrameId}'.",
                nameof(transform));
        }

        var transformedPosition =
            Vector3.Transform(Position, transform.Rotation) + transform.Translation;
        var transformedOrientation =
            Quaternion.Normalize(Quaternion.Multiply(transform.Rotation, Orientation));

        return new SpatialPoseObservation(
            SourceId,
            EffectorId,
            transform.TargetFrameId,
            TimestampNanoseconds,
            transformedPosition,
            transformedOrientation,
            TrackingConfidence,
            TrackingState);
    }

    private static string RequireIdentifier(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Identifiers must be non-empty.", parameterName);
        }

        return value.Trim();
    }

    private static bool IsFinite(Vector3 value) =>
        float.IsFinite(value.X) && float.IsFinite(value.Y) && float.IsFinite(value.Z);

    private static bool IsFinite(Quaternion value) =>
        float.IsFinite(value.X) &&
        float.IsFinite(value.Y) &&
        float.IsFinite(value.Z) &&
        float.IsFinite(value.W);
}

/// <summary>
/// A rigid transform from one named coordinate frame into another.
/// Translation is expressed in metres and rotation is a normalized quaternion.
/// </summary>
public readonly record struct SpatialCoordinateFrameTransform
{
    public string SourceFrameId { get; }
    public string TargetFrameId { get; }
    public Vector3 Translation { get; }
    public Quaternion Rotation { get; }

    public SpatialCoordinateFrameTransform(
        string sourceFrameId,
        string targetFrameId,
        Vector3 translation,
        Quaternion rotation)
    {
        if (string.IsNullOrWhiteSpace(sourceFrameId))
        {
            throw new ArgumentException("Source frame identifier must be non-empty.", nameof(sourceFrameId));
        }

        if (string.IsNullOrWhiteSpace(targetFrameId))
        {
            throw new ArgumentException("Target frame identifier must be non-empty.", nameof(targetFrameId));
        }

        if (!float.IsFinite(translation.X) ||
            !float.IsFinite(translation.Y) ||
            !float.IsFinite(translation.Z))
        {
            throw new ArgumentOutOfRangeException(nameof(translation), "Translation components must be finite.");
        }

        var lengthSquared = rotation.LengthSquared();
        if (!float.IsFinite(rotation.X) ||
            !float.IsFinite(rotation.Y) ||
            !float.IsFinite(rotation.Z) ||
            !float.IsFinite(rotation.W) ||
            !float.IsFinite(lengthSquared) ||
            lengthSquared < 1e-8f)
        {
            throw new ArgumentOutOfRangeException(nameof(rotation), "Rotation must be finite and non-zero.");
        }

        SourceFrameId = sourceFrameId.Trim();
        TargetFrameId = targetFrameId.Trim();
        Translation = translation;
        Rotation = Quaternion.Normalize(rotation);
    }
}

/// <summary>
/// Retains the latest accepted observation per source/effector pair and rejects
/// duplicate or out-of-order timestamps. This is an ordering guard, not a gesture evaluator.
/// </summary>
public sealed class SpatialObservationSequence
{
    private readonly object _gate = new();
    private readonly Dictionary<(string SourceId, string EffectorId), SpatialPoseObservation> _latest = new();

    public bool TryAccept(SpatialPoseObservation observation)
    {
        var key = (observation.SourceId, observation.EffectorId);

        lock (_gate)
        {
            if (_latest.TryGetValue(key, out var previous) &&
                observation.TimestampNanoseconds <= previous.TimestampNanoseconds)
            {
                return false;
            }

            _latest[key] = observation;
            return true;
        }
    }

    public bool TryGetLatest(
        string sourceId,
        string effectorId,
        out SpatialPoseObservation observation)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceId);
        ArgumentException.ThrowIfNullOrWhiteSpace(effectorId);

        // Observation identifiers are normalized at construction. Normalize lookup
        // keys identically so harmless surrounding whitespace cannot hide a sample.
        var key = (sourceId.Trim(), effectorId.Trim());

        lock (_gate)
        {
            return _latest.TryGetValue(key, out observation);
        }
    }
}
