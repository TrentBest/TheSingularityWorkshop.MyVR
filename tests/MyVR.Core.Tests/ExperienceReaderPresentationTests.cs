using TheSingularityWorkshop.MyVR;
using TheSingularityWorkshop.MyVR.Reading;
using Xunit;

namespace MyVR.Core.Tests;

public sealed class ExperienceReaderPresentationTests
{
    [Fact]
    public void Presentation_projects_dedication_page_and_closing_with_accessible_navigation()
    {
        var session = CreateSession(2);

        var dedication = ExperienceReaderPresentation.Create(session);
        Assert.Equal("Little Lenny and the Big Ocean Problem", dedication.Title);
        Assert.Equal(ExperienceReaderContentKind.Dedication, dedication.CurrentContent.Kind);
        Assert.Equal("Dedication", dedication.ContentAccessibilityLabel);
        Assert.Equal("Content 1 of 4", dedication.ProgressLabel);
        Assert.Equal("Read first page", dedication.NextActionLabel);
        Assert.False(dedication.CanMovePrevious);
        Assert.True(dedication.CanMoveNext);

        Assert.True(session.MoveNext());
        var firstPage = ExperienceReaderPresentation.Create(session);
        Assert.Equal("Page 1 of 2", firstPage.ContentAccessibilityLabel);
        Assert.Equal("Return to dedication", firstPage.PreviousActionLabel);
        Assert.Equal("Next page", firstPage.NextActionLabel);
        Assert.Equal(0.5d, firstPage.Progress);

        Assert.True(session.MoveNext());
        var lastPage = ExperienceReaderPresentation.Create(session);
        Assert.Equal("Read closing", lastPage.NextActionLabel);

        Assert.True(session.MoveNext());
        var closing = ExperienceReaderPresentation.Create(session);
        Assert.Equal(ExperienceReaderContentKind.Closing, closing.CurrentContent.Kind);
        Assert.Equal("Closing", closing.ContentAccessibilityLabel);
        Assert.Equal("Finish reading", closing.NextActionLabel);
        Assert.False(closing.CanMoveNext);
        Assert.Equal(1d, closing.Progress);
    }

    [Theory]
    [InlineData(ExperienceReaderMotionPreference.Standard)]
    [InlineData(ExperienceReaderMotionPreference.Reduced)]
    [InlineData(ExperienceReaderMotionPreference.Static)]
    public void Motion_preferences_preserve_the_same_reading_content_and_navigation(
        ExperienceReaderMotionPreference preference)
    {
        var session = CreateSession(1);

        var presentation = ExperienceReaderPresentation.Create(session, preference);

        Assert.Equal(preference, presentation.MotionPreference);
        Assert.Equal("Dedicated to Mother Earth", presentation.CurrentContent.Text);
        Assert.True(presentation.CanMoveNext);
        Assert.Equal(3, presentation.TotalContentCount);
    }

    [Fact]
    public void Presentation_rejects_null_or_invalid_inputs()
    {
        Assert.Throws<ArgumentNullException>(() => ExperienceReaderPresentation.Create(null!));

        var session = CreateSession(1);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ExperienceReaderPresentation.Create(session, (ExperienceReaderMotionPreference)99));
    }

    [Fact]
    public void Presentation_cannot_be_created_after_reader_is_closed()
    {
        var session = CreateSession(1);
        session.Close();

        Assert.Throws<InvalidOperationException>(() => ExperienceReaderPresentation.Create(session));
    }

    private static ExperienceReaderSession CreateSession(int pageCount)
    {
        var identity = new ExperienceIdentity(
            "experience.lenny", "1.0.0", "sha256:0123456789abcdef");
        var pages = Enumerable.Range(1, pageCount)
            .Select(number => new ExperienceReaderPage(number, $"lenny-page-{number:00}", $"Page {number}"));

        var document = new ExperienceReaderDocument(
            identity,
            "Little Lenny and the Big Ocean Problem",
            "lenny-dedication",
            "Dedicated to Mother Earth",
            pages,
            "lenny-closing",
            "The end");

        return new ExperienceReaderSession(document);
    }
}
