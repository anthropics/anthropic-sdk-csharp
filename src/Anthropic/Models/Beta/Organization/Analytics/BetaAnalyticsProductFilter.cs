using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Analytics;

/// <summary>
/// Publicly documented product surfaces. `claude-tag` is Claude Tag, the Claude
/// product in Slack. `chat_cowork_unified` is Chat and Cowork unified, Cowork's
/// features inside claude.ai chat: chat and Cowork usage by a member who has it
/// turned on is reported under this value instead of `chat` or `cowork`. It is accepted
/// as a filter only where Chat and Cowork unified is available. `claude_meetings`
/// is work that Claude Meetings runs for the organization rather than for a user
/// account. Some of that work is reported under `claude_code` instead, including
/// work from before the organization's reports began to show `claude_meetings`.
/// Other Claude Meetings usage, such as Claude using a member's connectors in a meeting,
/// is reported as a member's own usage and not under `claude_meetings`. `science`
/// is Claude Science. Use of the Claude Science plugin in chat and Cowork can be
/// reported under `chat`, `cowork`, or `chat_cowork_unified` instead.
/// </summary>
[JsonConverter(typeof(BetaAnalyticsProductFilterConverter))]
public enum BetaAnalyticsProductFilter
{
    Chat = 0,
    ChatCoworkUnified = 1,
    ClaudeTag = 2,
    ClaudeCode = 3,
    ClaudeDesign = 4,
    ClaudeInChrome = 5,
    ClaudeMeetings = 141621654,
    Cowork = 6,
    OfficeAgent = 7,
    Science = 123710389,
}

sealed class BetaAnalyticsProductFilterConverter : JsonConverter<BetaAnalyticsProductFilter>
{
    public override BetaAnalyticsProductFilter Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "chat" => BetaAnalyticsProductFilter.Chat,
            "chat_cowork_unified" => BetaAnalyticsProductFilter.ChatCoworkUnified,
            "claude-tag" => BetaAnalyticsProductFilter.ClaudeTag,
            "claude_code" => BetaAnalyticsProductFilter.ClaudeCode,
            "claude_design" => BetaAnalyticsProductFilter.ClaudeDesign,
            "claude_in_chrome" => BetaAnalyticsProductFilter.ClaudeInChrome,
            "claude_meetings" => BetaAnalyticsProductFilter.ClaudeMeetings,
            "cowork" => BetaAnalyticsProductFilter.Cowork,
            "office_agent" => BetaAnalyticsProductFilter.OfficeAgent,
            "science" => BetaAnalyticsProductFilter.Science,
            _ => (BetaAnalyticsProductFilter)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaAnalyticsProductFilter value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaAnalyticsProductFilter.Chat => "chat",
                BetaAnalyticsProductFilter.ChatCoworkUnified => "chat_cowork_unified",
                BetaAnalyticsProductFilter.ClaudeTag => "claude-tag",
                BetaAnalyticsProductFilter.ClaudeCode => "claude_code",
                BetaAnalyticsProductFilter.ClaudeDesign => "claude_design",
                BetaAnalyticsProductFilter.ClaudeInChrome => "claude_in_chrome",
                BetaAnalyticsProductFilter.ClaudeMeetings => "claude_meetings",
                BetaAnalyticsProductFilter.Cowork => "cowork",
                BetaAnalyticsProductFilter.OfficeAgent => "office_agent",
                BetaAnalyticsProductFilter.Science => "science",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
