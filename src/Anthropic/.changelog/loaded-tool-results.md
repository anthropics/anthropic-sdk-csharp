fix(meai): send tool results the same way after a chat history is loaded from JSON

After a save and load, the `IChatClient` adapters used to send a string, text, image or document tool result as JSON text, and a failed result without `is_error`. That could make each later request fail with "Invalid `signature` in `thinking` block".
A reply now records how its request sent these results, in `AdditionalProperties["anthropic:tool_results"]` of its thinking, text or tool calls. Histories saved by earlier versions are sent as before. If an earlier version continues a chat and its reply has thinking, the results before that reply are sent as JSON text again.
