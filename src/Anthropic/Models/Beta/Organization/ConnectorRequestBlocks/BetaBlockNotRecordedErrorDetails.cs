using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;

/// <summary>
/// The members waiting on the connector were denied, but the Connector Request Block
/// could not be recorded. Repeat the request to finish.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaBlockNotRecordedErrorDetails,
        BetaBlockNotRecordedErrorDetailsFromRaw
    >)
)]
public sealed record class BetaBlockNotRecordedErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("block_not_recorded")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaBlockNotRecordedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("block_not_recorded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaBlockNotRecordedErrorDetails(
        BetaBlockNotRecordedErrorDetails betaBlockNotRecordedErrorDetails
    )
        : base(betaBlockNotRecordedErrorDetails) { }
#pragma warning restore CS8618

    public BetaBlockNotRecordedErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("block_not_recorded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaBlockNotRecordedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaBlockNotRecordedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaBlockNotRecordedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaBlockNotRecordedErrorDetailsFromRaw : IFromRawJson<BetaBlockNotRecordedErrorDetails>
{
    /// <inheritdoc/>
    public BetaBlockNotRecordedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaBlockNotRecordedErrorDetails.FromRawUnchecked(rawData);
}
