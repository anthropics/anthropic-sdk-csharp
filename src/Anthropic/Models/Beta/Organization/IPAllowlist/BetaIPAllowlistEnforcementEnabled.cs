using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// The organization's allowlist is enforced.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaIPAllowlistEnforcementEnabled,
        BetaIPAllowlistEnforcementEnabledFromRaw
    >)
)]
public sealed record class BetaIPAllowlistEnforcementEnabled : JsonModel
{
    /// <summary>
    /// Whether people who manage the list may open its settings page from an address
    /// outside it, where that page is available. This does not exempt API keys.
    /// </summary>
    public required BetaIPAllowlistAdminAccess AdminAccess
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaIPAllowlistAdminAccess>("admin_access");
        }
        init { this._rawData.Set("admin_access", value); }
    }

    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.AdminAccess.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("enabled")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaIPAllowlistEnforcementEnabled()
    {
        this.Type = JsonSerializer.SerializeToElement("enabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIPAllowlistEnforcementEnabled(
        BetaIPAllowlistEnforcementEnabled betaIPAllowlistEnforcementEnabled
    )
        : base(betaIPAllowlistEnforcementEnabled) { }
#pragma warning restore CS8618

    public BetaIPAllowlistEnforcementEnabled(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("enabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIPAllowlistEnforcementEnabled(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIPAllowlistEnforcementEnabledFromRaw.FromRawUnchecked"/>
    public static BetaIPAllowlistEnforcementEnabled FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaIPAllowlistEnforcementEnabled(BetaIPAllowlistAdminAccess adminAccess)
        : this()
    {
        this.AdminAccess = adminAccess;
    }
}

class BetaIPAllowlistEnforcementEnabledFromRaw : IFromRawJson<BetaIPAllowlistEnforcementEnabled>
{
    /// <inheritdoc/>
    public BetaIPAllowlistEnforcementEnabled FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIPAllowlistEnforcementEnabled.FromRawUnchecked(rawData);
}
