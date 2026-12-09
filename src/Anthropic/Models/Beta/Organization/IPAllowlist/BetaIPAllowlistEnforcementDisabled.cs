using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// The organization's allowlist is not enforced.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaIPAllowlistEnforcementDisabled,
        BetaIPAllowlistEnforcementDisabledFromRaw
    >)
)]
public sealed record class BetaIPAllowlistEnforcementDisabled : JsonModel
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
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("disabled")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaIPAllowlistEnforcementDisabled()
    {
        this.Type = JsonSerializer.SerializeToElement("disabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIPAllowlistEnforcementDisabled(
        BetaIPAllowlistEnforcementDisabled betaIPAllowlistEnforcementDisabled
    )
        : base(betaIPAllowlistEnforcementDisabled) { }
#pragma warning restore CS8618

    public BetaIPAllowlistEnforcementDisabled(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("disabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIPAllowlistEnforcementDisabled(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIPAllowlistEnforcementDisabledFromRaw.FromRawUnchecked"/>
    public static BetaIPAllowlistEnforcementDisabled FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaIPAllowlistEnforcementDisabledFromRaw : IFromRawJson<BetaIPAllowlistEnforcementDisabled>
{
    /// <inheritdoc/>
    public BetaIPAllowlistEnforcementDisabled FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIPAllowlistEnforcementDisabled.FromRawUnchecked(rawData);
}
