fix(meai): send raw content blocks in system messages through the beta IChatClient

Blocks other than text, such as `tool_addition` and `tool_removal`, used to be dropped. A leading system message that contains one is now sent in `messages` instead of `system`, and the API may refuse it.
