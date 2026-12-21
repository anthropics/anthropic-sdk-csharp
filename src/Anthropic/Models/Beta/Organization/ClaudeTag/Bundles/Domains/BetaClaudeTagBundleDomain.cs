using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

/// <summary>
/// A network rule of a Bundle. It allows or blocks requests in the sessions that
/// can use the Bundle.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaClaudeTagBundleDomain, BetaClaudeTagBundleDomainFromRaw>)
)]
public sealed record class BetaClaudeTagBundleDomain : JsonModel
{
    /// <summary>
    /// The Bundle Domain's identifier. Starts with `apr_`.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// What happens to those requests.
    /// </summary>
    public required BetaClaudeTagBundleDomainAction Action
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaClaudeTagBundleDomainAction>("action");
        }
        init { this._rawData.Set("action", value); }
    }

    /// <summary>
    /// The Bundle's identifier. Starts with `capp_`.
    /// </summary>
    public required string BundleID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("bundle_id");
        }
        init { this._rawData.Set("bundle_id", value); }
    }

    /// <summary>
    /// Time the Bundle Domain was created.
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// The requests it covers.
    /// </summary>
    public required BetaClaudeTagBundleDomainMatch Match
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaClaudeTagBundleDomainMatch>("match");
        }
        init { this._rawData.Set("match", value); }
    }

    /// <summary>
    /// True when this API cannot update or delete the Bundle Domain.
    /// </summary>
    public required bool ReadOnly
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("read_only");
        }
        init { this._rawData.Set("read_only", value); }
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

    /// <summary>
    /// Time of the last change to the Bundle Domain.
    /// </summary>
    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Action.Validate();
        _ = this.BundleID;
        _ = this.CreatedAt;
        this.Match.Validate();
        _ = this.ReadOnly;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("bundle_domain")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UpdatedAt;
    }

    public BetaClaudeTagBundleDomain()
    {
        this.Type = JsonSerializer.SerializeToElement("bundle_domain");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleDomain(BetaClaudeTagBundleDomain betaClaudeTagBundleDomain)
        : base(betaClaudeTagBundleDomain) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleDomain(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("bundle_domain");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleDomain(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleDomainFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleDomain FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleDomainFromRaw : IFromRawJson<BetaClaudeTagBundleDomain>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleDomain FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleDomain.FromRawUnchecked(rawData);
}
