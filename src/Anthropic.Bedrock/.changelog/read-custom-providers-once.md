fix(bedrock): read keys from a custom AWS credentials provider once in `FromEnv()`

As in 1.1.1, `AnthropicBedrockCredentialsHelper.FromEnv()` now reads the keys once when they come from an `AWSCredentials` class that is not part of `AWSSDK.Core`, or from a role that is assumed with such a class. This includes classes from other AWS packages. Requests are signed with the keys that this call read. Call `FromEnv()` again after they expire. Keys from SSO, a container or instance role, `credential_process` or a role in a profile are still renewed.
