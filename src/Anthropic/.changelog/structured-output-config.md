fix(helpers): keep the other `OutputConfig` settings in `Create<T>`

`Create<T>` used to drop settings such as `Effort` from the `OutputConfig` you passed. They are now sent, and only `Format` is replaced.
