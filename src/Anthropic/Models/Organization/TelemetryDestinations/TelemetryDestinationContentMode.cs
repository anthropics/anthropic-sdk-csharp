using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations;

/// <summary>
/// What the spans that the API exports to a telemetry destination contain.
///
/// <para>See the [OpenTelemetry export guide](https://platform.claude.com/docs/en/manage-claude/opentelemetry#choose-a-content-mode)
/// to learn what the spans contain in each content mode.</para>
/// </summary>
[JsonConverter(typeof(TelemetryDestinationContentModeConverter))]
public enum TelemetryDestinationContentMode
{
    /// <summary>
    /// The spans contain identifiers, timing, status, token counts, and similar
    /// metadata. They don't contain prompt text, completion text, or tool inputs
    /// and outputs.
    /// </summary>
    MetadataOnly = 1825549008,

    /// <summary>
    /// The spans contain the same metadata as `metadata_only`, plus message and tool content.
    ///
    /// <para>An organization with a data-handling restriction, such as under HIPAA,
    /// can't choose this mode. The API exports only metadata for such an organization,
    /// even to a destination that already has `content`.</para>
    /// </summary>
    Content = 1481522858,
}

sealed class TelemetryDestinationContentModeConverter
    : JsonConverter<TelemetryDestinationContentMode>
{
    public override TelemetryDestinationContentMode Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "metadata_only" => TelemetryDestinationContentMode.MetadataOnly,
            "content" => TelemetryDestinationContentMode.Content,
            _ => (TelemetryDestinationContentMode)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TelemetryDestinationContentMode value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TelemetryDestinationContentMode.MetadataOnly => "metadata_only",
                TelemetryDestinationContentMode.Content => "content",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
