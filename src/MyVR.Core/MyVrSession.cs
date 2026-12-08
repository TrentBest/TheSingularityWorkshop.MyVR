namespace TheSingularityWorkshop.MyVR;

/// <summary>
/// Associates one immutable Experience identity with a device/runtime session.
/// Device lifecycle is owned by <see cref="DeviceRuntimeSession"/> and can begin before an Experience is selected.
/// </summary>
public sealed class MyVrSession
{
    public Guid SessionId => DeviceSession.SessionId;
    public ExperienceIdentity Experience { get; }
    public DeviceRuntimeSession DeviceSession { get; }
    public ImmersiveSessionState State => DeviceSession.State;

    public MyVrSession(ExperienceIdentity experience, Guid? sessionId = null)
        : this(experience, new DeviceRuntimeSession(sessionId))
    {
    }

    public MyVrSession(ExperienceIdentity experience, DeviceRuntimeSession deviceSession)
    {
        ArgumentNullException.ThrowIfNull(experience);
        ArgumentNullException.ThrowIfNull(deviceSession);
        Experience = experience;
        DeviceSession = deviceSession;
    }

    public void TransitionTo(ImmersiveSessionState next) => DeviceSession.TransitionTo(next);

    public void Resume() => DeviceSession.Resume();

    public void Disconnect() => DeviceSession.Disconnect();
}
