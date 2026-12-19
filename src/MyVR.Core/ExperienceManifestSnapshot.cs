#if WORKSHOP_REPOSITORY_SOURCES
using TheSingularityWorkshop.Experiences.Contracts;

namespace TheSingularityWorkshop.MyVR;

/// <summary>
/// Host-local snapshot of the validated Experiences schema-v1 manifest.
/// ExperienceId/Key/Version remain manifest metadata; the artifact roots retain
/// their complete immutable BundleId + Version + SHA-256 identities.
/// </summary>
public sealed record ExperienceManifestSnapshot(
    int SchemaVersion,
    ulong ExperienceId,
    string ExperienceKey,
    string Version,
    string Title,
    IReadOnlyList<ExperienceArtifactReference> Artifacts,
    IReadOnlyList<ExperienceCapabilityRequirement> Requirements);

/// <summary>One exact immutable artifact root declared by an Experience manifest.</summary>
public sealed record ExperienceArtifactReference(string BundleId, string Version, string Sha256);

/// <summary>A semantic capability requirement and its supported contract-version interval.</summary>
public sealed record ExperienceCapabilityRequirement(
    string CapabilityId,
    ExperienceContractVersion MinimumInclusive,
    ExperienceContractVersion? MaximumExclusive,
    bool Required,
    string? Rationale);

/// <summary>A semantic capability contract version.</summary>
public sealed record ExperienceContractVersion(int Major, int Minor, int Patch);

/// <summary>
/// Parses the owning Experiences repository's schema-v1 contract in repository-source mode.
/// This is metadata validation only: it does not retrieve artifact bytes, compose MicroBundles,
/// select a host, or start an Experience.
/// </summary>
public static class ExperienceManifestSnapshotParser
{
    /// <summary>
    /// Parses and validates a host-independent Experience manifest using the authoritative
    /// Experiences.Contracts parser, then snapshots its identity metadata, artifact roots,
    /// and semantic requirements for MyVR host planning.
    /// </summary>
    public static ExperienceManifestSnapshot Parse(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);

        var manifest = ExperienceManifest.Parse(json);
        var artifacts = manifest.Artifacts
            .Select(artifact => new ExperienceArtifactReference(
                artifact.BundleId,
                artifact.Version,
                artifact.Sha256))
            .ToArray();
        var requirements = manifest.Requirements
            .Select(requirement => new ExperienceCapabilityRequirement(
                requirement.CapabilityId,
                ToSnapshot(requirement.ContractVersions.MinimumInclusive),
                requirement.ContractVersions.MaximumExclusive is null
                    ? null
                    : ToSnapshot(requirement.ContractVersions.MaximumExclusive),
                requirement.Required,
                requirement.Rationale))
            .ToArray();

        return new ExperienceManifestSnapshot(
            manifest.SchemaVersion,
            manifest.ExperienceId,
            manifest.ExperienceKey,
            manifest.Version,
            manifest.Title,
            Array.AsReadOnly(artifacts),
            Array.AsReadOnly(requirements));
    }

    private static ExperienceContractVersion ToSnapshot(
        TheSingularityWorkshop.Experiences.Contracts.ContractVersion version) =>
        new(version.Major, version.Minor, version.Patch);
}
#endif
