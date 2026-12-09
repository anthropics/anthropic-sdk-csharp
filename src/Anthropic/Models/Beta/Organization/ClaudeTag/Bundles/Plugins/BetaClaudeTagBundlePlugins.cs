using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Plugins;

/// <summary>
/// The Plugins a Bundle holds, which load in the sessions that can use the Bundle.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaClaudeTagBundlePlugins, BetaClaudeTagBundlePluginsFromRaw>)
)]
public sealed record class BetaClaudeTagBundlePlugins : JsonModel
{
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
    /// The Plugins' identifiers, in the order the Bundle holds them. Each starts
    /// with `plugin_`, except that an entry added in claude.ai can have another
    /// form. Empty when it holds none.
    /// </summary>
    public required IReadOnlyList<string> PluginIds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("plugin_ids");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "plugin_ids",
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
        _ = this.PluginIds;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("bundle_plugins")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaClaudeTagBundlePlugins()
    {
        this.Type = JsonSerializer.SerializeToElement("bundle_plugins");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundlePlugins(BetaClaudeTagBundlePlugins betaClaudeTagBundlePlugins)
        : base(betaClaudeTagBundlePlugins) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundlePlugins(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("bundle_plugins");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundlePlugins(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundlePluginsFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundlePlugins FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundlePluginsFromRaw : IFromRawJson<BetaClaudeTagBundlePlugins>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundlePlugins FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundlePlugins.FromRawUnchecked(rawData);
}
