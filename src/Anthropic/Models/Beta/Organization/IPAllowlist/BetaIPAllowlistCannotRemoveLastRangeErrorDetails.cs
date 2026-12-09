using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// The list cannot be empty while it is enforced. Add a range, or turn enforcement
/// off first.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaIPAllowlistCannotRemoveLastRangeErrorDetails,
        BetaIPAllowlistCannotRemoveLastRangeErrorDetailsFromRaw
    >)
)]
public sealed record class BetaIPAllowlistCannotRemoveLastRangeErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("ip_allowlist_cannot_remove_last_range")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaIPAllowlistCannotRemoveLastRangeErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_cannot_remove_last_range");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIPAllowlistCannotRemoveLastRangeErrorDetails(
        BetaIPAllowlistCannotRemoveLastRangeErrorDetails betaIPAllowlistCannotRemoveLastRangeErrorDetails
    )
        : base(betaIPAllowlistCannotRemoveLastRangeErrorDetails) { }
#pragma warning restore CS8618

    public BetaIPAllowlistCannotRemoveLastRangeErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_cannot_remove_last_range");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIPAllowlistCannotRemoveLastRangeErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIPAllowlistCannotRemoveLastRangeErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaIPAllowlistCannotRemoveLastRangeErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaIPAllowlistCannotRemoveLastRangeErrorDetailsFromRaw
    : IFromRawJson<BetaIPAllowlistCannotRemoveLastRangeErrorDetails>
{
    /// <inheritdoc/>
    public BetaIPAllowlistCannotRemoveLastRangeErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIPAllowlistCannotRemoveLastRangeErrorDetails.FromRawUnchecked(rawData);
}
