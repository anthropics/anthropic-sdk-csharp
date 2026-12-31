using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Helpers;
using BedrockEvents = Anthropic.Models.Beta.Bedrock.Sessions.Events;
using BedrockThreads = Anthropic.Models.Beta.Bedrock.Sessions.Threads;
using Events = Anthropic.Models.Beta.Sessions.Events;
using Threads = Anthropic.Models.Beta.Sessions.Threads;

namespace Anthropic.Tests.Helpers;

public class BetaManagedAgentsEventAggregatorTest
{
    static Events::BetaManagedAgentsStreamSessionEvents SseEvent(string json)
    {
        var deserialized = JsonSerializer.Deserialize<Events::BetaManagedAgentsStreamSessionEvents>(
            json,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);
        return deserialized;
    }

    static T SseEvent<T>(string json)
    {
        var deserialized = JsonSerializer.Deserialize<T>(json, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);
        return deserialized;
    }

    static BetaManagedAgentsEventAggregator AggregateAs(Type union, params string[] stream)
    {
        BetaManagedAgentsEventAggregator aggregator = new();
        foreach (var json in stream)
        {
            if (union == typeof(Events::BetaManagedAgentsStreamSessionEvents))
            {
                aggregator.Aggregate(SseEvent<Events::BetaManagedAgentsStreamSessionEvents>(json));
            }
            else if (union == typeof(Threads::BetaManagedAgentsStreamSessionThreadEvents))
            {
                aggregator.Aggregate(
                    SseEvent<Threads::BetaManagedAgentsStreamSessionThreadEvents>(json)
                );
            }
            else if (union == typeof(BedrockEvents::BetaManagedAgentsStreamBedrockSessionEvents))
            {
                aggregator.Aggregate(
                    SseEvent<BedrockEvents::BetaManagedAgentsStreamBedrockSessionEvents>(json)
                );
            }
            else
            {
                aggregator.Aggregate(
                    SseEvent<BedrockThreads::BetaManagedAgentsStreamBedrockSessionThreadEvents>(
                        json
                    )
                );
            }
        }
        return aggregator;
    }

    static Events::BetaManagedAgentsStreamSessionEvents EventStart(string eventID)
    {
        return SseEvent(
            $$$"""{"type":"event_start","event":{"type":"agent.message","id":"{{{eventID}}}"}}"""
        );
    }

    static Events::BetaManagedAgentsStreamSessionEvents EventDelta(
        string eventID,
        string text,
        long index
    )
    {
        return SseEvent(
            $$$$"""{"type":"event_delta","event_id":"{{{{eventID}}}}","delta":{"type":"content_delta","index":{{{{index}}}},"content":{"type":"text","text":"{{{{text}}}}"}}}"""
        );
    }

    static Events::BetaManagedAgentsStreamSessionEvents EventDeltaWithContent(
        string eventID,
        string content,
        long index = 0
    )
    {
        return SseEvent(
            $$$"""{"type":"event_delta","event_id":"{{{eventID}}}","delta":{"type":"content_delta","index":{{{index}}},"content":{{{content}}}}}"""
        );
    }

    static Events::BetaManagedAgentsStreamSessionEvents AgentMessage(string eventID, string text)
    {
        return SseEvent(
            $$$$"""{"type":"agent.message","id":"{{{{eventID}}}}","processed_at":"2024-01-01T00:00:00Z","content":[{"type":"text","text":"{{{{text}}}}"}]}"""
        );
    }

    static Events::BetaManagedAgentsStreamSessionEvents ModelRequestEnd()
    {
        return SseEvent(
            """{"type":"span.model_request_end","id":"sevt_2","model_request_start_id":"sevt_1","is_error":true,"processed_at":"2024-01-01T00:00:00Z"}"""
        );
    }

    static string TextOf(Events::BetaManagedAgentsAgentMessageEventContent content)
    {
        Assert.True(content.TryPickBetaManagedAgentsTextBlock(out var textBlock));
        return textBlock.Text;
    }

    static void AssertJson(string expectedJson, JsonElement actual)
    {
        using var expected = JsonDocument.Parse(expectedJson);
        Assert.True(
            JsonElement.DeepEquals(expected.RootElement, actual),
            $"Expected {expectedJson} but got {actual.GetRawText()}"
        );
    }

    static BetaManagedAgentsEventAggregator Aggregate(
        params Events::BetaManagedAgentsStreamSessionEvents[] events
    )
    {
        BetaManagedAgentsEventAggregator aggregator = new();
        foreach (var streamEvents in events)
        {
            aggregator.Aggregate(streamEvents);
        }
        return aggregator;
    }

    [Fact]
    public void StartOpensEmptyPreview()
    {
        var aggregator = Aggregate(EventStart("evt_1"));

        var message = Assert.Contains("evt_1", aggregator.AgentMessages);
        Assert.Equal("evt_1", message.ID);
        Assert.Equal("agent.message", message.Type.GetString());
        Assert.Empty(message.Content);
    }

    [Fact]
    public void StartIgnoresNonAgentMessage()
    {
        var aggregator = Aggregate(
            SseEvent("""{"type":"event_start","event":{"type":"agent.thinking","id":"evt_1"}}""")
        );

        Assert.Empty(aggregator.AgentMessages);
    }

    [Fact]
    public void DeltaForIgnoredPreviewIsNoOp()
    {
        var aggregator = Aggregate(
            SseEvent("""{"type":"event_start","event":{"type":"agent.thinking","id":"evt_1"}}"""),
            EventDelta("evt_1", "x", 0)
        );

        Assert.Empty(aggregator.AgentMessages);
    }

    [Fact]
    public void StartIgnoresUnknownPreviewType()
    {
        var aggregator = Aggregate(
            SseEvent("""{"type":"event_start","event":{"type":"agent.tool_use","id":"evt_1"}}"""),
            EventDelta("evt_1", "x", 0)
        );

        Assert.Empty(aggregator.AgentMessages);
    }

    [Fact]
    public void UnknownPreviewWithoutIDIsIgnored()
    {
        var aggregator = Aggregate(
            SseEvent("""{"type":"event_start","event":{"type":"agent.future"}}""")
        );

        Assert.Empty(aggregator.AgentMessages);
    }

    [Fact]
    public void StragglerDeltaAfterCanonicalIsDropped()
    {
        var aggregator = Aggregate(
            EventStart("evt_1"),
            EventDelta("evt_1", "partial", 0),
            SseEvent(
                """{"type":"agent.message","id":"evt_1","processed_at":"2024-01-01T00:00:00Z","content":[{"type":"text","text":"complete"}]}"""
            ),
            EventDelta("evt_1", "straggler", 0)
        );

        Assert.Equal("complete", aggregator.GetAgentMessageText("evt_1"));
    }

    [Fact]
    public void StragglerStartAfterCanonicalIsDropped()
    {
        var aggregator = Aggregate(
            EventStart("evt_1"),
            EventDelta("evt_1", "partial", 0),
            SseEvent(
                """{"type":"agent.message","id":"evt_1","processed_at":"2024-01-01T00:00:00Z","content":[{"type":"text","text":"complete"}]}"""
            ),
            EventStart("evt_1")
        );

        Assert.Equal("complete", aggregator.GetAgentMessageText("evt_1"));
    }

    [Fact]
    public void PreviewProcessedAtIsPlaceholderUntilCanonical()
    {
        var aggregator = Aggregate(EventStart("evt_1"), EventDelta("evt_1", "partial", 0));
        var preview = Assert.Contains("evt_1", aggregator.AgentMessages);
        Assert.Equal(default, preview.ProcessedAt);

        aggregator.Aggregate(
            SseEvent(
                """{"type":"agent.message","id":"evt_1","processed_at":"2024-01-01T00:00:00Z","content":[{"type":"text","text":"complete"}]}"""
            )
        );
        var canonical = Assert.Contains("evt_1", aggregator.AgentMessages);
        Assert.Equal(System.DateTimeOffset.Parse("2024-01-01T00:00:00Z"), canonical.ProcessedAt);
    }

    [Fact]
    public void DeltaAppendsAndInserts()
    {
        var aggregator = Aggregate(
            EventStart("evt_1"),
            EventDelta("evt_1", "Hel", 0),
            EventDelta("evt_1", "lo", 0),
            EventDelta("evt_1", "World", 1)
        );

        var message = Assert.Contains("evt_1", aggregator.AgentMessages);
        Assert.Equal(2, message.Content.Count);
        Assert.Equal("Hello", TextOf(message.Content[0]));
        Assert.Equal("World", TextOf(message.Content[1]));
        Assert.Equal("HelloWorld", aggregator.GetAgentMessageText("evt_1"));
    }

    [Fact]
    public void RedactedBlocksContributeNoText()
    {
        var aggregator = Aggregate(
            SseEvent(
                """{"type":"agent.message","id":"evt_1","processed_at":"2024-01-01T00:00:00Z","content":[{"type":"text","text":"before"},{"type":"redacted"},{"type":"text","text":"after"}]}"""
            )
        );

        var message = Assert.Contains("evt_1", aggregator.AgentMessages);
        Assert.Equal(3, message.Content.Count);
        Assert.Equal("beforeafter", aggregator.GetAgentMessageText("evt_1"));
    }

    [Fact]
    public void DeltaDefaultsIndexZero()
    {
        var aggregator = Aggregate(
            EventStart("evt_1"),
            SseEvent(
                """{"type":"event_delta","event_id":"evt_1","delta":{"type":"content_delta","content":{"type":"text","text":"a"}}}"""
            ),
            SseEvent(
                """{"type":"event_delta","event_id":"evt_1","delta":{"type":"content_delta","content":{"type":"text","text":"b"}}}"""
            )
        );

        Assert.Equal("ab", aggregator.GetAgentMessageText("evt_1"));
    }

    [Fact]
    public void DeltaBeforeStartIsIgnored()
    {
        var aggregator = Aggregate(EventDelta("evt_1", "x", 0));

        Assert.Empty(aggregator.AgentMessages);
        Assert.Null(aggregator.TryGetAgentMessageText("evt_1"));
    }

    [Fact]
    public void IndexGapThrows()
    {
        BetaManagedAgentsEventAggregator aggregator = new();
        aggregator.Aggregate(EventStart("evt_1"));

        Assert.Throws<AnthropicInvalidDataException>(() =>
            aggregator.Aggregate(EventDelta("evt_1", "x", 2))
        );
        Assert.Throws<AnthropicInvalidDataException>(() =>
            aggregator.Aggregate(EventDelta("evt_1", "y", -1))
        );

        Assert.Empty(aggregator.AgentMessages["evt_1"].Content);
        aggregator.Aggregate(EventDelta("evt_1", "z", 0));
        Assert.Equal("z", aggregator.GetAgentMessageText("evt_1"));
    }

    [Fact]
    public void BufferedEventReplacesPreview()
    {
        var aggregator = Aggregate(
            EventStart("evt_1"),
            EventDelta("evt_1", "partial", 0),
            SseEvent(
                """{"type":"agent.message","id":"evt_1","processed_at":"2024-01-01T00:00:00Z","content":[{"type":"text","text":"complete"}]}"""
            )
        );

        Assert.Equal("complete", aggregator.GetAgentMessageText("evt_1"));
    }

    [Fact]
    public void BufferedEventFullyReplacesLossyPreviewContent()
    {
        // Deltas assemble two lossy content blocks; the canonical event has a single,
        // differently-worded block. The stored snapshot must become exactly the
        // canonical event, not a merge of the two.
        var canonical = SseEvent(
            """{"type":"agent.message","id":"evt_1","processed_at":"2024-01-01T00:00:00Z","content":[{"type":"text","text":"final"}]}"""
        );
        Assert.True(canonical.TryPickAgentMessageEvent(out var canonicalEvent));

        var aggregator = Aggregate(
            EventStart("evt_1"),
            EventDelta("evt_1", "Hel", 0),
            EventDelta("evt_1", "lo", 0),
            EventDelta("evt_1", "World", 1),
            canonical
        );

        var stored = Assert.Contains("evt_1", aggregator.AgentMessages);
        Assert.Same(canonicalEvent, stored);
        Assert.Single(stored.Content);
        Assert.Equal("final", aggregator.GetAgentMessageText("evt_1"));
    }

    [Fact]
    public void ModelRequestEndClearsOpenPreviews()
    {
        var aggregator = Aggregate(
            EventStart("evt_1"),
            EventDelta("evt_1", "x", 0),
            SseEvent(
                """{"type":"span.model_request_end","id":"sevt_2","model_request_start_id":"sevt_1","is_error":true,"processed_at":"2024-01-01T00:00:00Z"}"""
            )
        );

        Assert.Empty(aggregator.AgentMessages);
    }

    [Fact]
    public void ModelRequestEndWithoutOpenPreviewsLeavesEnumerationIntact()
    {
        var aggregator = Aggregate(AgentMessage("evt_a", "first"), AgentMessage("evt_b", "second"));
        using var messages = aggregator.AgentMessages.GetEnumerator();
        Assert.True(messages.MoveNext());
        Assert.Equal("evt_a", messages.Current.Key);

        aggregator.Aggregate(ModelRequestEnd());

        Assert.True(messages.MoveNext());
        Assert.Equal("evt_b", messages.Current.Key);
        Assert.False(messages.MoveNext());
    }

    [Fact]
    public void ModelRequestEndKeepsCanonicalMessages()
    {
        var aggregator = Aggregate(
            EventStart("evt_1"),
            EventDelta("evt_1", "partial", 0),
            SseEvent(
                """{"type":"agent.message","id":"evt_1","processed_at":"2024-01-01T00:00:00Z","content":[{"type":"text","text":"complete"}]}"""
            ),
            EventStart("evt_2"),
            EventDelta("evt_2", "open preview", 0),
            SseEvent(
                """{"type":"span.model_request_end","id":"sevt_2","model_request_start_id":"sevt_1","is_error":true,"processed_at":"2024-01-01T00:00:00Z"}"""
            )
        );

        var survivor = Assert.Single(aggregator.AgentMessages);
        Assert.Equal("evt_1", survivor.Key);
        Assert.Equal("complete", aggregator.GetAgentMessageText("evt_1"));
        Assert.Null(aggregator.TryGetAgentMessageText("evt_2"));
    }

    [Fact]
    public void OtherEventsAreNoOps()
    {
        var aggregator = Aggregate(
            SseEvent(
                """{"type":"session.status_running","id":"sevt_1","processed_at":"2024-01-01T00:00:00Z"}"""
            )
        );

        Assert.Empty(aggregator.AgentMessages);
    }

    [Theory]
    [InlineData(typeof(Events::BetaManagedAgentsStreamSessionEvents))]
    [InlineData(typeof(Threads::BetaManagedAgentsStreamSessionThreadEvents))]
    [InlineData(typeof(BedrockEvents::BetaManagedAgentsStreamBedrockSessionEvents))]
    [InlineData(typeof(BedrockThreads::BetaManagedAgentsStreamBedrockSessionThreadEvents))]
    public void EveryStreamFoldsTheSameWay(Type union)
    {
        var aggregator = AggregateAs(
            union,
            """{"type":"event_start","event":{"type":"agent.message","id":"evt_1"}}""",
            """{"type":"event_delta","event_id":"evt_1","delta":{"type":"content_delta","index":0,"content":{"type":"text","text":"Hel"}}}""",
            """{"type":"agent.tool_result","id":"evt_2","tool_use_id":"evt_0","content":[{"type":"text","text":"ok"}],"is_error":false,"processed_at":"2024-01-01T00:00:00Z"}""",
            """{"type":"session.future","id":"evt_3"}""",
            """{"type":"event_delta","event_id":"evt_1","delta":{"type":"content_delta","index":0,"content":{"type":"text","text":"lo"}}}"""
        );

        var message = Assert.Single(aggregator.AgentMessages).Value;
        Assert.Equal("Hello", TextOf(Assert.Single(message.Content)));
        Assert.Equal("Hello", aggregator.GetAgentMessageText("evt_1"));
    }

    [Theory]
    [InlineData(typeof(Events::BetaManagedAgentsStreamSessionEvents))]
    [InlineData(typeof(Threads::BetaManagedAgentsStreamSessionThreadEvents))]
    [InlineData(typeof(BedrockEvents::BetaManagedAgentsStreamBedrockSessionEvents))]
    [InlineData(typeof(BedrockThreads::BetaManagedAgentsStreamBedrockSessionThreadEvents))]
    public void EveryStreamsModelRequestEndKeepsCanonicalMessages(Type union)
    {
        var aggregator = AggregateAs(
            union,
            """{"type":"event_start","event":{"type":"agent.message","id":"evt_1"}}""",
            """{"type":"agent.message","id":"evt_1","processed_at":"2024-01-01T00:00:00Z","content":[{"type":"text","text":"complete"}]}""",
            """{"type":"event_start","event":{"type":"agent.message","id":"evt_2"}}""",
            """{"type":"span.model_request_end","id":"sevt_2","model_request_start_id":"sevt_1","is_error":true,"processed_at":"2024-01-01T00:00:00Z"}"""
        );

        var survivor = Assert.Single(aggregator.AgentMessages);
        Assert.Equal("evt_1", survivor.Key);
        Assert.Equal("complete", aggregator.GetAgentMessageText("evt_1"));
    }

    // Every stream union converts implicitly from this class. If this call stops compiling
    // (CS0121), a second Aggregate has become an instance overload; keep it an extension.
    [Fact]
    public void EventClassTheUnionsShareStillConvertsImplicitly()
    {
        BetaManagedAgentsEventAggregator aggregator = new();
        Events::BetaManagedAgentsAgentMessageEvent message = new()
        {
            ID = "evt_1",
            Content = [new Events::BetaManagedAgentsTextBlock { Text = "complete" }],
            ProcessedAt = System.DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
        };

        aggregator.Aggregate(message);

        Assert.Equal("complete", aggregator.GetAgentMessageText("evt_1"));
    }

    [Fact]
    public void MultiplePreviews()
    {
        var aggregator = Aggregate(
            EventStart("evt_a"),
            EventDelta("evt_a", "alpha", 0),
            EventStart("evt_b"),
            EventDelta("evt_b", "beta", 0),
            SseEvent("""{"type":"event_start","event":{"type":"agent.thinking","id":"evt_c"}}""")
        );

        Assert.Equal(2, aggregator.AgentMessages.Count);
        Assert.Equal("alpha", aggregator.GetAgentMessageText("evt_a"));
        Assert.Equal("beta", aggregator.GetAgentMessageText("evt_b"));
    }

    [Fact]
    public void EmptyAggregator()
    {
        BetaManagedAgentsEventAggregator aggregator = new();

        Assert.Null(aggregator.TryGetAgentMessageText("evt_1"));
        Assert.Throws<KeyNotFoundException>(() => aggregator.GetAgentMessageText("evt_1"));
        Assert.Empty(aggregator.AgentMessages);
    }

    [Fact]
    public void AgentMessagesEnumerateInInsertionOrder()
    {
        BetaManagedAgentsEventAggregator aggregator = new();
        foreach (var id in new[] { "evt_c", "evt_a", "evt_b" })
        {
            aggregator.Aggregate(EventStart(id));
        }
        // Replacing with the canonical event must not change the id's position.
        aggregator.Aggregate(
            SseEvent(
                """{"type":"agent.message","id":"evt_a","processed_at":"2024-01-01T00:00:00Z","content":[{"type":"text","text":"alpha"}]}"""
            )
        );

        string[] expected = ["evt_c", "evt_a", "evt_b"];
        Assert.Equal(expected, aggregator.AgentMessages.Keys);
    }

    [Fact]
    public void HeldSnapshotAndItsCopyNeverChange()
    {
        var aggregator = Aggregate(EventStart("evt_1"), EventDelta("evt_1", "Hel", 0));
        var held = aggregator.AgentMessages["evt_1"];
        var copy = held with { ID = "copy" };

        aggregator.Aggregate(EventDelta("evt_1", "lo", 0));
        Assert.Equal("Hello", TextOf(Assert.Single(aggregator.AgentMessages["evt_1"].Content)));
        aggregator.Aggregate(EventDelta("evt_1", "World", 1));
        aggregator.Aggregate(AgentMessage("evt_1", "complete"));

        Assert.Equal("evt_1", held.ID);
        Assert.Equal("Hel", TextOf(Assert.Single(held.Content)));
        Assert.Equal("Hel", TextOf(Assert.Single(copy.Content)));
        Assert.Equal("evt_1", Assert.Single(aggregator.AgentMessages).Key);
    }

    [Fact]
    public void ReadsWithNoEventBetweenThemReturnTheSameSnapshot()
    {
        var aggregator = Aggregate(EventStart("evt_1"), EventDelta("evt_1", "Hel", 0));
        var snapshot = aggregator.AgentMessages["evt_1"];

        Assert.Same(snapshot, aggregator.AgentMessages["evt_1"]);
        Assert.True(aggregator.AgentMessages.TryGetValue("evt_1", out var found));
        Assert.Same(snapshot, found);
        Assert.Same(snapshot, Assert.Single(aggregator.AgentMessages.Values));
        Assert.Same(snapshot, Assert.Single(aggregator.AgentMessages).Value);

        aggregator.Aggregate(EventDelta("evt_2", "ignored", 0));
        Assert.Same(snapshot, aggregator.AgentMessages["evt_1"]);

        aggregator.Aggregate(EventDelta("evt_1", "lo", 0));
        Assert.NotSame(snapshot, aggregator.AgentMessages["evt_1"]);
    }

    [Fact]
    public void DeltaToOneBlockKeepsTheOtherBlocksObjects()
    {
        var aggregator = Aggregate(
            EventStart("evt_1"),
            EventDelta("evt_1", "Hel", 0),
            EventDelta("evt_1", "lo", 0),
            EventDelta("evt_1", "Wor", 1)
        );
        var before = aggregator.AgentMessages["evt_1"].Content;

        aggregator.Aggregate(EventDelta("evt_1", "ld", 1));

        var after = aggregator.AgentMessages["evt_1"].Content;
        Assert.Same(before[0], after[0]);
        Assert.Equal("Wor", TextOf(before[1]));
        Assert.Equal("World", TextOf(after[1]));
    }

    [Fact]
    public void AgentMessagesIsALiveView()
    {
        BetaManagedAgentsEventAggregator aggregator = new();
        var view = aggregator.AgentMessages;
        var keys = view.Keys;
        var values = view.Values;

        aggregator.Aggregate(EventStart("evt_1"));
        aggregator.Aggregate(EventDelta("evt_1", "partial", 0));

        Assert.Same(view, aggregator.AgentMessages);
        Assert.Same(values, view.Values);
        Assert.True(view.ContainsKey("evt_1"));
        Assert.True(view.TryGetValue("evt_1", out var preview));
        Assert.Equal("partial", TextOf(Assert.Single(preview.Content)));
        Assert.False(view.ContainsKey("evt_2"));
        Assert.False(view.TryGetValue("evt_2", out _));
        Assert.Throws<KeyNotFoundException>(() => view["evt_2"]);

        aggregator.Aggregate(AgentMessage("evt_1", "complete"));
        aggregator.Aggregate(EventStart("evt_2"));
        aggregator.Aggregate(EventDelta("evt_2", "open", 0));

        Assert.Equal(2, view.Count);
        Assert.Equal(["evt_1", "evt_2"], keys);
        Assert.Equal(["evt_1", "evt_2"], view.Select(entry => entry.Key));
        Assert.Equal(["complete", "open"], values.Select(message => TextOf(message.Content[0])));

        aggregator.Aggregate(ModelRequestEnd());

        Assert.Equal(["evt_1"], keys);
        Assert.Equal("complete", TextOf(Assert.Single(values).Content[0]));
        Assert.False(view.ContainsKey("evt_2"));

        aggregator.Aggregate(EventStart("evt_2"));

        Assert.Equal(["evt_1", "evt_2"], keys);
        Assert.Empty(view["evt_2"].Content);
    }

    [Fact]
    public void RestartResetsAnOpenPreviewInPlace()
    {
        var aggregator = Aggregate(
            EventStart("evt_a"),
            EventDelta("evt_a", "old", 0),
            EventStart("evt_b"),
            EventStart("evt_a"),
            EventDelta("evt_a", "new", 0)
        );

        Assert.Equal(["evt_a", "evt_b"], aggregator.AgentMessages.Keys);
        Assert.Equal("new", TextOf(Assert.Single(aggregator.AgentMessages["evt_a"].Content)));
        Assert.Equal("new", aggregator.GetAgentMessageText("evt_a"));
    }

    [Fact]
    public void InterleavedDeltasLandInTheirOwnMessageAndBlock()
    {
        var aggregator = Aggregate(
            EventStart("evt_a"),
            EventStart("evt_b"),
            EventDelta("evt_a", "a0", 0),
            EventDelta("evt_b", "b0", 0),
            EventDelta("evt_a", "A1", 1),
            EventDelta("evt_b", "+b0", 0),
            EventDelta("evt_a", "+a0", 0),
            EventDelta("evt_a", "+A1", 1)
        );

        Assert.Equal(["a0+a0", "A1+A1"], aggregator.AgentMessages["evt_a"].Content.Select(TextOf));
        Assert.Equal("a0+a0A1+A1", aggregator.GetAgentMessageText("evt_a"));
        Assert.Equal("b0+b0", aggregator.GetAgentMessageText("evt_b"));
    }

    [Fact]
    public void PreviewEqualsTheSameMessageBuiltByHand()
    {
        var aggregator = Aggregate(
            EventStart("evt_1"),
            EventDelta("evt_1", """He said \"hi\"\n""", 0),
            EventDelta("evt_1", "é <&>", 0),
            EventDelta("evt_1", "second", 1)
        );

        Events::BetaManagedAgentsAgentMessageEvent expected = new()
        {
            ID = "evt_1",
            Content =
            [
                new Events::BetaManagedAgentsTextBlock("He said \"hi\"\né <&>"),
                new Events::BetaManagedAgentsTextBlock("second"),
            ],
            ProcessedAt = default,
        };
        Assert.Equal(expected, aggregator.AgentMessages["evt_1"]);
        Assert.Equal(
            JsonSerializer.Serialize(expected, ModelBase.SerializerOptions),
            JsonSerializer.Serialize(aggregator.AgentMessages["evt_1"], ModelBase.SerializerOptions)
        );
    }

    [Fact]
    public void FirstFragmentsOtherFieldsAreKept()
    {
        var aggregator = Aggregate(
            EventStart("evt_1"),
            EventDeltaWithContent("evt_1", """{"type":"text","text":"x","future":{"k":1}}"""),
            EventDeltaWithContent("evt_1", """{"type":"text","text":"y","other":2}""")
        );

        AssertJson(
            """{"type":"text","text":"xy","future":{"k":1}}""",
            Assert.Single(aggregator.AgentMessages["evt_1"].Content).Json
        );
    }

    // This records what callers see today. Aggregate's doc comment promises the exception for the
    // malformed fragment itself, and a fix for that changes this test.
    [Theory]
    [InlineData("""{"type":"text"}""")]
    [InlineData("""{"type":"text","text":null}""")]
    [InlineData("""{"type":"text","text":5}""")]
    public void MalformedFirstFragmentIsKeptAndFailsWhenItsTextIsRead(string content)
    {
        var aggregator = Aggregate(EventStart("evt_1"), EventDeltaWithContent("evt_1", content));

        Assert.Throws<AnthropicInvalidDataException>(() =>
            aggregator.TryGetAgentMessageText("evt_1")
        );
        Assert.Throws<AnthropicInvalidDataException>(() =>
            aggregator.Aggregate(EventDelta("evt_1", "x", 0))
        );
        AssertJson(content, Assert.Single(aggregator.AgentMessages["evt_1"].Content).Json);
    }

    [Theory]
    [InlineData(0, """{"type":"text"}""", typeof(AnthropicInvalidDataException))]
    [InlineData(0, """{"type":"text","text":null}""", typeof(AnthropicInvalidDataException))]
    [InlineData(0, """{"type":"text","text":5}""", typeof(AnthropicInvalidDataException))]
    [InlineData(0, "\"text\"", typeof(AnthropicInvalidDataException))]
    // Half a surrogate pair parses but can't be written again. The type is what callers see today:
    // Aggregate's doc comment promises AnthropicInvalidDataException, and a fix changes this row.
    [InlineData(1, """{"type":"text","text":"\ud83d"}""", typeof(JsonException))]
    public void FragmentThatThrowsLeavesTheStateIntact(int index, string content, Type exception)
    {
        var aggregator = Aggregate(EventStart("evt_1"), EventDelta("evt_1", "x", 0));
        var before = aggregator.AgentMessages["evt_1"];

        Assert.Throws(
            exception,
            () => aggregator.Aggregate(EventDeltaWithContent("evt_1", content, index))
        );

        Assert.Same(before, aggregator.AgentMessages["evt_1"]);
        aggregator.Aggregate(EventDelta("evt_1", "y", 0));
        Assert.Equal("xy", aggregator.GetAgentMessageText("evt_1"));
    }

    static void Meet(Barrier barrier)
    {
        Assert.True(
            barrier.SignalAndWait(TimeSpan.FromSeconds(30), TestContext.Current.CancellationToken)
        );
    }

    // The class isn't thread-safe, but a caller that redraws an open preview from another thread
    // has always been given whole texts, so a change shouldn't take that away unnoticed.
    [Fact]
    public async Task ReadersOnOtherThreadsSeeWholeTextsWhileDeltasArrive()
    {
        var fragments = Enumerable.Range(0, 1000).Select(i => $"[{i:D4}]").ToArray();
        var full = string.Concat(fragments);
        var aggregator = Aggregate(EventStart("evt_1"));
        Func<string>[] reads =
        [
            () => aggregator.GetAgentMessageText("evt_1"),
            () => string.Concat(aggregator.AgentMessages["evt_1"].Content.Select(TextOf)),
        ];
        using Barrier started = new(reads.Length + 1);
        var done = false;

        // Threads of their own, because they wait at a barrier and a busy pool could hold one back.
        var readers = reads
            .Select(read =>
                Task.Factory.StartNew(
                    () =>
                    {
                        var longest = read().Length;
                        Meet(started);
                        while (!Volatile.Read(ref done))
                        {
                            var text = read();
                            Assert.StartsWith(text, full, StringComparison.Ordinal);
                            Assert.Equal(0, text.Length % fragments[0].Length);
                            Assert.True(text.Length >= longest);
                            longest = text.Length;
                        }
                    },
                    TestContext.Current.CancellationToken,
                    TaskCreationOptions.LongRunning,
                    TaskScheduler.Default
                )
            )
            .ToArray();
        try
        {
            Meet(started);
            foreach (var fragment in fragments)
            {
                aggregator.Aggregate(EventDelta("evt_1", fragment, 0));
            }
        }
        finally
        {
            Volatile.Write(ref done, true);
        }

        await Task.WhenAll(readers);
        Assert.Equal(full, aggregator.GetAgentMessageText("evt_1"));
    }
}
