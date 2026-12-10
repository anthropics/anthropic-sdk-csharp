fix(meai): send `HostedMcpServerTool` requests that the API accepts

The beta `IChatClient` used to send a `HostedMcpServerTool` in a form that the API answers with a 400. Each server is now sent under its `ServerName`, with an `mcp_toolset` tool that refers to it.
`AllowedTools` turns on only the tools it lists. An empty list turns on none.
An `Authorization` header with a `Bearer` token is sent as the server's authorization token. Any other header throws `AnthropicException`, and so does an `ApprovalMode` other than `NeverRequire`, because the API has no way to honor them.
To configure the server's tools yourself, leave `AllowedTools` unset and add your own `BetaMcpToolset` with the same server name. It is then the only toolset sent for that server.
A `BetaMcpToolset` named `"mcp"` that you added to get around the 400 keeps working. The server is then sent under that name, with your toolset.
