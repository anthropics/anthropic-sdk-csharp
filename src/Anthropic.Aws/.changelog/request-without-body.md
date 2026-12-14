fix(aws): make signed GET requests work on .NET Framework

With SigV4 on .NET Framework, GET calls such as `Models.List` and `Files.List` threw `ProtocolViolationException`, because the client added an empty body. GET requests are now sent without it.
