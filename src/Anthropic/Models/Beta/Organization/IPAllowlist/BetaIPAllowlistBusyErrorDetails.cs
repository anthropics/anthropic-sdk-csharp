using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// Other changes to the organization were in progress, so nothing was saved. Repeat
/// the request.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaIPAllowlistBusyErrorDetails,
        BetaIPAllowlistBusyErrorDetailsFromRaw
    >)
)]
public sealed record class BetaIPAllowlistBusyErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("ip_allowlist_busy")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaIPAllowlistBusyErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_busy");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIPAllowlistBusyErrorDetails(
        BetaIPAllowlistBusyErrorDetails betaIPAllowlistBusyErrorDetails
    )
        : base(betaIPAllowlistBusyErrorDetails) { }
#pragma warning restore CS8618

    public BetaIPAllowlistBusyErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_busy");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIPAllowlistBusyErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIPAllowlistBusyErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaIPAllowlistBusyErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaIPAllowlistBusyErrorDetailsFromRaw : IFromRawJson<BetaIPAllowlistBusyErrorDetails>
{
    /// <inheritdoc/>
    public BetaIPAllowlistBusyErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIPAllowlistBusyErrorDetails.FromRawUnchecked(rawData);
}
