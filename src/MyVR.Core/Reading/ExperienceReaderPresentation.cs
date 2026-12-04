namespace TheSingularityWorkshop.MyVR.Reading;

/// <summary>
/// Immutable, host-neutral presentation snapshot for one reader position.
/// A renderer may turn this into a spatial panel, a static page, or another accessible
/// surface without taking ownership of Experience content or navigation state.
/// </summary>
public sealed class ExperienceReaderPresentation
{
    public string Title { get; }
    public ExperienceReaderContent CurrentContent { get; }
    public int CurrentOrdinal { get; }
    public int TotalContentCount { get; }
    public double Progress { get; }
    public bool CanMovePrevious { get; }
    public bool CanMoveNext { get; }
    public string ProgressLabel => $"Content {CurrentOrdinal} of {TotalContentCount}";
    public string ContentAccessibilityLabel { get; }
    public string PreviousActionLabel { get; }
    public string NextActionLabel { get; }
    public ExperienceReaderMotionPreference MotionPreference { get; }

    private ExperienceReaderPresentation(
        string title,
        ExperienceReaderContent currentContent,
        int currentOrdinal,
        int totalContentCount,
        double progress,
        bool canMovePrevious,
        bool canMoveNext,
        string contentAccessibilityLabel,
        string previousActionLabel,
        string nextActionLabel,
        ExperienceReaderMotionPreference motionPreference)
    {
        Title = title;
        CurrentContent = currentContent;
        CurrentOrdinal = currentOrdinal;
        TotalContentCount = totalContentCount;
        Progress = progress;
        CanMovePrevious = canMovePrevious;
        CanMoveNext = canMoveNext;
        ContentAccessibilityLabel = contentAccessibilityLabel;
        PreviousActionLabel = previousActionLabel;
        NextActionLabel = nextActionLabel;
        MotionPreference = motionPreference;
    }

    /// <summary>
    /// Creates a read-only presentation snapshot from the authoritative reader session.
    /// Call again after navigation to obtain the next snapshot.
    /// </summary>
    public static ExperienceReaderPresentation Create(
        ExperienceReaderSession session,
        ExperienceReaderMotionPreference motionPreference = ExperienceReaderMotionPreference.Standard)
    {
        ArgumentNullException.ThrowIfNull(session);

        if (!Enum.IsDefined(motionPreference))
        {
            throw new ArgumentOutOfRangeException(nameof(motionPreference));
        }

        var content = session.CurrentContent;
        var document = session.Document;
        var contentLabel = content.Kind switch
        {
            ExperienceReaderContentKind.Dedication => "Dedication",
            ExperienceReaderContentKind.StoryPage =>
                $"Page {content.StoryPageNumber} of {document.Pages.Count}",
            ExperienceReaderContentKind.Closing => "Closing",
            _ => throw new ArgumentOutOfRangeException(nameof(session), "Unknown reader content kind.")
        };

        var previousLabel = content.Kind == ExperienceReaderContentKind.StoryPage &&
                            content.StoryPageNumber == 1
            ? "Return to dedication"
            : "Previous content";

        var nextLabel = content.Kind switch
        {
            ExperienceReaderContentKind.Dedication => "Read first page",
            ExperienceReaderContentKind.StoryPage when content.StoryPageNumber == document.Pages.Count =>
                "Read closing",
            ExperienceReaderContentKind.Closing => "Finish reading",
            _ => "Next page"
        };

        return new ExperienceReaderPresentation(
            document.Title,
            content,
            session.CurrentOrdinal,
            session.TotalContentCount,
            session.Progress,
            session.CanMovePrevious,
            session.CanMoveNext,
            contentLabel,
            previousLabel,
            nextLabel,
            motionPreference);
    }
}

/// <summary>
/// Motion guidance for a host renderer. Static and reduced modes keep the same
/// content and navigation; they only constrain presentation transitions.
/// </summary>
public enum ExperienceReaderMotionPreference
{
    Standard,
    Reduced,
    Static
}
