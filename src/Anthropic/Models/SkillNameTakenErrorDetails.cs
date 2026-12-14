using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models;

/// <summary>
/// One of the Plugin's skills has the name of an organization skill that this API
/// does not list. `skill_name` is that name.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<SkillNameTakenErrorDetails, SkillNameTakenErrorDetailsFromRaw>)
)]
public sealed record class SkillNameTakenErrorDetails : JsonModel
{
    public JsonElement ErrorCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("error_code");
        }
        init { this._rawData.Set("error_code", value); }
    }

    public required string SkillName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("skill_name");
        }
        init { this._rawData.Set("skill_name", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("skill_name_taken")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.SkillName;
    }

    public SkillNameTakenErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("skill_name_taken");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SkillNameTakenErrorDetails(SkillNameTakenErrorDetails skillNameTakenErrorDetails)
        : base(skillNameTakenErrorDetails) { }
#pragma warning restore CS8618

    public SkillNameTakenErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("skill_name_taken");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SkillNameTakenErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SkillNameTakenErrorDetailsFromRaw.FromRawUnchecked"/>
    public static SkillNameTakenErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SkillNameTakenErrorDetails(string skillName)
        : this()
    {
        this.SkillName = skillName;
    }
}

class SkillNameTakenErrorDetailsFromRaw : IFromRawJson<SkillNameTakenErrorDetails>
{
    /// <inheritdoc/>
    public SkillNameTakenErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SkillNameTakenErrorDetails.FromRawUnchecked(rawData);
}
