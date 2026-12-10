using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Apps.Projects.Tags;

/// <summary>
/// A project's tags.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaProjectTags, BetaProjectTagsFromRaw>))]
public sealed record class BetaProjectTags : JsonModel
{
    /// <summary>
    /// The project's ID. Treat it as an opaque string.
    /// </summary>
    public required string ClaudeProjectID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("claude_project_id");
        }
        init { this._rawData.Set("claude_project_id", value); }
    }

    /// <summary>
    /// The project's tags. Each name is a tag key's `key`, and each value is the
    /// project's value for that key. Archived keys are included. A key with no value
    /// is absent, and the object is empty when the project has no tags.
    /// </summary>
    public required IReadOnlyDictionary<string, string> Tags
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, string>>("tags");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string>>(
                "tags",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Object type. Always `project_tags`.
    /// </summary>
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ClaudeProjectID;
        _ = this.Tags;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("project_tags")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaProjectTags()
    {
        this.Type = JsonSerializer.SerializeToElement("project_tags");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaProjectTags(BetaProjectTags betaProjectTags)
        : base(betaProjectTags) { }
#pragma warning restore CS8618

    public BetaProjectTags(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("project_tags");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaProjectTags(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaProjectTagsFromRaw.FromRawUnchecked"/>
    public static BetaProjectTags FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaProjectTagsFromRaw : IFromRawJson<BetaProjectTags>
{
    /// <inheritdoc/>
    public BetaProjectTags FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BetaProjectTags.FromRawUnchecked(rawData);
}
