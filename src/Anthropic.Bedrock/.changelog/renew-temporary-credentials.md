fix(bedrock): renew temporary AWS credentials from `FromEnv()`

`AnthropicBedrockCredentialsHelper.FromEnv()` read the credentials once, so requests failed with a 403 error after temporary ones expired. Credentials from SSO, a container or instance role, `credential_process` or an assumed role (which needs the `AWSSDK.SecurityToken` package) are now renewed. If a renewal fails, the request throws `AnthropicException`, and the wait for a renewal counts toward the client's timeout. Keys stored in environment variables or in a profile file are still read once.

`FromEnv()` now returns an `AnthropicBedrockPrivateKeyCredentials` only for those stored keys. A cast to that type fails for other sources, including App.config on .NET Framework.
