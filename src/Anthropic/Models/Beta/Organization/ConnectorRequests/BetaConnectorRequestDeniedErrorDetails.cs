using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ConnectorRequests;

/// <summary>
/// The Connector Request was denied and no member is waiting on it, so it cannot
/// be approved. Enable the connector in claude.ai's settings, or remove any Connector
/// Request Block and approve after a member asks again.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaConnectorRequestDeniedErrorDetails,
        BetaConnectorRequestDeniedErrorDetailsFromRaw
    >)
)]
public sealed record class BetaConnectorRequestDeniedErrorDetails : JsonModel
{
    public JsonElement ErrorCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("error_code");
        }
        init { this._rawData.Set("error_code", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("connector_request_denied")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaConnectorRequestDeniedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("connector_request_denied");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaConnectorRequestDeniedErrorDetails(
        BetaConnectorRequestDeniedErrorDetails betaConnectorRequestDeniedErrorDetails
    )
        : base(betaConnectorRequestDeniedErrorDetails) { }
#pragma warning restore CS8618

    public BetaConnectorRequestDeniedErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("connector_request_denied");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaConnectorRequestDeniedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaConnectorRequestDeniedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaConnectorRequestDeniedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaConnectorRequestDeniedErrorDetailsFromRaw
    : IFromRawJson<BetaConnectorRequestDeniedErrorDetails>
{
    /// <inheritdoc/>
    public BetaConnectorRequestDeniedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaConnectorRequestDeniedErrorDetails.FromRawUnchecked(rawData);
}
