perf(helpers): allocate less memory for refusal fallback requests with large images and PDFs

Request bodies that `BetaRefusalFallbackHandler` rewrites no longer escape `+`, `<`, `>`, `&`, `'`, backticks or most non-ASCII text as `\uXXXX`. The JSON means the same.
