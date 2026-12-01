using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// A folder in the session's sandbox that contains skills, as returned in API responses.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsSandboxPathSkill,
        BetaManagedAgentsSandboxPathSkillFromRaw
    >)
)]
public sealed record class BetaManagedAgentsSandboxPathSkill : JsonModel
{
    /// <summary>
    /// Absolute path of the folder.
    /// </summary>
    public required string Path
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("path");
        }
        init { this._rawData.Set("path", value); }
    }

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
        _ = this.Path;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("sandbox_path")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsSandboxPathSkill()
    {
        this.Type = JsonSerializer.SerializeToElement("sandbox_path");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsSandboxPathSkill(
        BetaManagedAgentsSandboxPathSkill betaManagedAgentsSandboxPathSkill
    )
        : base(betaManagedAgentsSandboxPathSkill) { }
#pragma warning restore CS8618

    public BetaManagedAgentsSandboxPathSkill(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("sandbox_path");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsSandboxPathSkill(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsSandboxPathSkillFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsSandboxPathSkill FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsSandboxPathSkill(string path)
        : this()
    {
        this.Path = path;
    }
}

class BetaManagedAgentsSandboxPathSkillFromRaw : IFromRawJson<BetaManagedAgentsSandboxPathSkill>
{
    /// <inheritdoc/>
    public BetaManagedAgentsSandboxPathSkill FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsSandboxPathSkill.FromRawUnchecked(rawData);
}
