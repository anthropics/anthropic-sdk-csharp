fix(tools): don't run tools for a turn that the caller takes over

When you call `SetParams()` or `PushMessages()` while handling a message, the beta tool runner no longer runs that message's tool calls.
