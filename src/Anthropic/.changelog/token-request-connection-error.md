fix(credentials): raise the connection error when a token request loses its connection

A token request for workload identity or a saved login now raises `AnthropicIOException` when its connection fails, where it raised `WorkloadIdentityException`. Code that catches `WorkloadIdentityException` for a failed connection should catch `AnthropicIOException` instead. A client call now retries a token request that fails this way, up to `MaxRetries`.
