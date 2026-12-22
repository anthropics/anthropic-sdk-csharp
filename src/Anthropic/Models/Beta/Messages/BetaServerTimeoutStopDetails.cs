using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// The response reached the server timeout.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaServerTimeoutStopDetails, BetaServerTimeoutStopDetailsFromRaw>)
)]
public sealed record class BetaServerTimeoutStopDetails : JsonModel
{
    /// <summary>
    /// Whether this stop has a token.
    /// </summary>
    public required BetaStopDetailsResumption Resumption
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaStopDetailsResumption>("resumption");
        }
        init { this._rawData.Set("resumption", value); }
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
        this.Resumption.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("server_timeout")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaServerTimeoutStopDetails()
    {
        this.Type = JsonSerializer.SerializeToElement("server_timeout");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaServerTimeoutStopDetails(BetaServerTimeoutStopDetails betaServerTimeoutStopDetails)
        : base(betaServerTimeoutStopDetails) { }
#pragma warning restore CS8618

    public BetaServerTimeoutStopDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("server_timeout");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaServerTimeoutStopDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaServerTimeoutStopDetailsFromRaw.FromRawUnchecked"/>
    public static BetaServerTimeoutStopDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaServerTimeoutStopDetails(BetaStopDetailsResumption resumption)
        : this()
    {
        this.Resumption = resumption;
    }
}

class BetaServerTimeoutStopDetailsFromRaw : IFromRawJson<BetaServerTimeoutStopDetails>
{
    /// <inheritdoc/>
    public BetaServerTimeoutStopDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaServerTimeoutStopDetails.FromRawUnchecked(rawData);
}
