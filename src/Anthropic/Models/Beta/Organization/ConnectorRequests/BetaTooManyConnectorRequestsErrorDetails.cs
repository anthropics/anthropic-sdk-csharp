using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ConnectorRequests;

/// <summary>
/// There are more connector requests than this endpoint can read in one call, and
/// retrying will not help. The message says which filter, if any, narrows the call.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaTooManyConnectorRequestsErrorDetails,
        BetaTooManyConnectorRequestsErrorDetailsFromRaw
    >)
)]
public sealed record class BetaTooManyConnectorRequestsErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("too_many_connector_requests")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaTooManyConnectorRequestsErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("too_many_connector_requests");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaTooManyConnectorRequestsErrorDetails(
        BetaTooManyConnectorRequestsErrorDetails betaTooManyConnectorRequestsErrorDetails
    )
        : base(betaTooManyConnectorRequestsErrorDetails) { }
#pragma warning restore CS8618

    public BetaTooManyConnectorRequestsErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("too_many_connector_requests");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaTooManyConnectorRequestsErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaTooManyConnectorRequestsErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaTooManyConnectorRequestsErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaTooManyConnectorRequestsErrorDetailsFromRaw
    : IFromRawJson<BetaTooManyConnectorRequestsErrorDetails>
{
    /// <inheritdoc/>
    public BetaTooManyConnectorRequestsErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaTooManyConnectorRequestsErrorDetails.FromRawUnchecked(rawData);
}
