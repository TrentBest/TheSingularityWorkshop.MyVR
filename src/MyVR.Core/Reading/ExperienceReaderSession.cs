namespace TheSingularityWorkshop.MyVR.Reading;

/// <summary>
/// Bounded navigation over a validated Experience reader projection.
/// Rendering, spatial layout, input mapping, and persistence belong to host/domain adapters.
/// </summary>
public sealed class ExperienceReaderSession
{
    public ExperienceReaderDocument Document { get; }
    public int CurrentPosition { get; private set; }
    public int CurrentOrdinal => CurrentPosition + 1;
    public int TotalContentCount => Document.TotalContentCount;
    public double Progress => (double)CurrentOrdinal / TotalContentCount;
    public bool CanMovePrevious => !IsClosed && CurrentPosition > 0;
    public bool CanMoveNext => !IsClosed && CurrentPosition < TotalContentCount - 1;
    public bool IsClosed { get; private set; }
    public ExperienceReaderContent CurrentContent
    {
        get
        {
            EnsureOpen();
            return Document.GetContentAt(CurrentPosition);
        }
    }

    public ExperienceReaderSession(ExperienceReaderDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        Document = document;
    }

    public bool MoveNext()
    {
        EnsureOpen();
        if (!CanMoveNext)
        {
            return false;
        }

        CurrentPosition++;
        return true;
    }

    public bool MovePrevious()
    {
        EnsureOpen();
        if (!CanMovePrevious)
        {
            return false;
        }

        CurrentPosition--;
        return true;
    }

    /// <summary>
    /// Closes this presentation session. Repeated close requests are harmless.
    /// </summary>
    public void Close() => IsClosed = true;

    private void EnsureOpen()
    {
        if (IsClosed)
        {
            throw new InvalidOperationException("The reader session is closed.");
        }
    }
}
