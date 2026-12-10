using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// A range the request adds is broader than the API accepts.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaIPAllowlistRangeTooBroadErrorDetails,
        BetaIPAllowlistRangeTooBroadErrorDetailsFromRaw
    >)
)]
public sealed record class BetaIPAllowlistRangeTooBroadErrorDetails : JsonModel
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
    /// The range, normalized.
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

    /// <summary>
    /// The shortest prefix accepted for the range's IP version.
    /// </summary>
    public required long MinPrefixLength
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("min_prefix_length");
        }
        init { this._rawData.Set("min_prefix_length", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("ip_allowlist_range_too_broad")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.IPRange;
        _ = this.MinPrefixLength;
    }

    public BetaIPAllowlistRangeTooBroadErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_range_too_broad");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIPAllowlistRangeTooBroadErrorDetails(
        BetaIPAllowlistRangeTooBroadErrorDetails betaIPAllowlistRangeTooBroadErrorDetails
    )
        : base(betaIPAllowlistRangeTooBroadErrorDetails) { }
#pragma warning restore CS8618

    public BetaIPAllowlistRangeTooBroadErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_range_too_broad");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIPAllowlistRangeTooBroadErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIPAllowlistRangeTooBroadErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaIPAllowlistRangeTooBroadErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaIPAllowlistRangeTooBroadErrorDetailsFromRaw
    : IFromRawJson<BetaIPAllowlistRangeTooBroadErrorDetails>
{
    /// <inheritdoc/>
    public BetaIPAllowlistRangeTooBroadErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIPAllowlistRangeTooBroadErrorDetails.FromRawUnchecked(rawData);
}
