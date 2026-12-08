using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Connectors;

/// <summary>
/// The organization enabled this connector earlier and has since removed it, and
/// only an owner in claude.ai can enable it again, which approves the Connector Request.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaConnectorPreviouslyRemovedErrorDetails,
        BetaConnectorPreviouslyRemovedErrorDetailsFromRaw
    >)
)]
public sealed record class BetaConnectorPreviouslyRemovedErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("connector_previously_removed")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaConnectorPreviouslyRemovedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("connector_previously_removed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaConnectorPreviouslyRemovedErrorDetails(
        BetaConnectorPreviouslyRemovedErrorDetails betaConnectorPreviouslyRemovedErrorDetails
    )
        : base(betaConnectorPreviouslyRemovedErrorDetails) { }
#pragma warning restore CS8618

    public BetaConnectorPreviouslyRemovedErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("connector_previously_removed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaConnectorPreviouslyRemovedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaConnectorPreviouslyRemovedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaConnectorPreviouslyRemovedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaConnectorPreviouslyRemovedErrorDetailsFromRaw
    : IFromRawJson<BetaConnectorPreviouslyRemovedErrorDetails>
{
    /// <inheritdoc/>
    public BetaConnectorPreviouslyRemovedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaConnectorPreviouslyRemovedErrorDetails.FromRawUnchecked(rawData);
}
