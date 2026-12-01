using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// A folder or file that the session's sandbox already holds. Nothing is mounted,
/// and the path is not checked to exist. The session's agent must have the `read`
/// tool enabled.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsSandboxPathResourceParams,
        BetaManagedAgentsSandboxPathResourceParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsSandboxPathResourceParams : JsonModel
{
    /// <summary>
    /// Absolute path of the folder or file. Up to 1024 printable ASCII characters,
    /// with no ".." segment and no template variable.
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

    /// <summary>
    /// What the path holds. Given to the model as context. Up to 1024 characters.
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// How the agent should use the path. Given to the model as context. Up to 4096 characters.
    /// </summary>
    public string? Instructions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("instructions");
        }
        init { this._rawData.Set("instructions", value); }
    }

    /// <summary>
    /// Whether the agent writes finished work here. If true, the model is told to
    /// put finished work there. Defaults to false, which null also selects.
    /// </summary>
    public bool? IsOutput
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("is_output");
        }
        init { this._rawData.Set("is_output", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Path;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("sandbox_path")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Description;
        _ = this.Instructions;
        _ = this.IsOutput;
    }

    public BetaManagedAgentsSandboxPathResourceParams()
    {
        this.Type = JsonSerializer.SerializeToElement("sandbox_path");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsSandboxPathResourceParams(
        BetaManagedAgentsSandboxPathResourceParams betaManagedAgentsSandboxPathResourceParams
    )
        : base(betaManagedAgentsSandboxPathResourceParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsSandboxPathResourceParams(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("sandbox_path");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsSandboxPathResourceParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsSandboxPathResourceParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsSandboxPathResourceParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsSandboxPathResourceParams(string path)
        : this()
    {
        this.Path = path;
    }
}

class BetaManagedAgentsSandboxPathResourceParamsFromRaw
    : IFromRawJson<BetaManagedAgentsSandboxPathResourceParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsSandboxPathResourceParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsSandboxPathResourceParams.FromRawUnchecked(rawData);
}
