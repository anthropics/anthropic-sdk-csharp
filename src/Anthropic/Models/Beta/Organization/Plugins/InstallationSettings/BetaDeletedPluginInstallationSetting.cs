using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Plugins.InstallationSettings;

/// <summary>
/// Confirmation that one target's installation setting was removed, naming the Plugin
/// and the target in place of an ID.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaDeletedPluginInstallationSetting,
        BetaDeletedPluginInstallationSettingFromRaw
    >)
)]
public sealed record class BetaDeletedPluginInstallationSetting : JsonModel
{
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
    /// Whose setting was removed.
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
    /// Always `plugin_installation_setting_deleted`.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.PluginID;
        this.Target.Validate();
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("plugin_installation_setting_deleted")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaDeletedPluginInstallationSetting()
    {
        this.Type = JsonSerializer.SerializeToElement("plugin_installation_setting_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaDeletedPluginInstallationSetting(
        BetaDeletedPluginInstallationSetting betaDeletedPluginInstallationSetting
    )
        : base(betaDeletedPluginInstallationSetting) { }
#pragma warning restore CS8618

    public BetaDeletedPluginInstallationSetting(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("plugin_installation_setting_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaDeletedPluginInstallationSetting(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaDeletedPluginInstallationSettingFromRaw.FromRawUnchecked"/>
    public static BetaDeletedPluginInstallationSetting FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaDeletedPluginInstallationSettingFromRaw
    : IFromRawJson<BetaDeletedPluginInstallationSetting>
{
    /// <inheritdoc/>
    public BetaDeletedPluginInstallationSetting FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaDeletedPluginInstallationSetting.FromRawUnchecked(rawData);
}
