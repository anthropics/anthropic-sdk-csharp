using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Organization.Plugins;

[JsonConverter(typeof(BetaPluginOwnerTypeConverter))]
public enum BetaPluginOwnerType
{
    Organization = 766532004,
    User = 415787312,
}

sealed class BetaPluginOwnerTypeConverter : JsonConverter<BetaPluginOwnerType>
{
    public override BetaPluginOwnerType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "organization" => BetaPluginOwnerType.Organization,
            "user" => BetaPluginOwnerType.User,
            _ => (BetaPluginOwnerType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaPluginOwnerType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaPluginOwnerType.Organization => "organization",
                BetaPluginOwnerType.User => "user",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
