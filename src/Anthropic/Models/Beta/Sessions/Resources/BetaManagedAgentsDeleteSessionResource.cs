using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Resources;

/// <summary>
/// Confirmation of resource deletion.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsDeleteSessionResource,
        BetaManagedAgentsDeleteSessionResourceFromRaw
    >)
)]
public sealed record class BetaManagedAgentsDeleteSessionResource : JsonModel
{
    [Obsolete("Use `session_resource_id` instead; `id` always has the same value.")]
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
    /// ID of the deleted session resource.
    /// </summary>
    public required string SessionResourceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("session_resource_id");
        }
        init { this._rawData.Set("session_resource_id", value); }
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
        _ = this.ID;
        _ = this.SessionResourceID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("session_resource_deleted")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    [Obsolete("Required properties are deprecated: id")]
    public BetaManagedAgentsDeleteSessionResource()
    {
        this.Type = JsonSerializer.SerializeToElement("session_resource_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    [Obsolete("Required properties are deprecated: id")]
    public BetaManagedAgentsDeleteSessionResource(
        BetaManagedAgentsDeleteSessionResource betaManagedAgentsDeleteSessionResource
    )
        : base(betaManagedAgentsDeleteSessionResource) { }
#pragma warning restore CS8618

    [Obsolete("Required properties are deprecated: id")]
    public BetaManagedAgentsDeleteSessionResource(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("session_resource_deleted");
    }

#pragma warning disable CS8618
    [Obsolete("Required properties are deprecated: id")]
    [SetsRequiredMembers]
    BetaManagedAgentsDeleteSessionResource(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsDeleteSessionResourceFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsDeleteSessionResource FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsDeleteSessionResourceFromRaw
    : IFromRawJson<BetaManagedAgentsDeleteSessionResource>
{
    /// <inheritdoc/>
    public BetaManagedAgentsDeleteSessionResource FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsDeleteSessionResource.FromRawUnchecked(rawData);
}
