namespace TheSingularityWorkshop.MyVR;

/// <summary>
/// Validates one host-owned immersive frame's stereo view and swapchain-image lifecycle.
/// It contains no OpenXR or graphics SDK types; the device adapter translates native events into these transitions.
/// </summary>
public sealed class ImmersiveFrameSubmission
{
    private readonly Dictionary<int, uint> _acquiredImages = [];
    private readonly HashSet<int> _waitedEyes = [];
    private readonly HashSet<int> _releasedEyes = [];
    private bool _begun;
    private IReadOnlyList<ImmersiveView>? _views;
    private bool _projectionLayerPrepared;
    private bool _completed;

    public long PredictedDisplayTime { get; }
    public bool ShouldRender { get; }
    public bool IsComplete => _completed;
    public bool IsAborted { get; private set; }
    public bool ProjectionLayerPrepared => _projectionLayerPrepared;
    public IReadOnlyList<ImmersiveView> Views => _views ?? Array.Empty<ImmersiveView>();

    public ImmersiveFrameSubmission(long predictedDisplayTime, bool shouldRender)
    {
        if (predictedDisplayTime <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(predictedDisplayTime),
                "Predicted display time must be a positive runtime timestamp.");
        }

        PredictedDisplayTime = predictedDisplayTime;
        ShouldRender = shouldRender;
    }

    /// <summary>Records a successful xrBeginFrame-equivalent transition.</summary>
    public void Begin()
    {
        EnsureNotCompleted();
        if (_begun)
        {
            throw new InvalidOperationException("The frame has already begun.");
        }

        _begun = true;
    }

    /// <summary>Records that the runtime located exactly the two primary-stereo views for this frame.</summary>
    public void LocateStereoViews(IReadOnlyList<ImmersiveView> views)
    {
        ArgumentNullException.ThrowIfNull(views);
        EnsureBegun();
        EnsureShouldRender();
        if (_views is not null)
        {
            throw new InvalidOperationException("Stereo views have already been located for this frame.");
        }

        if (views.Count != 2)
        {
            throw new ArgumentOutOfRangeException(
                nameof(views),
                views.Count,
                "MyVR requires exactly two primary-stereo views.");
        }

        if (views[0].EyeIndex != 0 || views[1].EyeIndex != 1)
        {
            throw new ArgumentException(
                "Stereo views must be supplied in left-eye (0), right-eye (1) order.",
                nameof(views));
        }

        _views = Array.AsReadOnly(new[] { views[0], views[1] });
    }

    /// <summary>Records acquisition of one eye's swapchain image.</summary>
    public void AcquireSwapchainImage(int eyeIndex, uint imageIndex)
    {
        EnsureBegun();
        EnsureShouldRender();
        EnsureStereoViewsLocated();
        ValidateEyeIndex(eyeIndex);

        if (_acquiredImages.ContainsKey(eyeIndex))
        {
            throw new InvalidOperationException($"Eye {eyeIndex} already owns an acquired swapchain image.");
        }

        _acquiredImages.Add(eyeIndex, imageIndex);
    }

    /// <summary>Records a successful wait for an image previously acquired by this frame.</summary>
    public void WaitSwapchainImage(int eyeIndex)
    {
        EnsureBegun();
        ValidateEyeIndex(eyeIndex);
        EnsureAcquired(eyeIndex);

        if (!_waitedEyes.Add(eyeIndex))
        {
            throw new InvalidOperationException($"Eye {eyeIndex}'s swapchain image has already been waited.");
        }
    }

    /// <summary>Records release of an image after its wait and GPU work have completed.</summary>
    public void ReleaseSwapchainImage(int eyeIndex)
    {
        EnsureBegun();
        ValidateEyeIndex(eyeIndex);

        if (!_waitedEyes.Contains(eyeIndex))
        {
            throw new InvalidOperationException($"Eye {eyeIndex}'s swapchain image must be waited before release.");
        }

        if (!_releasedEyes.Add(eyeIndex))
        {
            throw new InvalidOperationException($"Eye {eyeIndex}'s swapchain image has already been released.");
        }
    }

    /// <summary>
    /// Records that a complete two-view projection layer has been prepared for xrEndFrame.
    /// Both eye images must already have been released to the runtime.
    /// </summary>
    public void PrepareProjectionLayer()
    {
        EnsureBegun();
        EnsureShouldRender();
        EnsureStereoViewsLocated();

        if (_acquiredImages.Count != 2 || _waitedEyes.Count != 2 || _releasedEyes.Count != 2)
        {
            throw new InvalidOperationException(
                "A stereo projection layer requires both eye images to be acquired, waited, and released.");
        }

        if (_projectionLayerPrepared)
        {
            throw new InvalidOperationException("A projection layer has already been prepared for this frame.");
        }

        _projectionLayerPrepared = true;
    }

    /// <summary>Records successful completion of xrEndFrame.</summary>
    public void Complete()
    {
        EnsureBegun();
        EnsureNotCompleted();

        if (ShouldRender && !_projectionLayerPrepared)
        {
            throw new InvalidOperationException(
                "A renderable frame must prepare its complete stereo projection layer before completion.");
        }

        if (!ShouldRender &&
            (_views is not null || _acquiredImages.Count != 0 || _waitedEyes.Count != 0 ||
             _releasedEyes.Count != 0 || _projectionLayerPrepared))
        {
            throw new InvalidOperationException(
                "A frame the runtime does not want rendered must end without views, swapchain images, or layers.");
        }

        _completed = true;
    }

    /// <summary>
    /// Records a frame that ended without a projection layer after any successfully waited images were released.
    /// This is the failure path for view-location, rendering, or submission errors.
    /// </summary>
    public void Abort()
    {
        EnsureBegun();
        EnsureNotCompleted();

        if (_acquiredImages.Keys.Any(eye => !_releasedEyes.Contains(eye)))
        {
            throw new InvalidOperationException(
                "Every successfully waited swapchain image must be released before aborting the frame.");
        }

        _completed = true;
        IsAborted = true;
    }

    private void EnsureBegun()
    {
        EnsureNotCompleted();
        if (!_begun)
        {
            throw new InvalidOperationException("The frame must begin before views or swapchain images are processed.");
        }
    }

    private void EnsureNotCompleted()
    {
        if (_completed)
        {
            throw new InvalidOperationException("The frame has already completed.");
        }
    }

    private void EnsureShouldRender()
    {
        if (!ShouldRender)
        {
            throw new InvalidOperationException("The runtime marked this frame as not requiring rendering.");
        }
    }

    private void EnsureStereoViewsLocated()
    {
        if (_views is null)
        {
            throw new InvalidOperationException("Both stereo views must be located before acquiring swapchain images.");
        }
    }

    private void EnsureAcquired(int eyeIndex)
    {
        if (!_acquiredImages.ContainsKey(eyeIndex))
        {
            throw new InvalidOperationException($"Eye {eyeIndex} has no acquired swapchain image.");
        }
    }

    private static void ValidateEyeIndex(int eyeIndex)
    {
        if (eyeIndex is not (0 or 1))
        {
            throw new ArgumentOutOfRangeException(
                nameof(eyeIndex),
                eyeIndex,
                "Eye index must be 0 (left) or 1 (right).");
        }
    }
}
