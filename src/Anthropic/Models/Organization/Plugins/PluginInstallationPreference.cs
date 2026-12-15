using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

[JsonConverter(typeof(PluginInstallationPreferenceConverter))]
public enum PluginInstallationPreference
{
    AutoInstall = 618250643,
    Available = 1169705318,
    NotAvailable = 1520678302,
    Required = 1739114941,
}

sealed class PluginInstallationPreferenceConverter : JsonConverter<PluginInstallationPreference>
{
    public override PluginInstallationPreference Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "auto_install" => PluginInstallationPreference.AutoInstall,
            "available" => PluginInstallationPreference.Available,
            "not_available" => PluginInstallationPreference.NotAvailable,
            "required" => PluginInstallationPreference.Required,
            _ => (PluginInstallationPreference)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PluginInstallationPreference value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PluginInstallationPreference.AutoInstall => "auto_install",
                PluginInstallationPreference.Available => "available",
                PluginInstallationPreference.NotAvailable => "not_available",
                PluginInstallationPreference.Required => "required",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
