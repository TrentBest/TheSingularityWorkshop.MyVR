using TheSingularityWorkshop.MyVR;
using TheSingularityWorkshop.MyVR.Reading;
using Xunit;

namespace MyVR.Core.Tests;

public sealed class ExperienceReaderCoordinatorTests
{
    [Fact]
    public void Reader_can_begin_only_for_the_experience_bound_to_a_ready_session()
    {
        var identity = CreateIdentity();
        var device = CreateSessionAt(ImmersiveSessionState.Ready);
        var coordinator = new ExperienceReaderCoordinator(device);

        var reader = coordinator.BeginReading(CreateDocument(identity));

        Assert.True(coordinator.IsReading);
        Assert.Equal(ExperienceReaderContentKind.Dedication, coordinator.CurrentContent.Kind);
        Assert.Same(reader, reader);
    }

    [Fact]
    public void Reader_rejects_a_different_experience_even_when_device_is_ready()
    {
        var device = CreateSessionAt(ImmersiveSessionState.Ready);
        var coordinator = new ExperienceReaderCoordinator(device);
        var otherExperience = new ExperienceIdentity(
            "experience.other", "1.0.0", "sha256:fedcba9876543210");

        Assert.Throws<ArgumentException>(() => coordinator.BeginReading(CreateDocument(otherExperience)));
        Assert.False(coordinator.IsReading);
    }

    [Theory]
    [InlineData(ImmersiveSessionState.Disconnected)]
    [InlineData(ImmersiveSessionState.Connected)]
    [InlineData(ImmersiveSessionState.Synchronizing)]
    [InlineData(ImmersiveSessionState.Suspended)]
    public void Reader_cannot_begin_outside_ready_or_immersive_state(ImmersiveSessionState state)
    {
        var device = CreateSessionAt(state);
        var coordinator = new ExperienceReaderCoordinator(device);

        Assert.Throws<InvalidOperationException>(() => coordinator.BeginReading(CreateDocument(device.Experience)));
    }

    [Fact]
    public void Presentation_commands_are_blocked_while_device_session_is_suspended()
    {
        var device = CreateSessionAt(ImmersiveSessionState.Immersive);
        var coordinator = new ExperienceReaderCoordinator(device);
        coordinator.BeginReading(CreateDocument(device.Experience));

        device.TransitionTo(ImmersiveSessionState.Suspended);

        Assert.Throws<InvalidOperationException>(() => _ = coordinator.CurrentContent);
        Assert.Throws<InvalidOperationException>(() => coordinator.MoveNext());
        Assert.Throws<InvalidOperationException>(() => coordinator.MovePrevious());
        Assert.True(coordinator.IsReading);
    }

    [Fact]
    public void Closing_reader_does_not_disconnect_or_change_experience_identity()
    {
        var identity = CreateIdentity();
        var device = CreateSessionAt(ImmersiveSessionState.Immersive);
        var coordinator = new ExperienceReaderCoordinator(device);
        coordinator.BeginReading(CreateDocument(identity));

        coordinator.CloseReading();
        coordinator.CloseReading();

        Assert.False(coordinator.IsReading);
        Assert.Equal(ImmersiveSessionState.Immersive, device.State);
        Assert.Equal(identity, device.Experience);
        Assert.Throws<InvalidOperationException>(() => _ = coordinator.CurrentContent);
    }

    [Fact]
    public void Reader_can_restart_after_a_clean_close()
    {
        var device = CreateSessionAt(ImmersiveSessionState.Ready);
        var coordinator = new ExperienceReaderCoordinator(device);
        coordinator.BeginReading(CreateDocument(device.Experience));

        coordinator.CloseReading();
        coordinator.BeginReading(CreateDocument(device.Experience));

        Assert.True(coordinator.IsReading);
        Assert.Equal(ExperienceReaderContentKind.Dedication, coordinator.CurrentContent.Kind);
    }

    private static ExperienceIdentity CreateIdentity() =>
        new("experience.lenny", "1.0.0", "sha256:0123456789abcdef");

    private static ExperienceReaderDocument CreateDocument(ExperienceIdentity identity) =>
        new(
            identity,
            "Little Lenny and the Big Ocean Problem",
            "lenny-dedication",
            "Dedicated to Mother Earth",
            [new ExperienceReaderPage(1, "lenny-page-01", "Page 1")],
            "lenny-closing",
            "The end");

    private static MyVrSession CreateSessionAt(ImmersiveSessionState target)
    {
        var session = new MyVrSession(CreateIdentity());
        var path = new[]
        {
            ImmersiveSessionState.Discovering,
            ImmersiveSessionState.Connecting,
            ImmersiveSessionState.Connected,
            ImmersiveSessionState.Synchronizing,
            ImmersiveSessionState.Ready,
            ImmersiveSessionState.Immersive
        };

        foreach (var state in path.TakeWhile(state => state != target).Append(target))
        {
            if (state != session.State)
            {
                session.TransitionTo(state);
            }
        }

        if (target == ImmersiveSessionState.Suspended)
        {
            session.TransitionTo(ImmersiveSessionState.Suspended);
        }

        return session;
    }
}
