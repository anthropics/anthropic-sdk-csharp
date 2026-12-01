using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// A folder in the session's sandbox that contains skills. The session's agent must
/// have the `read` tool enabled.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsSandboxPathSkillParams,
        BetaManagedAgentsSandboxPathSkillParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsSandboxPathSkillParams : JsonModel
{
    /// <summary>
    /// Absolute path of the folder. Up to 1024 printable ASCII characters, with
    /// no ".." segment and no template variable. Not `/mnt/memory` or anything under
    /// it, because sessions write there.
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

    public BetaManagedAgentsSandboxPathSkillParams()
    {
        this.Type = JsonSerializer.SerializeToElement("sandbox_path");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsSandboxPathSkillParams(
        BetaManagedAgentsSandboxPathSkillParams betaManagedAgentsSandboxPathSkillParams
    )
        : base(betaManagedAgentsSandboxPathSkillParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsSandboxPathSkillParams(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("sandbox_path");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsSandboxPathSkillParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsSandboxPathSkillParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsSandboxPathSkillParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsSandboxPathSkillParams(string path)
        : this()
    {
        this.Path = path;
    }
}

class BetaManagedAgentsSandboxPathSkillParamsFromRaw
    : IFromRawJson<BetaManagedAgentsSandboxPathSkillParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsSandboxPathSkillParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsSandboxPathSkillParams.FromRawUnchecked(rawData);
}
