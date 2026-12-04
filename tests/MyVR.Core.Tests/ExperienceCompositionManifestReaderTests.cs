using System.Text.Json;
using TheSingularityWorkshop.MyVR;
using TheSingularityWorkshop.MyVR.Reading;
using Xunit;

namespace MyVR.Core.Tests;

public sealed class ExperienceCompositionManifestReaderTests
{
    [Fact]
    public void Parses_schema_v1_without_rewriting_content_or_identity()
    {
        var identity = CreateIdentity();
        var document = ExperienceCompositionManifestReader.Parse(CreateManifest(), identity);

        Assert.Same(identity, document.Experience);
        Assert.Equal("Synthetic reader test", document.Title);
        Assert.Equal("dedication-stable-id", document.Dedication.Id);
        Assert.Equal("Dedicated\nwith exact line break.", document.Dedication.Text);
        Assert.Equal(33, document.Pages.Count);
        Assert.Equal("page-01", document.Pages[0].Id);
        Assert.Equal("page-17", document.Pages[16].Id);
        Assert.Equal("Page 17\nsecond paragraph.", document.Pages[16].Text);
        Assert.Equal("page-33", document.Pages[32].Id);
        Assert.Equal("closing-stable-id", document.Closing.Id);
        Assert.Equal("Closing text.", document.Closing.Text);
    }

    [Fact]
    public void Parsed_manifest_can_drive_the_bounded_reader_session()
    {
        var document = ExperienceCompositionManifestReader.Parse(CreateManifest(), CreateIdentity());
        var session = new ExperienceReaderSession(document);

        Assert.Equal(ExperienceReaderContentKind.Dedication, session.CurrentContent.Kind);

        for (var page = 1; page <= 33; page++)
        {
            Assert.True(session.MoveNext());
            Assert.Equal(page, session.CurrentContent.StoryPageNumber);
            Assert.Equal($"page-{page:00}", session.CurrentContent.Id);
        }

        Assert.True(session.MoveNext());
        Assert.Equal(ExperienceReaderContentKind.Closing, session.CurrentContent.Kind);
        Assert.False(session.MoveNext());
    }

    [Fact]
    public void Rejects_unsupported_manifest_schema_versions()
    {
        var manifest = CreateManifest(schemaVersion: 2);

        Assert.Throws<NotSupportedException>(() =>
            ExperienceCompositionManifestReader.Parse(manifest, CreateIdentity()));
    }

    [Fact]
    public void Rejects_duplicate_stable_ids_and_out_of_order_pages()
    {
        var duplicateIds = CreateManifest(duplicatePageId: true);
        var outOfOrder = CreateManifest(outOfOrderPage: true);

        Assert.Throws<ArgumentException>(() =>
            ExperienceCompositionManifestReader.Parse(duplicateIds, CreateIdentity()));
        Assert.Throws<ArgumentException>(() =>
            ExperienceCompositionManifestReader.Parse(outOfOrder, CreateIdentity()));
    }

    [Fact]
    public void Rejects_missing_required_properties_and_empty_page_sequences()
    {
        Assert.Throws<JsonException>(() =>
            ExperienceCompositionManifestReader.Parse("{\"schemaVersion\":1}", CreateIdentity()));

        Assert.Throws<ArgumentException>(() =>
            ExperienceCompositionManifestReader.Parse(CreateManifest(pageCount: 0), CreateIdentity()));
    }

    [Fact]
    public void Rejects_invalid_json_and_missing_artifact_identity()
    {
        Assert.ThrowsAny<JsonException>(() =>
            ExperienceCompositionManifestReader.Parse("{not-json", CreateIdentity()));

        Assert.Throws<ArgumentNullException>(() =>
            ExperienceCompositionManifestReader.Parse(CreateManifest(), null!));
    }

    private static ExperienceIdentity CreateIdentity() =>
        new("experience.synthetic-reader", "1.0.0", "sha256:synthetic-test-hash");

    private static string CreateManifest(
        int schemaVersion = 1,
        int pageCount = 33,
        bool duplicatePageId = false,
        bool outOfOrderPage = false)
    {
        var pages = Enumerable.Range(1, pageCount)
            .Select(number => new
            {
                pageNumber = outOfOrderPage && number == 2 ? 3 : number,
                id = duplicatePageId && number == 2 ? "page-01" : $"page-{number:00}",
                text = number == 17 ? "Page 17\nsecond paragraph." : $"Page {number}."
            })
            .ToArray();

        return JsonSerializer.Serialize(new
        {
            schemaVersion,
            title = "Synthetic reader test",
            dedication = new
            {
                id = "dedication-stable-id",
                text = "Dedicated\nwith exact line break."
            },
            storyPages = pages,
            closingPage = new
            {
                id = "closing-stable-id",
                text = "Closing text."
            }
        });
    }
}
