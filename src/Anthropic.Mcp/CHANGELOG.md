# Changelog

## [1.0.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Mcp-v1.0.0...Mcp-v1.0.1) (2026-12-07)

### Bug Fixes

* **deps:** require System.Text.Json 10.0.13

  An app that pins System.Text.Json below 10.0.13 gets build error NU1605 until it raises the pin.

## 1.0.0 (2026-10-21)

### ⚠ BREAKING CHANGES

* **api:** add support for new API version 2026-10-21
* this package now requires `Anthropic` 13.0.0 or later

### Features

* **api:** add support for new API version 2026-10-21

### Chores

* this package is licensed under the Apache License, Version 2.0 from this version; see `LICENSE-MIT` for the versions published before it
