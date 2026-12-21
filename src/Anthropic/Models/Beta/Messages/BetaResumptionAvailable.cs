using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// This stop has a token.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaResumptionAvailable, BetaResumptionAvailableFromRaw>))]
public sealed record class BetaResumptionAvailable : JsonModel
{
    /// <summary>
    /// Opaque token that continues the turn. Send the request again with the response's
    /// content at the end of `messages` in an `assistant` message, and `resumption`
    /// set to `{"type": "enabled", "token": "..."}`, using this value as the token.
    ///
    /// <para>Store the token and send it back unchanged, within 24 hours. It can
    /// be far larger than the rest of the response, and its size and encoding can change.</para>
    /// </summary>
    public required string Token
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("token");
        }
        init { this._rawData.Set("token", value); }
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
        _ = this.Token;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("available")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaResumptionAvailable()
    {
        this.Type = JsonSerializer.SerializeToElement("available");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaResumptionAvailable(BetaResumptionAvailable betaResumptionAvailable)
        : base(betaResumptionAvailable) { }
#pragma warning restore CS8618

    public BetaResumptionAvailable(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("available");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaResumptionAvailable(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaResumptionAvailableFromRaw.FromRawUnchecked"/>
    public static BetaResumptionAvailable FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaResumptionAvailable(string token)
        : this()
    {
        this.Token = token;
    }
}

class BetaResumptionAvailableFromRaw : IFromRawJson<BetaResumptionAvailable>
{
    /// <inheritdoc/>
    public BetaResumptionAvailable FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaResumptionAvailable.FromRawUnchecked(rawData);
}
