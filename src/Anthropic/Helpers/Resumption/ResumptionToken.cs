using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Helpers.Resumption;

internal static class ResumptionToken
{
    internal static string? Of(BetaMessage? reply) =>
        reply?.StopDetails is { } details
        && WrappedJsonSerializer.GetNullableClassProperty<BetaStopDetailsResumption>(
            details.Json,
            "resumption"
        )
            is { Value: BetaResumptionAvailable available }
            ? available.Token
            : null;

    internal static bool IsSentBy(MessageCreateParams parameters) => SentBy(parameters) != null;

    internal static string? SentBy(MessageCreateParams parameters) =>
        (parameters.Resumption?.Value as BetaResumptionEnabled)?.Token;

    internal static MessageCreateParams Drop(MessageCreateParams fields) =>
        IsSentBy(fields) ? fields with { Resumption = new BetaResumptionEnabled() } : fields;

    internal static MessageCreateParams Continue(
        MessageCreateParams fields,
        BetaMessage? reply,
        Container? containerBeforeStop = null
    )
    {
        if (
            reply == null
            || fields.Compaction != null
            || fields.Resumption is not (null or { Value: BetaResumptionEnabled { Token: null } })
        )
        {
            return fields;
        }

        if (Of(reply) != null)
        {
            return Resume(fields, reply, containerBeforeStop);
        }

        return
            reply.StopReason?.Value() == BetaStopReason.PauseTurn
            && (reply.StopDetails != null || fields.Resumption != null)
            ? Resume(fields, reply, containerBeforeStop) with
            {
                Resumption = new BetaResumptionDisabled(),
            }
            : fields;
    }

    internal static MessageCreateParams Resume(
        MessageCreateParams fields,
        BetaMessage reply,
        Container? containerBeforeStop
    )
    {
        fields = fields with { Resumption = new BetaResumptionEnabled { Token = Of(reply) } };
        return (reply.Container, fields.Container?.Value) switch
        {
            (null, _) => fields,
            (_, string or BetaContainerParams { ID: not null })
                when fields.Container != containerBeforeStop => fields,
            ({ ID: var id }, BetaContainerParams named) => fields with
            {
                Container = named with { ID = id },
            },
            ({ ID: var id }, _) => fields with { Container = id },
        };
    }

    internal static IReadOnlyList<JsonElement> UnfinishedTurn(
        IReadOnlyList<BetaMessageParam> messages
    ) => [.. messages.Skip(CountBeforeUnfinishedTurn(messages)).SelectMany(Blocks)];

    internal static MessageCreateParams JoinUnfinishedTurn(MessageCreateParams request)
    {
        if (!IsSentBy(request))
        {
            return request;
        }

        var messages = request.Messages.Take(CountBeforeUnfinishedTurn(request.Messages)).ToList();
        if (UnfinishedTurn(request.Messages) is { Count: > 0 } turn)
        {
            BetaMessageContentParam content = new(JsonSerializer.SerializeToElement(turn));
            messages.Add(new BetaAssistantMessageParam { Content = content });
        }
        return request with { Messages = messages };
    }

    static int CountBeforeUnfinishedTurn(IReadOnlyList<BetaMessageParam> messages) =>
        messages.Count
        - messages.Reverse().TakeWhile(message => message.Role.Raw() == "assistant").Count();

    static IEnumerable<JsonElement> Blocks(BetaMessageParam message)
    {
        var content = message.Json.GetProperty("content");
        return content.ValueKind == JsonValueKind.Array ? content.EnumerateArray()
            : content.GetString() is { Length: > 0 } text
                ? [JsonSerializer.SerializeToElement(new BetaTextBlockParam(text))]
            : [];
    }
}
