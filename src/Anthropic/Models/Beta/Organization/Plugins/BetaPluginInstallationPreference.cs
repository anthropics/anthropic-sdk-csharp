using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Organization.Plugins;

[JsonConverter(typeof(BetaPluginInstallationPreferenceConverter))]
public enum BetaPluginInstallationPreference
{
    AutoInstall = 618250643,
    Available = 1169705318,
    NotAvailable = 1520678302,
    Required = 1739114941,
}

sealed class BetaPluginInstallationPreferenceConverter
    : JsonConverter<BetaPluginInstallationPreference>
{
    public override BetaPluginInstallationPreference Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "auto_install" => BetaPluginInstallationPreference.AutoInstall,
            "available" => BetaPluginInstallationPreference.Available,
            "not_available" => BetaPluginInstallationPreference.NotAvailable,
            "required" => BetaPluginInstallationPreference.Required,
            _ => (BetaPluginInstallationPreference)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaPluginInstallationPreference value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaPluginInstallationPreference.AutoInstall => "auto_install",
                BetaPluginInstallationPreference.Available => "available",
                BetaPluginInstallationPreference.NotAvailable => "not_available",
                BetaPluginInstallationPreference.Required => "required",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
