using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Organization.Plugins;

[JsonConverter(typeof(BetaPluginReachConverter))]
public enum BetaPluginReach
{
    Contained = 300084666,
    Privileged = 1542359836,
    Remote = 1369889182,
}

sealed class BetaPluginReachConverter : JsonConverter<BetaPluginReach>
{
    public override BetaPluginReach Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "contained" => BetaPluginReach.Contained,
            "privileged" => BetaPluginReach.Privileged,
            "remote" => BetaPluginReach.Remote,
            _ => (BetaPluginReach)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaPluginReach value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaPluginReach.Contained => "contained",
                BetaPluginReach.Privileged => "privileged",
                BetaPluginReach.Remote => "remote",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
