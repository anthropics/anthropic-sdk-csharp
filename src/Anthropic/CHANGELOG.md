# Changelog

## [13.25.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.24.0...Anthropic-v13.25.0) (2026-12-22)

### Features

* **api:** add schema_enforcement_failed to the beta stop_details types
* **api:** add support for Claude Tag Bundle credentials and domains
* **api:** add support for creating and renaming Claude Tag Bundles
* **api:** add support for resumption and server timeouts

  Send the `resumption-2026-10-08` beta and enable `resumption` to continue a response that stopped at a limit. `server_timeout_minutes` sets how long the server works on a request. In the beta types, `stop_details` is now a union, so check its type before reading a refusal's fields.

* **api:** return the `BetaStopDetails` union from `StopDetails` on beta messages

  Rebuild any library that was built against an earlier version and reads `StopDetails` on a beta message, or it throws `MissingMethodException`. To read a refusal's category:

  ```csharp
  message.StopDetails?.TryPickRefusal(out var refusal) == true ? refusal.Category : null
  ```

* **helpers:** add `BetaAutoResumeHandler` to resume turns that stop early
* **threads:** resume a turn from its token


### Bug Fixes

* **helpers:** keep unknown fields, citations and usage counters, and known deltas of unknown blocks, when aggregating a stream
* **meai:** don't resume IChatClient requests on the caller's synchronization context
* **meai:** keep the container ID when skill tools are added through the beta IChatClient

  When `ChatOptions.Tools` held a skill from `BetaSkillParams.AsAITool()`, the container set through `ChatOptions.RawRepresentationFactory` was replaced, so its ID and other fields were dropped and the request did not reuse that container. The container is now sent whole, with those skills added after its own.
  An expired container ID, which used to be ignored, can now fail the call.
  So can an invalid container ID, or a container field that is malformed or unknown to the API.

* **meai:** send the files in `HostedCodeInterpreterTool.Inputs`

  The `IChatClient` adapters used to ignore `Inputs`. Each `HostedFileContent` in it is now uploaded to the code execution container, and a change to `Inputs` applies from the next user message. A reply records its turn's files in `AdditionalProperties["anthropic:container_uploads"]` of its contents. Keep that property and the files for as long as the chat is in use, or later requests can be refused.
  A reused container gets only the files that the chat hasn't sent before. A request that continues a turn, such as one with tool results, can still upload that turn's files again, over any edits.
  A request with files is billed for execution time even if no code runs.
  A call that sets `Inputs` can now fail if a file is deleted, expired or from another provider, if it sends more than 16 files at once, or if the platform or credential can't use files. With thinking on, it can also fail if the recorded property is dropped, or if `Inputs` is first set inside a function loop.

* **meai:** send tool results the same way after a chat history is loaded from JSON

  After a save and load, the `IChatClient` adapters used to send a string, text, image or document tool result as JSON text, and a failed result without `is_error`. That could make each later request fail with "Invalid `signature` in `thinking` block".
  A reply now records how its request sent these results, in `AdditionalProperties["anthropic:tool_results"]` of its thinking, text or tool calls. Histories saved by earlier versions are sent as before. If an earlier version continues a chat and its reply has thinking, the results before that reply are sent as JSON text again.

* **tools:** continue a paused turn before a new tool runner sends tool changes or a compaction


### Chores

* **docs:** describe how analytics reports round date ranges


### Documentation

* **api:** describe who can set Workspace safeguards_storage to none
* **api:** say when analytics reports withhold a former member's email address
* use Claude Sonnet 5.6 in examples

## [13.24.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.23.0...Anthropic-v13.24.0) (2026-12-21)

### Features

* **api:** add claude-opus-5-6, claude-sonnet-5-6, the schema_enforcement_failed stop reason, and thinking titles (beta)
* **api:** add resource-named ID fields to more delete responses and deprecate `id`
* **api:** add support for Academy enrollments
* **api:** add the cmek_not_approved error code to message creation
* **api:** remove the endpoint that deletes Admin API keys


### Documentation

* **api:** note that adjacent AI research can trigger frontier_llm refusals
* **api:** say which credentials can read a compliance review item
* **api:** update the frontier_llm refusal category description

## [13.23.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.22.0...Anthropic-v13.23.0) (2026-12-18)

### Features

* **api:** add Claude Science to the product filter of the usage and cost reports
* **api:** add connector file upload and download counts to user analytics
* **api:** add each user's tagged request count to the analytics users report
* **api:** add images in MCP tool results

  Send `mcp-client-2026-11-21` in place of earlier MCP beta headers. In the beta types, the items of `mcp_tool_result` content are now text or image blocks, so code that assumes text needs to check each item's type.

* **api:** add none to Workspace safeguards_storage for zero data retention
* **api:** add organization_mcp_servers_disabled and organization_media_urls_disabled error codes
* **api:** add resource-named ID fields to Claude Tag delete responses and deprecate `id`
* **api:** add the schema_compilation_rate_limit_exceeded error code


### Bug Fixes

* **api:** declare organization_mcp_servers_disabled and organization_media_urls_disabled as 403 errors


### Chores

* **api:** deprecate five webhook event types that are never sent
* **api:** remove deprecated beta header values

  Delete `message-batches-2024-09-24`, `prompt-caching-2024-07-31`, `pdfs-2024-09-25`, `token-counting-2024-11-01`, `token-efficient-tools-2025-02-19`, `extended-cache-ttl-2025-04-11`, `cache-diagnosis-2026-04-07` and `ce-user-management-2026-07-13` from your requests. `files-api-2025-04-14` and `skills-2025-10-02` select the beta response shapes, so pass them as strings until you have followed the [Files API](https://platform.claude.com/docs/en/build-with-claude/files#migrate-from-files-api-2025-04-14) and [Skills](https://platform.claude.com/docs/en/build-with-claude/skills-guide#migrate-from-skills-2025-10-02) migration guides.

* **docs:** clarify sandbox, skill and S3 descriptions on Amazon Bedrock
* **docs:** reword the transcripts_storage_required error description
* **internal:** add file system and process modules
* **internal:** remove unreleased code


### Documentation

* **api:** attaching safeguards storage turns retention on with zero data retention


### Refactors

* **credentials:** read credential and config files through the internal file system module

  A profile name may now contain any character that a file name may, such as a leading dot. On Linux and macOS, a config file is now refused if its group or other users can write it, which is the default mode (0664) where the umask is 002, so run `chmod go-w` on it. A credentials file is now refused if others can execute it, and either one if it belongs to another user who is not root. Before .NET 8, a credentials file that other users can read or change is now refused too. An earlier version of this package may have written one there, so run `chmod 600` on it. A file that is refused, or that this user may not read, now throws a `WorkloadIdentityException`, and an I/O error in a credentials file throws an `AnthropicIOException`.

## [13.22.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.21.0...Anthropic-v13.22.0) (2026-12-16)

### Features

* **api:** add IAM user and root user caller types for Amazon Bedrock
* **api:** add plugin IDs to organization plugin analytics
* **api:** add support for telemetry destinations outside beta
* **api:** remove deprecated fields from beta telemetry destinations

  The beta telemetry destinations resource no longer sends a beta value by default and has the same fields as the generally available API.

  Read `last_error`, `last_error_at` and `last_success_at` under `delivery_health.traces` instead of directly under `delivery_health`. The API's response to a delete has `telemetry_destination_id` instead of `id`.


### Bug Fixes

* **api:** hide a webhook's new URL in debug output
* **client:** correct the token usage reported for server-side and streamed fallbacks, including on OpenTelemetry spans
* **client:** fall back to IPv4 or IPv6 when the other doesn't respond

  The default `HttpClient` on .NET 8 and later now tries a host's next IP address if one hasn't connected after 250 ms, and uses whichever connects first. If you allowlist IP addresses, include both IPv4 and IPv6 ranges.

* **credentials:** stop processes sharing one login from refreshing each other's tokens in a loop


### Chores

* **client:** keep IPv4-mapped IPv6 addresses reachable
* **docs:** clarify when Compliance Access Keys are accepted
* **docs:** describe plugin retry codes, scan findings and rate limits
* **docs:** name flat fees as a case where the Analytics API model field is null
* **docs:** update field descriptions for Amazon Bedrock
* **internal:** let a handler send a request as a call of its own


### Documentation

* **api:** clarify compaction block descriptions

## [13.21.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.20.0...Anthropic-v13.21.0) (2026-12-14)

### Features

* **api:** add `skill_id`, `message_batch_id` and similar fields to delete responses and deprecate their `id`
* **api:** add allow_on_chats_and_sessions to Project tag keys
* **api:** add chat and session tags to the usage and cost reports
* **api:** add Claude Meetings to the product filter of the usage and cost reports
* **api:** add named resource IDs such as session_id to webhook event data and deprecate data.id
* **api:** add read-only repositories to Claude Tag Bundles
* **api:** add support for plugins and plugin marketplaces outside beta

  The beta plugins methods and commands no longer send the
  ce-plugins-2026-09-01 beta header, which the API no longer needs.

  In the SDK libraries, for beta callers: the errors and details types for
  plugin_name_taken, registration_pending, scan_failed, scan_pending,
  skill_name_taken and unsupported_charset lose their Beta prefix and move out of
  the beta namespace. Plugin types that were nested under each use are now shared
  named types. An installation setting's target no longer has an
  organization_member variant. Names for the gitlab
  marketplace source and the cli component type now follow each language's
  spelling of GitLab and CLI.

  content_scan.reason is now an enum, and its values change from kebab-case to
  snake_case: credential-exposure becomes credential_exposure. Code that
  compares the old strings stops matching, with no error.

  In the SDK libraries and the CLI, the beta method and command that write a
  plugin's installation setting are renamed from set to update, the name they
  have outside beta.

  Names with the word sha now follow each language's spelling of SHA: commit_sha
  and last_sync_read_sha on plugin marketplaces, and sha on the beta Managed
  Agents commit checkout.

* **api:** add telemetry_destination_id to the telemetry destination delete response and deprecate id
* **api:** add the mcp_server_name_invalid error code
* **api:** filter the API key list by type and principal, list Admin API keys, and add `key_type`
* **api:** read, update and delete Admin API keys
* **api:** report automatic approvals of spend-limit increases
* **client:** add the refusal category to OpenTelemetry spans


### Bug Fixes

* **api:** accept null traces when creating telemetry destinations
* **api:** document the storage_quota_exceeded error on Skills uploads
* **client:** apply the request timeout to reading the response body

  A call whose response body takes longer than `Timeout` now fails and is retried. An error response whose body takes longer throws the exception for its status, with an empty body. The bodies of successful streams, downloads and raw responses are not limited.

* **client:** enable TCP keep-alive on the default HttpClient

  On .NET Framework, this replaces any keep-alive values that your app set for the API's host or for its proxy. To keep yours, pass your own `HttpClient`.

* **client:** trim the API key and keep it out of header errors

  A value of `ApiKey`, `ANTHROPIC_API_KEY` or `AuthToken` that starts or ends with a line break now works. A value with a comma, a stray quote or a line break inside throws a `FormatException` that doesn't contain the key. On .NET Framework and Mono, such a line break now throws instead of being sent.

* **helpers:** add missing message properties to the structured output results

  `StructuredMessage<T>` gains `Diagnostics` and `StopDetails`. `BetaStructuredMessage<T>` gains those two, `ContextManagement` and `InputTransformations`.

* **helpers:** keep the other `OutputConfig` settings in `Create<T>`

  `Create<T>` used to drop settings such as `Effort` from the `OutputConfig` you passed. They are now sent, and only `Format` is replaced.

* **meai:** include `fallback` blocks when streaming with the beta `IChatClient`
* **meai:** send web search citations back and keep streamed text blocks apart

  The `IChatClient` adapters used to leave web search citations out of follow-up requests, and to send a streamed reply's neighboring text blocks as one. Either could make the next request fail with "Invalid `signature` in `thinking` block".
  When streaming, an update now carries an empty `AIContent` between two text blocks that follow each other, so that `ToChatResponse` keeps them apart. Code that reads updates can skip it.
  Trailing whitespace is now trimmed only from the last text of an assistant message, not from every text.

* **meai:** stop adding a second code execution tool to requests that use a skill


### Chores

* **api:** deprecate three delivery_health fields on telemetry destinations
* **docs:** clarify when thinking deltas include estimated_tokens
* **internal:** shorten type references and compare map properties with their expected values in tests
* **internal:** use collection expressions and target-typed new, and lint for both
* **internal:** use collection expressions in hand-written code

## [13.20.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.19.0...Anthropic-v13.20.0) (2026-12-10)

### Features

* **api:** add claude.ai Project filtering and grouping to the usage and cost reports
* **api:** add delivery_health.traces to beta telemetry destinations
* **api:** add Project tag filtering and grouping to the usage and cost reports
* **api:** add support for Project tags in the Admin API


### Bug Fixes

* **client:** record the created resource's ID on spans for union responses
* **deps:** require System.Text.Json 10.0.16

  This version fixes CVE-2026-128145. An app that pins System.Text.Json, System.Text.Encodings.Web or System.IO.Pipelines below 10.0.16 gets build error NU1605 until it raises the pin. On .NET Framework, this also applies to Microsoft.Bcl.AsyncInterfaces.

* **meai:** report the error text of a failed MCP tool call

  When an `mcp_tool_result` block with `is_error` holds a list of text blocks, the beta `IChatClient` gave its `ErrorContent` a .NET type name as the message. The message is now the text of the blocks, one per line.

* **meai:** send `HostedMcpServerTool` requests that the API accepts

  The beta `IChatClient` used to send a `HostedMcpServerTool` in a form that the API answers with a 400. Each server is now sent under its `ServerName`, with an `mcp_toolset` tool that refers to it.
  `AllowedTools` turns on only the tools it lists. An empty list turns on none.
  An `Authorization` header with a `Bearer` token is sent as the server's authorization token. Any other header throws `AnthropicException`, and so does an `ApprovalMode` other than `NeverRequire`, because the API has no way to honor them.
  To configure the server's tools yourself, leave `AllowedTools` unset and add your own `BetaMcpToolset` with the same server name. It is then the only toolset sent for that server.
  A `BetaMcpToolset` named `"mcp"` that you added to get around the 400 keeps working. The server is then sent under that name, with your toolset.


### Performance Improvements

* **client:** allocate less when deserializing models
* **client:** allocate less when streaming on .NET Framework


### Chores

* **docs:** clarify plugin usage and unified chat counts in analytics
* **docs:** correct the descriptions of plugin warnings and `reach`

  A warning in a marketplace validation report can be a note that leaves nothing out of the plugin. The descriptions no longer say that every warning is something left out.

  A shell command marked with `!` in the text of a plugin's skills or commands can make the plugin's `reach` `privileged`. The description of `reach` now says so.

* **docs:** simplify descriptions of analytics counts
* **docs:** state the 456-day limit on how far back usage reports can start


### Documentation

* **api:** clarify when linked_billing_required is returned
* **client:** say that a passed HttpClient's own timeout cuts off longer requests

## [13.19.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.18.0...Anthropic-v13.19.0) (2026-12-09)

### Features

* **api:** add async tools and Managed Agents custom tool policies

  Adds `status` on tool results, the `wait_20261101` tool and `capabilities.async_tools`. Managed Agents gains `async_tools` on sessions and deployments, and `permission_policy` on custom tools.

* **api:** add Claude Tag Bundle repositories and plugins endpoints
* **api:** add compliance_api_in_use error for compliance settings updates
* **api:** add Connectors, Connector Requests and Connector Request Blocks to the Admin API
* **api:** add cryptanalysis refusal category
* **api:** add error codes for JSON value and document text limits
* **api:** add session error types for images and documents that an agent went on without
* **api:** add support for reading and replacing the IP allowlist
* **api:** add the baa_confirmation_required error to workspace create and update
* **api:** add the inference_geo_required error code to messages
* **api:** add the linked_billing_required error code
* **api:** add the media_download_failed and media_processing_failed error codes
* **api:** name the compliance review case action refusal


### Bug Fixes

* **client:** retry requests whose connection drops while the response body is read

  A request whose connection drops while its response body is read is now sent again, up to `MaxRetries`.
  This can repeat a POST that already succeeded; set `MaxRetries` to 0 to turn retries off.
  Streams and responses read through `WithRawResponse` are not retried.

* **client:** run more than two requests at a time on .NET Framework
* **client:** time out streams that send no data for 5 minutes
* **meai:** send server tool calls and results back in the chat history

  The `IChatClient` adapters used to leave server tool blocks out of follow-up requests. They now send web search, web fetch, code execution and tool search calls and results back. Calls that have their result also go back from a history that was saved as JSON. The beta client also sends MCP and advisor calls and results back.
  Follow-up requests use more input tokens, and saved histories are larger.
  A request that continues a response with finish reason `pause_turn` must declare the same tools as the request that paused. A code execution call that waits runs in a new container, unless you set the response's container through `RawRepresentationFactory`. A call that still waits for its result is sent only from the messages that the client returned, not from copies loaded from JSON. A call waits only after finish reason `pause_turn` or `tool_calls`. If a loaded history ends with the reply that holds such a call, all server tool blocks of that reply are left out, as before. They are also left out when you send the earlier history again after a stream broke, if the call's result had started to arrive.
  To save a loaded history again with your own source-generated `JsonSerializerContext`, add `[JsonSerializable(typeof(JsonElement))]` to it.
  When streaming with the beta client, an MCP call now arrives when it is complete, with its arguments, and advisor results arrive too.
  An advisor result is now a `ToolResultContent`. So is a result of a server tool that this SDK doesn't know, except when streaming, where it is still left out.

* **threads:** keep threading when `thread_not_found` follows a change to the request


### Performance Improvements

* **helpers:** allocate less memory for each structured output call

  `CreateJsonFormat<T>` and `CreateBetaJsonFormat<T>` now infer the schema of `T` once and return the same read-only `Schema` on later calls. `StructuredOutput.Parse<T>(JsonElement)` and `StructuredOutputModel.FromJsonElement<T>` no longer copy the element to a string. For an element with invalid UTF-8, they now throw `JsonException`, not `InvalidOperationException`. They do not throw when `T` has no property for that value, or when that property keeps it as raw JSON (`JsonElement`, `object` or extension data). Reading such a value as a string later throws `InvalidOperationException`.

* **helpers:** allocate less memory for refusal fallback requests with large images and PDFs

  Request bodies that `BetaRefusalFallbackHandler` rewrites no longer escape `+`, `<`, `>`, `&`, `'`, backticks or most non-ASCII text as `\uXXXX`. The JSON means the same.


### Chores

* **api:** remove retired Claude Mythos Preview model
* **docs:** add deprecation messages to deprecated fields
* **docs:** clarify what the Analytics file count includes
* **docs:** clarify when a plugin's skill name is already taken
* **docs:** drop workspace removal advice from telemetry destinations
* **docs:** say that Managed Agents keeps queued messages after an error
* **internal:** build each request before sending it
* **internal:** give each page a function that gets the next page


### Documentation

* **api:** list the supported order_by values for the analytics endpoints
* **api:** name the action that a compliance review case records
* **api:** say what to check when storage_not_ready lasts
* name the current permission for detaching External Storage

## [13.18.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.17.0...Anthropic-v13.18.0) (2026-12-07)

### Features

* **api:** add plugin_id to organization skills analytics
* **api:** add policy attestations and eligibility lists to beta user profiles

  The beta user profiles resource no longer sends a beta value by default and has the same fields as the generally available resource, plus policy_attestations. It keeps the enrollment URL method.

  Added: policy_attestations, eligibility list methods (list, retrieve, download), programs, enforcement_status, enforcement_actions and a filter on enforcement status when listing.

  Removed: trust_grants and its type, external_id and external_user_onboarded_at. Use programs, external_user_details.reference_id and external_user_details.onboarded_at.

  To read or write policy_attestations, pass the beta value platform-efs-attestation-2026-11-05. Each value is an object, or null to withdraw it. The eligibility list methods send that beta value themselves. Passing user-profiles-2026-08-18 or user-profiles-2026-09-04 returns that older format, which these types do not describe.

* **api:** add storage_capacity_reached error code on workspaces
* **api:** add typed errors for the eligibility list methods
* **api:** add user_profile_ids filter to list workspaces


### Bug Fixes

* **client:** hide sensitive values in ToString()

  A property that the API marks as sensitive now prints `REDACTED` in `ToString()`. Read its value from the property.

* **client:** raise the connection error when a download loses its connection

  Reading a response's body now raises `AnthropicIOException` when the connection drops, where it raised `HttpIOException` or `HttpRequestException`. An error response whose body is cut off raises the exception for its status.

* **credentials:** raise the connection error when a token request loses its connection

  A token request for workload identity or a saved login now raises `AnthropicIOException` when its connection fails, where it raised `WorkloadIdentityException`. Code that catches `WorkloadIdentityException` for a failed connection should catch `AnthropicIOException` instead. A client call now retries a token request that fails this way, up to `MaxRetries`.

* **deps:** require System.Text.Json 10.0.13

  An app that pins System.Text.Json below 10.0.13 gets build error NU1605 until it raises the pin.

* **pagination:** auto-paging continues past an empty page while last_id is set
* **tools:** don't run tools for a turn that the caller takes over

  When you call `SetParams()` or `PushMessages()` while handling a message, the beta tool runner no longer runs that message's tool calls.


### Performance Improvements

* **client:** speed up deserialization of unions

  Unions now read their JSON the way models already do.
  If you deserialize a union with your own `JsonSerializerOptions`, `AllowDuplicateProperties = false` no longer rejects a repeated property name inside the union, and a custom `JsonConverter<JsonElement>` is no longer consulted for the union's value.
  Reads through the client are unaffected.


### Chores

* **docs:** clarify that a service account's roles limit its org:admin token
* **docs:** clarify when a user profile can be deleted
* **docs:** correct the availability note on the project usage endpoint
* **docs:** reword Claude Code managed settings descriptions
* **docs:** update telemetry destination descriptions


### Documentation

* **api:** say which user a compliance review item's actor names

## [13.17.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.16.0...Anthropic-v13.17.0) (2026-12-03)

### Features

* **api:** add the beta analytics list of projects in the new projects experience
* **api:** add the organization_url_fetch_disabled error code


### Bug Fixes

* **client:** don't blame the connection when an upload stream can't be read
* **client:** name the host and the cause in connection error messages
* **client:** percent-encode query strings with uppercase hex digits

  The raw URL and the `url.query` and `url.full` span attributes change case: `%5b` becomes `%5B`. Decoded values stay the same.

* **client:** return null when a null enum converts to a nullable enum type
* **client:** throw when a null number or boolean enum converts to its raw value
* **client:** use the API's error message, not the whole response body, as the error message
* **streaming:** raise the connection error when a JSONL stream's connection drops

  A connection that drops while a JSONL stream such as message batch results is read used to end the iteration with .NET's own `System.IO.IOException`, which is an `HttpIOException` on .NET 8 and later.
  The iteration now ends with `AnthropicIOException`, after the complete lines that arrived, and the original exception is at the end of its `InnerException` chain, inside an `HttpRequestException`.
  Code that catches `IOException` around such a stream should catch `AnthropicIOException` instead.
  The request is not sent again.

* **streaming:** raise the connection error when a stream's connection drops

  A connection that drops while a stream is read used to end the iteration with .NET's own `System.IO.IOException`, which is an `HttpIOException` on .NET 8 and later.
  The iteration now ends with `AnthropicIOException`, and the original exception is at the end of its `InnerException` chain, inside an `HttpRequestException`.
  Code that catches `IOException` around a stream should catch `AnthropicIOException` instead.
  The request is not sent again.


### Performance Improvements

* **client:** speed up deserialization of large responses
* **client:** use less memory and time to build requests
* **helpers:** parse structured output text once in `Parsed()`


### Chores

* **docs:** clarify what a federation rule's match must contain


### Documentation

* **api:** clarify that max_tokens applies to each model call
* **api:** clarify when SCIM-provisioned RBAC groups can be changed
* **api:** say to retry storage_not_ready in a minute

## [13.16.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.15.0...Anthropic-v13.16.0) (2026-12-01)

### Features

* **api:** add support for Claude Managed Agents on Amazon Bedrock
* **api:** add the storage_not_ready error code

## [13.15.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.14.0...Anthropic-v13.15.0) (2026-11-30)

### Features

* **api:** add api_key_requester_unconfirmed error code to the Admin API
* **api:** add error codes for cost report size limits
* **api:** add the user_profile_cleared error code to workspace updates


### Bug Fixes

* **client:** let threads build requests from the same messages at once


### Chores

* **api:** remove retired Claude Sonnet 4.5 models
* **docs:** clarify which speed needs the fast mode beta header
* **docs:** explain the compliance review policy category values

## [13.14.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.13.0...Anthropic-v13.14.0) (2026-11-24)

### Features

* **api:** add Google-managed data controls for Google Cloud projects
* **api:** add Google-managed data controls for user profiles
* **api:** add support for compliance review cases, notices, and items


### Chores

* **docs:** name both causes of the tool use limit error

## [13.13.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.12.0...Anthropic-v13.13.0) (2026-11-23)

### Features

* **api:** add an error code to Message Batches creation
* **api:** add External Storage to the Admin API beta
* **api:** add webhook events for external storage failure and recovery


### Bug Fixes

* **api:** use 64-bit integers for Managed Agents usage token counts
* **client:** pick the right union variant when it holds unknown values


### Chores

* **api:** mark Claude Opus 4.5 as deprecated (end-of-life January 22, 2027)
* **docs:** clarify when plugin archive downloads are recorded and who gave a share
* **docs:** correct organization-type notes in usage and cost reports
* **docs:** describe the user profile endpoints and link to the guide


### Documentation

* **api:** shorten the human_review description


### Refactors

* **client:** move the retry customizations into RetryingExecutor

## [13.12.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.11.0...Anthropic-v13.12.0) (2026-11-20)

### Features

* **api:** add the image_dimensions_too_large error code


### Bug Fixes

* **client:** keep enum member numbers stable across versions

  Enum members keep the numbers they had in 13.11.0. Recompile any library that was built against 13.10.0 or earlier.

* **client:** send one user profile ID when the request and the client both set one

  A user profile ID set on a request and another set in the client's `ExtraHeaders` were both sent, as `anthropic-user-profile-id: a, b`. The request's ID is now sent alone, as `anthropic-workspace-id` already was.


### Chores

* **docs:** clarify billing_policy in batches and two billing errors

## [13.11.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.10.0...Anthropic-v13.11.0) (2026-11-19)

### Features

* **api:** add Claude Code managed settings to the Admin API
* **api:** add the sandbox_egress_restricted error to Admin API plugin methods
* **client:** throw if a library was built against another major version

  After you upgrade, building a client throws `AnthropicException` if your app has a library that was compiled against a different major version of `Anthropic`. Such a library can misbehave without an error. Upgrade the library or rebuild it. To turn off the check, call `AppContext.SetSwitch("Anthropic.CheckAssemblyVersionCompatibility", false)` before you build a client.


### Chores

* **docs:** explain how the input-token rate limit types differ
* **docs:** name Claude Security in the usage and cost report descriptions
* **docs:** note that a Google Cloud external key's provider and key_name can't be changed
* **internal:** add this repository's review rules

## [13.10.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.9.0...Anthropic-v13.10.0) (2026-11-17)

### Features

* **api:** add beta support for the billing_policy request parameter
* **api:** add contract_spend_limit_reached error code to messages
* **api:** add error codes for linked billing refusals
* **api:** add the user_profile_billing_not_authorized error code
* **api:** add webhook events for external key failure and recovery


### Bug Fixes

* **client:** encode spaces in query strings as %20

  The AWS SigV4 signature of a request now matches its query string when a parameter contains a space.


### Performance Improvements

* **client:** allocate less memory for large image and PDF requests

  Request bodies no longer escape `+`, `<`, `>`, `&`, `'`, backticks or most non-ASCII text as `\uXXXX`. A body that the SDK rewrites stays escaped: requests through `AnthropicVertexClient` and `AnthropicBedrockClient`, and some requests through `AnthropicBedrockMantleClient` and `BetaRefusalFallbackHandler`. The JSON means the same, but custom HTTP handlers now see non-ASCII UTF-8 bytes. The raw JSON text that models and unions keep (`GetRawText()`) changes in the same way; `ToString()` does not.

* **client:** allocate less memory to send each JSON request

  Custom HTTP handlers now see the request body as `ByteArrayContent`, not `StringContent`. The bytes and headers are the same.


### Chores

* **docs:** clarify which AWS KMS keys a workspace can use on Claude Platform on AWS
* **docs:** clarify which credential work get, update and list accept
* **docs:** clarify which uploads a plugin pin holds back
* **docs:** note that a plugin scan's reason also covers errored scans

  `content_scan.reason` on an errored scan now says why there is no verdict. It is not a security finding, so code that treats any `reason` as a concern should also check `status`.

## [13.9.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.8.0...Anthropic-v13.9.0) (2026-11-16)

### Features

* **api:** add source and error codes to the RBAC Role read endpoints
* **api:** add Update Bundle, which sets a Claude Tag Bundle's instructions, and return instructions on Bundle


### Bug Fixes

* **credentials:** refuse credentials files that group or others can write


### Chores

* **api:** deprecate old beta header values

  The API still accepts these values, but a later release removes them from the SDKs. Delete `prompt-caching-2024-07-31`, `pdfs-2024-09-25`, `token-counting-2024-11-01`, `token-efficient-tools-2025-02-19`, `extended-cache-ttl-2025-04-11`, `cache-diagnosis-2026-04-07` and `ce-user-management-2026-07-13` from your requests. `files-api-2025-04-14` and `skills-2025-10-02` select the beta response shapes, so follow the Files API and Skills migration guides before you delete them.

  In C#, the `AnthropicBeta` enum's members have new numbers, so code compiled against an earlier SDK version sends a different beta value, with no error, until you rebuild it.

* **api:** stop sending an old beta header on batch requests

  `beta.messages.batches` no longer sends `message-batches-2024-09-24`, which the API doesn't need. If your client sets a default `anthropic-beta` header, these requests now send it, where in some SDKs the old value replaced it. The API still accepts the old value. If you set it yourself, delete it: a later release removes it from the SDKs.

* **docs:** clarify data_refreshed_at on usage and cost reports
* **docs:** clarify when the auto permission policy denies a tool call
* **docs:** clarify which workspaces an external key can be attached to
* **docs:** recommend multiagent_20261001 over the coordinator type
* **docs:** remove note that a page of plugin shares may be short
* **docs:** say when organization_id is required on plugin reads
* **internal:** add a base class for wrappers of grouping services

## [13.8.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.7.0...Anthropic-v13.8.0) (2026-11-10)

### Features

* **api:** add Claude Tag metrics to the analytics summaries and users reports
* **api:** add reply_mode to Claude Tag Slack channel settings


### Chores

* **docs:** clarify display_name for RBAC Roles created by Anthropic
* **docs:** clarify plugin delete and skill name conflict descriptions
* **docs:** clarify when to omit user_profile_id on external keys
* **docs:** note that a page of plugin shares may be short or empty
* **docs:** note that Claude Tag settings accept self-hosted runner pools
* **docs:** update model descriptions

## [13.7.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.6.0...Anthropic-v13.7.0) (2026-11-09)

### Features

* **api:** accept user_profile.program_status_updated on organization webhook endpoints
* **api:** add claude-fable-5-2 and claude-mythos-5-2
* **api:** add parent organization filtering and grouping to the usage and cost reports
* **api:** add the sandbox_egress_restricted error to Admin API write methods
* **api:** add the user_profile.program_status_updated webhook event


### Bug Fixes

* **api:** type the per-user analytics report actor as a union
* **client:** return null when an API error has no InnerException
* **meai:** send the output format for a JSON schema with no required array


### Chores

* **api:** remove some error detail types and update descriptions
* **docs:** say when a work heartbeat does not compare its value
* **docs:** update model descriptions
* **internal:** read OpenTelemetry span attributes from generated tables


### Refactors

* **client:** move the retry loop into an internal RetryingExecutor

## [13.6.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.5.0...Anthropic-v13.6.0) (2026-11-05)

### Features

* **api:** add error code for ramp limit errors
* **api:** add error codes for External Key validation failures
* **api:** add support for signing organization members out everywhere


### Bug Fixes

* **client:** return null when a null enum converts to its raw value


### Chores

* **docs:** describe the type and message of API errors


### Documentation

* **client:** describe the type, message, code and details of API errors
* **client:** list each method's errors without their descriptions

## [13.5.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.4.0...Anthropic-v13.5.0) (2026-11-04)

### Features

* **api:** add error details types and new error type values
* **api:** add ids filter to list workspaces
* **client:** add exception classes for HTTP statuses and API error codes, and Body, Type, ApiMessage, ErrorCode and Details on AnthropicServiceException
* **client:** add RequestID and WorkspaceID to AnthropicApiException


### Bug Fixes

* **api:** move some error details types to the resource they describe
* **client:** send ; raw in path parameters and reject ";x" and "..;x"
* **client:** stop percent-encoding @ + & : ! $ ' ( ) * , = in path parameters
* **meai:** report thinking tokens in usage details


### Chores

* **docs:** clarify plugin reach values
* **docs:** clarify plugin version description and plugin reach
* **docs:** clarify plugin version description length
* **docs:** clarify some API field descriptions
* **docs:** clarify three error descriptions
* **docs:** clarify which blocks to send back around a fallback block
* **docs:** correct Claude Tag direct message notes in usage reports
* **docs:** reword Dream and RBAC role permission descriptions
* **docs:** update the telemetry destination headers description
* **docs:** use the Claude Platform name in analytics filter docs
* **internal:** share how exception members read the error body


### Documentation

* **api:** show each field's own description for `speed`

## [13.4.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.3.0...Anthropic-v13.4.0) (2026-11-02)

### Features

* **api:** add GA methods for analytics, spend limits and RBAC
* **api:** add named beta types for unified metrics and RBAC delete responses
* **api:** add shared analytics order and increase request actor types
* **api:** add tool_use_limit_reached_error and compaction_limit_reached_error session error types
* **api:** add types for analytics group_by and spend limit period filters
* **api:** add user_profile_id to External Keys and Workspaces

### Documentation

* **examples:** use current model IDs

### Bug Fixes

* **api:** make spend_limit nullable in the spend limit increase request approve response
* **api:** require always-sent analytics fields and drop the unused project product field
* **client:** throw the API exception for the status, not `InvalidOperationException`, when an error response or a stream's `error` event is JSON but not the expected object
* **client:** add missing ConfigureAwait(false) in Paginate


### Chores

* **docs:** clarify the Slack channel id description
* **docs:** clarify what disabling the Compliance API stops
* **docs:** clarify what the capability_access_all role action grants
* **docs:** link Dreams model fields to the supported models section
* **internal:** let releases set the version of Anthropic.Mcp


### Documentation

* add a description to the AnthropicBeta type

## [13.3.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.2.1...Anthropic-v13.3.0) (2026-10-23)

### Features

* **api:** add Claude Tag endpoints for Claude Enterprise organizations


### Bug Fixes

* **client:** link the long-request error message to the SDK documentation

### Chores

* **client:** stop sending query params hardcoded in endpoint paths
* **docs:** improve the descriptions of the code execution tool and its encrypted results
* **docs:** reword work queue, skill and external key descriptions
* **docs:** update descriptions of the per-user usage and cost reports
* **internal:** stop expecting the beta query param in tests


### Documentation

* update the README and the example request

## [13.2.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.2.0...Anthropic-v13.2.1) (2026-10-23)

### Chores

* **internal:** carry endpoint path query params to the request layer
* **internal:** read the beta route qualifier instead of the `beta=true` query

## [13.2.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.1.1...Anthropic-v13.2.0) (2026-10-23)

### Features

* **api:** add support for message threads
* **api:** add usage and cost reports by dimension, mark older reports legacy

### Bug Fixes

* **tools:** restore the released tool runner behavior when the caller changes its state
* **tools:** throw again when a stream of the tool runner is not read to its end

### Chores

* **docs:** fix usage and cost report examples and ending_at docs

## [13.1.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.1.0...Anthropic-v13.1.1) (2026-10-22)

### Chores

* **docs:** clarify plugin content scan and validation descriptions
* **docs:** clarify plugin served_version_pinned and updated_at
* **docs:** rate limit model lists vary by organization and workspace

## [13.1.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v13.0.0...Anthropic-v13.1.0) (2026-10-21)

### Features

* **api:** add enforcement status, actions and filter to user profiles

## [13.0.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.60.0...Anthropic-v13.0.0) (2026-10-21)

### ⚠ BREAKING CHANGES

* **api:** add support for new API version 2026-10-21

### Features

* **api:** add a workspace_id filter and the usage_tier scope type to list spend limits
* **api:** add support for new API version 2026-10-21


### Documentation

* **api:** remove outdated system role note from messages description

## [12.60.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.59.0...Anthropic-v12.60.0) (2026-10-20)

### Features

* **api:** add org webhook endpoints and user profile enforcement events

## [12.59.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.58.0...Anthropic-v12.59.0) (2026-10-20)

### Features

* **api:** add data_refreshed_at and has_more to analytics report pages
* **api:** add workspace rate-limit updates to the Admin API
* **api:** make User Profiles generally available
* **client:** yield server-sent events with unrecognized event names


### Chores

* **docs:** add credential expiry descriptions to the Managed Agents API reference
* **docs:** add Messages API request descriptions
* **docs:** correct plugin manifest_version and reach descriptions
* **docs:** improve Managed Agents memory store descriptions
* **docs:** improve Managed Agents vault and credential descriptions

## [12.58.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.57.0...Anthropic-v12.58.0) (2026-10-15)

### Features

* **api:** add between_tools to thinking types in model capabilities
* **api:** add the speed parameter and usage.speed to Messages


### Chores

* **docs:** describe headers on Managed Agents and telemetry endpoints


### Documentation

* **api:** note that some models need a beta header to use speed

## [12.57.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.56.0...Anthropic-v12.57.0) (2026-10-14)

### Features

* **api:** return a Console organization's usage-tier spend cap as a read-only spend limit

## [12.56.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.55.0...Anthropic-v12.56.0) (2026-10-14)

### Features

* **api:** add execution_identity to Managed Agents agents
* **api:** add organization_type_not_supported error to spend limit lists
* **api:** add telemetry destination test endpoint
* **api:** add telemetry destinations to the Admin API
* **client:** add native support for OpenTelemetry tracing

  To get the SDK's spans, add the `com.anthropic.sdk.csharp*` source to your tracer provider. To disable, initialize the client with `OpenTelemetry = false` or set `ANTHROPIC_OPEN_TELEMETRY=false`. Learn more in the [documentation](https://platform.claude.com/docs/en/manage-claude/opentelemetry/sdk).

* **client:** `Aggregate()` and `CollectAsync` now return when the response body ends, not at `message_stop`


### Bug Fixes

* **api:** rename telemetry destination test response model
* **client:** don't follow redirects on token requests
* **client:** leave the trace context headers unsigned with released `Anthropic.Aws` and `Anthropic.Bedrock` packages too


### Chores

* **docs:** correct prefill, thinking, fallback and model descriptions
* **docs:** document the scope required to assign the managed role
* **docs:** update model examples
* **internal:** observe the redirecting test server's task


### Documentation

* **api:** clarify when custom tool results can be sent
* **api:** say is_enabled is always true for user spend limits

## [12.55.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.54.1...Anthropic-v12.55.0) (2026-10-09)

### Features

* **api:** add types for the Chat and Cowork unified analytics metrics
* **api:** add workflows, multiagent configuration and thread status filtering to Managed Agents

## [12.54.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.54.0...Anthropic-v12.54.1) (2026-10-08)

### Bug Fixes

* **client:** throw before sending a request with an empty path parameter


### Chores

* **docs:** note that listing Claude Console spend limits is in early access

## 12.54.0 (2026-10-07)

Full Changelog: [Anthropic-v12.53.0...Anthropic-v12.54.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.53.0...Anthropic-v12.54.0)

### Features

* **api:** add claude-haiku-5-5 and typed computer and browser toolset tool calls ([bca56de](https://github.com/anthropics/anthropic-sdk-csharp/commit/bca56de999f39d664e9fc84673adcb8f7a2d0803))
* **api:** add disabled to thinking types in model capabilities ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))
* **api:** add display_name to RBAC roles and deprecate name ([d2f6d96](https://github.com/anthropics/anthropic-sdk-csharp/commit/d2f6d961e1fed1864d35801846a058a8e07170eb))
* **api:** add include_default parameter to list workspaces ([502f752](https://github.com/anthropics/anthropic-sdk-csharp/commit/502f752d7c006552fbe51e4cb9fcb1c9c59efb25))
* **api:** add lifecycle stage fields and filter to /v1/models ([05c792c](https://github.com/anthropics/anthropic-sdk-csharp/commit/05c792c03b8e590866145303fe502538583ffa57))
* **api:** add line to model objects ([df91307](https://github.com/anthropics/anthropic-sdk-csharp/commit/df9130728f66cd7f0662f71eea7d5d04eaf13f3a))
* **api:** add url_sources to the Managed Agents web_fetch tool config ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))
* **api:** add web search and code execution support to model capabilities ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))
* **client:** add union accessors for list properties shared by variants ([a19f2a5](https://github.com/anthropics/anthropic-sdk-csharp/commit/a19f2a54eace7522ccab81d8a6de2402c0d59991))


### Bug Fixes

* **api:** send the beta header by default when listing spend limits ([ec16f74](https://github.com/anthropics/anthropic-sdk-csharp/commit/ec16f74b981337286cc0ae99019f57b531e6fd18))
* **client:** return null when a nullable response body is null ([5122a30](https://github.com/anthropics/anthropic-sdk-csharp/commit/5122a3058bb43a73c929d7b2da5756e45b754f6f))
* **client:** send array header params as a single comma-separated header ([bac1eb7](https://github.com/anthropics/anthropic-sdk-csharp/commit/bac1eb753349aa4caa59a8e205678a56e1b99d13))
* **client:** send default and caller-provided array header values in a single header ([5020471](https://github.com/anthropics/anthropic-sdk-csharp/commit/502047174ecd2ab059980b3fedd9156feb532b4c))
* **client:** send numbers inside query and header array params ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))
* **client:** unset optional properties assigned null in with expressions ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))
* **tests:** read the hosted tools beta header as a comma-separated value ([#270](https://github.com/anthropics/anthropic-sdk-csharp/issues/270)) ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))


### Performance Improvements

* **client:** allocate less memory per model and params object ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))


### Chores

* **api:** mark the Text Completions API as deprecated ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))
* **docs:** correct example groups in rate limit list description ([74bde4d](https://github.com/anthropics/anthropic-sdk-csharp/commit/74bde4d194ae25e17fca08a824e69e964977ff8f))
* **docs:** correct when usage and cost report data becomes final ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))
* **docs:** describe a federation rule's target by its type ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))
* **docs:** fix example IDs in sessions, agents and vault credentials ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))
* **docs:** update Managed Agents multiagent and thread descriptions ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))
* **docs:** update the activity summaries endpoint description ([f8b02c9](https://github.com/anthropics/anthropic-sdk-csharp/commit/f8b02c983f2df564f97b2562b3cc29d1efb10ed6))
* **docs:** update the description of the Model line field ([7b99cc0](https://github.com/anthropics/anthropic-sdk-csharp/commit/7b99cc08c056ced597b1b69f44bf66d57dc5ab61))
* **internal:** add REVIEW.md with review instructions ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))
* **internal:** set the API key in a generated retry test ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))
* **tests:** remove redundant union constructors from examples and tests ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))
* **tests:** run the multi-client service tests ([#269](https://github.com/anthropics/anthropic-sdk-csharp/issues/269)) ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))


### Documentation

* **api:** state the agent tools limit as 256 ([e311735](https://github.com/anthropics/anthropic-sdk-csharp/commit/e311735bebf5f977dd20b92eb3ef1069387c408c))
* remove a stray "&gt;" from doc comments of union enum variants ([ced04c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/ced04c899972e41217b9d7044fa78749d8f96076))

## 12.53.0 (2026-09-30)

Full Changelog: [Anthropic-v12.52.0...Anthropic-v12.53.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.52.0...Anthropic-v12.53.0)

### Features

* **api:** add list spend limits endpoint ([a56d638](https://github.com/anthropics/anthropic-sdk-csharp/commit/a56d638ac15490492242e6b8c46ce1e9bb12df11))


### Chores

* **api:** mark Claude Sonnet 4.5 as deprecated (end-of-life November 30, 2026) ([ad62506](https://github.com/anthropics/anthropic-sdk-csharp/commit/ad625066f996ce1009aa57484ed2ed21c9b7d39d))

## 12.52.0 (2026-09-30)

Full Changelog: [Anthropic-v12.51.0...Anthropic-v12.52.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.51.0...Anthropic-v12.52.0)

### Features

* **api:** add a refusal stop reason and stop_details to Managed Agents session idle events ([de3c72d](https://github.com/anthropics/anthropic-sdk-csharp/commit/de3c72d786e12dd3ae99e87173ecbe5db6d027cd))
* **api:** add Claude Enterprise analytics, spend limits, and RBAC groups and roles to the Admin API ([35e80fc](https://github.com/anthropics/anthropic-sdk-csharp/commit/35e80fc97a39da48ba7b69bf3f5a385f210da0fd))
* **api:** add per-user usage and cost reports to the Admin API analytics ([69db0bf](https://github.com/anthropics/anthropic-sdk-csharp/commit/69db0bf35c3943d38524892466f22eaeac1e0955))
* **api:** add Plugins and Plugin Marketplaces to the Admin API ([2831b38](https://github.com/anthropics/anthropic-sdk-csharp/commit/2831b3809b404076b0a3f75cfaa2cc7db6ec829b))
* **api:** add repository error types to Managed Agents session errors ([a3a6a94](https://github.com/anthropics/anthropic-sdk-csharp/commit/a3a6a940ceeb9cd045c57ee96355fcdc599425d3))
* **api:** allow removing a plugin's org-wide installation setting ([8585c41](https://github.com/anthropics/anthropic-sdk-csharp/commit/8585c41b3fb702ca55430d9bffd058629661de13))
* **api:** MCP tunnels beta: add read-only `transport` object to Tunnel and return the one-time relay `token` in the create response ([4c36f08](https://github.com/anthropics/anthropic-sdk-csharp/commit/4c36f087ccd051f533008918e4ddd6898b139273))
* **api:** Organization API endpoints are now GA ([2804c98](https://github.com/anthropics/anthropic-sdk-csharp/commit/2804c984a0cafaa665d6c966f2589426fafe0201))


### Bug Fixes

* **api:** make memory store description, metadata, archived_at required ([24bc644](https://github.com/anthropics/anthropic-sdk-csharp/commit/24bc6445d0eebfb293fbf1f97b7045d52bd5ec8e))
* **api:** type admin plugin preference and marketplace fields as enums ([5243b91](https://github.com/anthropics/anthropic-sdk-csharp/commit/5243b910eb815e89ceca61bc37dd6ce664c0e706))
* **pagination:** auto-paging continues past an empty page while next_page is set ([9eaba95](https://github.com/anthropics/anthropic-sdk-csharp/commit/9eaba95eddb7347898a880cab915da1061d68bfb))


### Chores

* **api:** update MCP Tunnels types and descriptions ([b930975](https://github.com/anthropics/anthropic-sdk-csharp/commit/b9309758ab65bb6abdf5675c052ca55095d708c7))
* **docs:** remove placeholder enum descriptions ([b061143](https://github.com/anthropics/anthropic-sdk-csharp/commit/b061143e90a696112e70c5b8763a60cd522832ee))

## 12.51.0 (2026-09-28)

Full Changelog: [Anthropic-v12.50.0...Anthropic-v12.51.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.50.0...Anthropic-v12.51.0)

### Features

* **api:** add between_tools thinking type ([7cb59af](https://github.com/anthropics/anthropic-sdk-csharp/commit/7cb59af6e4ed43f9c812a8d3c87e720d46ee5fdd))
* **api:** add claude-sonnet-5-5 ([26ad891](https://github.com/anthropics/anthropic-sdk-csharp/commit/26ad89180b5c383fc8a28b65faf33aec97956433))
* **api:** add include_inherited and source to workspace rate limits ([bc781fc](https://github.com/anthropics/anthropic-sdk-csharp/commit/bc781fc9a8f202078416d2a92a159277de3ecebc))
* **api:** add typed event type values to the Managed Agents events list filter ([51c641e](https://github.com/anthropics/anthropic-sdk-csharp/commit/51c641e9bb68784bf9d732b060725efba268cd44))
* **api:** cache diagnostics GA — diagnostics on Message / MessageCreateParams ([005a47e](https://github.com/anthropics/anthropic-sdk-csharp/commit/005a47e033edeb8cb396a9ff635c08f8fd34876d))


### Bug Fixes

* **client:** accept an empty file name on file uploads ([70f0773](https://github.com/anthropics/anthropic-sdk-csharp/commit/70f07736fa38f88e8c343213ad9b7190a4379973))
* **client:** send multipart filenames as raw UTF-8 instead of RFC 2047/filename* ([5c42233](https://github.com/anthropics/anthropic-sdk-csharp/commit/5c42233f2df3e3743c1c00029f98e6dbd0dc0fb6))
* **helpers:** degrade between_tools thinking to disabled on fallback hops ([#259](https://github.com/anthropics/anthropic-sdk-csharp/issues/259)) ([f7f51b5](https://github.com/anthropics/anthropic-sdk-csharp/commit/f7f51b5d42c9aeb3d85024318d6b637494484e07))


### Chores

* **api:** deprecate the betas param on GA models and completions methods ([0d9b5bc](https://github.com/anthropics/anthropic-sdk-csharp/commit/0d9b5bc8a320889f1a9fd83383d6b9e272969ad9))
* **docs:** clarify that stream: true returns the raw event stream ([270aafd](https://github.com/anthropics/anthropic-sdk-csharp/commit/270aafdec8fe32d8f2ad8fca8efca20bac489463))
* **docs:** make Managed Agents actor descriptions resource-neutral ([ef5b868](https://github.com/anthropics/anthropic-sdk-csharp/commit/ef5b868a573457dddf699763076b95b28b63dfcd))
* **docs:** restore the research-preview notice on the Dream type ([5a5afae](https://github.com/anthropics/anthropic-sdk-csharp/commit/5a5afae313c8d541d70c3b2a6c2a26455d1ab9ad))


### Documentation

* **api:** prefer each field's own description over its shared type's ([20145a2](https://github.com/anthropics/anthropic-sdk-csharp/commit/20145a2e10454b91b18d13dc0e6f5f01f6ca90ed))

## 12.50.0 (2026-09-22)

Full Changelog: [Anthropic-v12.49.0...Anthropic-v12.50.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.49.0...Anthropic-v12.50.0)

### Features

* **api:** add support for claude-opus-5-5, inline tool definitions and MCP tool-list pinning (beta) ([f9c7c55](https://github.com/anthropics/anthropic-sdk-csharp/commit/f9c7c553b3e2c751892a4f1289d3da7097a77b96))


### Bug Fixes

* **api:** share one evaluated_permission enum across Managed Agents events ([783d859](https://github.com/anthropics/anthropic-sdk-csharp/commit/783d85902f02ca3310b3dd36fe93a7de00539c76))
* **tools:** AddTools takes effect straight away ([#250](https://github.com/anthropics/anthropic-sdk-csharp/issues/250)) ([ec16fde](https://github.com/anthropics/anthropic-sdk-csharp/commit/ec16fdeed473d69a119ef50336ce1c80ce999786))
* **tools:** leave reply-only params off the tool runner's compaction request ([#249](https://github.com/anthropics/anthropic-sdk-csharp/issues/249)) ([bd1483f](https://github.com/anthropics/anthropic-sdk-csharp/commit/bd1483f04861ce9c0c35b704d6b2d1fad3445dfc))


### Chores

* **docs:** add descriptions to the Dreams API reference ([5a28b92](https://github.com/anthropics/anthropic-sdk-csharp/commit/5a28b925987f0dda88cba8254b5ee2eb2abfc5e8))
* **docs:** add descriptions to the User Profiles API reference ([5a28b92](https://github.com/anthropics/anthropic-sdk-csharp/commit/5a28b925987f0dda88cba8254b5ee2eb2abfc5e8))
* **docs:** add memory store descriptions to the Managed Agents API reference ([5a28b92](https://github.com/anthropics/anthropic-sdk-csharp/commit/5a28b925987f0dda88cba8254b5ee2eb2abfc5e8))
* **docs:** improve descriptions in the Dreams API reference ([63d26f3](https://github.com/anthropics/anthropic-sdk-csharp/commit/63d26f3e891fc57b7a9ae6b596cf42f06795acf2))
* **docs:** remove placeholder parameter descriptions ([17905a0](https://github.com/anthropics/anthropic-sdk-csharp/commit/17905a0f319d97cbf5fe219fd25427a567dce400))
* **docs:** simplify the session thread agent type description ([be046f0](https://github.com/anthropics/anthropic-sdk-csharp/commit/be046f04733f26745bf521b51d20c5cb98065b4d))
* **docs:** update diagnostics field descriptions on beta messages ([a521395](https://github.com/anthropics/anthropic-sdk-csharp/commit/a5213954db41037d7c0234a31921bf3bfaa38bfe))


### Documentation

* add path and header parameter descriptions ([dfa3f27](https://github.com/anthropics/anthropic-sdk-csharp/commit/dfa3f2758b37e716bcdb38608e124c234e776683))

## 12.49.0 (2026-09-18)

Full Changelog: [Anthropic-v12.48.0...Anthropic-v12.49.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.48.0...Anthropic-v12.49.0)

### Features

* **api:** add group with display_name to rate limits, deprecate group_type ([05fd63c](https://github.com/anthropics/anthropic-sdk-csharp/commit/05fd63cfa6ac3a9f8dde84bc24b7682fae2de199))
* **tools:** add CompactBeforeNextTurn() to the tool runner ([#239](https://github.com/anthropics/anthropic-sdk-csharp/issues/239)) ([61cbe8b](https://github.com/anthropics/anthropic-sdk-csharp/commit/61cbe8b9b0b32e3a1f8342da3a4fef1fb5c1440f))


### Bug Fixes

* **client:** don't replay a stream upload on the 401 token-refresh retry ([#240](https://github.com/anthropics/anthropic-sdk-csharp/issues/240)) ([2617360](https://github.com/anthropics/anthropic-sdk-csharp/commit/26173606cc35caf987a26ba5273d75e29df115b0))
* **client:** join multiple anthropic-beta values with a comma and no space ([#237](https://github.com/anthropics/anthropic-sdk-csharp/issues/237)) ([5e47840](https://github.com/anthropics/anthropic-sdk-csharp/commit/5e47840dbc37598481cf86fd0720969ea4887690))
* **client:** retry file uploads given as bytes; send stream uploads once ([6e4229e](https://github.com/anthropics/anthropic-sdk-csharp/commit/6e4229ed833485f0b41231584049d6288d0870d7))
* **helpers:** keep absent encrypted_content out of streamed compaction blocks ([#242](https://github.com/anthropics/anthropic-sdk-csharp/issues/242)) ([716475c](https://github.com/anthropics/anthropic-sdk-csharp/commit/716475ca4e95a2448feefc96992e97dc230ce524))
* **meai:** honour RequiredChatToolMode.RequiredFunctionName as tool_choice.tool ([#265](https://github.com/anthropics/anthropic-sdk-csharp/issues/265)) ([dd51ea0](https://github.com/anthropics/anthropic-sdk-csharp/commit/dd51ea06dee67c254bd46117132bf67db5e79058))
* **meai:** keep type-specific keywords on union-typed schema nodes ([#266](https://github.com/anthropics/anthropic-sdk-csharp/issues/266)) ([0cb6328](https://github.com/anthropics/anthropic-sdk-csharp/commit/0cb6328ccfd7307947ebb8a1ce0f03349fcbdd2a))


### Chores

* **docs:** add descriptions for enum values and path parameters ([b30baae](https://github.com/anthropics/anthropic-sdk-csharp/commit/b30baae3d5e5623e1e4081f703395792d10ac94b))
* **docs:** clarify the compaction tool_changes and tool change descriptions ([850c348](https://github.com/anthropics/anthropic-sdk-csharp/commit/850c3481edb43e6728d0add742a1278a9f4913a3))

## 12.48.0 (2026-09-15)

Full Changelog: [Anthropic-v12.47.0...Anthropic-v12.48.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.47.0...Anthropic-v12.48.0)

### Features

* **api:** add auto mode tool permissions for Managed Agents ([0271c76](https://github.com/anthropics/anthropic-sdk-csharp/commit/0271c76f256f140dd9e65191cbaa0e83f46b6af3))
* **api:** add compaction parameter and signed compaction blocks (beta) ([8de3a4e](https://github.com/anthropics/anthropic-sdk-csharp/commit/8de3a4e675460be51a9c9892b44b760fb7d503e6))
* **api:** add enum types for workspace data-residency geo fields ([59cd52e](https://github.com/anthropics/anthropic-sdk-csharp/commit/59cd52ef786013f362d42bbb0c5c18cef8fdc274))
* **api:** add thinking_mismatch_allowed entries to input_transformations (beta) ([854c852](https://github.com/anthropics/anthropic-sdk-csharp/commit/854c8525232e2110346f2d065d08a20f167311ec))
* **api:** add url_sources to the web fetch tool ([136c43d](https://github.com/anthropics/anthropic-sdk-csharp/commit/136c43d40600541172b51d7978effa676fdfccbb))
* **api:** add workspace_id parameter to user profiles methods ([4147e37](https://github.com/anthropics/anthropic-sdk-csharp/commit/4147e376b5d9291b20935b68c0f0de4a1c7401d6))


### Bug Fixes

* **api:** mark usage iteration model as nullable ([0a48821](https://github.com/anthropics/anthropic-sdk-csharp/commit/0a48821d9c67e2700d63c7caba5c6771b5593292))
* **api:** use one input transformation type for message and delta event ([d289654](https://github.com/anthropics/anthropic-sdk-csharp/commit/d2896549ec6be563ca755610208a41bd4a72fd0f))
* **client:** format and parse headers culture-invariantly ([892e6c6](https://github.com/anthropics/anthropic-sdk-csharp/commit/892e6c6c799e5fb6a665ed0d9d59da0bdf391229))
* **client:** honor Retry-After values above 60 seconds ([892e6c6](https://github.com/anthropics/anthropic-sdk-csharp/commit/892e6c6c799e5fb6a665ed0d9d59da0bdf391229))
* **client:** ignore invalid Retry-After values and validate maxRetries ([0271c76](https://github.com/anthropics/anthropic-sdk-csharp/commit/0271c76f256f140dd9e65191cbaa0e83f46b6af3))
* **client:** retry connection errors in the async client and stop blocking in the coroutine retry loop ([0271c76](https://github.com/anthropics/anthropic-sdk-csharp/commit/0271c76f256f140dd9e65191cbaa0e83f46b6af3))
* **client:** retry requests that hit the client-side timeout ([892e6c6](https://github.com/anthropics/anthropic-sdk-csharp/commit/892e6c6c799e5fb6a665ed0d9d59da0bdf391229))


### Chores

* **docs:** clarify that session_thread_id on tool use events is informational ([1650c34](https://github.com/anthropics/anthropic-sdk-csharp/commit/1650c3428fef3e4360148f9c442a5bd987680e24))
* **docs:** correct the compaction beta's parameter descriptions ([d457980](https://github.com/anthropics/anthropic-sdk-csharp/commit/d45798001fdb3be0dcb543fbea886564b0ff5cda))
* **internal:** await the body read in HttpResponse.Deserialize ([0271c76](https://github.com/anthropics/anthropic-sdk-csharp/commit/0271c76f256f140dd9e65191cbaa0e83f46b6af3))


### Documentation

* **api:** clarify usage.iterations entry typing under server-side fallback ([885f75b](https://github.com/anthropics/anthropic-sdk-csharp/commit/885f75b95adda0392464db5e614264a14ee7dd0a))
* **api:** fix typo in temperature deprecation message ([68307ac](https://github.com/anthropics/anthropic-sdk-csharp/commit/68307ac30bd200569e680e88a86e8cb4a656a353))
* stop documenting unions with their first variant's description ([39560d6](https://github.com/anthropics/anthropic-sdk-csharp/commit/39560d64fecb9b19e34b4946642165a08ef21e90))

## 12.47.0 (2026-09-10)

Full Changelog: [Anthropic-v12.46.0...Anthropic-v12.47.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.46.0...Anthropic-v12.47.0)

### Features

* **api:** add auto mode tool permissions for Managed Agents ([3b432a1](https://github.com/anthropics/anthropic-sdk-csharp/commit/3b432a1abbacc921cc729ba58c3a09b4097032e6))
* **api:** add content_too_large web_fetch tool error code ([e6b2b4f](https://github.com/anthropics/anthropic-sdk-csharp/commit/e6b2b4f3319798fac4f173806b0cf4e4263a15b5))
* **api:** add the user-profiles-2026-09-04 beta value and external_user_details to user profiles ([04d3216](https://github.com/anthropics/anthropic-sdk-csharp/commit/04d3216900839cb719c4869f2eba68e9621f82c6))
* **api:** support mounting public GitHub repositories without an authorization_token in Managed Agents sessions ([278104e](https://github.com/anthropics/anthropic-sdk-csharp/commit/278104ea5390d42b5edce64deee75acde6981546))


### Bug Fixes

* **client:** use the default backoff when Retry-After is out of range ([340f7b3](https://github.com/anthropics/anthropic-sdk-csharp/commit/340f7b34b24280873dd5ce6f0afeef7200b37907))


### Chores

* **docs:** correct the environment scope field description ([2ab322d](https://github.com/anthropics/anthropic-sdk-csharp/commit/2ab322d7b10c8645ef940d2d07537c12aff64bca))

## 12.46.0 (2026-09-04)

Full Changelog: [Anthropic-v12.45.0...Anthropic-v12.46.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.45.0...Anthropic-v12.46.0)

### Features

* **api:** add named types for organization compliance settings state ([34af6e4](https://github.com/anthropics/anthropic-sdk-csharp/commit/34af6e41fae05471a082f1da0929325ff97ecd28))
* **api:** add workspace_id request option for multi-workspace credentials ([db8a192](https://github.com/anthropics/anthropic-sdk-csharp/commit/db8a192c18e59e649acdf9651288bbbefb6e27f9))
* **api:** raise Managed Agents vault refresh token limit to 8192 chars ([62290cd](https://github.com/anthropics/anthropic-sdk-csharp/commit/62290cde011d78e89d00f95efdff9f145dcd657f))


### Bug Fixes

* **client:** percent-encode path parameters and reject dot-segment values ([a3a741f](https://github.com/anthropics/anthropic-sdk-csharp/commit/a3a741f88a65988a372778a8d8abf80689b17b50))
* **client:** read union common properties from raw JSON for unknown variants ([6b3e63c](https://github.com/anthropics/anthropic-sdk-csharp/commit/6b3e63c8a1e33afd2449a755e7851644feff83d7))
* **client:** report the tool's own name from AsAITool ([#209](https://github.com/anthropics/anthropic-sdk-csharp/issues/209)) ([38fe4f8](https://github.com/anthropics/anthropic-sdk-csharp/commit/38fe4f809a45d6f7f8a0966ded0ad8d93cd50cf5))


### Chores

* **docs:** fix broken session link in memory version descriptions ([7932aa8](https://github.com/anthropics/anthropic-sdk-csharp/commit/7932aa8b124109f222c1d1d2e6cd1ce1268b2d48))
* **internal:** read formatter versions from one place ([db8a192](https://github.com/anthropics/anthropic-sdk-csharp/commit/db8a192c18e59e649acdf9651288bbbefb6e27f9))

## 12.45.0 (2026-09-01)

Full Changelog: [Anthropic-v12.44.0...Anthropic-v12.45.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.44.0...Anthropic-v12.45.0)

### Features

* **api:** add external_user_onboarded_at to user profiles ([41cc8b1](https://github.com/anthropics/anthropic-sdk-csharp/commit/41cc8b1d7ea7b5af0d161a97de6156437e88c3a9))
* **api:** add support for claude-fable-5-1 and claude-mythos-5-1 ([80e4311](https://github.com/anthropics/anthropic-sdk-csharp/commit/80e4311a07a84cdda2e8eba939061b6e1f7015b8))
* **api:** add support for organization compliance settings in the Admin API ([7b89777](https://github.com/anthropics/anthropic-sdk-csharp/commit/7b89777cae3f4d2412e7afcf157cadb81e94a090))
* **api:** support pagination on organization rate limit list endpoints ([41cc8b1](https://github.com/anthropics/anthropic-sdk-csharp/commit/41cc8b1d7ea7b5af0d161a97de6156437e88c3a9))
* **user_profiles:** sort the user profile list by name with order_by=name ([ddeda3c](https://github.com/anthropics/anthropic-sdk-csharp/commit/ddeda3c5adb0c425fdc68cf02abce137b34d2474))


### Bug Fixes

* **api:** remove unsupported allowed_callers from the toolset entries ([53eaf40](https://github.com/anthropics/anthropic-sdk-csharp/commit/53eaf40403efb26bf042da76f893c4dd69427c89))
* **client:** default BinaryContent.FileName to the file's base name for any FileStream ([59ad939](https://github.com/anthropics/anthropic-sdk-csharp/commit/59ad939dca435b4fed7e9debc65d678e79730dfa))
* **client:** omit trailing newline in API error message for empty bodies ([09d8bdb](https://github.com/anthropics/anthropic-sdk-csharp/commit/09d8bdb3feeb0610758d959160ca68dbcf95d966))


### Chores

* **api:** remove unreleased thinking prefix_mismatched_behavior param ([8b1490d](https://github.com/anthropics/anthropic-sdk-csharp/commit/8b1490d234eb5206666bac499e12ec4840dcce84))
* **api:** remove user profile relationship in favor of access_type ([8b1490d](https://github.com/anthropics/anthropic-sdk-csharp/commit/8b1490d234eb5206666bac499e12ec4840dcce84))
* **docs:** clarify disallowed characters in memory paths ([7e78962](https://github.com/anthropics/anthropic-sdk-csharp/commit/7e789623c08852ac6261aef5eb64c688e447892e))
* **internal:** add browser-stubbed internal/node module and lint rule for Node built-in imports ([41cc8b1](https://github.com/anthropics/anthropic-sdk-csharp/commit/41cc8b1d7ea7b5af0d161a97de6156437e88c3a9))
* **internal:** pin JAVA_HOME for detekt-rules tests and relax UnusedPrivateProperty for tests/examples ([41cc8b1](https://github.com/anthropics/anthropic-sdk-csharp/commit/41cc8b1d7ea7b5af0d161a97de6156437e88c3a9))
* **internal:** read the request id shown in Terraform error diagnostics from the response header ([41cc8b1](https://github.com/anthropics/anthropic-sdk-csharp/commit/41cc8b1d7ea7b5af0d161a97de6156437e88c3a9))
* **internal:** remove discriminator support from PropertyInfo ([7b89777](https://github.com/anthropics/anthropic-sdk-csharp/commit/7b89777cae3f4d2412e7afcf157cadb81e94a090))


### Documentation

* **api:** backtick identifiers in managed-agents API descriptions ([0195119](https://github.com/anthropics/anthropic-sdk-csharp/commit/01951193210f280e9b469aa3beebd1e325166ba9))
* **api:** describe external_key_id and compartment_id behavior on Claude Platform on AWS ([c87d043](https://github.com/anthropics/anthropic-sdk-csharp/commit/c87d043fe4d283b4c7cc84b76e9ecba3dc9677f6))
* **changelog:** detail the beta files/skills GA-shape change ([#254](https://github.com/anthropics/anthropic-sdk-csharp/issues/254)) ([87e59bc](https://github.com/anthropics/anthropic-sdk-csharp/commit/87e59bccda51f2566b49e956c780b64c06f0f938))

## 12.44.0 (2026-08-27)

Full Changelog: [Anthropic-v12.43.0...Anthropic-v12.44.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.43.0...Anthropic-v12.44.0)

### Features

* **api:** beta files/skills namespaces use GA shapes; drop dated beta header pins ([6e61d8f](https://github.com/anthropics/anthropic-sdk-csharp/commit/6e61d8f21991d30dfa1a5b8ded486f107b1b84cc))

  The beta Files and Skills services (`client.Beta.Files`, `client.Beta.Skills`) no longer send the `files-api-2025-04-14` / `skills-2025-10-02` headers and return the same shapes as `client.Files` / `client.Skills` (with `Beta`-prefixed model type names under `Anthropic.Models.Beta`). Requests that still send those headers on raw HTTP keep receiving the beta shapes.

  Changes in the beta services:
  - `client.Beta.Skills.Delete()` now deletes a Skill together with all of its versions (previously refused while any version existed). It returns `BetaDeletedSkill` (was `SkillDeleteResponse`).
  - Beta Messages type `Anthropic.Models.Beta.Messages.BetaSkill` (container skill reference with `SkillID`, `Type`, `Version`) is renamed `BetaContainerSkill`; the request-side `BetaSkillParams` keeps its name. `BetaSkill` now names the Skill object `Anthropic.Models.Beta.Skills.BetaSkill` returned by `client.Beta.Skills.Create()` / `Retrieve()` / `List()` (replacing `SkillCreateResponse` / `SkillRetrieveResponse` / `SkillListResponse`), and skill versions are `BetaSkillVersion` / `BetaDeletedSkillVersion` (replacing `Version*Response`).
  - `client.Beta.Files.List()` returns a `FileListPage` over a `FileListPageResponse` with `Data` and `NextPage`, and `FileListParams` paginates with `Page` / `Ids` (was `Data`, `HasMore`, `FirstID`, `LastID` with `BeforeID` / `AfterID`); `Paginate()` is unchanged, and `SkillListPageResponse` / `VersionListPageResponse` drop `HasMore`. `BetaSkill` uses `DisplayName` (was `DisplayTitle`, also on `SkillCreateParams`) and `LatestVersionID` (was `LatestVersion`), and `BetaSkillVersion` is addressed by its `skver_…` `ID` (the Unix-timestamp `Version` property is gone).

  Migration guides: [Migrate from `files-api-2025-04-14`](https://platform.claude.com/docs/en/build-with-claude/files#migrate-from-files-api-2025-04-14) · [Migrate from `skills-2025-10-02`](https://platform.claude.com/docs/en/build-with-claude/skills-guide#migrate-from-skills-2025-10-02)


### Bug Fixes

* **client:** page backward via before_id and stop on has_more=false ([cc8ef57](https://github.com/anthropics/anthropic-sdk-csharp/commit/cc8ef57d219b70a607579adefd45f4edaec1b162))
* **webhooks:** require headers to be passed to `unwrap()` ([ccd76b9](https://github.com/anthropics/anthropic-sdk-csharp/commit/ccd76b99d5924ed781345df8fd0bb2f7605e29cf))


### Documentation

* **api:** clarify pagination on the organization rate-limit list endpoints ([4b73f66](https://github.com/anthropics/anthropic-sdk-csharp/commit/4b73f6613c6392c443dfd72ae108562bef5c576f))

## 12.43.0 (2026-08-26)

Full Changelog: [Anthropic-v12.42.1...Anthropic-v12.43.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.42.1...Anthropic-v12.43.0)

### Features

* **api:** add `updates` thinking display mode (beta) ([ae0cead](https://github.com/anthropics/anthropic-sdk-csharp/commit/ae0cead41b7e2f2880314fa8a87ac24b57970c0a))
* **api:** add missing anthropic-beta values ([957f693](https://github.com/anthropics/anthropic-sdk-csharp/commit/957f6933b6f9c859c30d71ba21c844ee20c45f4d))
* **api:** add support for Organization API endpoints ([b255cba](https://github.com/anthropics/anthropic-sdk-csharp/commit/b255cba4fc11cae270c38b15902c8c065be407b1))


### Bug Fixes

* **tools:** keep the tool runner going on pause_turn ([#154](https://github.com/anthropics/anthropic-sdk-csharp/issues/154)) ([44412b1](https://github.com/anthropics/anthropic-sdk-csharp/commit/44412b163cba923e2b623e1d37f98c61ef5b054b))


### Documentation

* **api:** clarify session thread agent and usage.iterations compaction descriptions (beta) ([b6608a6](https://github.com/anthropics/anthropic-sdk-csharp/commit/b6608a63ccdfa7f60963394ef99069a582d13615))

## 12.42.1 (2026-08-25)

Full Changelog: [Anthropic-v12.42.0...Anthropic-v12.42.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.42.0...Anthropic-v12.42.1)

### Bug Fixes

* **streaming:** keep accumulated text blocks wire-faithful when no citations stream ([#156](https://github.com/anthropics/anthropic-sdk-csharp/issues/156)) ([f9e1512](https://github.com/anthropics/anthropic-sdk-csharp/commit/f9e15121a5ed8b7e8f218f1b3cd484ecb4878191))


### Chores

* **docs:** clarify skill version `latest` support and memory version retention ([131b16c](https://github.com/anthropics/anthropic-sdk-csharp/commit/131b16c442ac20d7029ad61b3d548a7e130334dd))

## 12.42.0 (2026-08-19)

Full Changelog: [Anthropic-v12.41.0...Anthropic-v12.42.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.41.0...Anthropic-v12.42.0)

### Features

* **api:** managed agents web search config and self hosted sandbox memory ([c293479](https://github.com/anthropics/anthropic-sdk-csharp/commit/c29347966b521e0f58a637381c6b96ab8b7d87d6))

## 12.41.0 (2026-08-19)

Full Changelog: [Anthropic-v12.40.0...Anthropic-v12.41.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.40.0...Anthropic-v12.41.0)

### Features

* **api:** add output_behavior to dream creation (create a new memory store or update the input store in place) ([4b31214](https://github.com/anthropics/anthropic-sdk-csharp/commit/4b3121446a4f83c90a3373c66ba6f4ef38512797))
* **api:** additions to files and memory stores ([9c9b7a6](https://github.com/anthropics/anthropic-sdk-csharp/commit/9c9b7a6515c022b598a523f75d65bdde4fccc84c))
* **api:** Files and Skills APIs are now GA; add computer use and browser use toolsets ([42206f3](https://github.com/anthropics/anthropic-sdk-csharp/commit/42206f355db7a557253a63307b102b2024561e23))
* **api:** updates to skill, files, and user profiles ([d34d983](https://github.com/anthropics/anthropic-sdk-csharp/commit/d34d983cec61383f84259b20f3bc69180c851ed4))
* **client:** add helpers for accessing the workspace ID in response headers ([d53e6f3](https://github.com/anthropics/anthropic-sdk-csharp/commit/d53e6f3f0761649638198e5ff3e9b3a75bffecda))
* **meai:** map mid-conversation system messages in place ([#207](https://github.com/anthropics/anthropic-sdk-csharp/issues/207)) ([fd9aa60](https://github.com/anthropics/anthropic-sdk-csharp/commit/fd9aa6065cfa9b7d216d15439786a5484d944cd7))


### Bug Fixes

* **api:** remove unsupported mid_conv_system content block ([851b4ff](https://github.com/anthropics/anthropic-sdk-csharp/commit/851b4ff50f721c5586d0e6ebf60b76b7941825ab))
* **client:** add models ([46c211c](https://github.com/anthropics/anthropic-sdk-csharp/commit/46c211caf9c5eecbe2d8b4a258afa68012020e73))
* **client:** don't hand responses the token of a disposed cancellation source ([#150](https://github.com/anthropics/anthropic-sdk-csharp/issues/150)) ([5c3fd9b](https://github.com/anthropics/anthropic-sdk-csharp/commit/5c3fd9b03c8e25b0cb2fb5c05206959db0367dbb))
* **client:** map stop reasons faithfully in IChatClient (pause_turn no longer reports Stop) ([#144](https://github.com/anthropics/anthropic-sdk-csharp/issues/144)) ([1a129de](https://github.com/anthropics/anthropic-sdk-csharp/commit/1a129de883e93f992f7111520fc3896b8c23a9c0))
* **client:** pass cache_control through AIFunction to Tool conversion in IChatClient ([#145](https://github.com/anthropics/anthropic-sdk-csharp/issues/145)) ([96cae05](https://github.com/anthropics/anthropic-sdk-csharp/commit/96cae05d4188f13432472d80684f893116bdc1db))
* **client:** retry HTTP 429 on all target frameworks ([#146](https://github.com/anthropics/anthropic-sdk-csharp/issues/146)) ([99e007f](https://github.com/anthropics/anthropic-sdk-csharp/commit/99e007f8ad8201b9d69e194be50c3f277d5c94a9))
* **client:** stop streaming aggregators throwing on server-tool blocks ([#148](https://github.com/anthropics/anthropic-sdk-csharp/issues/148)) ([5271dbd](https://github.com/anthropics/anthropic-sdk-csharp/commit/5271dbd45ebd55e6aea6df78ef5f165352486abe))
* **meai:** add context-management beta header when template carries context_management ([#236](https://github.com/anthropics/anthropic-sdk-csharp/issues/236)) ([eb297c0](https://github.com/anthropics/anthropic-sdk-csharp/commit/eb297c0dab40e7d3d34ef48d74710a8d6fe9480a))
* **streaming:** apply all message_delta fields when accumulating streamed messages ([#155](https://github.com/anthropics/anthropic-sdk-csharp/issues/155)) ([180eecf](https://github.com/anthropics/anthropic-sdk-csharp/commit/180eecfb311cc26e2c61f46bbcd2b836673507b7))
* **tool-runner:** reuse the response container on follow-up requests ([#172](https://github.com/anthropics/anthropic-sdk-csharp/issues/172)) ([87f332c](https://github.com/anthropics/anthropic-sdk-csharp/commit/87f332c6826a1836d6a6c147ab92f4d53f6c9c4f))


### Documentation

* **api:** clarify that user profile name is optional for resold profiles ([6f2a3b4](https://github.com/anthropics/anthropic-sdk-csharp/commit/6f2a3b4f2f1c5bcb43adac3c1929126171ba6f3c))

## 12.40.0 (2026-08-07)

Full Changelog: [Anthropic-v12.39.0...Anthropic-v12.40.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.39.0...Anthropic-v12.40.0)

### Features

* **api:** add `mid-conversation-tool-changes-2026-07-01` beta ([1fcee67](https://github.com/anthropics/anthropic-sdk-csharp/commit/1fcee675cf33d539f8cbf2e26552db65843a60f7))
* **api:** add support for session budgets, advisor tool, pinned inference location and skills auto-loading from GitHub ([1dc6838](https://github.com/anthropics/anthropic-sdk-csharp/commit/1dc6838c95b71298b30f34fa3cc0d5d0626fadc6))


### Bug Fixes

* **client:** preserve cache token counts when message_delta omits them ([#215](https://github.com/anthropics/anthropic-sdk-csharp/issues/215)) ([75fbb01](https://github.com/anthropics/anthropic-sdk-csharp/commit/75fbb017430d65b4138b08ce1cbe3dbbaaec5319))


### Chores

* **api:** remove retired Claude Opus 4.1 models ([e4b7d85](https://github.com/anthropics/anthropic-sdk-csharp/commit/e4b7d85c6abee982af144b8fa2769bb7c250fa08))
* **docs:** small updates to descriptions ([0cc3614](https://github.com/anthropics/anthropic-sdk-csharp/commit/0cc3614353e0e02c44fdd88aca9aab932feb48aa))
* **docs:** updates to a few documentation strings ([8f34be8](https://github.com/anthropics/anthropic-sdk-csharp/commit/8f34be885cb727214e27ae6b932f41f2a8b0e163))

## 12.39.0 (2026-07-24)

Full Changelog: [Anthropic-v12.38.0...Anthropic-v12.39.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.38.0...Anthropic-v12.39.0)

### Features

* **api:** add claude-opus-5 model ([bbee155](https://github.com/anthropics/anthropic-sdk-csharp/commit/bbee1551e31714b4355bea26892a48be672a91b9))
* **api:** add tool addition/removal blocks and tool_change events ([bbee155](https://github.com/anthropics/anthropic-sdk-csharp/commit/bbee1551e31714b4355bea26892a48be672a91b9))
* **api:** expand client-side fallback credit token types and add server-side fallbacks default option ([bbee155](https://github.com/anthropics/anthropic-sdk-csharp/commit/bbee1551e31714b4355bea26892a48be672a91b9))


### Bug Fixes

* **client:** streaming parallel tool-use emit logic (issue [#197](https://github.com/anthropics/anthropic-sdk-csharp/issues/197)) ([#200](https://github.com/anthropics/anthropic-sdk-csharp/issues/200)) ([c1373ac](https://github.com/anthropics/anthropic-sdk-csharp/commit/c1373ac4f775973ce0f4070986ea7b7246944084))

## 12.38.0 (2026-07-23)

Full Changelog: [Anthropic-v12.37.0...Anthropic-v12.38.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.37.0...Anthropic-v12.38.0)

### Features

* **api:** add new stop reason 'model_context_window_exceeded' ([c7ee988](https://github.com/anthropics/anthropic-sdk-csharp/commit/c7ee9886a217bf51c3b3ac932021549ddb8884c9))

## 12.37.0 (2026-07-22)

Full Changelog: [Anthropic-v12.36.1...Anthropic-v12.37.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.36.1...Anthropic-v12.37.0)

### Features

* **api:** add support for Managed Agents model effort, initial session events, and threads delta streaming ([fdca188](https://github.com/anthropics/anthropic-sdk-csharp/commit/fdca1880a73e2cb845f7975d91bbc460182fe7a8))


### Refactors

* **helpers:** restructure client-side refusal-fallback helpers ([#106](https://github.com/anthropics/anthropic-sdk-csharp/issues/106)) ([5fdc922](https://github.com/anthropics/anthropic-sdk-csharp/commit/5fdc922c94eac50da6778e8588e211eb02fd1406))

## 12.36.1 (2026-07-21)

Full Changelog: [Anthropic-v12.36.0...Anthropic-v12.36.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.36.0...Anthropic-v12.36.1)

### Chores

* **api:** add support for new refusal category ([d9b672c](https://github.com/anthropics/anthropic-sdk-csharp/commit/d9b672c2ec12127707e2954a422e0888d741915d))
* **client:** docs updates ([19a59f0](https://github.com/anthropics/anthropic-sdk-csharp/commit/19a59f0e165f793fb6b4cede4883fe35080c8257))
* **docs:** small updates ([580c2cb](https://github.com/anthropics/anthropic-sdk-csharp/commit/580c2cba4ef95c4bc022b7fb9f0d0e9b29582056))
* **docs:** small updates ([86985e7](https://github.com/anthropics/anthropic-sdk-csharp/commit/86985e7da18a2552d4426b5536e9d17e2bbd9e4c))

## 12.36.0 (2026-07-16)

Full Changelog: [Anthropic-v12.35.1...Anthropic-v12.36.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.35.1...Anthropic-v12.36.0)

### Features

* **api:** add support for dreaming ([1228406](https://github.com/anthropics/anthropic-sdk-csharp/commit/1228406b6983f844738e88965e6d837347b62532))
* **api:** add support for MCP Tunnels ([adea206](https://github.com/anthropics/anthropic-sdk-csharp/commit/adea2067ddf9253ba37ed21b79cb34e1082cae31))
* **helpers:** add session delta accumulator for agent.message previews ([#78](https://github.com/anthropics/anthropic-sdk-csharp/issues/78)) ([4b1f9d6](https://github.com/anthropics/anthropic-sdk-csharp/commit/4b1f9d671b72a320ba621116a3fcadb241d9a649))


### Chores

* **docs:** updates to descriptions and examples ([4696922](https://github.com/anthropics/anthropic-sdk-csharp/commit/4696922df2a735adb2f92cdb5cb8c1bd973ed8f1))

## 12.35.1 (2026-07-02)

Full Changelog: [Anthropic-v12.35.0...Anthropic-v12.35.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.35.0...Anthropic-v12.35.1)

### Chores

* **docs:** small updates to field descriptions ([8cc7e4b](https://github.com/anthropics/anthropic-sdk-csharp/commit/8cc7e4b0305c5de038dfd99ed2f4d7a7bd9ce150))

## 12.35.0 (2026-07-02)

Full Changelog: [Anthropic-v12.34.1...Anthropic-v12.35.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.34.1...Anthropic-v12.35.0)

### Features

* **api:** add agent-memory-2026-07-22 beta header ([6e712be](https://github.com/anthropics/anthropic-sdk-csharp/commit/6e712beb5411f5a3f91a62c661c68a6dfc751f64))

## 12.34.1 (2026-07-01)

Full Changelog: [Anthropic-v12.34.0...Anthropic-v12.34.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.34.0...Anthropic-v12.34.1)

### Chores

* **api:** remove some nonfunctional types from the SDKs ([7a70377](https://github.com/anthropics/anthropic-sdk-csharp/commit/7a70377407602870e0dc2b6ed45b6bda76cfa587))

## 12.34.0 (2026-06-30)

Full Changelog: [Anthropic-v12.33.0...Anthropic-v12.34.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.33.0...Anthropic-v12.34.0)

### Features

* **api:** add support for Managed Agents event delta streaming, agent overrides, reverse pagination, vault credential injection scoping, and agent and deployment webhook events ([78ef01b](https://github.com/anthropics/anthropic-sdk-csharp/commit/78ef01b08683f60e68a1c0f07ac4dfc74d1e4ad4))

## 12.33.0 (2026-06-30)

Full Changelog: [Anthropic-v12.32.0...Anthropic-v12.33.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.32.0...Anthropic-v12.33.0)

### Features

* **api:** add support for claude-sonnet-5 ([8dcc5b0](https://github.com/anthropics/anthropic-sdk-csharp/commit/8dcc5b035f15909da8625aa97e8e96a7728f205f))

## 12.32.0 (2026-06-29)

Full Changelog: [Anthropic-v12.31.0...Anthropic-v12.32.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.31.0...Anthropic-v12.32.0)

### Features

* **api:** add support for 20260318 web fetch and support tools ([77cb54a](https://github.com/anthropics/anthropic-sdk-csharp/commit/77cb54a78d1cc6e71ee4b44d77e5605121b71243))


### Chores

* **api:** accept user profile ID's when counting tokens ([4ffbe1e](https://github.com/anthropics/anthropic-sdk-csharp/commit/4ffbe1ea7f7aef72ef8a1800ca363c709a98500d))

## 12.31.0 (2026-06-24)

Full Changelog: [Anthropic-v12.30.0...Anthropic-v12.31.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.30.0...Anthropic-v12.31.0)

### Features

* **client:** add support for system.message streaming events ([9bfe2fc](https://github.com/anthropics/anthropic-sdk-csharp/commit/9bfe2fcf2847a6d103a4a654d9f51a2c2c9ceb3e))


### Chores

* **api:** add support for new refusal category ([052f687](https://github.com/anthropics/anthropic-sdk-csharp/commit/052f68781cb7e5072d54f02d49a448ea0622ccf3))
* **api:** add support for sending User Profile ID in request headers ([02d6377](https://github.com/anthropics/anthropic-sdk-csharp/commit/02d63779e4bac3cb2d200b25b74fa4430cbea97b))
* **internal:** add lock file ([#63](https://github.com/anthropics/anthropic-sdk-csharp/issues/63)) ([6a75efb](https://github.com/anthropics/anthropic-sdk-csharp/commit/6a75efbe17fc5741cd809bcb6d4ce4514eb0fd37))

## 12.30.0 (2026-06-18)

Full Changelog: [Anthropic-v12.29.1...Anthropic-v12.30.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.29.1...Anthropic-v12.30.0)

### Features

* **api:** add support for new code_execution_20260120 tool ([7943727](https://github.com/anthropics/anthropic-sdk-csharp/commit/794372758fb03b41da3699b4ac0fa75322497f1d))
* **helpers:** single source for x-stainless-helper + tag the refusal-fallback handler ([#56](https://github.com/anthropics/anthropic-sdk-csharp/issues/56)) ([d25bd32](https://github.com/anthropics/anthropic-sdk-csharp/commit/d25bd326d47112fc41b4fd876a1bfb08b4fbb888))


### Bug Fixes

* **client:** bad model definitions ([050cd3c](https://github.com/anthropics/anthropic-sdk-csharp/commit/050cd3ccf48ac843dd334175606c226820722623))
* compilation errors ([#55](https://github.com/anthropics/anthropic-sdk-csharp/issues/55)) ([ecd75dd](https://github.com/anthropics/anthropic-sdk-csharp/commit/ecd75dd2723cb38ba9448e3c59346d9a13b63f3d))

## 12.29.1 (2026-06-15)

Full Changelog: [Anthropic-v12.29.0...Anthropic-v12.29.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.29.0...Anthropic-v12.29.1)

### Bug Fixes

* **api:** add `frontier_llm` refusal category ([24fc8a9](https://github.com/anthropics/anthropic-sdk-csharp/commit/24fc8a92ee6753dc5a37ded93ffcba60c1fd13be))


### Chores

* **api:** remove retired models from API and SDKs ([bbb8c9e](https://github.com/anthropics/anthropic-sdk-csharp/commit/bbb8c9ef9767f984630291b9290280322dfa09ce))

## 12.29.0 (2026-06-09)

Full Changelog: [Anthropic-v12.28.0...Anthropic-v12.29.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.28.0...Anthropic-v12.29.0)

### Features

* **api:** add support for Managed Agents deployments and environment variable credentials ([01bc60a](https://github.com/anthropics/anthropic-sdk-csharp/commit/01bc60a83bf0bf95ae00d88ca48f9587644733a1))

## 12.28.0 (2026-06-09)

Full Changelog: [Anthropic-v12.27.0...Anthropic-v12.28.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.27.0...Anthropic-v12.28.0)

### Features

* **api:** add support for claude-mythos-5 and claude-fable-5, with support for server-side fallbacks on refusal ([a9d68ed](https://github.com/anthropics/anthropic-sdk-csharp/commit/a9d68ed7e6b023429943e8f9662a7d45bc407890))
* **client:** adds client-side fallbacks middleware for API providers that do not support server-side fallbacks ([a9d68ed](https://github.com/anthropics/anthropic-sdk-csharp/commit/a9d68ed7e6b023429943e8f9662a7d45bc407890))


### Bug Fixes

* **credentials:** accept access_token-type credentials files ([#23](https://github.com/anthropics/anthropic-sdk-csharp/issues/23)) ([4a5b809](https://github.com/anthropics/anthropic-sdk-csharp/commit/4a5b809e40f2815d22f3f79af2ff6081043e6299))

## 12.27.0 (2026-06-06)

Full Changelog: [Anthropic-v12.26.0...Anthropic-v12.27.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.26.0...Anthropic-v12.27.0)

### Features

* **api:** small updates to Managed Agents types ([f086ce2](https://github.com/anthropics/anthropic-sdk-csharp/commit/f086ce2f56e0abf6005ac8d80d2e39c1023fcdc5))

## 12.26.0 (2026-06-05)

Full Changelog: [Anthropic-v12.25.0...Anthropic-v12.26.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.25.0...Anthropic-v12.26.0)

### Features

* **api:** mark Claude Opus 4.1 as deprecated ([4658f3a](https://github.com/anthropics/anthropic-sdk-csharp/commit/4658f3a9ea431bc87b51febf282e7405f8c8e4cb))

## 12.25.0 (2026-06-05)

Full Changelog: [Anthropic-v12.24.1...Anthropic-v12.25.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.24.1...Anthropic-v12.25.0)

### Features

* **client:** add first class handler support ([86994df](https://github.com/anthropics/anthropic-sdk-csharp/commit/86994df354926eed8f538877a563265440b701a7))

## 12.24.1 (2026-05-28)

Full Changelog: [Anthropic-v12.24.0...Anthropic-v12.24.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.24.0...Anthropic-v12.24.1)

### Bug Fixes

* carry tool_use input and compaction deltas through accumulators ([#845](https://github.com/anthropics/anthropic-sdk-csharp/issues/845)) ([f257daf](https://github.com/anthropics/anthropic-sdk-csharp/commit/f257daff340ba62ead15f8260a116fe7f35ee497))
* preserve top-level json schema keywords ([#196](https://github.com/anthropics/anthropic-sdk-csharp/issues/196)) ([2321f9d](https://github.com/anthropics/anthropic-sdk-csharp/commit/2321f9df92de9e44ef7bf5cc78a0375d5d041ce0))

## 12.24.0 (2026-05-28)

Full Changelog: [Anthropic-v12.23.0...Anthropic-v12.24.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.23.0...Anthropic-v12.24.0)

### Features

* **api:** Add support for claude-opus-4-8, mid-conversation system blocks, and usage.output_tokens_details ([eae1ede](https://github.com/anthropics/anthropic-sdk-csharp/commit/eae1edeb46a95a2ac002b34b4e42753244d48ad4))


### Documentation

* replace literal newlines ([e1ef40d](https://github.com/anthropics/anthropic-sdk-csharp/commit/e1ef40d85394c58ccff1bb76e0bd750cdcab3a45))

## 12.23.0 (2026-05-21)

Full Changelog: [Anthropic-v12.22.0...Anthropic-v12.23.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.22.0...Anthropic-v12.23.0)

### Features

* **api:** Add support for thinking-token-count beta for estimated tokens in thinking block deltas when streaming ([4618399](https://github.com/anthropics/anthropic-sdk-csharp/commit/46183996ce30d05c9e050839a9eb5e852d2bd765))

## 12.22.0 (2026-05-19)

Full Changelog: [Anthropic-v12.21.0...Anthropic-v12.22.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.21.0...Anthropic-v12.22.0)

### Features

* **client:** Add support for self-hosted sandboxes in CMA with sandbox helpers ([363644e](https://github.com/anthropics/anthropic-sdk-csharp/commit/363644e3bd78ead8d1a1b1878695b27b36390c61))

## 12.21.0 (2026-05-13)

Full Changelog: [Anthropic-v12.20.1...Anthropic-v12.21.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.20.1...Anthropic-v12.21.0)

### Features

* **api:** Add BetaManagedAgentsSearchResultBlock types ([3e20ea7](https://github.com/anthropics/anthropic-sdk-csharp/commit/3e20ea7c84e344abbc73863c6f2674f932a51ee2))
* **api:** Add support for cache diagnostics beta ([bf1ba59](https://github.com/anthropics/anthropic-sdk-csharp/commit/bf1ba59346ddbf6decf92098ada5b3ad5d1d2f2b))


### Chores

* **api:** spec updates ([5fd91e0](https://github.com/anthropics/anthropic-sdk-csharp/commit/5fd91e0512894eecb6c9fc8ee665f8c85d793dfd))

## 12.20.1 (2026-05-11)

Full Changelog: [Anthropic-v12.20.0...Anthropic-v12.20.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.20.0...Anthropic-v12.20.1)

### Bug Fixes

* **internal:** disable default HttpClient timeout as we have our own ([fc84460](https://github.com/anthropics/anthropic-sdk-csharp/commit/fc8446059a2a13b40fcc54652ddf73f9ab09d02d))

## 12.20.0 (2026-05-06)

Full Changelog: [Anthropic-v12.19.0...Anthropic-v12.20.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.19.0...Anthropic-v12.20.0)

### Features

* **api:** add support for Managed Agents multiagents and outcomes, webhooks, vault validation ([31b3066](https://github.com/anthropics/anthropic-sdk-csharp/commit/31b306669314992e0b4a03a66c4c973662486ee7))


### Bug Fixes

* **api:** Adjust webhook configuration ([1fdd8a2](https://github.com/anthropics/anthropic-sdk-csharp/commit/1fdd8a2a1bc98d9384e2ffa542768ce112eca5f3))

## 12.19.0 (2026-05-05)

Full Changelog: [Anthropic-v12.18.0...Anthropic-v12.19.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.18.0...Anthropic-v12.19.0)

### Features

* **client:** allow targeting a workspace for OIDC federation token exchange ([64d0a3f](https://github.com/anthropics/anthropic-sdk-csharp/commit/64d0a3f26b02aa8b5085b9281c1495615d8a1ac7))

## 12.18.0 (2026-05-05)

Full Changelog: [Anthropic-v12.17.0...Anthropic-v12.18.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.17.0...Anthropic-v12.18.0)

### Features

* **api:** improve Managed Agents APIs ([1bf373a](https://github.com/anthropics/anthropic-sdk-csharp/commit/1bf373ab18ecfbb7554327411b8c5c762d9d1a10))
* **client:** add Workload Identity Federation, interactive OAuth, and auth profiles ([#832](https://github.com/anthropics/anthropic-sdk-csharp/issues/832)) ([cb1a18b](https://github.com/anthropics/anthropic-sdk-csharp/commit/cb1a18bd44f44838dd558ee5e74c40800f977703))
* **memory:** add beta memory tool ([#814](https://github.com/anthropics/anthropic-sdk-csharp/issues/814)) ([9ed1438](https://github.com/anthropics/anthropic-sdk-csharp/commit/9ed143869714f3d7ca006b10c1436ef02e5ce691))
* support setting headers via env ([aa93247](https://github.com/anthropics/anthropic-sdk-csharp/commit/aa93247c59ba9118c27af1dfa5f832e75abecb33))


### Bug Fixes

* **client:** Adjust credentials auth to be consistent with other SDKs ([#829](https://github.com/anthropics/anthropic-sdk-csharp/issues/829)) ([7dd7106](https://github.com/anthropics/anthropic-sdk-csharp/commit/7dd7106d73553e5768513d9aa3e8b3b523b789ee))
* **client:** map HostedFileContent with image media type to image block ([#183](https://github.com/anthropics/anthropic-sdk-csharp/issues/183)) ([6ed6f2b](https://github.com/anthropics/anthropic-sdk-csharp/commit/6ed6f2b4e2af7656094a34287dea1360201e1dd2))

## 12.17.0 (2026-04-23)

Full Changelog: [Anthropic-v12.16.0...Anthropic-v12.17.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.16.0...Anthropic-v12.17.0)

### Features

* **api:** CMA Memory public beta ([011860b](https://github.com/anthropics/anthropic-sdk-csharp/commit/011860bdbce23dd5c04421bd33eae30aefc2bf34))
* **client:** Add prompt caching support via WithCacheControl extension to Microsoft.Extensions.AI ([f007149](https://github.com/anthropics/anthropic-sdk-csharp/commit/f007149c471aa40a1ed7ab34e611cc749213f5ed))


### Bug Fixes

* **api:** fix errors in api spec ([c47a83f](https://github.com/anthropics/anthropic-sdk-csharp/commit/c47a83f9c2e8a0faa0d884e83bfe6877447fea2e))
* **api:** restore missing features ([48232d1](https://github.com/anthropics/anthropic-sdk-csharp/commit/48232d13565730034f2a731aae6b5c117d808dec))

## 12.16.0 (2026-04-16)

Full Changelog: [Anthropic-v12.15.0...Anthropic-v12.16.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.15.0...Anthropic-v12.16.0)

### Features

* add beta tool runner ([#799](https://github.com/anthropics/anthropic-sdk-csharp/issues/799)) ([41b1baa](https://github.com/anthropics/anthropic-sdk-csharp/commit/41b1baa43cbfb14a272a75a33a2f16e64e3015e1))
* **api:** add claude-opus-4-7, token budgets and user_profiles ([93c87dd](https://github.com/anthropics/anthropic-sdk-csharp/commit/93c87dd4d3a9179f7b5f3280fdb8ab27297607bb))

## 12.15.0 (2026-04-14)

Full Changelog: [Anthropic-v12.14.0...Anthropic-v12.15.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.14.0...Anthropic-v12.15.0)

### Features

* add structured outputs ([#588](https://github.com/anthropics/anthropic-sdk-csharp/issues/588)) ([9294463](https://github.com/anthropics/anthropic-sdk-csharp/commit/92944638f423c4109c1f763e07a16151ca47de77))
* **api:** mark Sonnet and Opus 4 as deprecated ([711457c](https://github.com/anthropics/anthropic-sdk-csharp/commit/711457cd6af3454ea860ce6b9e2b5594f3e5b5a2))


### Bug Fixes

* **streaming:** add missing events ([5dd38a9](https://github.com/anthropics/anthropic-sdk-csharp/commit/5dd38a9a9f87a2acd1c086634cb5abb6e49f9f31))

## 12.14.0 (2026-04-09)

Full Changelog: [Anthropic-v12.13.0...Anthropic-v12.14.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.13.0...Anthropic-v12.14.0)

### Features

* **api:** Add beta advisor tool ([74252f5](https://github.com/anthropics/anthropic-sdk-csharp/commit/74252f5fc9f120add951f4157b1a6d62003e203f))

## 12.13.0 (2026-04-08)

Full Changelog: [Anthropic-v12.12.0...Anthropic-v12.13.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.12.0...Anthropic-v12.13.0)

### Features

* **api:** add support for Claude Managed Agents ([aa4b900](https://github.com/anthropics/anthropic-sdk-csharp/commit/aa4b900c386fa073fc82db4f29bcb9473c8b6282))

## 12.12.0 (2026-04-07)

Full Changelog: [Anthropic-v12.11.0...Anthropic-v12.12.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.11.0...Anthropic-v12.12.0)

### Features

* **api:** Add support for claude-mythos-preview ([6b8007c](https://github.com/anthropics/anthropic-sdk-csharp/commit/6b8007ce216157114129ec32b0d61da27b865112))


### Bug Fixes

* add string case to FunctionResultContent.Result switch to prevent double-serialization ([#159](https://github.com/anthropics/anthropic-sdk-csharp/issues/159)) ([ccfca55](https://github.com/anthropics/anthropic-sdk-csharp/commit/ccfca55f603be2d9807b07f7277747dc71e013cf))
* **client:** merge response format into preconfigured output config ([#166](https://github.com/anthropics/anthropic-sdk-csharp/issues/166)) ([f565828](https://github.com/anthropics/anthropic-sdk-csharp/commit/f5658282d22a33a56f03ecee84e130c5d7cdacae))

## 12.11.0 (2026-04-01)

Full Changelog: [Anthropic-v12.10.0...Anthropic-v12.11.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.10.0...Anthropic-v12.11.0)

### Features

* **api:** add structured stop_details to message responses ([472c805](https://github.com/anthropics/anthropic-sdk-csharp/commit/472c805980b60095b711bedae4fd54a9b6ee2a09))
* **client:** enable gzip decompression ([8fe5303](https://github.com/anthropics/anthropic-sdk-csharp/commit/8fe5303cb0c0b989f0ba6b32ac1f8a1725cfd910))

## 12.10.0 (2026-03-31)

Full Changelog: [Anthropic-v12.9.0...Anthropic-v12.10.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.9.0...Anthropic-v12.10.0)

### Features

* add ErrorType property to API error exceptions ([#760](https://github.com/anthropics/anthropic-sdk-csharp/issues/760)) ([8f63a96](https://github.com/anthropics/anthropic-sdk-csharp/commit/8f63a9699edb0407d6abca37ff1fa3b9cec9fadd))
* **api:** GA thinking-display-setting ([b0f24aa](https://github.com/anthropics/anthropic-sdk-csharp/commit/b0f24aa6791c697d25b55ab7ca29b31e7aa121b2))
* **api:** manual updates ([e093d70](https://github.com/anthropics/anthropic-sdk-csharp/commit/e093d702f21caa56a275e420b8226d77f7f944d5))
* **api:** manual updates ([c9d41c1](https://github.com/anthropics/anthropic-sdk-csharp/commit/c9d41c1baf3a47acefc6972c6283d27b5a12d8ca))
* **client:** update to M.E.AI.Abstractions 10.4.0 and update with latest MEAI/Anthropic features ([#118](https://github.com/anthropics/anthropic-sdk-csharp/issues/118)) ([81ab1b8](https://github.com/anthropics/anthropic-sdk-csharp/commit/81ab1b8b59e9fd38fba438e9987040fccc7fa08e))


### Bug Fixes

* **client:** allow cancelling when enumerating over an http response ([d3e2312](https://github.com/anthropics/anthropic-sdk-csharp/commit/d3e2312ddfc187f12c32fc4d85762f962954a59c))
* **client:** don't overzealously validate union variants when deserializing ([1178915](https://github.com/anthropics/anthropic-sdk-csharp/commit/1178915fc59a6b2810bf89c0d894aadec97d60b8))
* **client:** handle empty messages properly in IChatClient when raw representation has messages ([#144](https://github.com/anthropics/anthropic-sdk-csharp/issues/144)) ([5268a2c](https://github.com/anthropics/anthropic-sdk-csharp/commit/5268a2cd1106f1943e510d7f4632ba5d477b0d4c))
* **client:** handle path params correctly in `FromRawUnchecked` ([9afe664](https://github.com/anthropics/anthropic-sdk-csharp/commit/9afe664c3874ba05618c48caf4e2dbb581c45c23))
* **client:** handle root bodies in requests properly ([56ab27b](https://github.com/anthropics/anthropic-sdk-csharp/commit/56ab27b439fe34febf4e1be695c54fd239d90dae))

## 12.9.0 (2026-03-16)

Full Changelog: [Anthropic-v12.8.0...Anthropic-v12.9.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.8.0...Anthropic-v12.9.0)

### Features

* **api:** change array_format to brackets ([4e216d2](https://github.com/anthropics/anthropic-sdk-csharp/commit/4e216d2851348627da6023c4647fdcecca0b06b5))
* **api:** chore(config): clean up model enum list ([#31](https://github.com/anthropics/anthropic-sdk-csharp/issues/31)) ([62852b4](https://github.com/anthropics/anthropic-sdk-csharp/commit/62852b48db86aefdd739b450b1d8c28575d06cf0))
* **api:** remove publishing section from cli target ([b7194a2](https://github.com/anthropics/anthropic-sdk-csharp/commit/b7194a2918c9ccaac1762df1b229a344cb6e62a7))
* **tests:** update mock server ([775f7d1](https://github.com/anthropics/anthropic-sdk-csharp/commit/775f7d174fe5729675c7fe91d1c7bd9749e7c053))


### Bug Fixes

* **docs:** make xml comments valid ([#141](https://github.com/anthropics/anthropic-sdk-csharp/issues/141)) ([6251881](https://github.com/anthropics/anthropic-sdk-csharp/commit/62518812ab63e2ef7162e803167e821815160661))
* **docs:** make xml syntactically correct ([b91c421](https://github.com/anthropics/anthropic-sdk-csharp/commit/b91c4215c1cf103aeff39a4fd08067a4a54f3d67))
* **client:** preserve RawRepresentation in IChatClient system message mapping ([4a324d7](https://github.com/anthropics/anthropic-sdk-csharp/commit/4a324d74fe8c835b6e1df20bd5b3a69c4a071560))


### Chores

* **client:** remove print statement ([#137](https://github.com/anthropics/anthropic-sdk-csharp/issues/137)) ([efd712b](https://github.com/anthropics/anthropic-sdk-csharp/commit/efd712bd707c87f554364dd6ecdf7573cd2d338a))
* **client:** update formatting ([621e6d6](https://github.com/anthropics/anthropic-sdk-csharp/commit/621e6d60437adf29d07b2de7c5a5e5994ca1732c))
* **docs:** add undocumented parameters to readme ([1d996bb](https://github.com/anthropics/anthropic-sdk-csharp/commit/1d996bb26dc18826832dc56ed44fb82669f1ee68))
* **internal:** codegen related update ([be001d7](https://github.com/anthropics/anthropic-sdk-csharp/commit/be001d73a7998111129f2c3ad529d9f39dd85083))
* **internal:** codegen related update ([55f00a1](https://github.com/anthropics/anthropic-sdk-csharp/commit/55f00a1b684ef39f00a026b8679eb405884492d0))


### Refactors

* **internal:** default headers ([cca4f5a](https://github.com/anthropics/anthropic-sdk-csharp/commit/cca4f5a996d7eed7925cf995e4920995a7bcc469))

## 12.8.0 (2026-02-19)

Full Changelog: [Anthropic-v12.7.0...Anthropic-v12.8.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.7.0...Anthropic-v12.8.0)

### Features

* **api:** Add top-level cache control (automatic caching) ([c294cb3](https://github.com/anthropics/anthropic-sdk-csharp/commit/c294cb3eec22f5ad865261d0a5acaee9e81d635c))
* **api:** Deprecate haiku-3 ([e087138](https://github.com/anthropics/anthropic-sdk-csharp/commit/e0871384ccc36aa31a0036e8cedbd2344b52522e))

## 12.7.0 (2026-02-18)

Full Changelog: [Anthropic-v12.6.0...Anthropic-v12.7.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.6.0...Anthropic-v12.7.0)

### Features

* **api:** fix shared UserLocation and error code types ([7dccdbf](https://github.com/anthropics/anthropic-sdk-csharp/commit/7dccdbf2fd7739d67e004684fe637a704f1735c9))
* **api:** manual updates ([0cd161c](https://github.com/anthropics/anthropic-sdk-csharp/commit/0cd161c08db1530f69e86957a921d2c739d96e55))

## 12.6.0 (2026-02-17)

Full Changelog: [Anthropic-v12.5.0...Anthropic-v12.6.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.5.0...Anthropic-v12.6.0)

### Features

* **api:** Releasing claude-sonnet-4-6 ([7e4730f](https://github.com/anthropics/anthropic-sdk-csharp/commit/7e4730f345d5beee1152b12ea20e130ecc0f8cf4))
* **client:** add equality and tostring for multipart data ([eebd5d5](https://github.com/anthropics/anthropic-sdk-csharp/commit/eebd5d557dd87f7a8f41aaac713724dcf0e3f765))
* warn when thinking is enabled for certain models ([#383](https://github.com/anthropics/anthropic-sdk-csharp/issues/383)) ([3f7f3c6](https://github.com/anthropics/anthropic-sdk-csharp/commit/3f7f3c6085434777b21180508bcd8213516c22b5))


### Bug Fixes

* **api:** fix spec errors ([99a28b3](https://github.com/anthropics/anthropic-sdk-csharp/commit/99a28b38160483dbfa9439f51b9a65607e313bc1))
* **client:** validate unions properly ([d56c992](https://github.com/anthropics/anthropic-sdk-csharp/commit/d56c992741c5233ad6f7a76ea664a5b8d9ef0cbb))

## 12.5.0 (2026-02-12)

Full Changelog: [Anthropic-v12.4.0...Anthropic-v12.5.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.4.0...Anthropic-v12.5.0)

### Features

* **api:** enabling fast-mode in claude-opus-4-6 ([d468eb3](https://github.com/anthropics/anthropic-sdk-csharp/commit/d468eb30eda01631bed6e83d9085fa08fbb0b10b))
* **client:** add union variant names for C# ([ad3d327](https://github.com/anthropics/anthropic-sdk-csharp/commit/ad3d327c0dc11803e9fc46ae7f81d7fb1d5bcbaa))
* **client:** enable upload endpoint ([90fef13](https://github.com/anthropics/anthropic-sdk-csharp/commit/90fef1336fde7c5fec2fdd13f025c231b313278d))
* **client:** streaming aggregators ([#105](https://github.com/anthropics/anthropic-sdk-csharp/issues/105)) ([7cd71a0](https://github.com/anthropics/anthropic-sdk-csharp/commit/7cd71a06fe80f938ab8dc3794e3e95f8dda553af))


### Bug Fixes

* **client:** handle edge case with renamed variable ([3fc3fa7](https://github.com/anthropics/anthropic-sdk-csharp/commit/3fc3fa7426f5d3e920820c55f1401830766e662f))
* **client:** improve behaviour for comma-delimited binary content in multipart requests ([9008576](https://github.com/anthropics/anthropic-sdk-csharp/commit/9008576a2dde10c416e8aaeb41f714475229b5a0))

## 12.4.0 (2026-02-05)

Full Changelog: [Anthropic-v12.3.0...Anthropic-v12.4.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.3.0...Anthropic-v12.4.0)

### Features

* **api:** Release Claude Opus 4.6, adaptive thinking, and other features ([f40db86](https://github.com/anthropics/anthropic-sdk-csharp/commit/f40db86a00ff6136e26f04204c42c39da5f02d43))
* **client:** add common response headers to `HttpResponse` ([9834908](https://github.com/anthropics/anthropic-sdk-csharp/commit/98349082a391234569be16049f1a6a1f24c20100))


### Bug Fixes

* **client:** improve union equality method ([2f857bb](https://github.com/anthropics/anthropic-sdk-csharp/commit/2f857bbad40967cb13f689dd773a59d2ef55614d))
* update beta service to use output_config.format ([#110](https://github.com/anthropics/anthropic-sdk-csharp/issues/110)) ([5d1eb0a](https://github.com/anthropics/anthropic-sdk-csharp/commit/5d1eb0a84492af9fd4be666c6b8c34b03982699d))

## 12.3.0 (2026-01-29)

Full Changelog: [Anthropic-v12.2.0...Anthropic-v12.3.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.2.0...Anthropic-v12.3.0)

### Features

* **api:** add support for Structured Outputs in the Messages API ([6d3d655](https://github.com/anthropics/anthropic-sdk-csharp/commit/6d3d655e52c43c91e8837dda186e04984d5dcf62))
* **api:** migrate sending message format in output_config rather than output_format ([e24676b](https://github.com/anthropics/anthropic-sdk-csharp/commit/e24676bda5b1409059c65064d1bf52d09973d884))
* **client:** add `ToString` and `Equals` methods ([91fe9dd](https://github.com/anthropics/anthropic-sdk-csharp/commit/91fe9dd6ff1f17e1fb1347a749e08722e9d3565e))
* **client:** add `ToString` to `ApiEnum` ([6c1887d](https://github.com/anthropics/anthropic-sdk-csharp/commit/6c1887d3e5ae0f0744bb67a455b7c2dd066884ce))
* **client:** add Equals and ToString to params ([3be5397](https://github.com/anthropics/anthropic-sdk-csharp/commit/3be53975b406cca32cb0cd311a0cf684863855a8))


### Bug Fixes

* **client:** handle unions containing unknown types properly ([9dc5b92](https://github.com/anthropics/anthropic-sdk-csharp/commit/9dc5b92ae074c54e9287f6e7179a4b5c1dfe02b1))


### Chores

* change visibility of QueryString() and AddDefaultHeaders ([38a18f9](https://github.com/anthropics/anthropic-sdk-csharp/commit/38a18f9cb6a258a8c59c1478e001ce4ede35af52))
* **internal:** add copy constructor tests ([5915cfe](https://github.com/anthropics/anthropic-sdk-csharp/commit/5915cfe6b9a0df56b5acda9ac7cef0d89ae4dbe1))
* **internal:** codegen related update ([7b0a0e8](https://github.com/anthropics/anthropic-sdk-csharp/commit/7b0a0e862ac2adcdf05be8635662ca2f01b93ca9))
* **internal:** codegen related update ([fc997b8](https://github.com/anthropics/anthropic-sdk-csharp/commit/fc997b8829b7a6a89d9e52695a6f919a45f771ef))
* **internal:** codegen related update ([5e32bb5](https://github.com/anthropics/anthropic-sdk-csharp/commit/5e32bb5ed0488321c6809aab25c72a85a0296aa6))
* **internal:** improve HttpResponse qualification ([8b4d892](https://github.com/anthropics/anthropic-sdk-csharp/commit/8b4d892a18d6b05ed031bfecb1e78bfc0094cf47))
* **internal:** simplify imports ([8324572](https://github.com/anthropics/anthropic-sdk-csharp/commit/8324572350d980ea4695f2830320b4c70bd9125c))
* **internal:** version bump ([4e6f6dd](https://github.com/anthropics/anthropic-sdk-csharp/commit/4e6f6ddd0cfff4d301f7adf608256480e5d3703c))
* **readme:** remove beta warning now that we're in ga ([0738e65](https://github.com/anthropics/anthropic-sdk-csharp/commit/0738e6548fefbd207b016a3b05b45448ff71896e))
* **readme:** remove beta warning now that we're in ga ([7c4b745](https://github.com/anthropics/anthropic-sdk-csharp/commit/7c4b7457f7d32da04cf21865f8daff626901f286))

## 12.2.0 (2026-01-14)

Full Changelog: [Anthropic-v12.1.0...Anthropic-v12.2.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.1.0...Anthropic-v12.2.0)

### Features

* **client:** add helper functions for raw messages ([c38e0f1](https://github.com/anthropics/anthropic-sdk-csharp/commit/c38e0f12290a08e6cabd3648aafdb9ff6805ef1b))
* **client:** add more `ToString` implementations ([ebebe2a](https://github.com/anthropics/anthropic-sdk-csharp/commit/ebebe2a91c38de423dd1c8c66f458e18ddfefb99))
* **client:** add strong naming ([4feeae5](https://github.com/anthropics/anthropic-sdk-csharp/commit/4feeae5326bdafe703446ea9d7d59998e75b44a2))
* **client:** support `WithRawResponse` in Foundry client ([#92](https://github.com/anthropics/anthropic-sdk-csharp/issues/92)) ([39ffeb2](https://github.com/anthropics/anthropic-sdk-csharp/commit/39ffeb28ba31d8d6efd419e70399ef40c5a821bf))
* **client:** support accessing raw responses ([81ad4fe](https://github.com/anthropics/anthropic-sdk-csharp/commit/81ad4febea7ad4d467e551ac1105ccbdb7e6f936))


### Bug Fixes

* **client:** add missing serializer options ([f08055c](https://github.com/anthropics/anthropic-sdk-csharp/commit/f08055c4c414f5a0178403236d93ed332e8f67e0))
* **client:** copy path params in params copy constructors ([23fd7c6](https://github.com/anthropics/anthropic-sdk-csharp/commit/23fd7c6f9d073f5178d4762add1586a11a165a15))
* **client:** ensure deep immutability for deep array/dict structures ([d9385f7](https://github.com/anthropics/anthropic-sdk-csharp/commit/d9385f70245608f7aaf79b799e6a2837e8b1f692))
* **client:** freeze models on property access ([4aec2c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/4aec2c8efd1b7be8736bc4ee374c0a2e2c9af565))
* **client:** throw api enum errors as invalid data exception ([6028977](https://github.com/anthropics/anthropic-sdk-csharp/commit/60289772157c9644f3f3c39cdbc20d468916c351))
* **client:** union switch method type checks ([e0c4fcb](https://github.com/anthropics/anthropic-sdk-csharp/commit/e0c4fcb5f379210c52549a3ebf0a0648ca186946))
* **client:** use readonly type for param ([b00209c](https://github.com/anthropics/anthropic-sdk-csharp/commit/b00209c458cae1609354d1c1a87a463b0fd7c421))
* **internal:** accidental custom code ([2025fbb](https://github.com/anthropics/anthropic-sdk-csharp/commit/2025fbb9472bee6bbf84db2f17e3509a31cc8eae))
* **internal:** build ([74ac455](https://github.com/anthropics/anthropic-sdk-csharp/commit/74ac455672b22d37973b92400578a32b30196f1f))
* **internal:** remove redundant line ([ed85010](https://github.com/anthropics/anthropic-sdk-csharp/commit/ed8501035c018797edadcb2c2bfecdb4a08d6fff))
* **internal:** remove roundtrip tests for multipart params ([1e3f6e1](https://github.com/anthropics/anthropic-sdk-csharp/commit/1e3f6e15792b9aa8ce9cd9b210af1484c0909be8))
* use Properties initializer for InputSchema in IChatClient extensions ([#83](https://github.com/anthropics/anthropic-sdk-csharp/issues/83)) ([b4d9faf](https://github.com/anthropics/anthropic-sdk-csharp/commit/b4d9faf036c145727a722ba586bbb38d692b8464))


### Performance Improvements

* **client:** add json deserialization caching ([d9385f7](https://github.com/anthropics/anthropic-sdk-csharp/commit/d9385f70245608f7aaf79b799e6a2837e8b1f692))


### Chores

* **client:** consistently use serializer options ([d02b2fa](https://github.com/anthropics/anthropic-sdk-csharp/commit/d02b2faac56aa4ebaaf7d018f87c68f804e56f49))
* **client:** mark claude-3-5-haiku as deprecated ([b5f147c](https://github.com/anthropics/anthropic-sdk-csharp/commit/b5f147c4ea57e8932a1bfb4dd93cdca23cb7d23e))
* **client:** use mutable collections for union deserialization ([bd75f30](https://github.com/anthropics/anthropic-sdk-csharp/commit/bd75f309274287c39b9bd3a6cf4a40220387267d))
* **internal:** codegen related update ([8565b06](https://github.com/anthropics/anthropic-sdk-csharp/commit/8565b06cac5d068ff9ada0b6dd46dcbf26f183f9))
* **internal:** codegen related update ([df7fd3c](https://github.com/anthropics/anthropic-sdk-csharp/commit/df7fd3c77ddbb9f94e0419e6759b24c30e45dffb))
* **internal:** format ([3af90a7](https://github.com/anthropics/anthropic-sdk-csharp/commit/3af90a7314837e1ff517454abf502b340f4ce86a))
* **internal:** use better namespace aliases ([16b810a](https://github.com/anthropics/anthropic-sdk-csharp/commit/16b810aa749bbc6d83e15730548183fa2a4d8ea2))
* **readme:** remove beta warning now that we're in ga ([613b5ce](https://github.com/anthropics/anthropic-sdk-csharp/commit/613b5ce8acc3da8fd563941e20d0717f01a2ca5e))


### Refactors

* **client:** add `JsonDictionary` identity methods ([2c26557](https://github.com/anthropics/anthropic-sdk-csharp/commit/2c265578de729bbc17ee4df21119aaf965a1d5b0))
* **client:** make unions implement `ModelBase` ([8500f1e](https://github.com/anthropics/anthropic-sdk-csharp/commit/8500f1e194d94965cb06d7b2bbf39c6430e8bfbe))
* **internal:** `JsonElement` constant construction ([bb19b2b](https://github.com/anthropics/anthropic-sdk-csharp/commit/bb19b2b59c1af409b393af06c39fb67371f763d1))
* **internal:** unnest constant converter ([65a1eec](https://github.com/anthropics/anthropic-sdk-csharp/commit/65a1eec251d0080a4336a3236c83f0a59aa91be6))

## 12.1.0 (2026-01-06)

Full Changelog: [Anthropic-v12.0.1...Anthropic-v12.1.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.0.1...Anthropic-v12.1.0)

### Features

* **client:** add EnvironmentUrl ([d593feb](https://github.com/anthropics/anthropic-sdk-csharp/commit/d593feb073c2135e6532212f917a92283f452d97))
* **client:** add multipart form data support ([95a5da6](https://github.com/anthropics/anthropic-sdk-csharp/commit/95a5da65eb7ba004bcda4c803375ee094b3e0252))


### Bug Fixes

* **internal:** test nullability warnings ([df69317](https://github.com/anthropics/anthropic-sdk-csharp/commit/df69317d1af83dc9f596d8262aa9179105106d9b))


### Chores

* **client:** improve object instantiation ([686026e](https://github.com/anthropics/anthropic-sdk-csharp/commit/686026e27e917acd7a8a10f2ccc964f210f117c9))
* fix lint error ([d3bef74](https://github.com/anthropics/anthropic-sdk-csharp/commit/d3bef74a70da9faf737a80f6e9251a30c16f223e))
* **internal:** add stainless main project tag ([#282](https://github.com/anthropics/anthropic-sdk-csharp/issues/282)) ([9b6fdd1](https://github.com/anthropics/anthropic-sdk-csharp/commit/9b6fdd18a486e2d8d182be23bd8604fc5f2446e9))
* **internal:** share csproj properties with dir build props ([df69317](https://github.com/anthropics/anthropic-sdk-csharp/commit/df69317d1af83dc9f596d8262aa9179105106d9b))
* **internal:** use `Random.Shared` in newer .NET versions ([f87fa65](https://github.com/anthropics/anthropic-sdk-csharp/commit/f87fa6582c33d0fc124c3c08db9911b2ea46b0b0))
* **internal:** use better test examples ([df69317](https://github.com/anthropics/anthropic-sdk-csharp/commit/df69317d1af83dc9f596d8262aa9179105106d9b))

## 12.0.1 (2025-12-18)

Full Changelog: [Anthropic-v12.0.0...Anthropic-v12.0.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v12.0.0...Anthropic-v12.0.1)

### Documentation

* fix typos and resolve merge conflict in CHANGELOG ([#78](https://github.com/anthropics/anthropic-sdk-csharp/issues/78)) ([a6ccfa7](https://github.com/anthropics/anthropic-sdk-csharp/commit/a6ccfa7968391a00dc92db625e4344d252eb3c03))

## 12.0.0 (2025-12-10)

Full Changelog: [Anthropic-v11.0.0...Anthropic-v12.0.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/Anthropic-v11.0.0...Anthropic-v12.0.0)

### ⚠ BREAKING CHANGES

* **client:** use readonly types for properties

### Features

* add Foundry client ([5f87e12](https://github.com/anthropics/anthropic-sdk-csharp/commit/5f87e129a262d8a373e5e10bcca4196cf5db0394))
* **api:** add claude-opus-4-1-20250805 ([c38689c](https://github.com/anthropics/anthropic-sdk-csharp/commit/c38689ce56b61bd5259785cd0478c8cecdf01630))
* **api:** add support for Search Result Content Blocks ([3300718](https://github.com/anthropics/anthropic-sdk-csharp/commit/33007185312999c941e9ece33dde30b397e1b2ec))
* **api:** add support for structured outputs beta ([a809be6](https://github.com/anthropics/anthropic-sdk-csharp/commit/a809be6a3bddca622662670044c480ecdfec83eb))
* **api:** adds support for Claude Opus 4.5, Effort, Advanced Tool Use Features, Autocompaction, and Computer Use v5 ([144a820](https://github.com/anthropics/anthropic-sdk-csharp/commit/144a8209e522f5bba2174b1efd3d5607a2d7c145))
* **api:** adds support for Documents in tool results ([a7b5086](https://github.com/anthropics/anthropic-sdk-csharp/commit/a7b5086b8dd0211e723b4d6f9b903091df387d37))
* **api:** adds support for text_editor_20250728 tool ([159d728](https://github.com/anthropics/anthropic-sdk-csharp/commit/159d7280cc3347b2241833ec32e64ddd8d467fbf))
* **api:** adds support for web_fetch_20250910 tool ([1d12859](https://github.com/anthropics/anthropic-sdk-csharp/commit/1d128598434a110447606a22c69394f9e24262d5))
* **api:** makes 1 hour TTL Cache Control generally available ([84b1ad3](https://github.com/anthropics/anthropic-sdk-csharp/commit/84b1ad3530ecf8f6fdb3c6dcd12e9a6331add9b4))
* **api:** removed older deprecated models ([f5aafba](https://github.com/anthropics/anthropic-sdk-csharp/commit/f5aafbabd37dce4c3d14e3a8925bd9fde926bbd3))
* **api:** rename C# package to Anthropic ([83b024f](https://github.com/anthropics/anthropic-sdk-csharp/commit/83b024f68676a9a244650172ec46352814fe3669))
* **api:** search result content blocks ([e4368ee](https://github.com/anthropics/anthropic-sdk-csharp/commit/e4368ee1df5de9963ecd5295db7adaa2f882b776))
* **api:** update PHP and C# ([d63878a](https://github.com/anthropics/anthropic-sdk-csharp/commit/d63878a830159b05ad5262de680cbd3c1cd1dd99))
* **api:** update to desired NuGet name ([c4b6820](https://github.com/anthropics/anthropic-sdk-csharp/commit/c4b682000227c3daf1b6c854f7b4b3fe316aec45))
* **betas:** add context-1m-2025-08-07 ([f65802a](https://github.com/anthropics/anthropic-sdk-csharp/commit/f65802a33c9474d32774a4aabae84ff53403acf8))
* **ci:** add publishing flow for nuget ([487ac2e](https://github.com/anthropics/anthropic-sdk-csharp/commit/487ac2e31527626cf2105bb3209faa49ddb1654a))
* **client:** add implicit conversions to enums ([324f263](https://github.com/anthropics/anthropic-sdk-csharp/commit/324f263ccdee745b3f815abb17c09310146e56c0))
* **client:** add some convenience constructors ([e2541e1](https://github.com/anthropics/anthropic-sdk-csharp/commit/e2541e10315a9304f4925fdafffc2494ab62a20f))
* **client:** add streaming methods ([b394064](https://github.com/anthropics/anthropic-sdk-csharp/commit/b394064caef025f0a8cacfc299dc1dbe9636b1c8))
* **client:** add switch and match helpers for unions ([d44a80c](https://github.com/anthropics/anthropic-sdk-csharp/commit/d44a80c8872f1fca137fbbfb4ed41c178ebe3c35))
* **client:** add x-stainless-retry-count ([ad0fba4](https://github.com/anthropics/anthropic-sdk-csharp/commit/ad0fba4c807bed061f3a79d39d12572fd6668452))
* **client:** additional methods for positional params ([08c27c6](https://github.com/anthropics/anthropic-sdk-csharp/commit/08c27c6a4cb45b886be44babbb51bf4934add374))
* **client:** additional methods for positional params ([8bc6323](https://github.com/anthropics/anthropic-sdk-csharp/commit/8bc6323c38ce551f995bec5e4b1584460b7f037b))
* **client:** adds support for code-execution-2025-08-26 tool ([5be3c78](https://github.com/anthropics/anthropic-sdk-csharp/commit/5be3c787f331d2dcaae55f1ed900b6cc04052818))
* **client:** allow omitting all params object when all optional ([68a792f](https://github.com/anthropics/anthropic-sdk-csharp/commit/68a792f6591d02d8fce140949831a84b21eed686))
* **client:** automatically set constants for user ([bb1343e](https://github.com/anthropics/anthropic-sdk-csharp/commit/bb1343ef5311c535a0836e83c65e156483eb4a45))
* **client:** basic paginated endpoint support ([4766f1e](https://github.com/anthropics/anthropic-sdk-csharp/commit/4766f1ec369b01863ce96a22264f40d9f953f412))
* **client:** implement implicit union casts ([e36b8fa](https://github.com/anthropics/anthropic-sdk-csharp/commit/e36b8fa372c81c387298bd2e700a74a0dac2c8d1))
* **client:** improve csproj ([0874d78](https://github.com/anthropics/anthropic-sdk-csharp/commit/0874d78b4d9418277b0912f88f251154c5cef3e5))
* **client:** improve model names ([18a0af9](https://github.com/anthropics/anthropic-sdk-csharp/commit/18a0af9f5d5eca5e0b1267c213e35d748ca3a0a0))
* **client:** improve signature of `trypickx` methods ([620b39b](https://github.com/anthropics/anthropic-sdk-csharp/commit/620b39bd653c5c5fbdf3ddd0d8bfe3921ec9c81f))
* **client:** improve some names ([8d28ac4](https://github.com/anthropics/anthropic-sdk-csharp/commit/8d28ac49a9a77b1486607c4fd4ddcfb40a138a3c))
* **client:** make union deserialization more robust ([26d42da](https://github.com/anthropics/anthropic-sdk-csharp/commit/26d42dae0039f709e4ca33449c9567bbc0ff689b))
* **client:** make union deserialization more robust ([f85bc36](https://github.com/anthropics/anthropic-sdk-csharp/commit/f85bc367ad3f076d36b233cc956768fea226d1ae))
* **client:** shorten union variant names ([c397c9b](https://github.com/anthropics/anthropic-sdk-csharp/commit/c397c9bda8cfde000e9b092fb0f384695a9993cd))
* **internal:** allow overriding mock url via `TEST_API_BASE_URL` env ([f14a23c](https://github.com/anthropics/anthropic-sdk-csharp/commit/f14a23c5b6065a377bf273189c5cf4d5b1826250))


### Bug Fixes

* **client:** better type names ([057bf2d](https://github.com/anthropics/anthropic-sdk-csharp/commit/057bf2ddf817d443f86fe5913cf5399705c65914))
* **client:** check response status when `MaxRetries = 0` ([6e568ec](https://github.com/anthropics/anthropic-sdk-csharp/commit/6e568ec525ca23e933660c6fec61fc81c27f9f7c))
* **client:** compilation error ([56d1c41](https://github.com/anthropics/anthropic-sdk-csharp/commit/56d1c41dbcca95ddbd40cb296ebe516a3598b30d))
* **client:** handle multiple auth options gracefully ([a5fdd62](https://github.com/anthropics/anthropic-sdk-csharp/commit/a5fdd6218b188cb45e9a10304edd40334261d272))
* **client:** handling of null value type ([eb6a775](https://github.com/anthropics/anthropic-sdk-csharp/commit/eb6a775164392f1a55bdfecee3ac402b5a0fdd0a))
* **client:** improve model validation ([b77753e](https://github.com/anthropics/anthropic-sdk-csharp/commit/b77753e46cad3eda6ef37f4ad2df2066199b1a14))
* **client:** return correct type for foundry#WithOptions ([#18](https://github.com/anthropics/anthropic-sdk-csharp/issues/18)) ([9ff2124](https://github.com/anthropics/anthropic-sdk-csharp/commit/9ff2124a9190269ff4a469b6e8c9f6b895f8d2d2))
* **client:** return correct type for foundry#WithOptions ([#18](https://github.com/anthropics/anthropic-sdk-csharp/issues/18)) ([f814a46](https://github.com/anthropics/anthropic-sdk-csharp/commit/f814a460503abf7fdf7a824b5bf446ef74d60f28))
* **client:** support non-optional client options ([fadaa63](https://github.com/anthropics/anthropic-sdk-csharp/commit/fadaa63599a9411094aede97aa59084916a3de6d))
* **client:** update custom code for readonly ([#198](https://github.com/anthropics/anthropic-sdk-csharp/issues/198)) ([e3c26f1](https://github.com/anthropics/anthropic-sdk-csharp/commit/e3c26f1fb586a8a4de5df1cd08618d73b36006f0))
* **client:** use readonly types for properties ([cd28fd5](https://github.com/anthropics/anthropic-sdk-csharp/commit/cd28fd566402011eed8f369bcc9173119cb1b262))
* **client:** with expressions for models ([b42ce94](https://github.com/anthropics/anthropic-sdk-csharp/commit/b42ce9405f04d3f830c2e4bfdeb9c433ba780222))
* **docs:** re-order using statements ([b77bdb2](https://github.com/anthropics/anthropic-sdk-csharp/commit/b77bdb2aa4bcde1a0e21938c1d4be5ea755dfaed))
* **internal:** don't format csproj files ([0b5c2c6](https://github.com/anthropics/anthropic-sdk-csharp/commit/0b5c2c660f8a2882034c6a96dd88ba7b2c98d6e8))
* **internal:** minor project fixes ([3c344e2](https://github.com/anthropics/anthropic-sdk-csharp/commit/3c344e2db929ed43cc49854c791ea10e5e42489c))
* **internal:** prefer to use implicit instantiation when possible ([b869753](https://github.com/anthropics/anthropic-sdk-csharp/commit/b86975337839d95e151e27421c84566ad0c6ecd7))
* **internal:** remove unused null class ([c46f844](https://github.com/anthropics/anthropic-sdk-csharp/commit/c46f844118f54ca85615794d420c8b4202761f27))
* **internal:** various minor code fixes ([136162a](https://github.com/anthropics/anthropic-sdk-csharp/commit/136162addc0812087d051e8e5844226f31eda895))
* remove bad preprocessor directive ([9420cfd](https://github.com/anthropics/anthropic-sdk-csharp/commit/9420cfd8cb741c0e5c79491e04ed4ea6df284f52))
* use correct header name ([c83471e](https://github.com/anthropics/anthropic-sdk-csharp/commit/c83471e37ec40cc70b5fccc5f125f731353699be))
* use correct version ([aeba41c](https://github.com/anthropics/anthropic-sdk-csharp/commit/aeba41c844ba58fe59a56090dd78fd794ad07a8b))
* use correct versions ([7c97d7f](https://github.com/anthropics/anthropic-sdk-csharp/commit/7c97d7f19c6937a2dacb666b05b9b9d040d677c7))
* use correct versions ([c78c8db](https://github.com/anthropics/anthropic-sdk-csharp/commit/c78c8db4b6effa6b1438bb879bcafdad2d155808))


### Performance Improvements

* **client:** use async deserialization in `HttpResponse` ([293020b](https://github.com/anthropics/anthropic-sdk-csharp/commit/293020b5e84414b751218f0c157ab49e9fb44980))


### Chores

* **api:** remove unsupported endpoints ([d318ba7](https://github.com/anthropics/anthropic-sdk-csharp/commit/d318ba7c3c652b813fe81316ac5d5110fd8ebcb2))
* **api:** update BetaCitationSearchResultLocation ([801a222](https://github.com/anthropics/anthropic-sdk-csharp/commit/801a222c8eeaa43625bdc078ef9da8ffec9351e4))
* **client:** add TextEditor_20250429 tool ([adee5b4](https://github.com/anthropics/anthropic-sdk-csharp/commit/adee5b42af4ac04e3569570aca45a931aa16dd6f))
* **client:** change name of underlying properties for models and params ([75a2cce](https://github.com/anthropics/anthropic-sdk-csharp/commit/75a2ccecefaf3fff5a07138a3c38ff0b9b9df476))
* **client:** deprecate some symbols ([08bfad9](https://github.com/anthropics/anthropic-sdk-csharp/commit/08bfad97735fda235d92655adae05be45d51eac0))
* **client:** improve union validation ([d86c38d](https://github.com/anthropics/anthropic-sdk-csharp/commit/d86c38d5ab783c07b67f95c581d44e644f48b0d2))
* **client:** make some interfaces internal ([476e69e](https://github.com/anthropics/anthropic-sdk-csharp/commit/476e69e077869ce56271dfe69837a02ea1d66811))
* **client:** swap `[@params](https://github.com/params)` to better name ([3d8e0d9](https://github.com/anthropics/anthropic-sdk-csharp/commit/3d8e0d96ba2e7e6d1c2aaf4da3848647bd6d5e1f))
* **client:** update namespace imports ([764df51](https://github.com/anthropics/anthropic-sdk-csharp/commit/764df5100097db98afeac71075e94eb84d4f5572))
* fix ci ([#196](https://github.com/anthropics/anthropic-sdk-csharp/issues/196)) ([8dede61](https://github.com/anthropics/anthropic-sdk-csharp/commit/8dede6176cb86e1ae85db9c8d0fae50c595ef964))
* **internal:** add logo to nuget package ([#181](https://github.com/anthropics/anthropic-sdk-csharp/issues/181)) ([e01f08d](https://github.com/anthropics/anthropic-sdk-csharp/commit/e01f08dbd35f05c3ecc964eb040312b4f7ca6713))
* **internal:** add tests for constants ([25b6f4f](https://github.com/anthropics/anthropic-sdk-csharp/commit/25b6f4f526fdc2b268ac850f2d73cdb5d39cb685))
* **internal:** clean up diffs vs codegen ([53b2d3c](https://github.com/anthropics/anthropic-sdk-csharp/commit/53b2d3cd5cc2d852deceba162f1482f0013af05b))
* **internal:** codegen related update ([fb6b738](https://github.com/anthropics/anthropic-sdk-csharp/commit/fb6b7383219e9fef56cdf0786170f1943249b9c7))
* **internal:** codegen related update ([135523a](https://github.com/anthropics/anthropic-sdk-csharp/commit/135523aad5f9df5ee22a25f4ba7670335f2b8647))
* **internal:** equality and more unit tests ([f270a7e](https://github.com/anthropics/anthropic-sdk-csharp/commit/f270a7ecbef5fb86d1193b48ae957ac1f3b4f563))
* **internal:** refactor tests to de-duplicate client instantiation logic ([f14a23c](https://github.com/anthropics/anthropic-sdk-csharp/commit/f14a23c5b6065a377bf273189c5cf4d5b1826250))
* **internal:** remove redundant keyword ([72e07e7](https://github.com/anthropics/anthropic-sdk-csharp/commit/72e07e7e8de33aa73203afa64d91ec6860a98283))
* **internal:** remove unnecessary internal aliasing ([d210122](https://github.com/anthropics/anthropic-sdk-csharp/commit/d2101221fc498b57c60593896491751a6c77f9d8))
* **internal:** rename parameters ([0013847](https://github.com/anthropics/anthropic-sdk-csharp/commit/0013847d2d7db6f4611b6c863f74b11a442310a1))
* **internal:** stop running whitespace lint ([f14a23c](https://github.com/anthropics/anthropic-sdk-csharp/commit/f14a23c5b6065a377bf273189c5cf4d5b1826250))
* **internal:** suppress diagnostic for .netstandard2.0 ([9ede62d](https://github.com/anthropics/anthropic-sdk-csharp/commit/9ede62de370abcad1fc1a5211700a6c967d360ca))
* **internal:** suppress diagnostic for .netstandard2.0 ([1b0714d](https://github.com/anthropics/anthropic-sdk-csharp/commit/1b0714dc78ba2e69ab149d7cf768963379ec73e5))
* **internal:** update csproj formatting ([6036c7f](https://github.com/anthropics/anthropic-sdk-csharp/commit/6036c7fa2683bc18299fa6d994b4cd117988d86a))
* **internal:** use nicer generic names ([00c3c7e](https://github.com/anthropics/anthropic-sdk-csharp/commit/00c3c7e215233ff0882930db8dc8177c22b85165))
* update formatting ([8b06f4f](https://github.com/anthropics/anthropic-sdk-csharp/commit/8b06f4f14153b608acbe1f00461a055e3c74d553))
* use non-aliased `using` ([ba9d1ac](https://github.com/anthropics/anthropic-sdk-csharp/commit/ba9d1ac2f5b3e86dc4fcf9f5857e550a40ec8995))


### Documentation

* add more comments ([8ade211](https://github.com/anthropics/anthropic-sdk-csharp/commit/8ade21175fb18a01e79a8393e49ee163c50e9e94))
* add more comments ([915d808](https://github.com/anthropics/anthropic-sdk-csharp/commit/915d80832dc1e11b212048081ce55255fe5b1024))
* **client:** add more property comments ([a3e973b](https://github.com/anthropics/anthropic-sdk-csharp/commit/a3e973b0e6d057e58e6f0bd08c8a5635da896974))
* **internal:** add warning about implementing interface ([2171969](https://github.com/anthropics/anthropic-sdk-csharp/commit/217196968fa67df4ef967333c1e0ed423d4fe1e6))


### Refactors

* **client:** make unknown variants implicit ([7b966ab](https://github.com/anthropics/anthropic-sdk-csharp/commit/7b966ab3dbfd1d41998fb0ab71f8f1ae9e0d625a))
* **client:** make unknown variants implicit ([eb0e5b6](https://github.com/anthropics/anthropic-sdk-csharp/commit/eb0e5b628d7090adc34300775043ecd26ccfffaf))
* **client:** refine enum representation ([a3e973b](https://github.com/anthropics/anthropic-sdk-csharp/commit/a3e973b0e6d057e58e6f0bd08c8a5635da896974))
* **client:** use `System.Net.ServerSentEvents` ([b733f32](https://github.com/anthropics/anthropic-sdk-csharp/commit/b733f32912e9b5a0ff1bd90c9a56de8ba14950a2))
* **client:** use plural for service namespace ([843da53](https://github.com/anthropics/anthropic-sdk-csharp/commit/843da53c91a4e925298aae8907f8990b7e13de9e))
* **internal:** remove abstract static methods ([a1e13bb](https://github.com/anthropics/anthropic-sdk-csharp/commit/a1e13bbf38dfa84858fe31e9418d80fe1284bebb))
* **internal:** share get/set logic ([eb6a775](https://github.com/anthropics/anthropic-sdk-csharp/commit/eb6a775164392f1a55bdfecee3ac402b5a0fdd0a))

## 11.0.0 (2025-12-01)

Full Changelog: [v10.4.0...v11.0.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/v10.4.0...v11.0.0)

### ⚠ BREAKING CHANGES

* **client:** use readonly types for properties

### Features

* **client:** improve csproj ([f9e5956](https://github.com/anthropics/anthropic-sdk-csharp/commit/f9e5956ba1f2ef3942f837a916c58c293dd933e8))


### Bug Fixes

* **client:** update custom code for readonly ([#198](https://github.com/anthropics/anthropic-sdk-csharp/issues/198)) ([11cdfa4](https://github.com/anthropics/anthropic-sdk-csharp/commit/11cdfa4f1e626fbbeccccea2ef8152665a70cabf))
* **client:** use readonly types for properties ([1d78f38](https://github.com/anthropics/anthropic-sdk-csharp/commit/1d78f38be82098a5f27fbd7f32b7a89fae3de844))
* **internal:** running net462 tests on ci ([23ca28a](https://github.com/anthropics/anthropic-sdk-csharp/commit/23ca28ab7f8b640e16aa08a164522c6122ecf1dc))
* release please config for foundry ([#52](https://github.com/anthropics/anthropic-sdk-csharp/issues/52)) ([45d4b76](https://github.com/anthropics/anthropic-sdk-csharp/commit/45d4b76048b9b5a574cf39cbb2b921e9db1277e1))


### Performance Improvements

* **client:** use async deserialization in `HttpResponse` ([1ce5af7](https://github.com/anthropics/anthropic-sdk-csharp/commit/1ce5af76ffbb7742c796240877f79f91ffdb49fb))


### Chores

* **client:** update namespace imports ([9d89414](https://github.com/anthropics/anthropic-sdk-csharp/commit/9d89414d410ada2667c6c1760877a6c862f7e9c5))
* fix ci ([#196](https://github.com/anthropics/anthropic-sdk-csharp/issues/196)) ([98beb5b](https://github.com/anthropics/anthropic-sdk-csharp/commit/98beb5bb6374969c9ccd40ff8553888bcb399fdf))
* **internal:** clean up diffs vs codegen ([ba8adc6](https://github.com/anthropics/anthropic-sdk-csharp/commit/ba8adc6ff59b060ad5c13d14fb5518b83564fee7))
* **internal:** fix release please config ([2732101](https://github.com/anthropics/anthropic-sdk-csharp/commit/27321011bea2ac4e3fbb591d4e81021e09469699))
* **internal:** set up cron release job ([2d1499c](https://github.com/anthropics/anthropic-sdk-csharp/commit/2d1499c142f635791ece0b62bd4d2827933d2d4d))
* **internal:** suppress diagnostic for .netstandard2.0 ([e781b24](https://github.com/anthropics/anthropic-sdk-csharp/commit/e781b24eaffd66d2a42b5994728fa09064b4314e))
* sync with release-please ([6c74dff](https://github.com/anthropics/anthropic-sdk-csharp/commit/6c74dff7c2c11aeac75ccb58f73fa06d9b380912))
* sync with release-please ([c0845ae](https://github.com/anthropics/anthropic-sdk-csharp/commit/c0845ae273c871b27ca9379392432a0bb37dc617))


### Documentation

* add more comments ([d4c4825](https://github.com/anthropics/anthropic-sdk-csharp/commit/d4c48257d26d2d394d5c15e475fe4875d42640e2))
* correct reqs ([0c67249](https://github.com/anthropics/anthropic-sdk-csharp/commit/0c672493b1c821d86fbcc31c06656eda4cdf739f))

## 10.4.0 (2025-11-25)

Full Changelog: [v10.3.0...v10.4.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/v10.3.0...v10.4.0)

### Features

* **client:** support .NET Standard 2.0 ([70928cd](https://github.com/anthropics/anthropic-sdk-csharp/commit/70928cdd02452b2b7ad37f419b43d92680e02f9d))


### Bug Fixes

* **internal:** don't format csproj files ([76affbf](https://github.com/anthropics/anthropic-sdk-csharp/commit/76affbf85b3f9c04bd500020644660265d361fb6))


### Chores

* **internal:** add logo to nuget package ([#181](https://github.com/anthropics/anthropic-sdk-csharp/issues/181)) ([f2ca130](https://github.com/anthropics/anthropic-sdk-csharp/commit/f2ca130ab65ec6db6ce164a33a7a820de5187e1a))
* **internal:** remove redundant keyword ([f33f185](https://github.com/anthropics/anthropic-sdk-csharp/commit/f33f185da453cc9c8293891cb653964d085e362e))
* remove .keep ([#37](https://github.com/anthropics/anthropic-sdk-csharp/issues/37)) ([3974964](https://github.com/anthropics/anthropic-sdk-csharp/commit/3974964dbf738d0a265f77482e3c9fecefdc5f67))


### Refactors

* **internal:** remove abstract static methods ([3a3dffe](https://github.com/anthropics/anthropic-sdk-csharp/commit/3a3dffedbc11260c1b5e65606671f9898af9531b))

## 10.3.0 (2025-11-24)

Full Changelog: [v10.2.1...v10.3.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/v10.2.1...v10.3.0)

### Features

* **api:** adds support for Claude Opus 4.5, Effort, Advance Tool Use Features, Autocompaction, and Computer Use v5 ([144a820](https://github.com/anthropics/anthropic-sdk-csharp/commit/144a8209e522f5bba2174b1efd3d5607a2d7c145))


### Bug Fixes

* **internal:** install csharpier during ci lint phase ([8898df9](https://github.com/anthropics/anthropic-sdk-csharp/commit/8898df9bf709867ddf3851bd5f5c0acbd8d90764))
* **internal:** minor project fixes ([3c344e2](https://github.com/anthropics/anthropic-sdk-csharp/commit/3c344e2db929ed43cc49854c791ea10e5e42489c))
* **internal:** remove release notes from foundry readme ([afeaa2f](https://github.com/anthropics/anthropic-sdk-csharp/commit/afeaa2f526c3818c244bb351b4dad56a59883395))


### Chores

* **client:** change name of underlying properties for models and params ([75a2cce](https://github.com/anthropics/anthropic-sdk-csharp/commit/75a2ccecefaf3fff5a07138a3c38ff0b9b9df476))
* formatting ([6850900](https://github.com/anthropics/anthropic-sdk-csharp/commit/6850900ae2b8f5da55381988af5d4cb5b2ee4351))
* **internal:** update release please config ([980d7fd](https://github.com/anthropics/anthropic-sdk-csharp/commit/980d7fd21375f9125c0bd0f58a378a081bfa11bb))

## 10.2.1 (2025-11-20)

Full Changelog: [v10.2.0...v10.2.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/v10.2.0...v10.2.1)

## 10.2.0 (2025-11-20)

Full Changelog: [v10.1.2...v10.2.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/v10.1.2...v10.2.0)

### Features

* **client:** additional methods for positional params ([8bc6323](https://github.com/anthropics/anthropic-sdk-csharp/commit/8bc6323c38ce551f995bec5e4b1584460b7f037b))


### Bug Fixes

* **client:** return correct type for foundry#WithOptions ([#18](https://github.com/anthropics/anthropic-sdk-csharp/issues/18)) ([f814a46](https://github.com/anthropics/anthropic-sdk-csharp/commit/f814a460503abf7fdf7a824b5bf446ef74d60f28))
* use correct versions ([c78c8db](https://github.com/anthropics/anthropic-sdk-csharp/commit/c78c8db4b6effa6b1438bb879bcafdad2d155808))


### Refactors

* **client:** make unknown variants implicit ([eb0e5b6](https://github.com/anthropics/anthropic-sdk-csharp/commit/eb0e5b628d7090adc34300775043ecd26ccfffaf))

## 10.1.2 (2025-11-18)

Full Changelog: [v10.1.1...v10.1.2](https://github.com/anthropics/anthropic-sdk-csharp/compare/v10.1.1...v10.1.2)

### Bug Fixes

* use correct version ([a808311](https://github.com/anthropics/anthropic-sdk-csharp/commit/a8083119584c82ec26e1d74f980b6c021e1fbb10))

## 10.1.1 (2025-11-18)

Full Changelog: [v10.1.0...v10.1.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/v10.1.0...v10.1.1)

## 10.1.0 (2025-11-18)

Full Changelog: [v10.0.1...v10.1.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/v10.0.1...v10.1.0)

### Features

* add Foundry client ([8ddea23](https://github.com/anthropics/anthropic-sdk-csharp/commit/8ddea2363a799b366740779703f074fbe8dadf56))

## 10.0.1 (2025-11-18)

Full Changelog: [v0.2.0...v10.0.1](https://github.com/anthropics/anthropic-sdk-csharp/compare/v0.2.0...v10.0.1)

### ⚠ BREAKING CHANGES

* **client:** improve names of some types
* **client:** use `DateTimeOffset` instead of `DateTime`
* **client:** flatten service namespaces
* **client:** interpret null as omitted in some properties

### Features

* **api:** add file download method ([a03d526](https://github.com/anthropics/anthropic-sdk-csharp/commit/a03d5267282ba893e96ca96c70c7b28326076d1a))
* **api:** add support for structured outputs beta ([17ea9b3](https://github.com/anthropics/anthropic-sdk-csharp/commit/17ea9b388f10cfe621af9aeb9f3ddd799027fc09))
* **api:** rename C# package to Anthropic ([2ba3485](https://github.com/anthropics/anthropic-sdk-csharp/commit/2ba34850dcd783b672aff1371970db7e5f0abc14))
* **client:** add `HttpResponse.ReadAsStream` method ([677857b](https://github.com/anthropics/anthropic-sdk-csharp/commit/677857b53e4bcfbc3f6a7b0d3cd7e2c9af86c9cd))
* **client:** add cancellation token support ([bf4c0e5](https://github.com/anthropics/anthropic-sdk-csharp/commit/bf4c0e57952376844c27f63311e70cb903c5897c))
* **client:** add per-resource headers ([1d7658a](https://github.com/anthropics/anthropic-sdk-csharp/commit/1d7658ad37ade9ed4d5a73521f72cb3a389535de))
* **client:** add retries support ([3327c9b](https://github.com/anthropics/anthropic-sdk-csharp/commit/3327c9b2fd704a2807a9d4453d1c99c7f12e97f9))
* **client:** add some implicit operators ([bf26da8](https://github.com/anthropics/anthropic-sdk-csharp/commit/bf26da89cad05f586a7f24fbcf0ad5adcfefc44f))
* **client:** send `User-Agent` header ([e8a0844](https://github.com/anthropics/anthropic-sdk-csharp/commit/e8a08449899460d22522336714d86264755e1a57))
* **client:** send `X-Stainless-Arch` header ([d66d180](https://github.com/anthropics/anthropic-sdk-csharp/commit/d66d180ff7c04aff7ec53cfefaa1dff0236ce53c))
* **client:** send `X-Stainless-Lang` and `X-Stainless-OS` headers ([bcc30e9](https://github.com/anthropics/anthropic-sdk-csharp/commit/bcc30e9a754798c96d28516d556e40c4e8cbf802))
* **client:** send `X-Stainless-Package-Version` headers ([84bf583](https://github.com/anthropics/anthropic-sdk-csharp/commit/84bf583218f56682972add2c77784c88700eff53))
* **client:** send `X-Stainless-Runtime` and `X-Stainless-Runtime-Version` ([94d2581](https://github.com/anthropics/anthropic-sdk-csharp/commit/94d25812e111657e81e9f7c27dfdab97c0af82f4))
* **client:** send `X-Stainless-Timeout` header ([95ec578](https://github.com/anthropics/anthropic-sdk-csharp/commit/95ec578685f65b8ff008b35b4cf43f289107dc86))
* **client:** validate constant values ([493a9ef](https://github.com/anthropics/anthropic-sdk-csharp/commit/493a9efb26479cf26e21d7c7c95b70507c0d3dc9))
* **csharp:** enable nuget publishing ([4a4a1bc](https://github.com/anthropics/anthropic-sdk-csharp/commit/4a4a1bccd369b7f7b38db636c2f5846c43b7d826))
* **docs:** add package/version notice ([76b74eb](https://github.com/anthropics/anthropic-sdk-csharp/commit/76b74eb7f1aaee9ba6cb1844b061aee8c1288633))
* **docs:** Semver warning ([55c20ba](https://github.com/anthropics/anthropic-sdk-csharp/commit/55c20bad38b05b7a2ec166ca403214833103b9c1))
* **docs:** tweak readme notice ([82d5990](https://github.com/anthropics/anthropic-sdk-csharp/commit/82d5990cb33ba6acc55d12954c94aafaa75b7f7d))
* **docs:** Update README for nuget (instead of just github) ([6bde0b4](https://github.com/anthropics/anthropic-sdk-csharp/commit/6bde0b45452e1ecde305ebace0b8a063ac205e40))
* **docs:** Update version refs in README ([70d787d](https://github.com/anthropics/anthropic-sdk-csharp/commit/70d787dcc7d47a79e47814209f81a1366a3460c7))


### Bug Fixes

* **client:** interpret null as omitted in some properties ([56059db](https://github.com/anthropics/anthropic-sdk-csharp/commit/56059db7047e7263cbd666f19293985577f8339d))
* **client:** use `DateTimeOffset` instead of `DateTime` ([dbc7f6f](https://github.com/anthropics/anthropic-sdk-csharp/commit/dbc7f6f086dd0a75d869c1c683fa3c245c18f548))
* use correct header name ([f6d0942](https://github.com/anthropics/anthropic-sdk-csharp/commit/f6d0942657fd87bc7b479602e1e913f404da0bb7))


### Performance Improvements

* **client:** optimize header creation ([3d37bb5](https://github.com/anthropics/anthropic-sdk-csharp/commit/3d37bb54241981dfbfdfc7a8f69c2430de808bfb))


### Chores

* **client:** deprecate some symbols ([b3446f6](https://github.com/anthropics/anthropic-sdk-csharp/commit/b3446f6d62f8d6e53a6871aee5979903f6b04498))
* **internal:** add prism log file to gitignore ([8588901](https://github.com/anthropics/anthropic-sdk-csharp/commit/8588901ed4a32880165b344246bc3b8c1dc2464d))
* **internal:** codegen related update ([cf3f5d5](https://github.com/anthropics/anthropic-sdk-csharp/commit/cf3f5d5f9af0f066c53c2dcb0d27bed5f602edce))
* **internal:** delete empty test files ([a79abd1](https://github.com/anthropics/anthropic-sdk-csharp/commit/a79abd17f32d1313f77365faf0fed8d004ff48c3))
* **internal:** improve devcontainer ([ab246ff](https://github.com/anthropics/anthropic-sdk-csharp/commit/ab246ffcde051808c017d73c46d18a769ec7d2c0))
* **internal:** minor improvements to csproj and gitignore ([bf94b8c](https://github.com/anthropics/anthropic-sdk-csharp/commit/bf94b8c15a7f296780660134ceb251e28ee0ed23))
* **internal:** reduce import qualification ([137c8b4](https://github.com/anthropics/anthropic-sdk-csharp/commit/137c8b4b2103d5b510698629359e7ef2a28512ad))
* **internal:** update release please config ([bd94183](https://github.com/anthropics/anthropic-sdk-csharp/commit/bd9418322fe76a3c7db57375ddb2f0ba8ee49543))


### Documentation

* **client:** document max retries ([e1f611f](https://github.com/anthropics/anthropic-sdk-csharp/commit/e1f611fdd28e19788f0fe843396707d20bb069fa))
* **client:** separate comment content into paragraphs ([1f89605](https://github.com/anthropics/anthropic-sdk-csharp/commit/1f89605692d5cfee120c740098f0a35ccded6d93))
* **internal:** add warning about implementing interface ([5476caf](https://github.com/anthropics/anthropic-sdk-csharp/commit/5476cafac1904b8185fecd56ebbe088136df3ccd))


### Refactors

* **client:** flatten service namespaces ([8de3f66](https://github.com/anthropics/anthropic-sdk-csharp/commit/8de3f666532cf1ed31031587c4819e024e3bfb6f))
* **client:** improve names of some types ([2e52d59](https://github.com/anthropics/anthropic-sdk-csharp/commit/2e52d5996dd0121814b2827eafa3a6fca6f5c3d9))
* **client:** move some defaults out of `ClientOptions` ([d536293](https://github.com/anthropics/anthropic-sdk-csharp/commit/d536293d0cc42d3341437f390587907cc4a8df5e))
* **client:** pass around `ClientOptions` instead of client ([608310d](https://github.com/anthropics/anthropic-sdk-csharp/commit/608310d02a14ccfdaefad3c0f8d921ed98c2375e))

## 0.2.0 (2025-11-05)

Full Changelog: [v0.1.0...v0.2.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/v0.1.0...v0.2.0)

### ⚠ BREAKING CHANGES

* **client:** make models immutable

### Features

* **api:** add ability to clear thinking in context management ([05d2ce6](https://github.com/anthropics/anthropic-sdk-csharp/commit/05d2ce6bc64fe547fe7bc695d383af89caf7a45d))
* **client:** add response validation option ([6130f1b](https://github.com/anthropics/anthropic-sdk-csharp/commit/6130f1bc759bcc6c54cac411f69dd237c7fb40ce))
* **client:** add support for option modification ([e105fba](https://github.com/anthropics/anthropic-sdk-csharp/commit/e105fbad5f26c737c57ce23ad2cbcd81b89bd07e))
* **client:** make models immutable ([f55629c](https://github.com/anthropics/anthropic-sdk-csharp/commit/f55629c40cf51fc43cf3a64ec87e53051f88fee6))
* **client:** support request timeout ([7411046](https://github.com/anthropics/anthropic-sdk-csharp/commit/7411046b4bc02671bd805d96a6c2745df0af4fcc))


### Chores

* **api:** mark older sonnet models as deprecated ([fc00d2b](https://github.com/anthropics/anthropic-sdk-csharp/commit/fc00d2b1dd5f100e523acf6f440e7a32c2452576))
* **client:** simplify field validations ([6130f1b](https://github.com/anthropics/anthropic-sdk-csharp/commit/6130f1bc759bcc6c54cac411f69dd237c7fb40ce))
* **internal:** codegen related update ([2798e0a](https://github.com/anthropics/anthropic-sdk-csharp/commit/2798e0a5fdc81a6076d449a73e8e880eb451b500))
* **internal:** extract `ClientOptions` struct ([7e906c8](https://github.com/anthropics/anthropic-sdk-csharp/commit/7e906c854b0b68e981565df411407039dc6486e9))
* **internal:** full qualify some references ([8a52868](https://github.com/anthropics/anthropic-sdk-csharp/commit/8a528685fbb605a06427773868638ebdcecb97b6))


### Documentation

* **client:** document `WithOptions` ([38352b0](https://github.com/anthropics/anthropic-sdk-csharp/commit/38352b0ec8b3b1d1f98ef08e83437875440cb9ba))
* **client:** document response validation ([0e9f728](https://github.com/anthropics/anthropic-sdk-csharp/commit/0e9f72869c1c85f3e116c17eae5422847e2615fb))
* **client:** document timeout option ([80d8d7f](https://github.com/anthropics/anthropic-sdk-csharp/commit/80d8d7fa0f2251892ee6c17e99c9a8db04334321))
* **client:** improve snippet formatting ([94dc213](https://github.com/anthropics/anthropic-sdk-csharp/commit/94dc21334c5caeb106f5d07971c92c8b4a45aa1a))

## 0.1.0 (2025-10-27)

Full Changelog: [v0.0.1...v0.1.0](https://github.com/anthropics/anthropic-sdk-csharp/compare/v0.0.1...v0.1.0)

### Features

* **api:** add claude-opus-4-1-20250805 ([c38689c](https://github.com/anthropics/anthropic-sdk-csharp/commit/c38689ce56b61bd5259785cd0478c8cecdf01630))
* **api:** add support for Search Result Content Blocks ([3300718](https://github.com/anthropics/anthropic-sdk-csharp/commit/33007185312999c941e9ece33dde30b397e1b2ec))
* **api:** adding support for agent skills ([4acc546](https://github.com/anthropics/anthropic-sdk-csharp/commit/4acc546f3d2117c098bf5eada070a83e619dbe5f))
* **api:** adds support for Claude Sonnet 4.5 and context management features ([bab904c](https://github.com/anthropics/anthropic-sdk-csharp/commit/bab904c771612cde421696bda8616819024e863e))
* **api:** adds support for Documents in tool results ([a7b5086](https://github.com/anthropics/anthropic-sdk-csharp/commit/a7b5086b8dd0211e723b4d6f9b903091df387d37))
* **api:** adds support for text_editor_20250728 tool ([159d728](https://github.com/anthropics/anthropic-sdk-csharp/commit/159d7280cc3347b2241833ec32e64ddd8d467fbf))
* **api:** adds support for web_fetch_20250910 tool ([74a7a92](https://github.com/anthropics/anthropic-sdk-csharp/commit/74a7a923abf5eef3ba34d6b2dda23a0e038d1064))
* **api:** makes 1 hour TTL Cache Control generally available ([84b1ad3](https://github.com/anthropics/anthropic-sdk-csharp/commit/84b1ad3530ecf8f6fdb3c6dcd12e9a6331add9b4))
* **api:** manual updates ([1528d71](https://github.com/anthropics/anthropic-sdk-csharp/commit/1528d714aee94bec3e0218e3f12d207fb5178878))
* **api:** removed older deprecated models ([f5aafba](https://github.com/anthropics/anthropic-sdk-csharp/commit/f5aafbabd37dce4c3d14e3a8925bd9fde926bbd3))
* **api:** search result content blocks ([e4368ee](https://github.com/anthropics/anthropic-sdk-csharp/commit/e4368ee1df5de9963ecd5295db7adaa2f882b776))
* **api:** update PHP and C# ([d63878a](https://github.com/anthropics/anthropic-sdk-csharp/commit/d63878a830159b05ad5262de680cbd3c1cd1dd99))
* **api:** update to desired NuGet name ([c4b6820](https://github.com/anthropics/anthropic-sdk-csharp/commit/c4b682000227c3daf1b6c854f7b4b3fe316aec45))
* **betas:** add context-1m-2025-08-07 ([f65802a](https://github.com/anthropics/anthropic-sdk-csharp/commit/f65802a33c9474d32774a4aabae84ff53403acf8))
* **ci:** add publishing flow for nuget ([487ac2e](https://github.com/anthropics/anthropic-sdk-csharp/commit/487ac2e31527626cf2105bb3209faa49ddb1654a))
* **ci:** implement test/lint ci ([b34d54a](https://github.com/anthropics/anthropic-sdk-csharp/commit/b34d54ab994e80cb9a57721bfef817f857b4a0b9))
* **client:** add and set all client ops ([3dee455](https://github.com/anthropics/anthropic-sdk-csharp/commit/3dee45538cd1f65cfa6da729ab9c3e6b47dafab7))
* **client:** add implicit conversions to enums ([324f263](https://github.com/anthropics/anthropic-sdk-csharp/commit/324f263ccdee745b3f815abb17c09310146e56c0))
* **client:** add some convenience constructors ([e2541e1](https://github.com/anthropics/anthropic-sdk-csharp/commit/e2541e10315a9304f4925fdafffc2494ab62a20f))
* **client:** add streaming methods ([b394064](https://github.com/anthropics/anthropic-sdk-csharp/commit/b394064caef025f0a8cacfc299dc1dbe9636b1c8))
* **client:** add switch and match helpers for unions ([d44a80c](https://github.com/anthropics/anthropic-sdk-csharp/commit/d44a80c8872f1fca137fbbfb4ed41c178ebe3c35))
* **client:** adds support for code-execution-2025-08-26 tool ([5be3c78](https://github.com/anthropics/anthropic-sdk-csharp/commit/5be3c787f331d2dcaae55f1ed900b6cc04052818))
* **client:** allow omitting all params object when all optional ([68a792f](https://github.com/anthropics/anthropic-sdk-csharp/commit/68a792f6591d02d8fce140949831a84b21eed686))
* **client:** automatically set constants for user ([bb1343e](https://github.com/anthropics/anthropic-sdk-csharp/commit/bb1343ef5311c535a0836e83c65e156483eb4a45))
* **client:** basic paginated endpoint support ([4766f1e](https://github.com/anthropics/anthropic-sdk-csharp/commit/4766f1ec369b01863ce96a22264f40d9f953f412))
* **client:** implement implicit union casts ([e36b8fa](https://github.com/anthropics/anthropic-sdk-csharp/commit/e36b8fa372c81c387298bd2e700a74a0dac2c8d1))
* **client:** improve model names ([18a0af9](https://github.com/anthropics/anthropic-sdk-csharp/commit/18a0af9f5d5eca5e0b1267c213e35d748ca3a0a0))
* **client:** improve signature of `trypickx` methods ([620b39b](https://github.com/anthropics/anthropic-sdk-csharp/commit/620b39bd653c5c5fbdf3ddd0d8bfe3921ec9c81f))
* **client:** make union deserialization more robust ([26d42da](https://github.com/anthropics/anthropic-sdk-csharp/commit/26d42dae0039f709e4ca33449c9567bbc0ff689b))
* **client:** make union deserialization more robust ([f85bc36](https://github.com/anthropics/anthropic-sdk-csharp/commit/f85bc367ad3f076d36b233cc956768fea226d1ae))
* **client:** refactor exceptions ([e5cfd36](https://github.com/anthropics/anthropic-sdk-csharp/commit/e5cfd364afd96ce37f01a639a6587e7c27801715))
* **client:** refactor unions ([f6b60e3](https://github.com/anthropics/anthropic-sdk-csharp/commit/f6b60e3e4ce82b5442d27989f751c86de0354fc2))
* **client:** shorten union variant names ([c397c9b](https://github.com/anthropics/anthropic-sdk-csharp/commit/c397c9bda8cfde000e9b092fb0f384695a9993cd))
* **internal:** add dedicated build job in ci ([9d46238](https://github.com/anthropics/anthropic-sdk-csharp/commit/9d46238a5bfc3c25276ed63bcc55b26aa42674d7))
* **internal:** add dev container ([e7682c0](https://github.com/anthropics/anthropic-sdk-csharp/commit/e7682c0790e1adbe4b24c9c6cadfb2c6c7c43112))
* **internal:** allow overriding mock url via `TEST_API_BASE_URL` env ([f14a23c](https://github.com/anthropics/anthropic-sdk-csharp/commit/f14a23c5b6065a377bf273189c5cf4d5b1826250))
* **internal:** generate release flow files ([7a759d7](https://github.com/anthropics/anthropic-sdk-csharp/commit/7a759d76d63bd673defaa8a00aeb9c1111ce20a4))


### Bug Fixes

* **client:** better type names ([057bf2d](https://github.com/anthropics/anthropic-sdk-csharp/commit/057bf2ddf817d443f86fe5913cf5399705c65914))
* **client:** compilation error ([56d1c41](https://github.com/anthropics/anthropic-sdk-csharp/commit/56d1c41dbcca95ddbd40cb296ebe516a3598b30d))
* **client:** handle multiple auth options gracefully ([beabac5](https://github.com/anthropics/anthropic-sdk-csharp/commit/beabac5836af2a6bb946605d978cdc1325912aba))
* **client:** improve model validation ([b77753e](https://github.com/anthropics/anthropic-sdk-csharp/commit/b77753e46cad3eda6ef37f4ad2df2066199b1a14))
* **client:** instantiate union variant from list properly ([0db37e5](https://github.com/anthropics/anthropic-sdk-csharp/commit/0db37e5874d4a361048feac13014f25740e5142a))
* **client:** support non-optional client options ([fadaa63](https://github.com/anthropics/anthropic-sdk-csharp/commit/fadaa63599a9411094aede97aa59084916a3de6d))
* **docs:** re-order using statements ([b77bdb2](https://github.com/anthropics/anthropic-sdk-csharp/commit/b77bdb2aa4bcde1a0e21938c1d4be5ea755dfaed))
* **internal:** add message to sse exception ([8481832](https://github.com/anthropics/anthropic-sdk-csharp/commit/8481832fd8861b4f1ec9ed46389716ce0be4589c))
* **internal:** minor bug fixes on model instantiation and union validation ([6d0f0d9](https://github.com/anthropics/anthropic-sdk-csharp/commit/6d0f0d9b399fb1e270f215d130e9e59b37bec627))
* **internal:** prefer to use implicit instantiation when possible ([b869753](https://github.com/anthropics/anthropic-sdk-csharp/commit/b86975337839d95e151e27421c84566ad0c6ecd7))
* **internal:** remove example csproj ([e6e2c93](https://github.com/anthropics/anthropic-sdk-csharp/commit/e6e2c932f4ac99d7dacef0fad4177f0d0d76c9f2))
* **internal:** remove unused null class ([c46f844](https://github.com/anthropics/anthropic-sdk-csharp/commit/c46f844118f54ca85615794d420c8b4202761f27))
* **internal:** rename package directory ([a2557ac](https://github.com/anthropics/anthropic-sdk-csharp/commit/a2557ac8a9567267147d2d4f296c674f74460b82))
* **internal:** various minor code fixes ([136162a](https://github.com/anthropics/anthropic-sdk-csharp/commit/136162addc0812087d051e8e5844226f31eda895))


### Chores

* **api:** remove unsupported endpoints ([d318ba7](https://github.com/anthropics/anthropic-sdk-csharp/commit/d318ba7c3c652b813fe81316ac5d5110fd8ebcb2))
* **api:** update BetaCitationSearchResultLocation ([801a222](https://github.com/anthropics/anthropic-sdk-csharp/commit/801a222c8eeaa43625bdc078ef9da8ffec9351e4))
* **client:** add context-management-2025-06-27 beta header ([c716a85](https://github.com/anthropics/anthropic-sdk-csharp/commit/c716a85034072a14e1c189ca2422f6ec5fce680b))
* **client:** add model-context-window-exceeded-2025-08-26 beta header ([6ea4ac3](https://github.com/anthropics/anthropic-sdk-csharp/commit/6ea4ac36590316c30a7622f1cf67ce5dd473ed7e))
* **client:** add TextEditor_20250429 tool ([adee5b4](https://github.com/anthropics/anthropic-sdk-csharp/commit/adee5b42af4ac04e3569570aca45a931aa16dd6f))
* **client:** make some interfaces internal ([476e69e](https://github.com/anthropics/anthropic-sdk-csharp/commit/476e69e077869ce56271dfe69837a02ea1d66811))
* **client:** swap `[@params](https://github.com/params)` to better name ([3d8e0d9](https://github.com/anthropics/anthropic-sdk-csharp/commit/3d8e0d96ba2e7e6d1c2aaf4da3848647bd6d5e1f))
* **docs:** clarify beta library limitations in readme ([0aafa74](https://github.com/anthropics/anthropic-sdk-csharp/commit/0aafa74d0d8d2e4664033eacb248688aab52247b))
* improve example values ([7b3bc97](https://github.com/anthropics/anthropic-sdk-csharp/commit/7b3bc9703a5d189f5a7b41a96e91efb5463e0e8e))
* **internal:** codegen related update ([b98acb4](https://github.com/anthropics/anthropic-sdk-csharp/commit/b98acb42e3fe9bae70c6a799e48f914019e003b1))
* **internal:** codegen related update ([c765e20](https://github.com/anthropics/anthropic-sdk-csharp/commit/c765e20eada019988d7d13597258f5eff28431e8))
* **internal:** codegen related update ([fb6b738](https://github.com/anthropics/anthropic-sdk-csharp/commit/fb6b7383219e9fef56cdf0786170f1943249b9c7))
* **internal:** codegen related update ([135523a](https://github.com/anthropics/anthropic-sdk-csharp/commit/135523aad5f9df5ee22a25f4ba7670335f2b8647))
* **internal:** fix tests ([c7205c2](https://github.com/anthropics/anthropic-sdk-csharp/commit/c7205c25c86ce6f61d49a97d24827c21853f4d19))
* **internal:** refactor tests to de-duplicate client instantiation logic ([f14a23c](https://github.com/anthropics/anthropic-sdk-csharp/commit/f14a23c5b6065a377bf273189c5cf4d5b1826250))
* **internal:** remove unnecessary internal aliasing ([d210122](https://github.com/anthropics/anthropic-sdk-csharp/commit/d2101221fc498b57c60593896491751a6c77f9d8))
* **internal:** rename parameters ([0013847](https://github.com/anthropics/anthropic-sdk-csharp/commit/0013847d2d7db6f4611b6c863f74b11a442310a1))
* **internal:** restructure some imports ([974e4a3](https://github.com/anthropics/anthropic-sdk-csharp/commit/974e4a31bde9f9e64e8115fd0198baa4342603c7))
* **internal:** stop running whitespace lint ([f14a23c](https://github.com/anthropics/anthropic-sdk-csharp/commit/f14a23c5b6065a377bf273189c5cf4d5b1826250))
* **internal:** update comment in script ([d9ff761](https://github.com/anthropics/anthropic-sdk-csharp/commit/d9ff7619e8a211f948913945e3f3d2b94a122611))
* **internal:** update test skipping reason ([124aab3](https://github.com/anthropics/anthropic-sdk-csharp/commit/124aab31ade145f7e326483f6ffc4aeda8005fe1))
* **internal:** use nicer generic names ([00c3c7e](https://github.com/anthropics/anthropic-sdk-csharp/commit/00c3c7e215233ff0882930db8dc8177c22b85165))
* rename some things ([654eb75](https://github.com/anthropics/anthropic-sdk-csharp/commit/654eb75cd6097c1554d07e2ec81da2c212e395be))
* update @stainless-api/prism-cli to v5.15.0 ([3a1d8f7](https://github.com/anthropics/anthropic-sdk-csharp/commit/3a1d8f7920630ca2111f401d0c4792ba324135ff))
* update formatting ([8b06f4f](https://github.com/anthropics/anthropic-sdk-csharp/commit/8b06f4f14153b608acbe1f00461a055e3c74d553))
* update SDK settings ([f5e0568](https://github.com/anthropics/anthropic-sdk-csharp/commit/f5e05681a49e4de0d8cc3f73e08d9590997c27a6))
* use non-aliased `using` ([ba9d1ac](https://github.com/anthropics/anthropic-sdk-csharp/commit/ba9d1ac2f5b3e86dc4fcf9f5857e550a40ec8995))


### Documentation

* add more info to the readme ([9f20bf2](https://github.com/anthropics/anthropic-sdk-csharp/commit/9f20bf26184307069b94c81d219d732ac46ace50))
* **client:** add more property comments ([a3e973b](https://github.com/anthropics/anthropic-sdk-csharp/commit/a3e973b0e6d057e58e6f0bd08c8a5635da896974))
* fix installation instructions ([4c76768](https://github.com/anthropics/anthropic-sdk-csharp/commit/4c767688eca1a4a873c8f80e266c1600bfd4bafa))
* note alpha status ([cc023e3](https://github.com/anthropics/anthropic-sdk-csharp/commit/cc023e3d5096fc5bdb08f86f85c3afd71090159a))
* streaming in readme ([6063490](https://github.com/anthropics/anthropic-sdk-csharp/commit/6063490d142965cf0be2d937e4d39f5d624a5b84))


### Refactors

* **client:** refine enum representation ([a3e973b](https://github.com/anthropics/anthropic-sdk-csharp/commit/a3e973b0e6d057e58e6f0bd08c8a5635da896974))
* **client:** use plural for service namespace ([843da53](https://github.com/anthropics/anthropic-sdk-csharp/commit/843da53c91a4e925298aae8907f8990b7e13de9e))
