perf(vertex): allocate less memory for large image and PDF requests

Request bodies no longer escape `+`, `<`, `>`, `&`, `'`, backticks or most non-ASCII text as `\uXXXX`. The JSON means the same.
