using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// People who manage the list may open its settings page from any address.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaIPAllowlistAdminAccessAnyAddress,
        BetaIPAllowlistAdminAccessAnyAddressFromRaw
    >)
)]
public sealed record class BetaIPAllowlistAdminAccessAnyAddress : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("any_address")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaIPAllowlistAdminAccessAnyAddress()
    {
        this.Type = JsonSerializer.SerializeToElement("any_address");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIPAllowlistAdminAccessAnyAddress(
        BetaIPAllowlistAdminAccessAnyAddress betaIPAllowlistAdminAccessAnyAddress
    )
        : base(betaIPAllowlistAdminAccessAnyAddress) { }
#pragma warning restore CS8618

    public BetaIPAllowlistAdminAccessAnyAddress(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("any_address");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIPAllowlistAdminAccessAnyAddress(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIPAllowlistAdminAccessAnyAddressFromRaw.FromRawUnchecked"/>
    public static BetaIPAllowlistAdminAccessAnyAddress FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaIPAllowlistAdminAccessAnyAddressFromRaw
    : IFromRawJson<BetaIPAllowlistAdminAccessAnyAddress>
{
    /// <inheritdoc/>
    public BetaIPAllowlistAdminAccessAnyAddress FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIPAllowlistAdminAccessAnyAddress.FromRawUnchecked(rawData);
}
