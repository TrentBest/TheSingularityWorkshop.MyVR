using System.Text.Json;

namespace TheSingularityWorkshop.MyVR.Reading;

/// <summary>
/// Adapts the Experiences repository's CompositionManifest schema version 1
/// into MyVR's presentation-only reader projection.
/// The immutable Experience identity is supplied by the trusted artifact resolver;
/// source-manuscript provenance is not an artifact identity.
/// </summary>
public static class ExperienceCompositionManifestReader
{
    public static ExperienceReaderDocument Parse(string manifestJson, ExperienceIdentity experience)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(manifestJson);
        ArgumentNullException.ThrowIfNull(experience);

        using var json = JsonDocument.Parse(manifestJson);
        var root = RequireObject(json.RootElement, "manifest");

        var schemaVersion = RequireInt32(root, "schemaVersion");
        if (schemaVersion != 1)
        {
            throw new NotSupportedException(
                $"CompositionManifest schema version {schemaVersion} is not supported; expected version 1.");
        }

        var title = RequireString(root, "title");
        var dedication = RequireObject(RequireProperty(root, "dedication"), "dedication");
        var closing = RequireObject(RequireProperty(root, "closingPage"), "closingPage");
        var pageElements = RequireArray(root, "storyPages");
        var pages = new List<ExperienceReaderPage>(pageElements.GetArrayLength());

        foreach (var pageElement in pageElements.EnumerateArray())
        {
            var page = RequireObject(pageElement, "storyPages entry");
            pages.Add(new ExperienceReaderPage(
                RequireInt32(page, "pageNumber"),
                RequireString(page, "id"),
                RequireString(page, "text")));
        }

        return new ExperienceReaderDocument(
            experience,
            title,
            RequireString(dedication, "id"),
            RequireString(dedication, "text"),
            pages,
            RequireString(closing, "id"),
            RequireString(closing, "text"));
    }

    private static JsonElement RequireProperty(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            throw new JsonException($"Required CompositionManifest property '{propertyName}' is missing.");
        }

        return property;
    }

    private static JsonElement RequireObject(JsonElement element, string description)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            throw new JsonException($"CompositionManifest {description} must be an object.");
        }

        return element;
    }

    private static JsonElement RequireArray(JsonElement element, string propertyName)
    {
        var value = RequireProperty(element, propertyName);
        if (value.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException($"CompositionManifest property '{propertyName}' must be an array.");
        }

        return value;
    }

    private static string RequireString(JsonElement element, string propertyName)
    {
        var value = RequireProperty(element, propertyName);
        if (value.ValueKind != JsonValueKind.String)
        {
            throw new JsonException($"CompositionManifest property '{propertyName}' must be a string.");
        }

        var text = value.GetString();
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new JsonException($"CompositionManifest property '{propertyName}' cannot be empty.");
        }

        return text;
    }

    private static int RequireInt32(JsonElement element, string propertyName)
    {
        var value = RequireProperty(element, propertyName);
        if (value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var number))
        {
            throw new JsonException($"CompositionManifest property '{propertyName}' must be a 32-bit integer.");
        }

        return number;
    }
}
