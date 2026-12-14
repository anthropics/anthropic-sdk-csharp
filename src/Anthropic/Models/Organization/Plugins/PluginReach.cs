using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

[JsonConverter(typeof(PluginReachConverter))]
public enum PluginReach
{
    Contained = 300084666,
    Privileged = 1542359836,
    Remote = 1369889182,
}

sealed class PluginReachConverter : JsonConverter<PluginReach>
{
    public override PluginReach Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "contained" => PluginReach.Contained,
            "privileged" => PluginReach.Privileged,
            "remote" => PluginReach.Remote,
            _ => (PluginReach)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PluginReach value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PluginReach.Contained => "contained",
                PluginReach.Privileged => "privileged",
                PluginReach.Remote => "remote",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
