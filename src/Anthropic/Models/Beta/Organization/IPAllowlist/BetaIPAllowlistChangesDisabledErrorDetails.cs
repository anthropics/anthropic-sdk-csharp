using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// Anthropic sets this organization's IP allowlist, so only Anthropic support can
/// change it.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaIPAllowlistChangesDisabledErrorDetails,
        BetaIPAllowlistChangesDisabledErrorDetailsFromRaw
    >)
)]
public sealed record class BetaIPAllowlistChangesDisabledErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("ip_allowlist_changes_disabled")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaIPAllowlistChangesDisabledErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_changes_disabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIPAllowlistChangesDisabledErrorDetails(
        BetaIPAllowlistChangesDisabledErrorDetails betaIPAllowlistChangesDisabledErrorDetails
    )
        : base(betaIPAllowlistChangesDisabledErrorDetails) { }
#pragma warning restore CS8618

    public BetaIPAllowlistChangesDisabledErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_changes_disabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIPAllowlistChangesDisabledErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIPAllowlistChangesDisabledErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaIPAllowlistChangesDisabledErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaIPAllowlistChangesDisabledErrorDetailsFromRaw
    : IFromRawJson<BetaIPAllowlistChangesDisabledErrorDetails>
{
    /// <inheritdoc/>
    public BetaIPAllowlistChangesDisabledErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIPAllowlistChangesDisabledErrorDetails.FromRawUnchecked(rawData);
}
