using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// Two elements of `ip_ranges` are the same network.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaIPAllowlistDuplicateRangeErrorDetails,
        BetaIPAllowlistDuplicateRangeErrorDetailsFromRaw
    >)
)]
public sealed record class BetaIPAllowlistDuplicateRangeErrorDetails : JsonModel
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

    /// <summary>
    /// The network, normalized.
    /// </summary>
    public required string IPRange
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("ip_range");
        }
        init { this._rawData.Set("ip_range", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("ip_allowlist_duplicate_range")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.IPRange;
    }

    public BetaIPAllowlistDuplicateRangeErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_duplicate_range");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIPAllowlistDuplicateRangeErrorDetails(
        BetaIPAllowlistDuplicateRangeErrorDetails betaIPAllowlistDuplicateRangeErrorDetails
    )
        : base(betaIPAllowlistDuplicateRangeErrorDetails) { }
#pragma warning restore CS8618

    public BetaIPAllowlistDuplicateRangeErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_duplicate_range");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIPAllowlistDuplicateRangeErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIPAllowlistDuplicateRangeErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaIPAllowlistDuplicateRangeErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaIPAllowlistDuplicateRangeErrorDetails(string ipRange)
        : this()
    {
        this.IPRange = ipRange;
    }
}

class BetaIPAllowlistDuplicateRangeErrorDetailsFromRaw
    : IFromRawJson<BetaIPAllowlistDuplicateRangeErrorDetails>
{
    /// <inheritdoc/>
    public BetaIPAllowlistDuplicateRangeErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIPAllowlistDuplicateRangeErrorDetails.FromRawUnchecked(rawData);
}
