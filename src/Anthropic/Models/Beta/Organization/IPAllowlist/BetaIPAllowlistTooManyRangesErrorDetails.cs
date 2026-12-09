using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// The list would grow past the most ranges it can hold.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaIPAllowlistTooManyRangesErrorDetails,
        BetaIPAllowlistTooManyRangesErrorDetailsFromRaw
    >)
)]
public sealed record class BetaIPAllowlistTooManyRangesErrorDetails : JsonModel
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
    /// The most ranges the list can hold.
    /// </summary>
    public required long MaxRanges
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("max_ranges");
        }
        init { this._rawData.Set("max_ranges", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("ip_allowlist_too_many_ranges")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.MaxRanges;
    }

    public BetaIPAllowlistTooManyRangesErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_too_many_ranges");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIPAllowlistTooManyRangesErrorDetails(
        BetaIPAllowlistTooManyRangesErrorDetails betaIPAllowlistTooManyRangesErrorDetails
    )
        : base(betaIPAllowlistTooManyRangesErrorDetails) { }
#pragma warning restore CS8618

    public BetaIPAllowlistTooManyRangesErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_too_many_ranges");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIPAllowlistTooManyRangesErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIPAllowlistTooManyRangesErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaIPAllowlistTooManyRangesErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaIPAllowlistTooManyRangesErrorDetails(long maxRanges)
        : this()
    {
        this.MaxRanges = maxRanges;
    }
}

class BetaIPAllowlistTooManyRangesErrorDetailsFromRaw
    : IFromRawJson<BetaIPAllowlistTooManyRangesErrorDetails>
{
    /// <inheritdoc/>
    public BetaIPAllowlistTooManyRangesErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIPAllowlistTooManyRangesErrorDetails.FromRawUnchecked(rawData);
}
