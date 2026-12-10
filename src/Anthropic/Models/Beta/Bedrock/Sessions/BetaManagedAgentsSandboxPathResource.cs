using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// A folder or file that the session's sandbox already holds.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsSandboxPathResource,
        BetaManagedAgentsSandboxPathResourceFromRaw
    >)
)]
public sealed record class BetaManagedAgentsSandboxPathResource : JsonModel
{
    /// <summary>
    /// Unique identifier of the resource.
    /// </summary>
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
    /// When the resource was created.
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// What the path holds. Null if unset.
    /// </summary>
    public required string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// How the agent should use the path. Null if unset.
    /// </summary>
    public required string? Instructions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("instructions");
        }
        init { this._rawData.Set("instructions", value); }
    }

    /// <summary>
    /// Whether the agent writes finished work here.
    /// </summary>
    public required bool IsOutput
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_output");
        }
        init { this._rawData.Set("is_output", value); }
    }

    /// <summary>
    /// Absolute path of the folder or file.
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
    /// When the resource was last updated.
    /// </summary>
    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        _ = this.Description;
        _ = this.Instructions;
        _ = this.IsOutput;
        _ = this.Path;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("sandbox_path")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UpdatedAt;
    }

    public BetaManagedAgentsSandboxPathResource()
    {
        this.Type = JsonSerializer.SerializeToElement("sandbox_path");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsSandboxPathResource(
        BetaManagedAgentsSandboxPathResource betaManagedAgentsSandboxPathResource
    )
        : base(betaManagedAgentsSandboxPathResource) { }
#pragma warning restore CS8618

    public BetaManagedAgentsSandboxPathResource(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("sandbox_path");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsSandboxPathResource(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsSandboxPathResourceFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsSandboxPathResource FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsSandboxPathResourceFromRaw
    : IFromRawJson<BetaManagedAgentsSandboxPathResource>
{
    /// <inheritdoc/>
    public BetaManagedAgentsSandboxPathResource FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsSandboxPathResource.FromRawUnchecked(rawData);
}
