using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Connectors;

/// <summary>
/// The connector cannot be enabled for the organization, through this API or in claude.ai:
/// for example, the connector directory no longer lists it or does not offer it
/// to the organization. Deny the Connector Request so that the members waiting on
/// it are answered.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaConnectorUnavailableErrorDetails,
        BetaConnectorUnavailableErrorDetailsFromRaw
    >)
)]
public sealed record class BetaConnectorUnavailableErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("connector_unavailable")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaConnectorUnavailableErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("connector_unavailable");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaConnectorUnavailableErrorDetails(
        BetaConnectorUnavailableErrorDetails betaConnectorUnavailableErrorDetails
    )
        : base(betaConnectorUnavailableErrorDetails) { }
#pragma warning restore CS8618

    public BetaConnectorUnavailableErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("connector_unavailable");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaConnectorUnavailableErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaConnectorUnavailableErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaConnectorUnavailableErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaConnectorUnavailableErrorDetailsFromRaw
    : IFromRawJson<BetaConnectorUnavailableErrorDetails>
{
    /// <inheritdoc/>
    public BetaConnectorUnavailableErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaConnectorUnavailableErrorDetails.FromRawUnchecked(rawData);
}
