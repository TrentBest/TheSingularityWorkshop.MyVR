namespace TheSingularityWorkshop.MyVR;

/// <summary>
/// Stack-local, allocation-free guard for one host-owned immersive frame's stereo
/// view and swapchain-image lifecycle. It contains no graphics SDK types.
/// Keep one instance per xrWaitFrame/xrBeginFrame sequence; do not copy it.
/// </summary>
public struct ImmersiveFrameSubmission
{
    private bool _initialized;
    private bool _begun;
    private bool _hasStereoViews;
    private ImmersiveView _leftView;
    private ImmersiveView _rightView;
    private bool _leftAcquired;
    private bool _rightAcquired;
    private bool _leftWaited;
    private bool _rightWaited;
    private bool _leftReleased;
    private bool _rightReleased;
    private bool _leftRendered;
    private bool _rightRendered;
    private uint _leftImageIndex;
    private uint _rightImageIndex;
    private bool _projectionLayerPrepared;
    private bool _completed;

    public long PredictedDisplayTime { get; }
    public bool ShouldRender { get; }
    public bool IsComplete => _completed;
    public bool IsAborted { get; private set; }
    public bool ProjectionLayerPrepared => _projectionLayerPrepared;
    public bool HasStereoViews => _hasStereoViews;

    public ImmersiveView LeftView
    {
        get
        {
            EnsureStereoViewsLocated();
            return _leftView;
        }
    }

    public ImmersiveView RightView
    {
        get
        {
            EnsureStereoViewsLocated();
            return _rightView;
        }
    }

    public ImmersiveFrameSubmission(long predictedDisplayTime, bool shouldRender)
    {
        _initialized = true;
        _begun = false;
        _hasStereoViews = false;
        _leftView = default;
        _rightView = default;
        _leftAcquired = false;
        _rightAcquired = false;
        _leftWaited = false;
        _rightWaited = false;
        _leftReleased = false;
        _rightReleased = false;
        _leftRendered = false;
        _rightRendered = false;
        _leftImageIndex = 0;
        _rightImageIndex = 0;
        _projectionLayerPrepared = false;
        _completed = false;
        IsAborted = false;

        // OpenXR time has an implementation-defined epoch. Zero and negative
        // timestamps are valid; MyVR preserves the runtime value unchanged.
        PredictedDisplayTime = predictedDisplayTime;
        ShouldRender = shouldRender;
    }

    public void Begin()
    {
        EnsureNotCompleted();
        if (_begun)
        {
            throw new InvalidOperationException("The frame has already begun.");
        }

        _begun = true;
    }

    public void LocateStereoViews(ImmersiveView leftView, ImmersiveView rightView)
    {
        EnsureBegun();
        EnsureShouldRender();
        if (_hasStereoViews)
        {
            throw new InvalidOperationException("Stereo views have already been located for this frame.");
        }

        if (leftView.EyeIndex != 0 || rightView.EyeIndex != 1)
        {
            throw new ArgumentException(
                "Stereo views must be supplied in left-eye (0), right-eye (1) order.");
        }

        _leftView = leftView;
        _rightView = rightView;
        _hasStereoViews = true;
    }

    public void AcquireSwapchainImage(int eyeIndex, uint imageIndex)
    {
        EnsureBegun();
        EnsureShouldRender();
        EnsureStereoViewsLocated();

        switch (eyeIndex)
        {
            case 0:
                if (_leftAcquired)
                {
                    throw new InvalidOperationException("The left eye already owns an acquired swapchain image.");
                }

                _leftAcquired = true;
                _leftImageIndex = imageIndex;
                break;

            case 1:
                if (_rightAcquired)
                {
                    throw new InvalidOperationException("The right eye already owns an acquired swapchain image.");
                }

                _rightAcquired = true;
                _rightImageIndex = imageIndex;
                break;

            default:
                throw InvalidEyeIndex(eyeIndex);
        }
    }

    public void WaitSwapchainImage(int eyeIndex)
    {
        EnsureBegun();

        switch (eyeIndex)
        {
            case 0:
                if (!_leftAcquired)
                {
                    throw new InvalidOperationException("The left eye has no acquired swapchain image.");
                }

                if (_leftWaited)
                {
                    throw new InvalidOperationException("The left eye's swapchain image has already been waited.");
                }

                _leftWaited = true;
                break;

            case 1:
                if (!_rightAcquired)
                {
                    throw new InvalidOperationException("The right eye has no acquired swapchain image.");
                }

                if (_rightWaited)
                {
                    throw new InvalidOperationException("The right eye's swapchain image has already been waited.");
                }

                _rightWaited = true;
                break;

            default:
                throw InvalidEyeIndex(eyeIndex);
        }
    }

    public void ReleaseSwapchainImage(int eyeIndex)
    {
        EnsureBegun();

        switch (eyeIndex)
        {
            case 0:
                if (!_leftWaited)
                {
                    throw new InvalidOperationException("The left eye's swapchain image must be waited before release.");
                }

                if (_leftReleased)
                {
                    throw new InvalidOperationException("The left eye's swapchain image has already been released.");
                }

                _leftReleased = true;
                break;

            case 1:
                if (!_rightWaited)
                {
                    throw new InvalidOperationException("The right eye's swapchain image must be waited before release.");
                }

                if (_rightReleased)
                {
                    throw new InvalidOperationException("The right eye's swapchain image has already been released.");
                }

                _rightReleased = true;
                break;

            default:
                throw InvalidEyeIndex(eyeIndex);
        }
    }

    /// <summary>
    /// Records that the host completed GPU rendering into an acquired and waited
    /// eye image. Aborted diagnostic frames may release images without rendering;
    /// a projection layer may not.
    /// </summary>
    public void MarkSwapchainImageRendered(int eyeIndex)
    {
        EnsureBegun();

        switch (eyeIndex)
        {
            case 0:
                if (!_leftAcquired || !_leftWaited)
                {
                    throw new InvalidOperationException(
                        "The left eye image must be acquired and waited before rendering can be recorded.");
                }

                if (_leftReleased)
                {
                    throw new InvalidOperationException(
                        "The left eye image must remain acquired until its rendering is complete.");
                }

                if (_leftRendered)
                {
                    throw new InvalidOperationException("The left eye image has already been marked rendered.");
                }

                _leftRendered = true;
                break;

            case 1:
                if (!_rightAcquired || !_rightWaited)
                {
                    throw new InvalidOperationException(
                        "The right eye image must be acquired and waited before rendering can be recorded.");
                }

                if (_rightReleased)
                {
                    throw new InvalidOperationException(
                        "The right eye image must remain acquired until its rendering is complete.");
                }

                if (_rightRendered)
                {
                    throw new InvalidOperationException("The right eye image has already been marked rendered.");
                }

                _rightRendered = true;
                break;

            default:
                throw InvalidEyeIndex(eyeIndex);
        }
    }

    public uint GetAcquiredImageIndex(int eyeIndex)
    {
        EnsureBegun();

        return eyeIndex switch
        {
            0 when _leftAcquired => _leftImageIndex,
            1 when _rightAcquired => _rightImageIndex,
            0 or 1 => throw new InvalidOperationException($"Eye {eyeIndex} has no acquired swapchain image."),
            _ => throw InvalidEyeIndex(eyeIndex)
        };
    }

    public void PrepareProjectionLayer()
    {
        EnsureBegun();
        EnsureShouldRender();
        EnsureStereoViewsLocated();

        if (!_leftAcquired || !_rightAcquired ||
            !_leftWaited || !_rightWaited ||
            !_leftRendered || !_rightRendered ||
            !_leftReleased || !_rightReleased)
        {
            throw new InvalidOperationException(
                "A stereo projection layer requires both eye images to be acquired, waited, rendered, and released.");
        }

        if (_projectionLayerPrepared)
        {
            throw new InvalidOperationException("A projection layer has already been prepared for this frame.");
        }

        _projectionLayerPrepared = true;
    }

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
            (_hasStereoViews || _leftAcquired || _rightAcquired ||
             _leftWaited || _rightWaited || _leftReleased || _rightReleased ||
             _projectionLayerPrepared))
        {
            throw new InvalidOperationException(
                "A frame the runtime does not want rendered must end without views, swapchain images, or layers.");
        }

        _completed = true;
    }

    public void Abort()
    {
        EnsureBegun();
        EnsureNotCompleted();

        if ((_leftAcquired && !_leftReleased) || (_rightAcquired && !_rightReleased))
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
        if (!_initialized)
        {
            throw new InvalidOperationException("The frame tracker must be constructed before use.");
        }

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
        if (!_hasStereoViews)
        {
            throw new InvalidOperationException("Both stereo views must be located before acquiring swapchain images.");
        }
    }

    private static ArgumentOutOfRangeException InvalidEyeIndex(int eyeIndex) =>
        new(nameof(eyeIndex), eyeIndex, "Eye index must be 0 (left) or 1 (right).");
}
