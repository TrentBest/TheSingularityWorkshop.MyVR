namespace TheSingularityWorkshop.MyVR;

/// <summary>
/// Describes what the host adapter actually knows about one capability.
/// Availability is observation, not permission to perform an Experience operation.
/// </summary>
public enum HostCapabilityState
{
    Unknown = 0,
    Available = 1,
    PermissionRequired = 2,
    Unavailable = 3,
    Degraded = 4,
    Revoked = 5
}

/// <summary>
/// One timestamped, source-attributed observation of a host capability.
/// This portable value deliberately contains no platform SDK or permission token.
/// </summary>
public sealed record HostCapabilityObservation
{
    public string CapabilityId { get; }
    public HostCapabilityState State { get; }
    public string SourceId { get; }
    public DateTimeOffset ObservedAtUtc { get; }
    public string? Detail { get; }

    public HostCapabilityObservation(
        string capabilityId,
        HostCapabilityState state,
        string sourceId,
        DateTimeOffset observedAt,
        string? detail = null)
    {
        CapabilityId = RequireIdentifier(capabilityId, nameof(capabilityId));
        SourceId = RequireIdentifier(sourceId, nameof(sourceId));

        if (!Enum.IsDefined(state))
        {
            throw new ArgumentOutOfRangeException(nameof(state));
        }

        if (string.IsNullOrWhiteSpace(observedAt.ToString()))
        {
            throw new ArgumentOutOfRangeException(nameof(observedAt));
        }

        State = state;
        ObservedAtUtc = observedAt.ToUniversalTime();
        Detail = string.IsNullOrWhiteSpace(detail) ? null : detail.Trim();
    }

    /// <summary>
    /// Reports whether this observation has exceeded the caller's freshness window.
    /// A stale observation must not be treated as current availability.
    /// </summary>
    public bool IsStale(DateTimeOffset now, TimeSpan maximumAge)
    {
        if (maximumAge <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(maximumAge));
        }

        return now.ToUniversalTime() - ObservedAtUtc > maximumAge;
    }

    private static string RequireIdentifier(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Identifiers must be non-empty.", parameterName);
        }

        return value.Trim();
    }
}

/// <summary>
/// Immutable, deterministic snapshot of capabilities observed from one host/runtime.
/// It records what the adapter knows; it does not grant authority or invoke host actions.
/// </summary>
public sealed class HostCapabilityMap
{
    private readonly IReadOnlyDictionary<string, HostCapabilityObservation> _observations;
    private readonly IReadOnlyCollection<HostCapabilityObservation> _orderedObservations;

    public string RuntimeId { get; }

    public IReadOnlyCollection<HostCapabilityObservation> Observations => _orderedObservations;

    public HostCapabilityMap(
        string runtimeId,
        IEnumerable<HostCapabilityObservation> observations)
    {
        if (string.IsNullOrWhiteSpace(runtimeId))
        {
            throw new ArgumentException("Runtime identifier must be non-empty.", nameof(runtimeId));
        }

        ArgumentNullException.ThrowIfNull(observations);

        RuntimeId = runtimeId.Trim();

        var indexed = new Dictionary<string, HostCapabilityObservation>(StringComparer.Ordinal);
        foreach (var observation in observations)
        {
            ArgumentNullException.ThrowIfNull(observation);
            if (!indexed.TryAdd(observation.CapabilityId, observation))
            {
                throw new ArgumentException(
                    $"Capability '{observation.CapabilityId}' occurs more than once in this snapshot.",
                    nameof(observations));
            }
        }

        var ordered = indexed.Values
            .OrderBy(observation => observation.CapabilityId, StringComparer.Ordinal)
            .ToArray();

        _observations = new System.Collections.ObjectModel.ReadOnlyDictionary<string, HostCapabilityObservation>(indexed);
        _orderedObservations = Array.AsReadOnly(ordered);
    }

    public bool TryGetObservation(
        string capabilityId,
        out HostCapabilityObservation? observation)
    {
        if (string.IsNullOrWhiteSpace(capabilityId))
        {
            throw new ArgumentException("Capability identifier must be non-empty.", nameof(capabilityId));
        }

        return _observations.TryGetValue(capabilityId.Trim(), out observation);
    }

    /// <summary>
    /// Returns true only for a current, explicitly available observation.
    /// Unknown, permission-required, degraded, revoked, missing, and stale
    /// observations all fail closed.
    /// </summary>
    public bool IsCurrentlyAvailable(
        string capabilityId,
        DateTimeOffset now,
        TimeSpan maximumAge)
    {
        if (!TryGetObservation(capabilityId, out var observation) || observation is null)
        {
            return false;
        }

        return observation.State == HostCapabilityState.Available
            && !observation.IsStale(now, maximumAge);
    }
}
