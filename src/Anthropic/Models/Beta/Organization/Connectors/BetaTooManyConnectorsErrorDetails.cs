using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Connectors;

/// <summary>
/// The organization has more connectors than this endpoint can list or, with the
/// `enabled` filter, more connector tool restrictions than it can filter by, and
/// retrying will not help. The message says whether listing without `enabled` will.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaTooManyConnectorsErrorDetails,
        BetaTooManyConnectorsErrorDetailsFromRaw
    >)
)]
public sealed record class BetaTooManyConnectorsErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("too_many_connectors")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaTooManyConnectorsErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("too_many_connectors");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaTooManyConnectorsErrorDetails(
        BetaTooManyConnectorsErrorDetails betaTooManyConnectorsErrorDetails
    )
        : base(betaTooManyConnectorsErrorDetails) { }
#pragma warning restore CS8618

    public BetaTooManyConnectorsErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("too_many_connectors");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaTooManyConnectorsErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaTooManyConnectorsErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaTooManyConnectorsErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaTooManyConnectorsErrorDetailsFromRaw : IFromRawJson<BetaTooManyConnectorsErrorDetails>
{
    /// <inheritdoc/>
    public BetaTooManyConnectorsErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaTooManyConnectorsErrorDetails.FromRawUnchecked(rawData);
}
