using System.Numerics;
using TheSingularityWorkshop.MyVR;
using Xunit;

namespace MyVR.Core.Tests;

public sealed class ImmersiveViewTests
{
    [Fact]
    public void Eye_pose_normalizes_orientation_and_preserves_asymmetric_fov()
    {
        var fov = new ImmersiveFieldOfView(-0.7f, 0.9f, 0.8f, -0.6f);
        var view = new ImmersiveView(1, new Vector3(0.03f, 1.6f, 0f), new Quaternion(0, 0, 0, 2), fov);

        Assert.Equal(1f, view.Orientation.Length(), 5);
        Assert.Equal(-0.7f, view.FieldOfView.AngleLeft);
        Assert.Equal(0.9f, view.FieldOfView.AngleRight);
        Assert.Equal(0.8f, view.FieldOfView.AngleUp);
        Assert.Equal(-0.6f, view.FieldOfView.AngleDown);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void Eye_pose_rejects_invalid_eye_index(int eyeIndex)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new ImmersiveView(eyeIndex, Vector3.Zero, Quaternion.Identity, CreateFov()));
    }

    [Fact]
    public void Eye_pose_rejects_non_finite_position()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new ImmersiveView(0, new Vector3(float.NaN, 0, 0), Quaternion.Identity, CreateFov()));
    }

    [Fact]
    public void Eye_pose_rejects_zero_or_non_finite_orientation()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new ImmersiveView(0, Vector3.Zero, default, CreateFov()));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new ImmersiveView(0, Vector3.Zero, new Quaternion(0, 0, float.PositiveInfinity, 1), CreateFov()));
    }

    [Fact]
    public void Field_of_view_rejects_non_finite_or_unordered_angles()
    {
        Assert.Throws<ArgumentException>(() => new ImmersiveFieldOfView(0.5f, -0.5f, 0.5f, -0.5f));
        Assert.Throws<ArgumentException>(() => new ImmersiveFieldOfView(-0.5f, 0.5f, float.NaN, -0.5f));
    }

    private static ImmersiveFieldOfView CreateFov() =>
        new(-0.8f, 0.8f, 0.8f, -0.8f);
}
