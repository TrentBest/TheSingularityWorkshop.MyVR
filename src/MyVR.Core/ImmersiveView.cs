using System.Numerics;

namespace TheSingularityWorkshop.MyVR;

/// <summary>
/// A runtime-located primary-stereo eye pose and asymmetric field of view, expressed without graphics SDK types.
/// </summary>
public readonly record struct ImmersiveView
{
    public int EyeIndex { get; }
    public Vector3 Position { get; }
    public Quaternion Orientation { get; }
    public ImmersiveFieldOfView FieldOfView { get; }

    public ImmersiveView(
        int eyeIndex,
        Vector3 position,
        Quaternion orientation,
        ImmersiveFieldOfView fieldOfView)
    {
        if (eyeIndex is not (0 or 1))
        {
            throw new ArgumentOutOfRangeException(nameof(eyeIndex), eyeIndex, "Eye index must be 0 (left) or 1 (right).");
        }

        if (!float.IsFinite(position.X) || !float.IsFinite(position.Y) || !float.IsFinite(position.Z))
        {
            throw new ArgumentOutOfRangeException(nameof(position), "Eye position components must be finite.");
        }

        var orientationLengthSquared = orientation.LengthSquared();
        if (!float.IsFinite(orientation.X) ||
            !float.IsFinite(orientation.Y) ||
            !float.IsFinite(orientation.Z) ||
            !float.IsFinite(orientation.W) ||
            !float.IsFinite(orientationLengthSquared) ||
            orientationLengthSquared < 1e-8f)
        {
            throw new ArgumentOutOfRangeException(nameof(orientation), "Eye orientation must be finite and non-zero.");
        }

        if (!fieldOfView.IsValid)
        {
            throw new ArgumentException("The eye field of view must contain finite, ordered angles.", nameof(fieldOfView));
        }

        EyeIndex = eyeIndex;
        Position = position;
        Orientation = Quaternion.Normalize(orientation);
        FieldOfView = fieldOfView;
    }
}

/// <summary>An asymmetric eye field of view in radians, using OpenXR's left/right/up/down angle convention.</summary>
public readonly record struct ImmersiveFieldOfView
{
    public float AngleLeft { get; }
    public float AngleRight { get; }
    public float AngleUp { get; }
    public float AngleDown { get; }

    public bool IsValid =>
        float.IsFinite(AngleLeft) &&
        float.IsFinite(AngleRight) &&
        float.IsFinite(AngleUp) &&
        float.IsFinite(AngleDown) &&
        AngleLeft < AngleRight &&
        AngleDown < AngleUp;

    public ImmersiveFieldOfView(float angleLeft, float angleRight, float angleUp, float angleDown)
    {
        if (!float.IsFinite(angleLeft) ||
            !float.IsFinite(angleRight) ||
            !float.IsFinite(angleUp) ||
            !float.IsFinite(angleDown) ||
            angleLeft >= angleRight ||
            angleDown >= angleUp)
        {
            throw new ArgumentException("Field-of-view angles must be finite and ordered left-to-right and down-to-up.");
        }

        AngleLeft = angleLeft;
        AngleRight = angleRight;
        AngleUp = angleUp;
        AngleDown = angleDown;
    }
}
