using TheSingularityWorkshop.MyVR;
using TheSingularityWorkshop.MyVR.Reading;
using Xunit;

namespace MyVR.Core.Tests;

public sealed class ExperienceReaderSessionTests
{
    [Fact]
    public void Reader_preserves_experience_identity_and_entire_ordered_projection()
    {
        var identity = CreateIdentity();
        var pages = CreatePages(33);
        var document = CreateDocument(identity, pages);
        var session = new ExperienceReaderSession(document);

        Assert.Same(identity, document.Experience);
        Assert.Equal("Little Lenny and the Big Ocean Problem", document.Title);
        Assert.Equal(35, session.TotalContentCount);
        Assert.Equal(ExperienceReaderContentKind.Dedication, session.CurrentContent.Kind);

        for (var pageNumber = 1; pageNumber <= 33; pageNumber++)
        {
            Assert.True(session.MoveNext());
            Assert.Equal(ExperienceReaderContentKind.StoryPage, session.CurrentContent.Kind);
            Assert.Equal(pageNumber, session.CurrentContent.StoryPageNumber);
            Assert.Equal($"lenny-page-{pageNumber:00}", session.CurrentContent.Id);
            Assert.Equal($"Page {pageNumber}", session.CurrentContent.Text);
        }

        Assert.True(session.MoveNext());
        Assert.Equal(ExperienceReaderContentKind.Closing, session.CurrentContent.Kind);
        Assert.Equal("lenny-closing", session.CurrentContent.Id);
        Assert.False(session.MoveNext());
        Assert.Equal(1d, session.Progress);
    }

    [Fact]
    public void Navigation_is_bounded_and_progress_tracks_current_content()
    {
        var session = new ExperienceReaderSession(CreateDocument(CreateIdentity(), CreatePages(2)));

        Assert.False(session.MovePrevious());
        Assert.Equal(1d / 4d, session.Progress);

        Assert.True(session.MoveNext());
        Assert.Equal(2d / 4d, session.Progress);
        Assert.True(session.MoveNext());
        Assert.True(session.MoveNext());
        Assert.False(session.MoveNext());

        Assert.True(session.MovePrevious());
        Assert.Equal(3d / 4d, session.Progress);
    }

    [Fact]
    public void Document_rejects_noncontiguous_or_out_of_order_pages()
    {
        var pages = new[]
        {
            new ExperienceReaderPage(1, "page-1", "First"),
            new ExperienceReaderPage(3, "page-3", "Third")
        };

        Assert.Throws<ArgumentException>(() => CreateDocument(CreateIdentity(), pages));
    }

    [Fact]
    public void Document_rejects_duplicate_content_ids()
    {
        var pages = new[]
        {
            new ExperienceReaderPage(1, "shared", "First"),
            new ExperienceReaderPage(2, "shared", "Second")
        };

        Assert.Throws<ArgumentException>(() => CreateDocument(CreateIdentity(), pages));
    }

    [Fact]
    public void Document_rejects_missing_pages_and_empty_content()
    {
        Assert.Throws<ArgumentException>(() =>
            CreateDocument(CreateIdentity(), Array.Empty<ExperienceReaderPage>()));

        Assert.Throws<ArgumentException>(() =>
            new ExperienceReaderDocument(
                CreateIdentity(), "Title", "dedication", "Dedicated",
                [new ExperienceReaderPage(1, "page-1", " ")],
                "closing", "The end"));
    }

    [Fact]
    public void Reader_close_is_idempotent_and_prevents_further_navigation()
    {
        var session = new ExperienceReaderSession(CreateDocument(CreateIdentity(), CreatePages(1)));

        session.Close();
        session.Close();

        Assert.True(session.IsClosed);
        Assert.False(session.CanMoveNext);
        Assert.False(session.CanMovePrevious);
        Assert.Throws<InvalidOperationException>(() => _ = session.CurrentContent);
        Assert.Throws<InvalidOperationException>(() => session.MoveNext());
        Assert.Throws<InvalidOperationException>(() => session.MovePrevious());
    }

    private static ExperienceIdentity CreateIdentity() =>
        new("experience.lenny", "1.0.0", "sha256:0123456789abcdef");

    private static ExperienceReaderPage[] CreatePages(int count) =>
        Enumerable.Range(1, count)
            .Select(number => new ExperienceReaderPage(number, $"lenny-page-{number:00}", $"Page {number}"))
            .ToArray();

    private static ExperienceReaderDocument CreateDocument(
        ExperienceIdentity identity,
        IEnumerable<ExperienceReaderPage> pages) =>
        new(
            identity,
            "Little Lenny and the Big Ocean Problem",
            "lenny-dedication",
            "Dedicated to Mother Earth",
            pages,
            "lenny-closing",
            "The end");
}
