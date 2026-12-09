perf(bedrock): allocate less memory for large image and PDF requests

Request bodies no longer escape `+`, `<`, `>`, `&`, `'`, backticks or most non-ASCII text as `\uXXXX`. The JSON means the same, but a custom `IAnthropicBedrockCredentials` now sees non-ASCII UTF-8 bytes. If it hashes the body as ASCII text, requests with such characters get a wrong signature.
