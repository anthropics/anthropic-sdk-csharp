feat(api): return the `BetaStopDetails` union from `StopDetails` on beta messages

Rebuild any library that was built against an earlier version and reads `StopDetails` on a beta message, or it throws `MissingMethodException`. To read a refusal's category:

```csharp
message.StopDetails?.TryPickRefusal(out var refusal) == true ? refusal.Category : null
```
