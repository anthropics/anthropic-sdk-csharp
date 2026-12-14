using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins.InstallationSettings;

/// <summary>
/// Confirmation that one target's installation setting was removed, naming the Plugin
/// and the target in place of an ID.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        DeletedPluginInstallationSetting,
        DeletedPluginInstallationSettingFromRaw
    >)
)]
public sealed record class DeletedPluginInstallationSetting : JsonModel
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
    public required PluginInstallationTarget Target
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PluginInstallationTarget>("target");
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

    public DeletedPluginInstallationSetting()
    {
        this.Type = JsonSerializer.SerializeToElement("plugin_installation_setting_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DeletedPluginInstallationSetting(
        DeletedPluginInstallationSetting deletedPluginInstallationSetting
    )
        : base(deletedPluginInstallationSetting) { }
#pragma warning restore CS8618

    public DeletedPluginInstallationSetting(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("plugin_installation_setting_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DeletedPluginInstallationSetting(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DeletedPluginInstallationSettingFromRaw.FromRawUnchecked"/>
    public static DeletedPluginInstallationSetting FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DeletedPluginInstallationSettingFromRaw : IFromRawJson<DeletedPluginInstallationSetting>
{
    /// <inheritdoc/>
    public DeletedPluginInstallationSetting FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => DeletedPluginInstallationSetting.FromRawUnchecked(rawData);
}
