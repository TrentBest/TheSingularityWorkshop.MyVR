#if WORKSHOP_REPOSITORY_SOURCES
using System.Text.Json;
using TheSingularityWorkshop.MyVR;
using Xunit;

namespace MyVR.Core.Tests;

public sealed class ExperienceManifestSnapshotTests
{
    private const string ValidManifest = """
    {
      "schemaVersion": 1,
      "experienceId": 9001,
      "experienceKey": "workshop.moniker",
      "version": "1.0.0",
      "title": "Workshop Moniker",
      "artifacts": [
        {
          "bundleId": "TheSingularityWorkshop/Experiences/Moniker",
          "version": "1.0.0",
          "sha256": "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"
        },
        {
          "bundleId": "TheSingularityWorkshop/Renderer",
          "version": "1.0.0",
          "sha256": "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb"
        }
      ],
      "requirements": [
        {
          "capabilityId": "workshop.presentation.spatial",
          "contractVersions": {
            "minimumInclusive": { "major": 1, "minor": 2, "patch": 0 },
            "maximumExclusive": { "major": 2, "minor": 0, "patch": 0 }
          },
          "required": true,
          "rationale": "The initial arrival requires spatial presentation."
        }
      ]
    }
    """;

    [Fact]
    public void Parser_uses_authoritative_experiences_contract_and_preserves_all_roots()
    {
        var snapshot = ExperienceManifestSnapshotParser.Parse(ValidManifest);

        Assert.Equal(1, snapshot.SchemaVersion);
        Assert.Equal((ulong)9001, snapshot.ExperienceId);
        Assert.Equal("workshop.moniker", snapshot.ExperienceKey);
        Assert.Equal("1.0.0", snapshot.Version);
        Assert.Equal("Workshop Moniker", snapshot.Title);
        Assert.Collection(
            snapshot.Artifacts,
            first =>
            {
                Assert.Equal("TheSingularityWorkshop/Experiences/Moniker", first.BundleId);
                Assert.Equal("1.0.0", first.Version);
                Assert.Equal(new string('a', 64), first.Sha256);
            },
            second =>
            {
                Assert.Equal("TheSingularityWorkshop/Renderer", second.BundleId);
                Assert.Equal("1.0.0", second.Version);
                Assert.Equal(new string('b', 64), second.Sha256);
            });

        var requirement = Assert.Single(snapshot.Requirements);
        Assert.Equal("workshop.presentation.spatial", requirement.CapabilityId);
        Assert.Equal(new ExperienceContractVersion(1, 2, 0), requirement.MinimumInclusive);
        Assert.Equal(new ExperienceContractVersion(2, 0, 0), requirement.MaximumExclusive);
        Assert.True(requirement.Required);
        Assert.Equal("The initial arrival requires spatial presentation.", requirement.Rationale);
    }

    [Fact]
    public void Parser_rejects_unsupported_manifest_schema_versions()
    {
        var unsupported = ValidManifest.Replace("\"schemaVersion\": 1", "\"schemaVersion\": 2", StringComparison.Ordinal);

        Assert.Throws<InvalidOperationException>(() =>
            ExperienceManifestSnapshotParser.Parse(unsupported));
    }

    [Fact]
    public void Parser_rejects_invalid_immutable_artifact_hashes()
    {
        var invalid = ValidManifest.Replace(new string('a', 64), "not-a-sha256", StringComparison.Ordinal);

        Assert.Throws<InvalidOperationException>(() =>
            ExperienceManifestSnapshotParser.Parse(invalid));
    }
}
#endif
