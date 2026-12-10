# Changelog

## [1.0.2](https://github.com/anthropics/anthropic-sdk-csharp/compare/Foundry-v1.0.1...Foundry-v1.0.2) (2026-12-10)

### Bug Fixes

* **deps:** require System.Text.Json 10.0.16

  This version fixes CVE-2026-128145. An app that pins System.Text.Json, System.Text.Encodings.Web or System.IO.Pipelines below 10.0.16 gets build error NU1605 until it raises the pin. On .NET Framework, this also applies to Microsoft.Bcl.AsyncInterfaces.

## [1.0.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Foundry-v1.0.0...Foundry-v1.0.1) (2026-12-07)

### Bug Fixes

* **deps:** require System.Text.Json 10.0.13

  An app that pins System.Text.Json below 10.0.13 gets build error NU1605 until it raises the pin.

## [1.0.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Foundry-v0.8.0...Foundry-v1.0.0) (2026-10-21)

### ⚠ BREAKING CHANGES

* **api:** add support for new API version 2026-10-21

### Features

* **api:** add support for new API version 2026-10-21

## [0.8.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Foundry-v0.7.1...Foundry-v0.8.0) (2026-10-14)

### Features

* **client:** add native support for OpenTelemetry tracing

  To get the SDK's spans, add the `com.anthropic.sdk.csharp*` source to your tracer provider. To disable, initialize the client with `OpenTelemetry = false` or set `ANTHROPIC_OPEN_TELEMETRY=false`. Learn more in the [documentation](https://platform.claude.com/docs/en/manage-claude/opentelemetry/sdk).

## 0.7.1 (2026-06-24)

Full Changelog: [Foundry-v0.7.0...Foundry-v0.7.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Foundry-v0.7.0...Foundry-v0.7.1)

### Bug Fixes

* **foundry:** suppress env-resolved ApiKey/AuthToken in Foundry client ([#69](https://github.com/anthropics/anthropic-sdk-csharp/issues/69)) ([34f36b8](https://github.com/anthropics/anthropic-sdk-csharp/commit/34f36b86817dda0c478517a7c3cda6bd60b50bda))


### Chores

* **internal:** add lock file ([#63](https://github.com/anthropics/anthropic-sdk-csharp/issues/63)) ([6a75efb](https://github.com/anthropics/anthropic-sdk-csharp/commit/6a75efbe17fc5741cd809bcb6d4ce4514eb0fd37))

## 0.7.0 (2026-06-09)

Full Changelog: [Foundry-v0.6.0...Foundry-v0.7.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Foundry-v0.6.0...Foundry-v0.7.0)

### Features

* **api:** add support for claude-mythos-5 and claude-fable-5, with support for server-side fallbacks on refusal ([a9d68ed](https://github.com/anthropics/anthropic-sdk-csharp/commit/a9d68ed7e6b023429943e8f9662a7d45bc407890))
* **client:** adds client-side fallbacks middleware for API providers that do not support server-side fallbacks ([a9d68ed](https://github.com/anthropics/anthropic-sdk-csharp/commit/a9d68ed7e6b023429943e8f9662a7d45bc407890))

## 0.6.0 (2026-05-05)

Full Changelog: [Foundry-v0.5.0...Foundry-v0.6.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Foundry-v0.5.0...Foundry-v0.6.0)

### Features

* **client:** add Workload Identity Federation, interactive OAuth, and auth profiles ([#832](https://github.com/anthropics/anthropic-sdk-csharp/issues/832)) ([cb1a18b](https://github.com/anthropics/anthropic-sdk-csharp/commit/cb1a18bd44f44838dd558ee5e74c40800f977703))


### Bug Fixes

* **client:** Adjust credentials auth to be consistent with other SDKs ([#829](https://github.com/anthropics/anthropic-sdk-csharp/issues/829)) ([7dd7106](https://github.com/anthropics/anthropic-sdk-csharp/commit/7dd7106d73553e5768513d9aa3e8b3b523b789ee))

## 0.5.0 (2026-03-16)

Full Changelog: [Foundry-v0.4.2...Foundry-v0.5.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Foundry-v0.4.2...Foundry-v0.5.0)

### Features

* **tests:** update mock server ([775f7d1](https://github.com/anthropics/anthropic-sdk-csharp/commit/775f7d174fe5729675c7fe91d1c7bd9749e7c053))


### Bug Fixes

* **docs:** make xml comments valid ([#141](https://github.com/anthropics/anthropic-sdk-csharp/issues/141)) ([6251881](https://github.com/anthropics/anthropic-sdk-csharp/commit/62518812ab63e2ef7162e803167e821815160661))


### Chores

* **docs:** add undocumented parameters to readme ([1d996bb](https://github.com/anthropics/anthropic-sdk-csharp/commit/1d996bb26dc18826832dc56ed44fb82669f1ee68))

## 0.4.2 (2026-02-05)

Full Changelog: [Foundry-v0.4.1...Foundry-v0.4.2](https://github.com/anthropics/anthropic-sdk-csharp/compare/Foundry-v0.4.1...Foundry-v0.4.2)

## 0.4.1 (2026-01-29)

Full Changelog: [Foundry-v0.4.0...Foundry-v0.4.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Foundry-v0.4.0...Foundry-v0.4.1)

### Chores

* **internal:** codegen related update ([fc997b8](https://github.com/anthropics/anthropic-sdk-csharp/commit/fc997b8829b7a6a89d9e52695a6f919a45f771ef))
* **internal:** codegen related update ([5e32bb5](https://github.com/anthropics/anthropic-sdk-csharp/commit/5e32bb5ed0488321c6809aab25c72a85a0296aa6))
* **internal:** version bump ([4e6f6dd](https://github.com/anthropics/anthropic-sdk-csharp/commit/4e6f6ddd0cfff4d301f7adf608256480e5d3703c))
* **readme:** remove beta warning now that we're in ga ([0738e65](https://github.com/anthropics/anthropic-sdk-csharp/commit/0738e6548fefbd207b016a3b05b45448ff71896e))
* **readme:** remove beta warning now that we're in ga ([7c4b745](https://github.com/anthropics/anthropic-sdk-csharp/commit/7c4b7457f7d32da04cf21865f8daff626901f286))

## 0.4.0 (2026-01-14)

Full Changelog: [Foundry-v0.3.0...Foundry-v0.4.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Foundry-v0.3.0...Foundry-v0.4.0)

### Features

* **client:** support `WithRawResponse` in Foundry client ([#92](https://github.com/anthropics/anthropic-sdk-csharp/issues/92)) ([39ffeb2](https://github.com/anthropics/anthropic-sdk-csharp/commit/39ffeb28ba31d8d6efd419e70399ef40c5a821bf))


### Chores

* **internal:** codegen related update ([8565b06](https://github.com/anthropics/anthropic-sdk-csharp/commit/8565b06cac5d068ff9ada0b6dd46dcbf26f183f9))
* **internal:** codegen related update ([df7fd3c](https://github.com/anthropics/anthropic-sdk-csharp/commit/df7fd3c77ddbb9f94e0419e6759b24c30e45dffb))
* **readme:** remove beta warning now that we're in ga ([613b5ce](https://github.com/anthropics/anthropic-sdk-csharp/commit/613b5ce8acc3da8fd563941e20d0717f01a2ca5e))

## 0.3.0 (2026-01-06)

Full Changelog: [Foundry-v0.2.0...Foundry-v0.3.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Foundry-v0.2.0...Foundry-v0.3.0)

### Features

* **client:** add EnvironmentUrl ([d593feb](https://github.com/anthropics/anthropic-sdk-csharp/commit/d593feb073c2135e6532212f917a92283f452d97))


### Bug Fixes

* **internal:** test nullability warnings ([df69317](https://github.com/anthropics/anthropic-sdk-csharp/commit/df69317d1af83dc9f596d8262aa9179105106d9b))


### Chores

* **internal:** share csproj properties with dir build props ([df69317](https://github.com/anthropics/anthropic-sdk-csharp/commit/df69317d1af83dc9f596d8262aa9179105106d9b))
* **internal:** use better test examples ([df69317](https://github.com/anthropics/anthropic-sdk-csharp/commit/df69317d1af83dc9f596d8262aa9179105106d9b))

## 0.2.0 (2025-12-10)

Full Changelog: [Foundry-v0.1.0...Foundry-v0.2.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Foundry-v0.1.0...Foundry-v0.2.0)

### Features

* add Foundry client ([5f87e12](https://github.com/anthropics/anthropic-sdk-csharp/commit/5f87e129a262d8a373e5e10bcca4196cf5db0394))
* **client:** additional methods for positional params ([08c27c6](https://github.com/anthropics/anthropic-sdk-csharp/commit/08c27c6a4cb45b886be44babbb51bf4934add374))
* **client:** additional methods for positional params ([8bc6323](https://github.com/anthropics/anthropic-sdk-csharp/commit/8bc6323c38ce551f995bec5e4b1584460b7f037b))


### Bug Fixes

* **client:** return correct type for foundry#WithOptions ([#18](https://github.com/anthropics/anthropic-sdk-csharp/issues/18)) ([9ff2124](https://github.com/anthropics/anthropic-sdk-csharp/commit/9ff2124a9190269ff4a469b6e8c9f6b895f8d2d2))
* **client:** return correct type for foundry#WithOptions ([#18](https://github.com/anthropics/anthropic-sdk-csharp/issues/18)) ([f814a46](https://github.com/anthropics/anthropic-sdk-csharp/commit/f814a460503abf7fdf7a824b5bf446ef74d60f28))
* **internal:** remove release notes from foundry readme ([afeaa2f](https://github.com/anthropics/anthropic-sdk-csharp/commit/afeaa2f526c3818c244bb351b4dad56a59883395))
* use correct versions ([7c97d7f](https://github.com/anthropics/anthropic-sdk-csharp/commit/7c97d7f19c6937a2dacb666b05b9b9d040d677c7))
* use correct versions ([c78c8db](https://github.com/anthropics/anthropic-sdk-csharp/commit/c78c8db4b6effa6b1438bb879bcafdad2d155808))


### Chores

* fix ci ([#196](https://github.com/anthropics/anthropic-sdk-csharp/issues/196)) ([8dede61](https://github.com/anthropics/anthropic-sdk-csharp/commit/8dede6176cb86e1ae85db9c8d0fae50c595ef964))
* **internal:** add logo to nuget package ([#181](https://github.com/anthropics/anthropic-sdk-csharp/issues/181)) ([e01f08d](https://github.com/anthropics/anthropic-sdk-csharp/commit/e01f08dbd35f05c3ecc964eb040312b4f7ca6713))
* **internal:** suppress diagnostic for .netstandard2.0 ([9ede62d](https://github.com/anthropics/anthropic-sdk-csharp/commit/9ede62de370abcad1fc1a5211700a6c967d360ca))
* **internal:** suppress diagnostic for .netstandard2.0 ([1b0714d](https://github.com/anthropics/anthropic-sdk-csharp/commit/1b0714dc78ba2e69ab149d7cf768963379ec73e5))
* sync with release-please ([2f5aa29](https://github.com/anthropics/anthropic-sdk-csharp/commit/2f5aa2992a2d462bb1f547efa09355e4f0b60656))
* sync with release-please ([191236b](https://github.com/anthropics/anthropic-sdk-csharp/commit/191236bf5fb39092a2e2afc062e9cd222b859d2d))

## 0.1.0 (2025-12-01)

Full Changelog: [v0.0.3...v0.1.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/v0.0.3...v0.1.0)

### Features

* add Foundry client ([5f87e12](https://github.com/anthropics/anthropic-sdk-csharp/commit/5f87e129a262d8a373e5e10bcca4196cf5db0394))
* **client:** additional methods for positional params ([08c27c6](https://github.com/anthropics/anthropic-sdk-csharp/commit/08c27c6a4cb45b886be44babbb51bf4934add374))
* **client:** additional methods for positional params ([8bc6323](https://github.com/anthropics/anthropic-sdk-csharp/commit/8bc6323c38ce551f995bec5e4b1584460b7f037b))


### Bug Fixes

* **client:** return correct type for foundry#WithOptions ([#18](https://github.com/anthropics/anthropic-sdk-csharp/issues/18)) ([9ff2124](https://github.com/anthropics/anthropic-sdk-csharp/commit/9ff2124a9190269ff4a469b6e8c9f6b895f8d2d2))
* **client:** return correct type for foundry#WithOptions ([#18](https://github.com/anthropics/anthropic-sdk-csharp/issues/18)) ([f814a46](https://github.com/anthropics/anthropic-sdk-csharp/commit/f814a460503abf7fdf7a824b5bf446ef74d60f28))
* **internal:** remove release notes from foundry readme ([afeaa2f](https://github.com/anthropics/anthropic-sdk-csharp/commit/afeaa2f526c3818c244bb351b4dad56a59883395))
* use correct versions ([7c97d7f](https://github.com/anthropics/anthropic-sdk-csharp/commit/7c97d7f19c6937a2dacb666b05b9b9d040d677c7))
* use correct versions ([c78c8db](https://github.com/anthropics/anthropic-sdk-csharp/commit/c78c8db4b6effa6b1438bb879bcafdad2d155808))


### Chores

* fix ci ([#196](https://github.com/anthropics/anthropic-sdk-csharp/issues/196)) ([98beb5b](https://github.com/anthropics/anthropic-sdk-csharp/commit/98beb5bb6374969c9ccd40ff8553888bcb399fdf))
* **internal:** add logo to nuget package ([#181](https://github.com/anthropics/anthropic-sdk-csharp/issues/181)) ([e01f08d](https://github.com/anthropics/anthropic-sdk-csharp/commit/e01f08dbd35f05c3ecc964eb040312b4f7ca6713))
* **internal:** suppress diagnostic for .netstandard2.0 ([e781b24](https://github.com/anthropics/anthropic-sdk-csharp/commit/e781b24eaffd66d2a42b5994728fa09064b4314e))
* sync with release-please ([6c74dff](https://github.com/anthropics/anthropic-sdk-csharp/commit/6c74dff7c2c11aeac75ccb58f73fa06d9b380912))
* sync with release-please ([c0845ae](https://github.com/anthropics/anthropic-sdk-csharp/commit/c0845ae273c871b27ca9379392432a0bb37dc617))
