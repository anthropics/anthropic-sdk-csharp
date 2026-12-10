using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;

/// <summary>
/// The connector was enabled and the Connector Request approved, but its Connector
/// Request Block could not be removed. Repeat the request, or delete the block, to finish.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaBlockNotRemovedErrorDetails,
        BetaBlockNotRemovedErrorDetailsFromRaw
    >)
)]
public sealed record class BetaBlockNotRemovedErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("block_not_removed")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaBlockNotRemovedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("block_not_removed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaBlockNotRemovedErrorDetails(
        BetaBlockNotRemovedErrorDetails betaBlockNotRemovedErrorDetails
    )
        : base(betaBlockNotRemovedErrorDetails) { }
#pragma warning restore CS8618

    public BetaBlockNotRemovedErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("block_not_removed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaBlockNotRemovedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaBlockNotRemovedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaBlockNotRemovedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaBlockNotRemovedErrorDetailsFromRaw : IFromRawJson<BetaBlockNotRemovedErrorDetails>
{
    /// <inheritdoc/>
    public BetaBlockNotRemovedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaBlockNotRemovedErrorDetails.FromRawUnchecked(rawData);
}
