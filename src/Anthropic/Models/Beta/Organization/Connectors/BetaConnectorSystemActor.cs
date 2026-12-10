using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Connectors;

/// <summary>
/// An automated Anthropic process, acting without a member or an API key.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaConnectorSystemActor, BetaConnectorSystemActorFromRaw>)
)]
public sealed record class BetaConnectorSystemActor : JsonModel
{
    /// <summary>
    /// Which Anthropic process acted: `default-connectors`, which adds an organization's
    /// default connectors, or `connector-migration`, which turned the organization's
    /// earlier Google integrations (Gmail, Google Calendar, Google Drive) into connectors.
    /// Always set on a Connector.
    /// </summary>
    public required string? Service
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("service");
        }
        init { this._rawData.Set("service", value); }
    }

    /// <summary>
    /// Actor type. Always `system_actor`.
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
        _ = this.Service;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("system_actor")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaConnectorSystemActor()
    {
        this.Type = JsonSerializer.SerializeToElement("system_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaConnectorSystemActor(BetaConnectorSystemActor betaConnectorSystemActor)
        : base(betaConnectorSystemActor) { }
#pragma warning restore CS8618

    public BetaConnectorSystemActor(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("system_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaConnectorSystemActor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaConnectorSystemActorFromRaw.FromRawUnchecked"/>
    public static BetaConnectorSystemActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaConnectorSystemActor(string? service)
        : this()
    {
        this.Service = service;
    }
}

class BetaConnectorSystemActorFromRaw : IFromRawJson<BetaConnectorSystemActor>
{
    /// <inheritdoc/>
    public BetaConnectorSystemActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaConnectorSystemActor.FromRawUnchecked(rawData);
}
