namespace TheSingularityWorkshop.MyVR;

/// <summary>
/// Runtime-reported limits for one primary-stereo eye's swapchain image rectangle.
/// This value deliberately contains no OpenXR or graphics API types.
/// </summary>
public readonly record struct ImmersiveViewConfiguration
{
    public int EyeIndex { get; }
    public uint RecommendedImageRectWidth { get; }
    public uint MaxImageRectWidth { get; }
    public uint RecommendedImageRectHeight { get; }
    public uint MaxImageRectHeight { get; }
    public uint RecommendedSwapchainSampleCount { get; }
    public uint MaxSwapchainSampleCount { get; }

    public bool IsValid =>
        (EyeIndex is 0 or 1) &&
        RecommendedImageRectWidth > 0 &&
        MaxImageRectWidth > 0 &&
        RecommendedImageRectWidth <= MaxImageRectWidth &&
        RecommendedImageRectHeight > 0 &&
        MaxImageRectHeight > 0 &&
        RecommendedImageRectHeight <= MaxImageRectHeight &&
        RecommendedSwapchainSampleCount > 0 &&
        MaxSwapchainSampleCount > 0 &&
        RecommendedSwapchainSampleCount <= MaxSwapchainSampleCount;

    public ImmersiveViewConfiguration(
        int eyeIndex,
        uint recommendedImageRectWidth,
        uint maxImageRectWidth,
        uint recommendedImageRectHeight,
        uint maxImageRectHeight,
        uint recommendedSwapchainSampleCount,
        uint maxSwapchainSampleCount)
    {
        if (eyeIndex is not (0 or 1))
        {
            throw new ArgumentOutOfRangeException(nameof(eyeIndex), eyeIndex, "Eye index must be 0 (left) or 1 (right).");
        }

        if (recommendedImageRectWidth == 0 ||
            maxImageRectWidth == 0 ||
            recommendedImageRectWidth > maxImageRectWidth)
        {
            throw new ArgumentOutOfRangeException(
                nameof(recommendedImageRectWidth),
                "Recommended width must be positive and no greater than the runtime maximum.");
        }

        if (recommendedImageRectHeight == 0 ||
            maxImageRectHeight == 0 ||
            recommendedImageRectHeight > maxImageRectHeight)
        {
            throw new ArgumentOutOfRangeException(
                nameof(recommendedImageRectHeight),
                "Recommended height must be positive and no greater than the runtime maximum.");
        }

        if (recommendedSwapchainSampleCount == 0 ||
            maxSwapchainSampleCount == 0 ||
            recommendedSwapchainSampleCount > maxSwapchainSampleCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(recommendedSwapchainSampleCount),
                "Recommended sample count must be positive and no greater than the runtime maximum.");
        }

        EyeIndex = eyeIndex;
        RecommendedImageRectWidth = recommendedImageRectWidth;
        MaxImageRectWidth = maxImageRectWidth;
        RecommendedImageRectHeight = recommendedImageRectHeight;
        MaxImageRectHeight = maxImageRectHeight;
        RecommendedSwapchainSampleCount = recommendedSwapchainSampleCount;
        MaxSwapchainSampleCount = maxSwapchainSampleCount;
    }
}

/// <summary>
/// A validated, API-neutral choice applied to one single-layer swapchain per primary-stereo eye.
/// FormatId is an opaque host/runtime token; it is not a graphics SDK enum.
/// </summary>
public readonly record struct ImmersiveSwapchainSelection
{
    public long FormatId { get; }
    public uint Width { get; }
    public uint Height { get; }
    public uint ArraySize { get; }
    public uint SampleCount { get; }

    private ImmersiveSwapchainSelection(
        long formatId,
        uint width,
        uint height,
        uint arraySize,
        uint sampleCount)
    {
        FormatId = formatId;
        Width = width;
        Height = height;
        ArraySize = arraySize;
        SampleCount = sampleCount;
    }

    /// <summary>
    /// Selects a common two-eye primary-stereo configuration using separate single-layer swapchains
    /// from runtime-reported eye limits and formats. Preferred formats are considered in caller-supplied order.
    /// </summary>
    public static ImmersiveSwapchainSelection SelectPrimaryStereo(
        IReadOnlyList<ImmersiveViewConfiguration> views,
        IReadOnlyList<long> supportedFormatIds,
        IReadOnlyList<long> preferredFormatIds)
    {
        ArgumentNullException.ThrowIfNull(views);
        ArgumentNullException.ThrowIfNull(supportedFormatIds);
        ArgumentNullException.ThrowIfNull(preferredFormatIds);

        if (views.Count != 2 ||
            views[0].EyeIndex != 0 ||
            views[1].EyeIndex != 1 ||
            !views[0].IsValid ||
            !views[1].IsValid)
        {
            throw new ArgumentException(
                "Exactly two runtime view configurations are required in left-eye, right-eye order.",
                nameof(views));
        }

        if (supportedFormatIds.Count == 0)
        {
            throw new ArgumentException("The runtime must report at least one supported swapchain format.", nameof(supportedFormatIds));
        }

        var selectedFormat = supportedFormatIds[0];
        foreach (var preferredFormat in preferredFormatIds)
        {
            var supported = false;
            for (var index = 0; index < supportedFormatIds.Count; index++)
            {
                if (supportedFormatIds[index] == preferredFormat)
                {
                    supported = true;
                    break;
                }
            }

            if (supported)
            {
                selectedFormat = preferredFormat;
                break;
            }
        }

        var recommendedWidth = Math.Max(
            views[0].RecommendedImageRectWidth,
            views[1].RecommendedImageRectWidth);
        var maximumWidth = Math.Min(views[0].MaxImageRectWidth, views[1].MaxImageRectWidth);
        var width = Math.Min(recommendedWidth, maximumWidth);

        var recommendedHeight = Math.Max(
            views[0].RecommendedImageRectHeight,
            views[1].RecommendedImageRectHeight);
        var maximumHeight = Math.Min(views[0].MaxImageRectHeight, views[1].MaxImageRectHeight);
        var height = Math.Min(recommendedHeight, maximumHeight);

        // The first Visualize Vulkan path uses single-sample color and depth
        // attachments. Choose the universally required 1x sample mode rather
        // than the runtime's possibly multi-sampled recommendation.
        const uint sampleCount = 1;

        return new ImmersiveSwapchainSelection(
            selectedFormat,
            width,
            height,
            arraySize: 1,
            sampleCount: sampleCount);
    }
}
