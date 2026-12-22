using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

/// <summary>
/// The requests to cover.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleDomainMatchParam,
        BetaClaudeTagBundleDomainMatchParamFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleDomainMatchParam : JsonModel
{
    /// <summary>
    /// The hosts. An entry is a hostname, or `*.` followed by a domain. `*.example.com`
    /// does not cover `example.com` itself. To allow every host, send `["*"]`. You
    /// cannot use `*` in a block or with other hosts.
    /// </summary>
    public required IReadOnlyList<string> Hosts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("hosts");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "hosts",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The HTTP methods. Null covers every method, including `POST` and `DELETE`.
    /// Defaults to `GET`, `HEAD`, and `OPTIONS` for an allow and to every method
    /// for a block.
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
    /// RE2 regular expressions for the paths. A pattern can match anywhere in the
    /// path. Null, the default, covers every path.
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
    /// The port numbers. Defaults to `[443]` for an allow, and to null, which covers
    /// every port, for a block. It cannot be null for an allow.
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

    public BetaClaudeTagBundleDomainMatchParam() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleDomainMatchParam(
        BetaClaudeTagBundleDomainMatchParam betaClaudeTagBundleDomainMatchParam
    )
        : base(betaClaudeTagBundleDomainMatchParam) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleDomainMatchParam(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleDomainMatchParam(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleDomainMatchParamFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleDomainMatchParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaClaudeTagBundleDomainMatchParam(IReadOnlyList<string> hosts)
        : this()
    {
        this.Hosts = hosts;
    }
}

class BetaClaudeTagBundleDomainMatchParamFromRaw : IFromRawJson<BetaClaudeTagBundleDomainMatchParam>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleDomainMatchParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleDomainMatchParam.FromRawUnchecked(rawData);
}
