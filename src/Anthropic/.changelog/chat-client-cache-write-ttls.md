fix(meai): report cache writes per TTL in usage details

`UsageDetails.AdditionalCounts` now has `Ephemeral5mInputTokens` and `Ephemeral1hInputTokens`. When streaming, they don't include cache writes made by server tools later in the response.
