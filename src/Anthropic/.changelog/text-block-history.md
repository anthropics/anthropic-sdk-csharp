fix(meai): send web search citations back and keep streamed text blocks apart

The `IChatClient` adapters used to leave web search citations out of follow-up requests, and to send a streamed reply's neighboring text blocks as one. Either could make the next request fail with "Invalid `signature` in `thinking` block".
When streaming, an update now carries an empty `AIContent` between two text blocks that follow each other, so that `ToChatResponse` keeps them apart. Code that reads updates can skip it.
Trailing whitespace is now trimmed only from the last text of an assistant message, not from every text.
