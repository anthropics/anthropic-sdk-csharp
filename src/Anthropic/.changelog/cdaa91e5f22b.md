fix(client): raise the connection error when a download loses its connection

Reading a response's body now raises `AnthropicIOException` when the connection drops, where it raised `HttpIOException` or `HttpRequestException`. An error response whose body is cut off raises the exception for its status.
