using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Organization.PluginMarketplaces;

[JsonConverter(
    typeof(JsonModelConverter<
        PluginMarketplaceValidationPluginErrorObject,
        PluginMarketplaceValidationPluginErrorObjectFromRaw
    >)
)]
public sealed record class PluginMarketplaceValidationPluginErrorObject : JsonModel
{
    /// <summary>
    /// Why the plugin would be skipped by a synchronization.
    /// </summary>
    public required string Error
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("error");
        }
        init { this._rawData.Set("error", value); }
    }

    /// <summary>
    /// A stable identifier for the reason — the value to branch on. For these codes,
    /// try the same request again later: `marketplace_host_rate_limited`, `marketplace_host_server_error`,
    /// `marketplace_host_timeout`, `marketplace_host_unreachable`, `marketplace_repo_access_denied`,
    /// `marketplace_sync_transient_fetch_budget_exhausted`. Any other code usually
    /// means something to fix, which `error` describes. More codes may be added.
    /// </summary>
    public required string ErrorCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("error_code");
        }
        init { this._rawData.Set("error_code", value); }
    }

    /// <summary>
    /// The plugin's name, as its entry in marketplace.json declares it.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Error;
        _ = this.ErrorCode;
        _ = this.Name;
    }

    public PluginMarketplaceValidationPluginErrorObject() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PluginMarketplaceValidationPluginErrorObject(
        PluginMarketplaceValidationPluginErrorObject pluginMarketplaceValidationPluginErrorObject
    )
        : base(pluginMarketplaceValidationPluginErrorObject) { }
#pragma warning restore CS8618

    public PluginMarketplaceValidationPluginErrorObject(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PluginMarketplaceValidationPluginErrorObject(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PluginMarketplaceValidationPluginErrorObjectFromRaw.FromRawUnchecked"/>
    public static PluginMarketplaceValidationPluginErrorObject FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PluginMarketplaceValidationPluginErrorObjectFromRaw
    : IFromRawJson<PluginMarketplaceValidationPluginErrorObject>
{
    /// <inheritdoc/>
    public PluginMarketplaceValidationPluginErrorObject FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PluginMarketplaceValidationPluginErrorObject.FromRawUnchecked(rawData);
}
