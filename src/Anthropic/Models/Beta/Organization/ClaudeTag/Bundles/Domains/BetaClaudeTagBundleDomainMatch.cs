using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

/// <summary>
/// The requests that a Bundle Domain covers: those that fit every field.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleDomainMatch,
        BetaClaudeTagBundleDomainMatchFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleDomainMatch : JsonModel
{
    /// <summary>
    /// A CEL expression that the requests also fit. Null when there is none. This
    /// API cannot set it.
    /// </summary>
    public required string? Condition
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("condition");
        }
        init { this._rawData.Set("condition", value); }
    }

    /// <summary>
    /// The hosts. An entry is a hostname, or `*.` followed by a domain, which covers
    /// the hosts under that domain and not the domain itself. `["*"]` covers every
    /// host. Never empty.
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
    /// The HTTP methods. Null for every method.
    /// </summary>
    public required IReadOnlyList<ApiEnum<string, BetaClaudeTagBundleDomainMethod>>? Methods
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
    /// RE2 regular expressions for the paths. Null for every path.
    /// </summary>
    public required IReadOnlyList<string>? PathPatterns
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
    /// The ports. Null for every port.
    /// </summary>
    public required IReadOnlyList<int>? Ports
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
        _ = this.Condition;
        _ = this.Hosts;
        foreach (var item in this.Methods ?? [])
        {
            item.Validate();
        }
        _ = this.PathPatterns;
        _ = this.Ports;
    }

    public BetaClaudeTagBundleDomainMatch() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleDomainMatch(
        BetaClaudeTagBundleDomainMatch betaClaudeTagBundleDomainMatch
    )
        : base(betaClaudeTagBundleDomainMatch) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleDomainMatch(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleDomainMatch(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleDomainMatchFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleDomainMatch FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleDomainMatchFromRaw : IFromRawJson<BetaClaudeTagBundleDomainMatch>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleDomainMatch FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleDomainMatch.FromRawUnchecked(rawData);
}
