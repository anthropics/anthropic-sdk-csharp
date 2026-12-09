using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// The list is enforced, and the new list leaves out the address the request came from.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaIPAllowlistWouldLockOutErrorDetails,
        BetaIPAllowlistWouldLockOutErrorDetailsFromRaw
    >)
)]
public sealed record class BetaIPAllowlistWouldLockOutErrorDetails : JsonModel
{
    /// <summary>
    /// The address the request came from.
    /// </summary>
    public required string CurrentIP
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("current_ip");
        }
        init { this._rawData.Set("current_ip", value); }
    }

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
        _ = this.CurrentIP;
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("ip_allowlist_would_lock_out")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaIPAllowlistWouldLockOutErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_would_lock_out");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIPAllowlistWouldLockOutErrorDetails(
        BetaIPAllowlistWouldLockOutErrorDetails betaIPAllowlistWouldLockOutErrorDetails
    )
        : base(betaIPAllowlistWouldLockOutErrorDetails) { }
#pragma warning restore CS8618

    public BetaIPAllowlistWouldLockOutErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_would_lock_out");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIPAllowlistWouldLockOutErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIPAllowlistWouldLockOutErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaIPAllowlistWouldLockOutErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaIPAllowlistWouldLockOutErrorDetails(string currentIP)
        : this()
    {
        this.CurrentIP = currentIP;
    }
}

class BetaIPAllowlistWouldLockOutErrorDetailsFromRaw
    : IFromRawJson<BetaIPAllowlistWouldLockOutErrorDetails>
{
    /// <inheritdoc/>
    public BetaIPAllowlistWouldLockOutErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIPAllowlistWouldLockOutErrorDetails.FromRawUnchecked(rawData);
}
