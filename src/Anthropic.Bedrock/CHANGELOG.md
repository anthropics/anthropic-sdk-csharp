# Changelog

## [1.2.2](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v1.2.1...Bedrock-v1.2.2) (2026-12-21)

### Chores

* **internal:** share the AWS sign-in code between the AWS and Bedrock Mantle clients

## [1.2.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v1.2.0...Bedrock-v1.2.1) (2026-12-18)

### Chores

* **internal:** refuse unknown message endpoints on cloud platform clients

## [1.2.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v1.1.4...Bedrock-v1.2.0) (2026-12-16)

### Features

* **bedrock:** support token counting on the Bedrock client


### Chores

* **internal:** generate the clients for other platforms

## [1.1.4](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v1.1.3...Bedrock-v1.1.4) (2026-12-14)

### Bug Fixes

* **bedrock:** make signed GET requests of `AnthropicBedrockMantleClient` work on .NET Framework

## [1.1.3](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v1.1.2...Bedrock-v1.1.3) (2026-12-10)

### Bug Fixes

* **bedrock:** read keys from a custom AWS credentials provider once in `FromEnv()`

  As in 1.1.1, `AnthropicBedrockCredentialsHelper.FromEnv()` now reads the keys once when they come from an `AWSCredentials` class that is not part of `AWSSDK.Core`, or from a role that is assumed with such a class. This includes classes from other AWS packages. Requests are signed with the keys that this call read. Call `FromEnv()` again after they expire. Keys from SSO, a container or instance role, `credential_process` or a role in a profile are still renewed.

* **deps:** require System.Text.Json 10.0.16

  This version fixes CVE-2026-128145. An app that pins System.Text.Json, System.Text.Encodings.Web or System.IO.Pipelines below 10.0.16 gets build error NU1605 until it raises the pin. On .NET Framework, this also applies to Microsoft.Bcl.AsyncInterfaces.

## [1.1.2](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v1.1.1...Bedrock-v1.1.2) (2026-12-09)

### Bug Fixes

* **bedrock:** renew temporary AWS credentials from `FromEnv()`

  `AnthropicBedrockCredentialsHelper.FromEnv()` read the credentials once, so requests failed with a 403 error after temporary ones expired. Credentials from SSO, a container or instance role, `credential_process` or an assumed role (which needs the `AWSSDK.SecurityToken` package) are now renewed. If a renewal fails, the request throws `AnthropicException`, and the wait for a renewal counts toward the client's timeout. Keys stored in environment variables or in a profile file are still read once.

  `FromEnv()` now returns an `AnthropicBedrockPrivateKeyCredentials` only for those stored keys. A cast to that type fails for other sources, including App.config on .NET Framework.


### Performance Improvements

* **bedrock:** allocate less memory for large image and PDF requests

  Request bodies no longer escape `+`, `<`, `>`, `&`, `'`, backticks or most non-ASCII text as `\uXXXX`. The JSON means the same, but a custom `IAnthropicBedrockCredentials` now sees non-ASCII UTF-8 bytes. If it hashes the body as ASCII text, requests with such characters get a wrong signature.

## [1.1.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v1.1.0...Bedrock-v1.1.1) (2026-12-07)

### Bug Fixes

* **deps:** require System.Text.Json 10.0.13

  An app that pins System.Text.Json below 10.0.13 gets build error NU1605 until it raises the pin.

## [1.1.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v1.0.7...Bedrock-v1.1.0) (2026-12-01)

### Features

* **api:** add support for Claude Managed Agents on Amazon Bedrock

## [1.0.7](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v1.0.6...Bedrock-v1.0.7) (2026-11-30)

### Bug Fixes

* **bedrock:** refuse the Admin API with a clear error

## [1.0.6](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v1.0.5...Bedrock-v1.0.6) (2026-11-20)

### Bug Fixes

* **bedrock:** send the user profile ID in the request body

  Amazon Bedrock reads `user_profile_id` from the request body and ignores the `anthropic-user-profile-id` header, so a profile ID given to `AnthropicBedrockClient` was not applied. `AnthropicBedrockClient` now moves it into the body of Messages requests and no longer sends the header. A `user_profile_id` already in the body takes priority over the header.

  Some models on Bedrock do not support user profiles. A request to one of them with a profile ID now fails with a 400 error; before, the ID was ignored. Leave the ID off requests to those models.

## [1.0.5](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v1.0.4...Bedrock-v1.0.5) (2026-11-19)

### Bug Fixes

* **bedrock:** send `User-Agent` with spaces and sign headers that have several values in `AnthropicBedrockMantleClient`

## [1.0.4](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v1.0.3...Bedrock-v1.0.4) (2026-11-17)

### Bug Fixes

* **bedrock:** sign repeated header values

  The signature no longer covers `User-Agent`. The header is sent as before.


### Chores

* **internal:** base the Mantle beta wrappers on the generated decorator

## [1.0.3](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v1.0.2...Bedrock-v1.0.3) (2026-11-16)

### Bug Fixes

* **bedrock:** format SigV4 dates with the invariant culture

## [1.0.2](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v1.0.1...Bedrock-v1.0.2) (2026-11-10)

### Bug Fixes

* **bedrock:** throw on an empty model or one of `"."` or `".."`, and send the `/` in an inference profile's ARN as `%2F`, so the model can't change the request path

## [1.0.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v1.0.0...Bedrock-v1.0.1) (2026-10-21)

### Bug Fixes

* **bedrock:** use the region name from the AWS config in `FromEnv()`

## [1.0.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.14.1...Bedrock-v1.0.0) (2026-10-21)

### ⚠ BREAKING CHANGES

* **api:** add support for new API version 2026-10-21

### Features

* **api:** add support for new API version 2026-10-21

## [0.14.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.14.0...Bedrock-v0.14.1) (2026-10-19)

### Bug Fixes

* **bedrock:** sign requests with temporary AWS credentials in `FromEnv()`

## [0.14.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.13.7...Bedrock-v0.14.0) (2026-10-14)

### Features

* **client:** add native support for OpenTelemetry tracing

  To get the SDK's spans, add the `com.anthropic.sdk.csharp*` source to your tracer provider. To disable, initialize the client with `OpenTelemetry = false` or set `ANTHROPIC_OPEN_TELEMETRY=false`. Learn more in the [documentation](https://platform.claude.com/docs/en/manage-claude/opentelemetry/sdk).

## 0.13.7 (2026-10-07)

Full Changelog: [Bedrock-v0.13.6...Bedrock-v0.13.7](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.13.6...Bedrock-v0.13.7)

## 0.13.6 (2026-09-30)

Full Changelog: [Bedrock-v0.13.5...Bedrock-v0.13.6](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.13.5...Bedrock-v0.13.6)

## 0.13.5 (2026-09-30)

Full Changelog: [Bedrock-v0.13.4...Bedrock-v0.13.5](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.13.4...Bedrock-v0.13.5)

## 0.13.4 (2026-09-28)

Full Changelog: [Bedrock-v0.13.3...Bedrock-v0.13.4](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.13.3...Bedrock-v0.13.4)

## 0.13.3 (2026-09-22)

Full Changelog: [Bedrock-v0.13.2...Bedrock-v0.13.3](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.13.2...Bedrock-v0.13.3)

## 0.13.2 (2026-09-18)

Full Changelog: [Bedrock-v0.13.1...Bedrock-v0.13.2](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.13.1...Bedrock-v0.13.2)

### Bug Fixes

* **bedrock:** surface EventStream exception and error frames as stream errors ([#236](https://github.com/anthropics/anthropic-sdk-csharp/issues/236)) ([9b299f3](https://github.com/anthropics/anthropic-sdk-csharp/commit/9b299f3bb249e23d24f30ca30334a22cc3de5a08))
* **client:** join multiple anthropic-beta values with a comma and no space ([#237](https://github.com/anthropics/anthropic-sdk-csharp/issues/237)) ([5e47840](https://github.com/anthropics/anthropic-sdk-csharp/commit/5e47840dbc37598481cf86fd0720969ea4887690))

## 0.13.1 (2026-08-27)

Full Changelog: [Bedrock-v0.13.0...Bedrock-v0.13.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.13.0...Bedrock-v0.13.1)

### Bug Fixes

* **aws,bedrock:** sign every value of repeated query keys ([#197](https://github.com/anthropics/anthropic-sdk-csharp/issues/197)) ([f7aee66](https://github.com/anthropics/anthropic-sdk-csharp/commit/f7aee665abf6e810afa2167bd1e9650b3ffeca6d))

## 0.13.0 (2026-08-26)

Full Changelog: [Bedrock-v0.12.0...Bedrock-v0.13.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.12.0...Bedrock-v0.13.0)

### Features

* **api:** add support for Organization API endpoints ([b255cba](https://github.com/anthropics/anthropic-sdk-csharp/commit/b255cba4fc11cae270c38b15902c8c065be407b1))

## 0.12.0 (2026-08-19)

Full Changelog: [Bedrock-v0.11.1...Bedrock-v0.12.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.11.1...Bedrock-v0.12.0)

### Features

* **api:** Files and Skills APIs are now GA; add computer use and browser use toolsets ([42206f3](https://github.com/anthropics/anthropic-sdk-csharp/commit/42206f355db7a557253a63307b102b2024561e23))


### Bug Fixes

* suppress env-resolved first-party credentials in Vertex, Aws, and Mantle clients ([#153](https://github.com/anthropics/anthropic-sdk-csharp/issues/153)) ([e955dfe](https://github.com/anthropics/anthropic-sdk-csharp/commit/e955dfef3cc11cdc03991c6b32ff497b24766550))

## 0.11.1 (2026-08-07)

Full Changelog: [Bedrock-v0.11.0...Bedrock-v0.11.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.11.0...Bedrock-v0.11.1)

### Bug Fixes

* **client:** preserve the URL port when adapting Bedrock and Vertex requests ([#137](https://github.com/anthropics/anthropic-sdk-csharp/issues/137)) ([6ef8819](https://github.com/anthropics/anthropic-sdk-csharp/commit/6ef881945d122f20c551c8875d49eefb40dc58f6))

## 0.11.0 (2026-07-16)

Full Changelog: [Bedrock-v0.10.2...Bedrock-v0.11.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.10.2...Bedrock-v0.11.0)

### Features

* **api:** add support for dreaming ([1228406](https://github.com/anthropics/anthropic-sdk-csharp/commit/1228406b6983f844738e88965e6d837347b62532))
* **api:** add support for MCP Tunnels ([adea206](https://github.com/anthropics/anthropic-sdk-csharp/commit/adea2067ddf9253ba37ed21b79cb34e1082cae31))

## 0.10.2 (2026-06-24)

Full Changelog: [Bedrock-v0.10.1...Bedrock-v0.10.2](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.10.1...Bedrock-v0.10.2)

### Chores

* **internal:** add lock file ([#63](https://github.com/anthropics/anthropic-sdk-csharp/issues/63)) ([6a75efb](https://github.com/anthropics/anthropic-sdk-csharp/commit/6a75efbe17fc5741cd809bcb6d4ce4514eb0fd37))

## 0.10.1 (2026-06-15)

Full Changelog: [Bedrock-v0.10.0...Bedrock-v0.10.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.10.0...Bedrock-v0.10.1)

### Bug Fixes

* **bedrock:** never send first-party env credentials to AWS ([#43](https://github.com/anthropics/anthropic-sdk-csharp/issues/43)) ([a22084e](https://github.com/anthropics/anthropic-sdk-csharp/commit/a22084e557ee826c887ab5241b742a79caecdc9a))

## 0.10.0 (2026-06-09)

Full Changelog: [Bedrock-v0.9.0...Bedrock-v0.10.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.9.0...Bedrock-v0.10.0)

### Features

* **api:** add support for Managed Agents deployments and environment variable credentials ([01bc60a](https://github.com/anthropics/anthropic-sdk-csharp/commit/01bc60a83bf0bf95ae00d88ca48f9587644733a1))

## 0.9.0 (2026-06-09)

Full Changelog: [Bedrock-v0.8.1...Bedrock-v0.9.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.8.1...Bedrock-v0.9.0)

### Features

* **api:** add support for claude-mythos-5 and claude-fable-5, with support for server-side fallbacks on refusal ([a9d68ed](https://github.com/anthropics/anthropic-sdk-csharp/commit/a9d68ed7e6b023429943e8f9662a7d45bc407890))
* **client:** adds client-side fallbacks middleware for API providers that do not support server-side fallbacks ([a9d68ed](https://github.com/anthropics/anthropic-sdk-csharp/commit/a9d68ed7e6b023429943e8f9662a7d45bc407890))

## 0.8.1 (2026-05-11)

Full Changelog: [Bedrock-v0.8.0...Bedrock-v0.8.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.8.0...Bedrock-v0.8.1)

### Bug Fixes

* **aws,bedrock:** preserve multipart Content-Type and collapse multi-value headers in SigV4 signing; add SSO package deps ([#837](https://github.com/anthropics/anthropic-sdk-csharp/issues/837)) ([9aa2083](https://github.com/anthropics/anthropic-sdk-csharp/commit/9aa20832da1ad509afeeeb9d55bca84959672ef4))

## 0.8.0 (2026-05-06)

Full Changelog: [Bedrock-v0.7.0...Bedrock-v0.8.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.7.0...Bedrock-v0.8.0)

### Features

* **api:** add support for Managed Agents multiagents and outcomes, webhooks, vault validation ([31b3066](https://github.com/anthropics/anthropic-sdk-csharp/commit/31b306669314992e0b4a03a66c4c973662486ee7))

## 0.7.0 (2026-05-05)

Full Changelog: [Bedrock-v0.6.0...Bedrock-v0.7.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.6.0...Bedrock-v0.7.0)

### Features

* **client:** add Workload Identity Federation, interactive OAuth, and auth profiles ([#832](https://github.com/anthropics/anthropic-sdk-csharp/issues/832)) ([cb1a18b](https://github.com/anthropics/anthropic-sdk-csharp/commit/cb1a18bd44f44838dd558ee5e74c40800f977703))


### Bug Fixes

* **client:** Adjust credentials auth to be consistent with other SDKs ([#829](https://github.com/anthropics/anthropic-sdk-csharp/issues/829)) ([7dd7106](https://github.com/anthropics/anthropic-sdk-csharp/commit/7dd7106d73553e5768513d9aa3e8b3b523b789ee))

## 0.6.0 (2026-04-23)

Full Changelog: [Bedrock-v0.5.0...Bedrock-v0.6.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.5.0...Bedrock-v0.6.0)

### Features

* **api:** CMA Memory public beta ([011860b](https://github.com/anthropics/anthropic-sdk-csharp/commit/011860bdbce23dd5c04421bd33eae30aefc2bf34))


### Chores

* add missing interface method ([9e9a5b3](https://github.com/anthropics/anthropic-sdk-csharp/commit/9e9a5b37a5bbefa6ad53d6349e447e272b6ec091))

## 0.5.0 (2026-04-16)

Full Changelog: [Bedrock-v0.4.0...Bedrock-v0.5.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.4.0...Bedrock-v0.5.0)

### Features

* **api:** add claude-opus-4-7, token budgets and user_profiles ([93c87dd](https://github.com/anthropics/anthropic-sdk-csharp/commit/93c87dd4d3a9179f7b5f3280fdb8ab27297607bb))

## 0.4.0 (2026-04-14)

Full Changelog: [Bedrock-v0.3.0...Bedrock-v0.4.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.3.0...Bedrock-v0.4.0)

### Features

* **bedrock:** use auth header for mantle client ([#793](https://github.com/anthropics/anthropic-sdk-csharp/issues/793)) ([2a2e2c3](https://github.com/anthropics/anthropic-sdk-csharp/commit/2a2e2c3cc4740381f52a364acefeb25656abcfcd))

## 0.3.0 (2026-04-08)

Full Changelog: [Bedrock-v0.2.0...Bedrock-v0.3.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.2.0...Bedrock-v0.3.0)

### Features

* **api:** add support for Claude Managed Agents ([aa4b900](https://github.com/anthropics/anthropic-sdk-csharp/commit/aa4b900c386fa073fc82db4f29bcb9473c8b6282))

## 0.2.0 (2026-04-07)

Full Changelog: [Bedrock-v0.1.2...Bedrock-v0.2.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.1.2...Bedrock-v0.2.0)

### Features

* **bedrock:** Create Bedrock Mantle client ([#768](https://github.com/anthropics/anthropic-sdk-csharp/issues/768)) ([7141e34](https://github.com/anthropics/anthropic-sdk-csharp/commit/7141e3487d09f8e02567359d438e48061554b858))

## 0.1.2 (2026-04-01)

Full Changelog: [Bedrock-v0.1.1...Bedrock-v0.1.2](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.1.1...Bedrock-v0.1.2)

### Bug Fixes

* **client:** update Bearer scheme casing to match AWS requirement ([#152](https://github.com/anthropics/anthropic-sdk-csharp/issues/152)) ([aa71d57](https://github.com/anthropics/anthropic-sdk-csharp/commit/aa71d5766f1053501f88e97519205cd41e9e2371))

## 0.1.1 (2026-03-31)

Full Changelog: [Bedrock-v0.1.0...Bedrock-v0.1.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.1.0...Bedrock-v0.1.1)

### Bug Fixes

* handle oversized SSE events in Bedrock SseEventContentWrapper ([#147](https://github.com/anthropics/anthropic-sdk-csharp/issues/147)) ([dcbf8cc](https://github.com/anthropics/anthropic-sdk-csharp/commit/dcbf8ccb4dc4f1d67fe85e3ff1248517bea6af23))

## 0.1.0 (2026-03-16)

Full Changelog: [Bedrock-v0.0.1...Bedrock-v0.1.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Bedrock-v0.0.1...Bedrock-v0.1.0)

### Features

* **tests:** update mock server ([775f7d1](https://github.com/anthropics/anthropic-sdk-csharp/commit/775f7d174fe5729675c7fe91d1c7bd9749e7c053))


### Bug Fixes

* **docs:** make xml comments valid ([#141](https://github.com/anthropics/anthropic-sdk-csharp/issues/141)) ([6251881](https://github.com/anthropics/anthropic-sdk-csharp/commit/62518812ab63e2ef7162e803167e821815160661))


### Chores

* **client:** update microsoft.bcl.memory ([5fcec90](https://github.com/anthropics/anthropic-sdk-csharp/commit/5fcec90dffb11bb3f99ff5ecd919d193c8994abb))
* **docs:** add undocumented parameters to readme ([1d996bb](https://github.com/anthropics/anthropic-sdk-csharp/commit/1d996bb26dc18826832dc56ed44fb82669f1ee68))
* **docs:** minor example cleanup ([e14da75](https://github.com/anthropics/anthropic-sdk-csharp/commit/e14da75bf138420ed889c2fbc0b6f80956345e4d))

## 0.0.1 (2026-02-12)

Full Changelog: [...Bedrock-v0.0.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/...Bedrock-v0.0.1)

### Features

* Add vertex provider ([#108](https://github.com/anthropics/anthropic-sdk-csharp/issues/108)) ([154b77b](https://github.com/anthropics/anthropic-sdk-csharp/commit/154b77beb7957e731e1ff0620bf913d632897c47))
