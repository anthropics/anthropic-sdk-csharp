using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ApiKeys;

/// <summary>
/// A deleted Admin API key.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaDeletedApiKey, BetaDeletedApiKeyFromRaw>))]
public sealed record class BetaDeletedApiKey : JsonModel
{
    /// <summary>
    /// ID of the deleted API key.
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
    /// Deleted object type. Always `"api_key_deleted"`.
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
        if (
            !JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("api_key_deleted"))
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaDeletedApiKey()
    {
        this.Type = JsonSerializer.SerializeToElement("api_key_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaDeletedApiKey(BetaDeletedApiKey betaDeletedApiKey)
        : base(betaDeletedApiKey) { }
#pragma warning restore CS8618

    public BetaDeletedApiKey(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("api_key_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaDeletedApiKey(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaDeletedApiKeyFromRaw.FromRawUnchecked"/>
    public static BetaDeletedApiKey FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaDeletedApiKey(string apiKeyID)
        : this()
    {
        this.ApiKeyID = apiKeyID;
    }
}

class BetaDeletedApiKeyFromRaw : IFromRawJson<BetaDeletedApiKey>
{
    /// <inheritdoc/>
    public BetaDeletedApiKey FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BetaDeletedApiKey.FromRawUnchecked(rawData);
}
