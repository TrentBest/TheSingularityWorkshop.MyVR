using TheSingularityWorkshop.MyVR;
using Xunit;

namespace MyVR.Core.Tests;

public sealed class ImmersiveFrameSubmissionTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-123456789)]
    [InlineData(123456789)]
    public void Frame_preserves_runtime_timestamp_without_assuming_epoch_origin(long timestamp)
    {
        var frame = new ImmersiveFrameSubmission(timestamp, shouldRender: false);

        Assert.Equal(timestamp, frame.PredictedDisplayTime);
    }

    [Fact]
    public void Stereo_frame_requires_two_views_and_complete_image_lifecycle()
    {
        var frame = new ImmersiveFrameSubmission(123456789, shouldRender: true);
        frame.Begin();
        var views = CreateStereoViews();
        frame.LocateStereoViews(views[0], views[1]);

        frame.AcquireSwapchainImage(0, 3);
        frame.WaitSwapchainImage(0);
        frame.MarkSwapchainImageRendered(0);
        frame.ReleaseSwapchainImage(0);

        frame.AcquireSwapchainImage(1, 4);
        frame.WaitSwapchainImage(1);
        frame.MarkSwapchainImageRendered(1);
        frame.ReleaseSwapchainImage(1);

        frame.PrepareProjectionLayer();
        frame.Complete();

        Assert.True(frame.IsComplete);
        Assert.False(frame.IsAborted);
        Assert.True(frame.ProjectionLayerPrepared);
    }

    [Fact]
    public void Frame_preserves_independent_runtime_swapchain_image_indices_for_each_eye()
    {
        var frame = CreateLocatedFrame();
        frame.AcquireSwapchainImage(0, 7);
        frame.AcquireSwapchainImage(1, 2);

        Assert.Equal(7u, frame.GetAcquiredImageIndex(0));
        Assert.Equal(2u, frame.GetAcquiredImageIndex(1));
    }

    [Fact]
    public void Aborted_stereo_frame_releases_both_images_without_preparing_a_projection_layer()
    {
        var frame = CreateLocatedFrame();
        frame.AcquireSwapchainImage(0, 5);
        frame.AcquireSwapchainImage(1, 1);
        frame.WaitSwapchainImage(1);
        frame.WaitSwapchainImage(0);
        frame.ReleaseSwapchainImage(0);
        frame.ReleaseSwapchainImage(1);

        Assert.Equal(5u, frame.GetAcquiredImageIndex(0));
        Assert.Equal(1u, frame.GetAcquiredImageIndex(1));

        frame.Abort();

        Assert.True(frame.IsComplete);
        Assert.True(frame.IsAborted);
        Assert.False(frame.ProjectionLayerPrepared);
    }

    [Fact]
    public void Frame_rejects_duplicate_or_reversed_eye_order()
    {
        var duplicateViews = CreateStereoViews();
        duplicateViews[1] = duplicateViews[0];
        var frame = new ImmersiveFrameSubmission(123, shouldRender: true);
        frame.Begin();

        Assert.Throws<ArgumentException>(() => frame.LocateStereoViews(duplicateViews[0], duplicateViews[0]));
        Assert.Throws<ArgumentException>(() => frame.LocateStereoViews(CreateStereoViews()[1], CreateStereoViews()[0]));
    }

    [Fact]
    public void Frame_preserves_the_runtime_located_pose_and_fov_for_both_eyes()
    {
        var views = CreateStereoViews();
        var frame = new ImmersiveFrameSubmission(123, shouldRender: true);
        frame.Begin();
        frame.LocateStereoViews(views[0], views[1]);

        Assert.Equal(views[0], frame.LeftView);
        Assert.Equal(views[1], frame.RightView);
    }

    [Fact]
    public void Frame_rejects_image_acquisition_before_stereo_views_are_located()
    {
        var frame = new ImmersiveFrameSubmission(1, shouldRender: true);
        frame.Begin();

        Assert.Throws<InvalidOperationException>(() => frame.AcquireSwapchainImage(0, 0));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void Frame_rejects_eye_indices_outside_primary_stereo(int eyeIndex)
    {
        var frame = CreateLocatedFrame();

        Assert.Throws<ArgumentOutOfRangeException>(() => frame.AcquireSwapchainImage(eyeIndex, 0));
    }

    [Fact]
    public void Frame_rejects_duplicate_image_acquisition_for_an_eye()
    {
        var frame = CreateLocatedFrame();
        frame.AcquireSwapchainImage(0, 5);

        Assert.Throws<InvalidOperationException>(() => frame.AcquireSwapchainImage(0, 6));
    }

    [Fact]
    public void Frame_requires_acquisition_before_wait_and_wait_before_release()
    {
        var frame = CreateLocatedFrame();

        Assert.Throws<InvalidOperationException>(() => frame.WaitSwapchainImage(0));
        Assert.Throws<InvalidOperationException>(() => frame.ReleaseSwapchainImage(0));

        frame.AcquireSwapchainImage(0, 7);
        Assert.Throws<InvalidOperationException>(() => frame.ReleaseSwapchainImage(0));

        frame.WaitSwapchainImage(0);
        frame.ReleaseSwapchainImage(0);
    }

    [Fact]
    public void Frame_rejects_projection_layer_when_both_images_were_released_without_rendering()
    {
        var frame = CreateLocatedFrame();
        frame.AcquireSwapchainImage(0, 1);
        frame.WaitSwapchainImage(0);
        frame.ReleaseSwapchainImage(0);
        frame.AcquireSwapchainImage(1, 2);
        frame.WaitSwapchainImage(1);
        frame.ReleaseSwapchainImage(1);

        Assert.Throws<InvalidOperationException>(() => frame.PrepareProjectionLayer());
    }

    [Fact]
    public void Frame_requires_rendering_after_wait_and_before_release_for_each_eye()
    {
        var frame = CreateLocatedFrame();
        frame.AcquireSwapchainImage(0, 1);

        Assert.Throws<InvalidOperationException>(() => frame.MarkSwapchainImageRendered(0));

        frame.WaitSwapchainImage(0);
        frame.MarkSwapchainImageRendered(0);
        frame.ReleaseSwapchainImage(0);

        Assert.Throws<InvalidOperationException>(() => frame.MarkSwapchainImageRendered(0));
        Assert.Throws<InvalidOperationException>(() => frame.MarkSwapchainImageRendered(1));
    }

    [Fact]
    public void Frame_rejects_projection_layer_when_only_one_eye_was_rendered()
    {
        var frame = CreateLocatedFrame();
        frame.AcquireSwapchainImage(0, 1);
        frame.WaitSwapchainImage(0);
        frame.MarkSwapchainImageRendered(0);
        frame.ReleaseSwapchainImage(0);

        frame.AcquireSwapchainImage(1, 2);
        frame.WaitSwapchainImage(1);
        frame.ReleaseSwapchainImage(1);

        Assert.Throws<InvalidOperationException>(() => frame.PrepareProjectionLayer());
    }

    [Fact]
    public void Frame_rejects_duplicate_render_completion_for_an_eye()
    {
        var frame = CreateLocatedFrame();
        frame.AcquireSwapchainImage(0, 1);
        frame.WaitSwapchainImage(0);
        frame.MarkSwapchainImageRendered(0);

        Assert.Throws<InvalidOperationException>(() => frame.MarkSwapchainImageRendered(0));

        frame.ReleaseSwapchainImage(0);
        frame.Abort();
    }


    [Fact]
    public void Runtime_not_rendering_frame_completes_without_views_or_layers()
    {
        var frame = new ImmersiveFrameSubmission(42, shouldRender: false);
        frame.Begin();
        frame.Complete();

        Assert.True(frame.IsComplete);
        Assert.False(frame.IsAborted);
        Assert.False(frame.ProjectionLayerPrepared);
    }

    [Fact]
    public void Runtime_not_rendering_frame_rejects_view_or_image_work()
    {
        var frame = new ImmersiveFrameSubmission(42, shouldRender: false);
        frame.Begin();

        var views = CreateStereoViews();
        Assert.Throws<InvalidOperationException>(() => frame.LocateStereoViews(views[0], views[1]));
        Assert.Throws<InvalidOperationException>(() => frame.AcquireSwapchainImage(0, 0));
    }

    [Fact]
    public void Aborted_frame_must_release_every_acquired_image()
    {
        var frame = CreateLocatedFrame();
        frame.AcquireSwapchainImage(0, 2);

        Assert.Throws<InvalidOperationException>(() => frame.Abort());

        frame.WaitSwapchainImage(0);
        frame.ReleaseSwapchainImage(0);
        frame.Abort();

        Assert.True(frame.IsComplete);
        Assert.True(frame.IsAborted);
        Assert.False(frame.ProjectionLayerPrepared);
    }

    [Fact]
    public void Completed_frame_rejects_further_transitions()
    {
        var frame = new ImmersiveFrameSubmission(42, shouldRender: false);
        frame.Begin();
        frame.Complete();

        Assert.Throws<InvalidOperationException>(() => frame.Complete());
        Assert.Throws<InvalidOperationException>(() => frame.Abort());
        Assert.Throws<InvalidOperationException>(() => frame.Begin());
    }

    private static ImmersiveView[] CreateStereoViews() =>
    [
        new ImmersiveView(
            0,
            new System.Numerics.Vector3(-0.032f, 1.65f, 0f),
            System.Numerics.Quaternion.Identity,
            new ImmersiveFieldOfView(-0.8f, 0.8f, 0.8f, -0.8f)),
        new ImmersiveView(
            1,
            new System.Numerics.Vector3(0.032f, 1.65f, 0f),
            System.Numerics.Quaternion.Identity,
            new ImmersiveFieldOfView(-0.8f, 0.8f, 0.8f, -0.8f))
    ];

    private static ImmersiveFrameSubmission CreateLocatedFrame()
    {
        var frame = new ImmersiveFrameSubmission(99, shouldRender: true);
        frame.Begin();
        var views = CreateStereoViews();
        frame.LocateStereoViews(views[0], views[1]);
        return frame;
    }
}
