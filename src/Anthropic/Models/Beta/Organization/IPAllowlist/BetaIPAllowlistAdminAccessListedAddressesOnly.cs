using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// People who manage the list must open its settings page from a listed address.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaIPAllowlistAdminAccessListedAddressesOnly,
        BetaIPAllowlistAdminAccessListedAddressesOnlyFromRaw
    >)
)]
public sealed record class BetaIPAllowlistAdminAccessListedAddressesOnly : JsonModel
{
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
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("listed_addresses_only")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaIPAllowlistAdminAccessListedAddressesOnly()
    {
        this.Type = JsonSerializer.SerializeToElement("listed_addresses_only");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIPAllowlistAdminAccessListedAddressesOnly(
        BetaIPAllowlistAdminAccessListedAddressesOnly betaIPAllowlistAdminAccessListedAddressesOnly
    )
        : base(betaIPAllowlistAdminAccessListedAddressesOnly) { }
#pragma warning restore CS8618

    public BetaIPAllowlistAdminAccessListedAddressesOnly(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("listed_addresses_only");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIPAllowlistAdminAccessListedAddressesOnly(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIPAllowlistAdminAccessListedAddressesOnlyFromRaw.FromRawUnchecked"/>
    public static BetaIPAllowlistAdminAccessListedAddressesOnly FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaIPAllowlistAdminAccessListedAddressesOnlyFromRaw
    : IFromRawJson<BetaIPAllowlistAdminAccessListedAddressesOnly>
{
    /// <inheritdoc/>
    public BetaIPAllowlistAdminAccessListedAddressesOnly FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIPAllowlistAdminAccessListedAddressesOnly.FromRawUnchecked(rawData);
}
