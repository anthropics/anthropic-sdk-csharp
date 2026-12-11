using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Skills.Versions;

[JsonConverter(typeof(JsonModelConverter<BetaDeletedSkillVersion, BetaDeletedSkillVersionFromRaw>))]
public sealed record class BetaDeletedSkillVersion : JsonModel
{
    /// <summary>
    /// Unique identifier for this Skill Version. The id addresses the version in
    /// paths and pins it in references.
    /// </summary>
    [Obsolete("Use `skill_version_id` instead; `id` always has the same value.")]
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// ID of the deleted Skill Version.
    /// </summary>
    public required string SkillVersionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("skill_version_id");
        }
        init { this._rawData.Set("skill_version_id", value); }
    }

    /// <summary>
    /// Deleted object type.
    ///
    /// <para>For Skill Versions, this is always `"skill_version_deleted"`.</para>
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
        _ = this.ID;
        _ = this.SkillVersionID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("skill_version_deleted")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    [Obsolete("Required properties are deprecated: id")]
    public BetaDeletedSkillVersion()
    {
        this.Type = JsonSerializer.SerializeToElement("skill_version_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    [Obsolete("Required properties are deprecated: id")]
    public BetaDeletedSkillVersion(BetaDeletedSkillVersion betaDeletedSkillVersion)
        : base(betaDeletedSkillVersion) { }
#pragma warning restore CS8618

    [Obsolete("Required properties are deprecated: id")]
    public BetaDeletedSkillVersion(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("skill_version_deleted");
    }

#pragma warning disable CS8618
    [Obsolete("Required properties are deprecated: id")]
    [SetsRequiredMembers]
    BetaDeletedSkillVersion(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaDeletedSkillVersionFromRaw.FromRawUnchecked"/>
    public static BetaDeletedSkillVersion FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaDeletedSkillVersionFromRaw : IFromRawJson<BetaDeletedSkillVersion>
{
    /// <inheritdoc/>
    public BetaDeletedSkillVersion FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaDeletedSkillVersion.FromRawUnchecked(rawData);
}
