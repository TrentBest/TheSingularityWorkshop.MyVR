using TheSingularityWorkshop.MyVR;
using Xunit;

namespace MyVR.Core.Tests;

public sealed class ImmersiveSwapchainSelectionTests
{
    [Fact]
    public void Selects_preferred_runtime_supported_format_and_common_stereo_dimensions()
    {
        var views = CreateViews(
            leftWidth: 1800, leftMaxWidth: 2000,
            rightWidth: 1900, rightMaxWidth: 2100,
            leftHeight: 1900, leftMaxHeight: 2000,
            rightHeight: 1800, rightMaxHeight: 2100,
            leftSamples: 4, rightSamples: 2);

        var selection = ImmersiveSwapchainSelection.SelectPrimaryStereo(
            views,
            supportedFormatIds: [44, 50, 97],
            preferredFormatIds: [97, 50]);

        Assert.Equal(97L, selection.FormatId);
        Assert.Equal(1900u, selection.Width);
        Assert.Equal(1900u, selection.Height);
        Assert.Equal(1u, selection.ArraySize);
        Assert.Equal(2u, selection.SampleCount);
    }

    [Fact]
    public void Falls_back_to_first_runtime_format_when_no_preference_is_supported()
    {
        var selection = ImmersiveSwapchainSelection.SelectPrimaryStereo(
            CreateViews(),
            supportedFormatIds: [44, 50],
            preferredFormatIds: [97, 98]);

        Assert.Equal(44L, selection.FormatId);
    }

    [Fact]
    public void Clamps_common_dimensions_to_the_lower_eye_maximum()
    {
        var views = CreateViews(
            leftWidth: 2000, leftMaxWidth: 2050,
            rightWidth: 2200, rightMaxWidth: 2300,
            leftHeight: 1800, leftMaxHeight: 1850,
            rightHeight: 2000, rightMaxHeight: 2100);

        var selection = ImmersiveSwapchainSelection.SelectPrimaryStereo(
            views,
            supportedFormatIds: [44],
            preferredFormatIds: []);

        Assert.Equal(2050u, selection.Width);
        Assert.Equal(1850u, selection.Height);
    }

    [Fact]
    public void Rejects_missing_or_reversed_stereo_view_descriptors()
    {
        var views = CreateViews();

        Assert.Throws<ArgumentException>(() =>
            ImmersiveSwapchainSelection.SelectPrimaryStereo(
                [views[0]],
                supportedFormatIds: [44],
                preferredFormatIds: []));

        Assert.Throws<ArgumentException>(() =>
            ImmersiveSwapchainSelection.SelectPrimaryStereo(
                [views[1], views[0]],
                supportedFormatIds: [44],
                preferredFormatIds: []));
    }

    [Fact]
    public void Rejects_default_uninitialized_view_descriptors()
    {
        Assert.Throws<ArgumentException>(() =>
            ImmersiveSwapchainSelection.SelectPrimaryStereo(
                [default, CreateViews()[1]],
                supportedFormatIds: [44],
                preferredFormatIds: []));
    }

    [Fact]
    public void Rejects_empty_runtime_format_list()
    {
        Assert.Throws<ArgumentException>(() =>
            ImmersiveSwapchainSelection.SelectPrimaryStereo(
                CreateViews(),
                supportedFormatIds: [],
                preferredFormatIds: [44]));
    }

    [Theory]
    [InlineData(0u, 100u)]
    [InlineData(101u, 100u)]
    public void Rejects_invalid_runtime_width_limits(uint recommended, uint maximum)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new ImmersiveViewConfiguration(0, recommended, maximum, 100, 100, 1, 1));
    }

    [Fact]
    public void Rejects_invalid_sample_count_limits()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new ImmersiveViewConfiguration(0, 100, 100, 100, 100, 2, 1));
    }

    private static ImmersiveViewConfiguration[] CreateViews(
        uint leftWidth = 1800,
        uint leftMaxWidth = 2000,
        uint rightWidth = 1800,
        uint rightMaxWidth = 2000,
        uint leftHeight = 1800,
        uint leftMaxHeight = 2000,
        uint rightHeight = 1800,
        uint rightMaxHeight = 2000,
        uint leftSamples = 1,
        uint rightSamples = 1) =>
    [
        new ImmersiveViewConfiguration(0, leftWidth, leftMaxWidth, leftHeight, leftMaxHeight, leftSamples, 4),
        new ImmersiveViewConfiguration(1, rightWidth, rightMaxWidth, rightHeight, rightMaxHeight, rightSamples, 4)
    ];
}
