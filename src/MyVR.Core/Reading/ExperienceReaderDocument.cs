namespace TheSingularityWorkshop.MyVR.Reading;

/// <summary>
/// An immutable, host-neutral reading projection of an already-published Experience.
/// This is presentation input, not a manuscript store, publication format, or authoring model.
/// </summary>
public sealed class ExperienceReaderDocument
{
    public ExperienceIdentity Experience { get; }
    public string Title { get; }
    public ExperienceReaderContent Dedication { get; }
    public IReadOnlyList<ExperienceReaderPage> Pages { get; }
    public ExperienceReaderContent Closing { get; }
    public int TotalContentCount => Pages.Count + 2;

    public ExperienceReaderDocument(
        ExperienceIdentity experience,
        string title,
        string dedicationId,
        string dedicationText,
        IEnumerable<ExperienceReaderPage> pages,
        string closingId,
        string closingText)
    {
        ArgumentNullException.ThrowIfNull(experience);
        ArgumentNullException.ThrowIfNull(pages);

        Experience = experience;
        Title = RequireText(title, nameof(title));

        var dedication = new ExperienceReaderContent(
            RequireId(dedicationId, nameof(dedicationId)),
            ExperienceReaderContentKind.Dedication,
            RequireText(dedicationText, nameof(dedicationText)));

        var pageSnapshot = pages.ToArray();
        if (pageSnapshot.Length == 0)
        {
            throw new ArgumentException("A reader document must contain at least one story page.", nameof(pages));
        }

        var identifiers = new HashSet<string>(StringComparer.Ordinal) { dedication.Id };
        for (var index = 0; index < pageSnapshot.Length; index++)
        {
            var page = pageSnapshot[index] ?? throw new ArgumentException("Story pages cannot contain null entries.", nameof(pages));
            if (page.PageNumber != index + 1)
            {
                throw new ArgumentException("Story pages must be contiguous and ordered starting at page one.", nameof(pages));
            }

            if (!identifiers.Add(RequireId(page.Id, nameof(pages))))
            {
                throw new ArgumentException($"Duplicate reader content ID '{page.Id}'.", nameof(pages));
            }

            RequireText(page.Text, nameof(pages));
        }

        var closing = new ExperienceReaderContent(
            RequireId(closingId, nameof(closingId)),
            ExperienceReaderContentKind.Closing,
            RequireText(closingText, nameof(closingText)));

        if (!identifiers.Add(closing.Id))
        {
            throw new ArgumentException($"Duplicate reader content ID '{closing.Id}'.", nameof(closingId));
        }

        Dedication = dedication;
        Pages = Array.AsReadOnly(pageSnapshot);
        Closing = closing;
    }

    internal ExperienceReaderContent GetContentAt(int position)
    {
        if (position < 0 || position >= TotalContentCount)
        {
            throw new ArgumentOutOfRangeException(nameof(position));
        }

        if (position == 0)
        {
            return Dedication;
        }

        if (position == TotalContentCount - 1)
        {
            return Closing;
        }

        var page = Pages[position - 1];
        return new ExperienceReaderContent(
            page.Id,
            ExperienceReaderContentKind.StoryPage,
            page.Text,
            page.PageNumber);
    }

    private static string RequireId(string value, string parameterName) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("A stable content ID is required.", parameterName)
            : value.Trim();

    private static string RequireText(string value, string parameterName) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Reader content cannot be empty.", parameterName)
            : value;
}

/// <summary>
/// One ordered story page projected from the canonical Experience artifact.
/// The stable ID and text are preserved; MyVR does not author or rewrite them.
/// </summary>
public sealed record ExperienceReaderPage(int PageNumber, string Id, string Text);

public enum ExperienceReaderContentKind
{
    Dedication,
    StoryPage,
    Closing
}

/// <summary>
/// The content currently presented by a reader session.
/// </summary>
public sealed record ExperienceReaderContent(
    string Id,
    ExperienceReaderContentKind Kind,
    string Text,
    int? StoryPageNumber = null);
