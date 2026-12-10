using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Analytics;

[JsonConverter(typeof(BetaAnalyticsSessionProjectStatusConverter))]
public enum BetaAnalyticsSessionProjectStatus
{
    Active = 1837619551,
    Archived = 984600664,
}

sealed class BetaAnalyticsSessionProjectStatusConverter
    : JsonConverter<BetaAnalyticsSessionProjectStatus>
{
    public override BetaAnalyticsSessionProjectStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => BetaAnalyticsSessionProjectStatus.Active,
            "archived" => BetaAnalyticsSessionProjectStatus.Archived,
            _ => (BetaAnalyticsSessionProjectStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaAnalyticsSessionProjectStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaAnalyticsSessionProjectStatus.Active => "active",
                BetaAnalyticsSessionProjectStatus.Archived => "archived",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
