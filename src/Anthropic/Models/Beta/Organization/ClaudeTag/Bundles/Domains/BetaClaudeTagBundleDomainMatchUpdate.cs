using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

/// <summary>
/// The requests to cover. A field left out is unchanged.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleDomainMatchUpdate,
        BetaClaudeTagBundleDomainMatchUpdateFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleDomainMatchUpdate : JsonModel
{
    /// <summary>
    /// The hosts, as the whole list. An entry is a hostname, or `*.` followed by
    /// a domain. `*.example.com` does not cover `example.com` itself. To allow every
    /// host, send `["*"]`. You cannot use `*` in a block or with other hosts.
    /// </summary>
    public IReadOnlyList<string>? Hosts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("hosts");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("hosts");
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "hosts",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The HTTP methods, as the whole list. Null covers every method, including
    /// `POST` and `DELETE`.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, BetaClaudeTagBundleDomainMethod>>? Methods
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, BetaClaudeTagBundleDomainMethod>>
            >("methods");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ApiEnum<string, BetaClaudeTagBundleDomainMethod>>?>(
                "methods",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// RE2 regular expressions for the paths, as the whole list. A pattern can match
    /// anywhere in the path. Null covers every path.
    /// </summary>
    public IReadOnlyList<string>? PathPatterns
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("path_patterns");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "path_patterns",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The port numbers, as the whole list. Null covers every port. It cannot be
    /// null for an allow.
    /// </summary>
    public IReadOnlyList<int>? Ports
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<int>>("ports");
        }
        init
        {
            this._rawData.Set<ImmutableArray<int>?>(
                "ports",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Hosts;
        foreach (var item in this.Methods ?? [])
        {
            item.Validate();
        }
        _ = this.PathPatterns;
        _ = this.Ports;
    }

    public BetaClaudeTagBundleDomainMatchUpdate() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleDomainMatchUpdate(
        BetaClaudeTagBundleDomainMatchUpdate betaClaudeTagBundleDomainMatchUpdate
    )
        : base(betaClaudeTagBundleDomainMatchUpdate) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleDomainMatchUpdate(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleDomainMatchUpdate(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleDomainMatchUpdateFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleDomainMatchUpdate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleDomainMatchUpdateFromRaw
    : IFromRawJson<BetaClaudeTagBundleDomainMatchUpdate>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleDomainMatchUpdate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleDomainMatchUpdate.FromRawUnchecked(rawData);
}
