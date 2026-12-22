fix(meai): send the files in `HostedCodeInterpreterTool.Inputs`

The `IChatClient` adapters used to ignore `Inputs`. Each `HostedFileContent` in it is now uploaded to the code execution container, and a change to `Inputs` applies from the next user message. A reply records its turn's files in `AdditionalProperties["anthropic:container_uploads"]` of its contents. Keep that property and the files for as long as the chat is in use, or later requests can be refused.
A reused container gets only the files that the chat hasn't sent before. A request that continues a turn, such as one with tool results, can still upload that turn's files again, over any edits.
A request with files is billed for execution time even if no code runs.
A call that sets `Inputs` can now fail if a file is deleted, expired or from another provider, if it sends more than 16 files at once, or if the platform or credential can't use files. With thinking on, it can also fail if the recorded property is dropped, or if `Inputs` is first set inside a function loop.
