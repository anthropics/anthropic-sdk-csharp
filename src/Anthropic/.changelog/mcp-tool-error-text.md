fix(meai): report the error text of a failed MCP tool call

When an `mcp_tool_result` block with `is_error` holds a list of text blocks, the beta `IChatClient` gave its `ErrorContent` a .NET type name as the message. The message is now the text of the blocks, one per line.
