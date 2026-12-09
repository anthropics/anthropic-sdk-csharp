using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// The organization's IP allowlist.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaIPAllowlist, BetaIPAllowlistFromRaw>))]
public sealed record class BetaIPAllowlist : JsonModel
{
    /// <summary>
    /// Whether the list is enforced. Read-only: turn enforcement on or off in the
    /// organization's settings.
    /// </summary>
    public required BetaIPAllowlistEnforcement Enforcement
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaIPAllowlistEnforcement>("enforcement");
        }
        init { this._rawData.Set("enforcement", value); }
    }

    /// <summary>
    /// The allowed ranges in CIDR notation, sorted by their text.
    /// </summary>
    public required IReadOnlyList<string> IPRanges
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("ip_ranges");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "ip_ranges",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// An opaque version of `ip_ranges`. Send it with a replace, so that the replace
    /// cannot overwrite a change made since this read.
    /// </summary>
    public required string IPRangesVersion
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("ip_ranges_version");
        }
        init { this._rawData.Set("ip_ranges_version", value); }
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
        this.Enforcement.Validate();
        _ = this.IPRanges;
        _ = this.IPRangesVersion;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("ip_allowlist")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaIPAllowlist()
    {
        this.Type = JsonSerializer.SerializeToElement("ip_allowlist");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIPAllowlist(BetaIPAllowlist betaIPAllowlist)
        : base(betaIPAllowlist) { }
#pragma warning restore CS8618

    public BetaIPAllowlist(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("ip_allowlist");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIPAllowlist(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIPAllowlistFromRaw.FromRawUnchecked"/>
    public static BetaIPAllowlist FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaIPAllowlistFromRaw : IFromRawJson<BetaIPAllowlist>
{
    /// <inheritdoc/>
    public BetaIPAllowlist FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BetaIPAllowlist.FromRawUnchecked(rawData);
}
