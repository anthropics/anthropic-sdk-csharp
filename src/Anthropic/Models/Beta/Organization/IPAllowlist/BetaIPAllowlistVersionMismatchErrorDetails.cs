using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// The list has changed since `ip_ranges_version` was read, so nothing was saved.
/// Read the list again.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaIPAllowlistVersionMismatchErrorDetails,
        BetaIPAllowlistVersionMismatchErrorDetailsFromRaw
    >)
)]
public sealed record class BetaIPAllowlistVersionMismatchErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("ip_allowlist_version_mismatch")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaIPAllowlistVersionMismatchErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_version_mismatch");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIPAllowlistVersionMismatchErrorDetails(
        BetaIPAllowlistVersionMismatchErrorDetails betaIPAllowlistVersionMismatchErrorDetails
    )
        : base(betaIPAllowlistVersionMismatchErrorDetails) { }
#pragma warning restore CS8618

    public BetaIPAllowlistVersionMismatchErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_version_mismatch");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIPAllowlistVersionMismatchErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIPAllowlistVersionMismatchErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaIPAllowlistVersionMismatchErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaIPAllowlistVersionMismatchErrorDetailsFromRaw
    : IFromRawJson<BetaIPAllowlistVersionMismatchErrorDetails>
{
    /// <inheritdoc/>
    public BetaIPAllowlistVersionMismatchErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIPAllowlistVersionMismatchErrorDetails.FromRawUnchecked(rawData);
}
