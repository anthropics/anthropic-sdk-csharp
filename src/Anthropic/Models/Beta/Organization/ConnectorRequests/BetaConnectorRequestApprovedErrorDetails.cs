using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ConnectorRequests;

/// <summary>
/// The Connector Request is already approved and no member is waiting on it, so
/// it cannot be denied. Set a Connector Request Block if members should not be able
/// to ask for the connector again.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaConnectorRequestApprovedErrorDetails,
        BetaConnectorRequestApprovedErrorDetailsFromRaw
    >)
)]
public sealed record class BetaConnectorRequestApprovedErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("connector_request_approved")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaConnectorRequestApprovedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("connector_request_approved");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaConnectorRequestApprovedErrorDetails(
        BetaConnectorRequestApprovedErrorDetails betaConnectorRequestApprovedErrorDetails
    )
        : base(betaConnectorRequestApprovedErrorDetails) { }
#pragma warning restore CS8618

    public BetaConnectorRequestApprovedErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("connector_request_approved");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaConnectorRequestApprovedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaConnectorRequestApprovedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaConnectorRequestApprovedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaConnectorRequestApprovedErrorDetailsFromRaw
    : IFromRawJson<BetaConnectorRequestApprovedErrorDetails>
{
    /// <inheritdoc/>
    public BetaConnectorRequestApprovedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaConnectorRequestApprovedErrorDetails.FromRawUnchecked(rawData);
}
