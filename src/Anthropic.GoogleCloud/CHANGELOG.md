# Changelog

## [1.0.6](https://github.com/anthropics/anthropic-sdk-csharp/compare/GoogleCloud-v1.0.5...GoogleCloud-v1.0.6) (2026-12-16)

### Chores

* **internal:** generate the clients for other platforms

## [1.0.5](https://github.com/anthropics/anthropic-sdk-csharp/compare/GoogleCloud-v1.0.4...GoogleCloud-v1.0.5) (2026-12-10)

### Bug Fixes

* **deps:** require System.Text.Json 10.0.16

  This version fixes CVE-2026-128145. An app that pins System.Text.Json, System.Text.Encodings.Web or System.IO.Pipelines below 10.0.16 gets build error NU1605 until it raises the pin. On .NET Framework, this also applies to Microsoft.Bcl.AsyncInterfaces.

## [1.0.4](https://github.com/anthropics/anthropic-sdk-csharp/compare/GoogleCloud-v1.0.3...GoogleCloud-v1.0.4) (2026-12-09)

### Bug Fixes

* **google-cloud:** send compliance routes to the organization endpoint

## [1.0.3](https://github.com/anthropics/anthropic-sdk-csharp/compare/GoogleCloud-v1.0.2...GoogleCloud-v1.0.3) (2026-12-07)

### Bug Fixes

* **deps:** require System.Text.Json 10.0.13

  An app that pins System.Text.Json below 10.0.13 gets build error NU1605 until it raises the pin.

## [1.0.2](https://github.com/anthropics/anthropic-sdk-csharp/compare/GoogleCloud-v1.0.1...GoogleCloud-v1.0.2) (2026-11-10)

### Bug Fixes

* **google-cloud:** percent-encode the project, location and workspace ID in the derived base URL, so one with a `/` in it can't send the request to a different path, and throw on an empty value or one of `"."` or `".."`

## [1.0.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/GoogleCloud-v1.0.0...GoogleCloud-v1.0.1) (2026-10-22)

### Bug Fixes

* **google-cloud:** send user profiles requests to the organization endpoint

### Documentation

* **google-cloud:** update the product name

## [1.0.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/GoogleCloud-v0.3.0...GoogleCloud-v1.0.0) (2026-10-21)

### ⚠ BREAKING CHANGES

* **api:** add support for new API version 2026-10-21

### Features

* **api:** add support for new API version 2026-10-21

## [0.3.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/GoogleCloud-v0.2.0...GoogleCloud-v0.3.0) (2026-10-20)

### Features

* **google-cloud:** use the v1 endpoints and add the organization endpoint

## 0.2.0 (2026-10-14)

### Features

* **client:** add native support for OpenTelemetry tracing

  To get the SDK's spans, add the `com.anthropic.sdk.csharp*` source to your tracer provider. To disable, initialize the client with `OpenTelemetry = false` or set `ANTHROPIC_OPEN_TELEMETRY=false`. Learn more in the [documentation](https://platform.claude.com/docs/en/manage-claude/opentelemetry/sdk).
