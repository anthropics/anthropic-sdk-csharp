using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Connectors;

/// <summary>
/// The Admin API key that acted, identified by its ID.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaConnectorApiActor, BetaConnectorApiActorFromRaw>))]
public sealed record class BetaConnectorApiActor : JsonModel
{
    /// <summary>
    /// Tagged ID of the API key (`apikey_` prefix).
    /// </summary>
    public required string ApiKeyID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("api_key_id");
        }
        init { this._rawData.Set("api_key_id", value); }
    }

    /// <summary>
    /// Actor type. Always `api_actor`.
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
        _ = this.ApiKeyID;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("api_actor")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaConnectorApiActor()
    {
        this.Type = JsonSerializer.SerializeToElement("api_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaConnectorApiActor(BetaConnectorApiActor betaConnectorApiActor)
        : base(betaConnectorApiActor) { }
#pragma warning restore CS8618

    public BetaConnectorApiActor(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("api_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaConnectorApiActor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaConnectorApiActorFromRaw.FromRawUnchecked"/>
    public static BetaConnectorApiActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaConnectorApiActor(string apiKeyID)
        : this()
    {
        this.ApiKeyID = apiKeyID;
    }
}

class BetaConnectorApiActorFromRaw : IFromRawJson<BetaConnectorApiActor>
{
    /// <inheritdoc/>
    public BetaConnectorApiActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaConnectorApiActor.FromRawUnchecked(rawData);
}
