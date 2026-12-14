using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Plugins.InstallationSettings;

/// <summary>
/// The installation setting an organization-owned Plugin holds for one target. It
/// has no ID of its own: it is addressed by the Plugin's ID and the target.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaPluginInstallationSetting, BetaPluginInstallationSettingFromRaw>)
)]
public sealed record class BetaPluginInstallationSetting : JsonModel
{
    /// <summary>
    /// When the target was first given a setting for this Plugin.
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
    /// The setting the target holds for this Plugin. One of `required`, `auto_install`,
    /// `available`, `not_available`; a value this API does not yet name is returned
    /// as stored.
    /// </summary>
    public required ApiEnum<string, BetaPluginInstallationPreference> InstallationPreference
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, BetaPluginInstallationPreference>>(
                "installation_preference"
            );
        }
        init { this._rawData.Set("installation_preference", value); }
    }

    /// <summary>
    /// The Plugin's ID.
    /// </summary>
    public required string PluginID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("plugin_id");
        }
        init { this._rawData.Set("plugin_id", value); }
    }

    /// <summary>
    /// Whose setting this is: `organization` (the Plugin's own organization-wide
    /// setting) or `rbac_group` (one RBAC Group's own setting).
    /// </summary>
    public required BetaPluginInstallationTarget Target
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BetaPluginInstallationTarget>("target");
        }
        init { this._rawData.Set("target", value); }
    }

    /// <summary>
    /// Always `plugin_installation_setting`.
    /// </summary>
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
    /// When its setting last changed.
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
        _ = this.CreatedAt;
        this.InstallationPreference.Validate();
        _ = this.PluginID;
        this.Target.Validate();
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("plugin_installation_setting")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UpdatedAt;
    }

    public BetaPluginInstallationSetting()
    {
        this.Type = JsonSerializer.SerializeToElement("plugin_installation_setting");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaPluginInstallationSetting(
        BetaPluginInstallationSetting betaPluginInstallationSetting
    )
        : base(betaPluginInstallationSetting) { }
#pragma warning restore CS8618

    public BetaPluginInstallationSetting(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("plugin_installation_setting");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaPluginInstallationSetting(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaPluginInstallationSettingFromRaw.FromRawUnchecked"/>
    public static BetaPluginInstallationSetting FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaPluginInstallationSettingFromRaw : IFromRawJson<BetaPluginInstallationSetting>
{
    /// <inheritdoc/>
    public BetaPluginInstallationSetting FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaPluginInstallationSetting.FromRawUnchecked(rawData);
}
