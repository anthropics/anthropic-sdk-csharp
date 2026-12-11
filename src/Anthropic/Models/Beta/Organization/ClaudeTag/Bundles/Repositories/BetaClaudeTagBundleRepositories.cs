using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Repositories;

/// <summary>
/// The GitHub repositories a Bundle grants Claude write access or read-only access to.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleRepositories,
        BetaClaudeTagBundleRepositoriesFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleRepositories : JsonModel
{
    /// <summary>
    /// The Bundle's identifier, starting with `capp_`.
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
    /// The repositories with read-only access, spelled and sorted like `repositories`.
    /// A repository with write access is only in `repositories`.
    /// </summary>
    public required IReadOnlyList<string> ReadOnlyRepositories
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("read_only_repositories");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "read_only_repositories",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The repositories with write access. Entries of the form `owner/repo`, or `owner/*`
    /// for every repository Claude's GitHub App reaches in that GitHub organization,
    /// with `host/` in front on a GitHub Enterprise host. Each is spelled as GitHub
    /// spells it now, and the list is sorted by code point after lowercasing.
    /// </summary>
    public required IReadOnlyList<string> Repositories
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("repositories");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "repositories",
                ImmutableArray.ToImmutableArray(value)
            );
        }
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
        _ = this.BundleID;
        _ = this.ReadOnlyRepositories;
        _ = this.Repositories;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("bundle_repositories")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaClaudeTagBundleRepositories()
    {
        this.Type = JsonSerializer.SerializeToElement("bundle_repositories");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleRepositories(
        BetaClaudeTagBundleRepositories betaClaudeTagBundleRepositories
    )
        : base(betaClaudeTagBundleRepositories) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleRepositories(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("bundle_repositories");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleRepositories(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleRepositoriesFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleRepositories FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleRepositoriesFromRaw : IFromRawJson<BetaClaudeTagBundleRepositories>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleRepositories FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleRepositories.FromRawUnchecked(rawData);
}
