# Changelog

## [1.1.2](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v1.1.1...Vertex-v1.1.2) (2026-12-22)

### Bug Fixes

* **vertex:** keep a custom BaseUrl in clients made with WithOptions

## [1.1.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v1.1.0...Vertex-v1.1.1) (2026-12-21)

### Bug Fixes

* **vertex:** name the unsupported endpoint in the error

## [1.1.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v1.0.7...Vertex-v1.1.0) (2026-12-18)

### Features

* **vertex:** support token counting on the Vertex AI client

## [1.0.7](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v1.0.6...Vertex-v1.0.7) (2026-12-10)

### Bug Fixes

* **deps:** require System.Text.Json 10.0.16

  This version fixes CVE-2026-128145. An app that pins System.Text.Json, System.Text.Encodings.Web or System.IO.Pipelines below 10.0.16 gets build error NU1605 until it raises the pin. On .NET Framework, this also applies to Microsoft.Bcl.AsyncInterfaces.

## [1.0.6](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v1.0.5...Vertex-v1.0.6) (2026-12-09)

### Performance Improvements

* **vertex:** allocate less memory for large image and PDF requests

  Request bodies no longer escape `+`, `<`, `>`, `&`, `'`, backticks or most non-ASCII text as `\uXXXX`. The JSON means the same.

## [1.0.5](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v1.0.4...Vertex-v1.0.5) (2026-12-07)

### Bug Fixes

* **deps:** require System.Text.Json 10.0.13

  An app that pins System.Text.Json below 10.0.13 gets build error NU1605 until it raises the pin.

## [1.0.4](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v1.0.3...Vertex-v1.0.4) (2026-11-30)

### Bug Fixes

* **vertex:** refuse the Admin API with a clear error

## [1.0.3](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v1.0.2...Vertex-v1.0.3) (2026-11-16)

### Bug Fixes

* **vertex:** request the cloud-platform scope for default credentials

## [1.0.2](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v1.0.1...Vertex-v1.0.2) (2026-11-10)

### Bug Fixes

* **vertex:** percent-encode the project ID, region and model in the request path, so one with a `/` in it can't send the request to a different path, and throw on an empty project ID or region or one of `"."` or `".."`
* **vertex:** throw on an empty model, and on one that starts with `;`, `.;` or `..;`, such as `"..;x"`, because a server that drops `;` and what follows it would read it as an empty or dot segment

## [1.0.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v1.0.0...Vertex-v1.0.1) (2026-10-26)

### Bug Fixes

* **vertex:** send the `Content-Type` header

## [1.0.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v0.7.0...Vertex-v1.0.0) (2026-10-21)

### ⚠ BREAKING CHANGES

* **api:** add support for new API version 2026-10-21

### Features

* **api:** add support for new API version 2026-10-21

## [0.7.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v0.6.0...Vertex-v0.7.0) (2026-10-20)

### Features

* **vertex:** throw `NotSupportedException` for `UserProfiles` requests on `AnthropicVertexClient`, which doesn't support them

## [0.6.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v0.5.3...Vertex-v0.6.0) (2026-10-14)

### Features

* **client:** add native support for OpenTelemetry tracing

  To get the SDK's spans, add the `com.anthropic.sdk.csharp*` source to your tracer provider. To disable, initialize the client with `OpenTelemetry = false` or set `ANTHROPIC_OPEN_TELEMETRY=false`. Learn more in the [documentation](https://platform.claude.com/docs/en/manage-claude/opentelemetry/sdk).

## 0.5.3 (2026-08-19)

Full Changelog: [Vertex-v0.5.2...Vertex-v0.5.3](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v0.5.2...Vertex-v0.5.3)

### Bug Fixes

* suppress env-resolved first-party credentials in Vertex, Aws, and Mantle clients ([#153](https://github.com/anthropics/anthropic-sdk-csharp/issues/153)) ([e955dfe](https://github.com/anthropics/anthropic-sdk-csharp/commit/e955dfef3cc11cdc03991c6b32ff497b24766550))
* **vertex:** use VERTEX_ACCESS_TOKEN when set instead of application default credentials ([#164](https://github.com/anthropics/anthropic-sdk-csharp/issues/164)) ([e8449d7](https://github.com/anthropics/anthropic-sdk-csharp/commit/e8449d78ddbc7f1bcb8069ec82418b22b8ab815b))

## 0.5.2 (2026-08-07)

Full Changelog: [Vertex-v0.5.1...Vertex-v0.5.2](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v0.5.1...Vertex-v0.5.2)

### Bug Fixes

* **client:** preserve the URL port when adapting Bedrock and Vertex requests ([#137](https://github.com/anthropics/anthropic-sdk-csharp/issues/137)) ([6ef8819](https://github.com/anthropics/anthropic-sdk-csharp/commit/6ef881945d122f20c551c8875d49eefb40dc58f6))

## 0.5.1 (2026-06-24)

Full Changelog: [Vertex-v0.5.0...Vertex-v0.5.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v0.5.0...Vertex-v0.5.1)

### Chores

* **internal:** add lock file ([#63](https://github.com/anthropics/anthropic-sdk-csharp/issues/63)) ([6a75efb](https://github.com/anthropics/anthropic-sdk-csharp/commit/6a75efbe17fc5741cd809bcb6d4ce4514eb0fd37))

## 0.5.0 (2026-06-09)

Full Changelog: [Vertex-v0.4.0...Vertex-v0.5.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v0.4.0...Vertex-v0.5.0)

### Features

* **api:** add support for claude-mythos-5 and claude-fable-5, with support for server-side fallbacks on refusal ([a9d68ed](https://github.com/anthropics/anthropic-sdk-csharp/commit/a9d68ed7e6b023429943e8f9662a7d45bc407890))
* **client:** adds client-side fallbacks middleware for API providers that do not support server-side fallbacks ([a9d68ed](https://github.com/anthropics/anthropic-sdk-csharp/commit/a9d68ed7e6b023429943e8f9662a7d45bc407890))

## 0.4.0 (2026-05-05)

Full Changelog: [Vertex-v0.3.2...Vertex-v0.4.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v0.3.2...Vertex-v0.4.0)

### Features

* **client:** add Workload Identity Federation, interactive OAuth, and auth profiles ([#832](https://github.com/anthropics/anthropic-sdk-csharp/issues/832)) ([cb1a18b](https://github.com/anthropics/anthropic-sdk-csharp/commit/cb1a18bd44f44838dd558ee5e74c40800f977703))


### Bug Fixes

* **client:** Adjust credentials auth to be consistent with other SDKs ([#829](https://github.com/anthropics/anthropic-sdk-csharp/issues/829)) ([7dd7106](https://github.com/anthropics/anthropic-sdk-csharp/commit/7dd7106d73553e5768513d9aa3e8b3b523b789ee))

## 0.3.2 (2026-04-16)

Full Changelog: [Vertex-v0.3.1...Vertex-v0.3.2](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v0.3.1...Vertex-v0.3.2)

## 0.3.1 (2026-04-14)

Full Changelog: [Vertex-v0.3.0...Vertex-v0.3.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v0.3.0...Vertex-v0.3.1)

## 0.3.0 (2026-04-10)

Full Changelog: [Vertex-v0.2.1...Vertex-v0.3.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v0.2.1...Vertex-v0.3.0)

### Features

* vertex eu region ([#798](https://github.com/anthropics/anthropic-sdk-csharp/issues/798)) ([761d0b2](https://github.com/anthropics/anthropic-sdk-csharp/commit/761d0b28ffd1e5c02edf815b0ae79250bf34a0b6))

## 0.2.1 (2026-04-07)

Full Changelog: [Vertex-v0.2.0...Vertex-v0.2.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v0.2.0...Vertex-v0.2.1)

## 0.2.0 (2026-04-03)

Full Changelog: [Vertex-v0.1.0...Vertex-v0.2.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v0.1.0...Vertex-v0.2.0)

### Features

* **vertex:** add support for US multi-region endpoint ([b1b7998](https://github.com/anthropics/anthropic-sdk-csharp/commit/b1b7998df74445f8ec4af7d60e817616ebaec686))

## 0.1.0 (2026-03-16)

Full Changelog: [Vertex-v0.0.1...Vertex-v0.1.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Vertex-v0.0.1...Vertex-v0.1.0)

### Features

* **tests:** update mock server ([775f7d1](https://github.com/anthropics/anthropic-sdk-csharp/commit/775f7d174fe5729675c7fe91d1c7bd9749e7c053))


### Bug Fixes

* **docs:** make xml comments valid ([#141](https://github.com/anthropics/anthropic-sdk-csharp/issues/141)) ([6251881](https://github.com/anthropics/anthropic-sdk-csharp/commit/62518812ab63e2ef7162e803167e821815160661))


### Chores

* **client:** update microsoft.bcl.memory ([5fcec90](https://github.com/anthropics/anthropic-sdk-csharp/commit/5fcec90dffb11bb3f99ff5ecd919d193c8994abb))
* **docs:** add undocumented parameters to readme ([1d996bb](https://github.com/anthropics/anthropic-sdk-csharp/commit/1d996bb26dc18826832dc56ed44fb82669f1ee68))
* **docs:** minor example cleanup ([e14da75](https://github.com/anthropics/anthropic-sdk-csharp/commit/e14da75bf138420ed889c2fbc0b6f80956345e4d))

## 0.0.1 (2026-02-12)

Full Changelog: [...Vertex-v0.0.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/...Vertex-v0.0.1)

### Features

* Add vertex provider ([#108](https://github.com/anthropics/anthropic-sdk-csharp/issues/108)) ([154b77b](https://github.com/anthropics/anthropic-sdk-csharp/commit/154b77beb7957e731e1ff0620bf913d632897c47))
