namespace TheSingularityWorkshop.MyVR.Reading;

/// <summary>
/// Coordinates a reader presentation with the lifecycle of the MyVR device session.
/// It does not own device discovery or rendering; it prevents presentation commands
/// from escaping the session's ready/immersive window.
/// </summary>
public sealed class ExperienceReaderCoordinator
{
    private readonly MyVrSession _deviceSession;
    private ExperienceReaderSession? _reader;

    public bool IsReading => _reader is { IsClosed: false };

    public ExperienceReaderCoordinator(MyVrSession deviceSession)
    {
        ArgumentNullException.ThrowIfNull(deviceSession);
        _deviceSession = deviceSession;
    }

    /// <summary>
    /// Starts reading only when the device session is ready to present the same
    /// immutable Experience identity.
    /// </summary>
    public ExperienceReaderSession BeginReading(ExperienceReaderDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        EnsurePresentationAvailable();

        if (document.Experience != _deviceSession.Experience)
        {
            throw new ArgumentException(
                "The reader document must identify the Experience bound to this MyVR session.",
                nameof(document));
        }

        if (IsReading)
        {
            throw new InvalidOperationException("A reader is already active for this MyVR session.");
        }

        _reader = new ExperienceReaderSession(document);
        return _reader;
    }

    public ExperienceReaderContent CurrentContent
    {
        get
        {
            EnsureActiveReader();
            EnsurePresentationAvailable();
            return _reader!.CurrentContent;
        }
    }

    public bool MoveNext()
    {
        EnsureActiveReader();
        EnsurePresentationAvailable();
        return _reader!.MoveNext();
    }

    public bool MovePrevious()
    {
        EnsureActiveReader();
        EnsurePresentationAvailable();
        return _reader!.MovePrevious();
    }

    /// <summary>
    /// Ends presentation without ending or mutating the underlying device session.
    /// Repeated close requests are harmless.
    /// </summary>
    public void CloseReading()
    {
        _reader?.Close();
    }

    private void EnsureActiveReader()
    {
        if (!IsReading)
        {
            throw new InvalidOperationException("No active reader is attached to this MyVR session.");
        }
    }

    private void EnsurePresentationAvailable()
    {
        if (_deviceSession.State is not (ImmersiveSessionState.Ready or ImmersiveSessionState.Immersive))
        {
            throw new InvalidOperationException(
                $"Experience reading requires a ready or immersive MyVR session; current state is {_deviceSession.State}.");
        }
    }
}
