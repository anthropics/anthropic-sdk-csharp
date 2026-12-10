using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Messages;

[JsonConverter(typeof(MessageCountTokensToolConverter))]
public record class MessageCountTokensTool : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public CacheControlEphemeral? CacheControl
    {
        get
        {
            return this.Value switch
            {
                Tool x => x.CacheControl,
                ToolBash20250124 x => x.CacheControl,
                CodeExecutionTool20250522 x => x.CacheControl,
                CodeExecutionTool20250825 x => x.CacheControl,
                CodeExecutionTool20260120 x => x.CacheControl,
                CodeExecutionTool20260521 x => x.CacheControl,
                BrowserToolset20260801 x => x.CacheControl,
                MemoryTool20250818 x => x.CacheControl,
                ComputerToolset20260801 x => x.CacheControl,
                ToolTextEditor20250124 x => x.CacheControl,
                ToolTextEditor20250429 x => x.CacheControl,
                ToolTextEditor20250728 x => x.CacheControl,
                WebSearchTool20250305 x => x.CacheControl,
                WebFetchTool20250910 x => x.CacheControl,
                WebSearchTool20260209 x => x.CacheControl,
                WebFetchTool20260209 x => x.CacheControl,
                WebFetchTool20260309 x => x.CacheControl,
                WebSearchTool20260318 x => x.CacheControl,
                WebFetchTool20260318 x => x.CacheControl,
                ToolSearchToolBm25_20251119 x => x.CacheControl,
                ToolSearchToolRegex20251119 x => x.CacheControl,
                WaitTool20261101 x => x.CacheControl,
                _ => WrappedJsonSerializer.GetNullableClassProperty<CacheControlEphemeral>(
                    this.Json,
                    "cache_control"
                ),
            };
        }
    }

    public bool? DeferLoading
    {
        get
        {
            return this.Value switch
            {
                Tool x => x.DeferLoading,
                ToolBash20250124 x => x.DeferLoading,
                CodeExecutionTool20250522 x => x.DeferLoading,
                CodeExecutionTool20250825 x => x.DeferLoading,
                CodeExecutionTool20260120 x => x.DeferLoading,
                CodeExecutionTool20260521 x => x.DeferLoading,
                BrowserToolset20260801 _ => null,
                MemoryTool20250818 x => x.DeferLoading,
                ComputerToolset20260801 _ => null,
                ToolTextEditor20250124 x => x.DeferLoading,
                ToolTextEditor20250429 x => x.DeferLoading,
                ToolTextEditor20250728 x => x.DeferLoading,
                WebSearchTool20250305 x => x.DeferLoading,
                WebFetchTool20250910 x => x.DeferLoading,
                WebSearchTool20260209 x => x.DeferLoading,
                WebFetchTool20260209 x => x.DeferLoading,
                WebFetchTool20260309 x => x.DeferLoading,
                WebSearchTool20260318 x => x.DeferLoading,
                WebFetchTool20260318 x => x.DeferLoading,
                ToolSearchToolBm25_20251119 x => x.DeferLoading,
                ToolSearchToolRegex20251119 x => x.DeferLoading,
                WaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<bool>(
                    this.Json,
                    "defer_loading"
                ),
            };
        }
    }

    public bool? Strict
    {
        get
        {
            return this.Value switch
            {
                Tool x => x.Strict,
                ToolBash20250124 x => x.Strict,
                CodeExecutionTool20250522 x => x.Strict,
                CodeExecutionTool20250825 x => x.Strict,
                CodeExecutionTool20260120 x => x.Strict,
                CodeExecutionTool20260521 x => x.Strict,
                BrowserToolset20260801 _ => null,
                MemoryTool20250818 x => x.Strict,
                ComputerToolset20260801 _ => null,
                ToolTextEditor20250124 x => x.Strict,
                ToolTextEditor20250429 x => x.Strict,
                ToolTextEditor20250728 x => x.Strict,
                WebSearchTool20250305 x => x.Strict,
                WebFetchTool20250910 x => x.Strict,
                WebSearchTool20260209 x => x.Strict,
                WebFetchTool20260209 x => x.Strict,
                WebFetchTool20260309 x => x.Strict,
                WebSearchTool20260318 x => x.Strict,
                WebFetchTool20260318 x => x.Strict,
                ToolSearchToolBm25_20251119 x => x.Strict,
                ToolSearchToolRegex20251119 x => x.Strict,
                WaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<bool>(this.Json, "strict"),
            };
        }
    }

    public IReadOnlyList<string>? AllowedDomains
    {
        get
        {
            return this.Value switch
            {
                Tool _ => null,
                ToolBash20250124 _ => null,
                CodeExecutionTool20250522 _ => null,
                CodeExecutionTool20250825 _ => null,
                CodeExecutionTool20260120 _ => null,
                CodeExecutionTool20260521 _ => null,
                BrowserToolset20260801 _ => null,
                MemoryTool20250818 _ => null,
                ComputerToolset20260801 _ => null,
                ToolTextEditor20250124 _ => null,
                ToolTextEditor20250429 _ => null,
                ToolTextEditor20250728 _ => null,
                WebSearchTool20250305 x => x.AllowedDomains,
                WebFetchTool20250910 x => x.AllowedDomains,
                WebSearchTool20260209 x => x.AllowedDomains,
                WebFetchTool20260209 x => x.AllowedDomains,
                WebFetchTool20260309 x => x.AllowedDomains,
                WebSearchTool20260318 x => x.AllowedDomains,
                WebFetchTool20260318 x => x.AllowedDomains,
                ToolSearchToolBm25_20251119 _ => null,
                ToolSearchToolRegex20251119 _ => null,
                WaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<IReadOnlyList<string>>(
                    this.Json,
                    "allowed_domains"
                ),
            };
        }
    }

    public IReadOnlyList<string>? BlockedDomains
    {
        get
        {
            return this.Value switch
            {
                Tool _ => null,
                ToolBash20250124 _ => null,
                CodeExecutionTool20250522 _ => null,
                CodeExecutionTool20250825 _ => null,
                CodeExecutionTool20260120 _ => null,
                CodeExecutionTool20260521 _ => null,
                BrowserToolset20260801 _ => null,
                MemoryTool20250818 _ => null,
                ComputerToolset20260801 _ => null,
                ToolTextEditor20250124 _ => null,
                ToolTextEditor20250429 _ => null,
                ToolTextEditor20250728 _ => null,
                WebSearchTool20250305 x => x.BlockedDomains,
                WebFetchTool20250910 x => x.BlockedDomains,
                WebSearchTool20260209 x => x.BlockedDomains,
                WebFetchTool20260209 x => x.BlockedDomains,
                WebFetchTool20260309 x => x.BlockedDomains,
                WebSearchTool20260318 x => x.BlockedDomains,
                WebFetchTool20260318 x => x.BlockedDomains,
                ToolSearchToolBm25_20251119 _ => null,
                ToolSearchToolRegex20251119 _ => null,
                WaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<IReadOnlyList<string>>(
                    this.Json,
                    "blocked_domains"
                ),
            };
        }
    }

    public long? MaxUses
    {
        get
        {
            return this.Value switch
            {
                Tool _ => null,
                ToolBash20250124 _ => null,
                CodeExecutionTool20250522 _ => null,
                CodeExecutionTool20250825 _ => null,
                CodeExecutionTool20260120 _ => null,
                CodeExecutionTool20260521 _ => null,
                BrowserToolset20260801 _ => null,
                MemoryTool20250818 _ => null,
                ComputerToolset20260801 _ => null,
                ToolTextEditor20250124 _ => null,
                ToolTextEditor20250429 _ => null,
                ToolTextEditor20250728 _ => null,
                WebSearchTool20250305 x => x.MaxUses,
                WebFetchTool20250910 x => x.MaxUses,
                WebSearchTool20260209 x => x.MaxUses,
                WebFetchTool20260209 x => x.MaxUses,
                WebFetchTool20260309 x => x.MaxUses,
                WebSearchTool20260318 x => x.MaxUses,
                WebFetchTool20260318 x => x.MaxUses,
                ToolSearchToolBm25_20251119 _ => null,
                ToolSearchToolRegex20251119 _ => null,
                WaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<long>(this.Json, "max_uses"),
            };
        }
    }

    public UserLocation? UserLocation
    {
        get
        {
            return this.Value switch
            {
                Tool _ => null,
                ToolBash20250124 _ => null,
                CodeExecutionTool20250522 _ => null,
                CodeExecutionTool20250825 _ => null,
                CodeExecutionTool20260120 _ => null,
                CodeExecutionTool20260521 _ => null,
                BrowserToolset20260801 _ => null,
                MemoryTool20250818 _ => null,
                ComputerToolset20260801 _ => null,
                ToolTextEditor20250124 _ => null,
                ToolTextEditor20250429 _ => null,
                ToolTextEditor20250728 _ => null,
                WebSearchTool20250305 x => x.UserLocation,
                WebFetchTool20250910 _ => null,
                WebSearchTool20260209 x => x.UserLocation,
                WebFetchTool20260209 _ => null,
                WebFetchTool20260309 _ => null,
                WebSearchTool20260318 x => x.UserLocation,
                WebFetchTool20260318 _ => null,
                ToolSearchToolBm25_20251119 _ => null,
                ToolSearchToolRegex20251119 _ => null,
                WaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<UserLocation>(
                    this.Json,
                    "user_location"
                ),
            };
        }
    }

    public CitationsConfigParam? Citations
    {
        get
        {
            return this.Value switch
            {
                Tool _ => null,
                ToolBash20250124 _ => null,
                CodeExecutionTool20250522 _ => null,
                CodeExecutionTool20250825 _ => null,
                CodeExecutionTool20260120 _ => null,
                CodeExecutionTool20260521 _ => null,
                BrowserToolset20260801 _ => null,
                MemoryTool20250818 _ => null,
                ComputerToolset20260801 _ => null,
                ToolTextEditor20250124 _ => null,
                ToolTextEditor20250429 _ => null,
                ToolTextEditor20250728 _ => null,
                WebSearchTool20250305 _ => null,
                WebFetchTool20250910 x => x.Citations,
                WebSearchTool20260209 _ => null,
                WebFetchTool20260209 x => x.Citations,
                WebFetchTool20260309 x => x.Citations,
                WebSearchTool20260318 _ => null,
                WebFetchTool20260318 x => x.Citations,
                ToolSearchToolBm25_20251119 _ => null,
                ToolSearchToolRegex20251119 _ => null,
                WaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<CitationsConfigParam>(
                    this.Json,
                    "citations"
                ),
            };
        }
    }

    public long? MaxContentTokens
    {
        get
        {
            return this.Value switch
            {
                Tool _ => null,
                ToolBash20250124 _ => null,
                CodeExecutionTool20250522 _ => null,
                CodeExecutionTool20250825 _ => null,
                CodeExecutionTool20260120 _ => null,
                CodeExecutionTool20260521 _ => null,
                BrowserToolset20260801 _ => null,
                MemoryTool20250818 _ => null,
                ComputerToolset20260801 _ => null,
                ToolTextEditor20250124 _ => null,
                ToolTextEditor20250429 _ => null,
                ToolTextEditor20250728 _ => null,
                WebSearchTool20250305 _ => null,
                WebFetchTool20250910 x => x.MaxContentTokens,
                WebSearchTool20260209 _ => null,
                WebFetchTool20260209 x => x.MaxContentTokens,
                WebFetchTool20260309 x => x.MaxContentTokens,
                WebSearchTool20260318 _ => null,
                WebFetchTool20260318 x => x.MaxContentTokens,
                ToolSearchToolBm25_20251119 _ => null,
                ToolSearchToolRegex20251119 _ => null,
                WaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<long>(
                    this.Json,
                    "max_content_tokens"
                ),
            };
        }
    }

    public WebFetchUrlSources? UrlSources
    {
        get
        {
            return this.Value switch
            {
                Tool _ => null,
                ToolBash20250124 _ => null,
                CodeExecutionTool20250522 _ => null,
                CodeExecutionTool20250825 _ => null,
                CodeExecutionTool20260120 _ => null,
                CodeExecutionTool20260521 _ => null,
                BrowserToolset20260801 _ => null,
                MemoryTool20250818 _ => null,
                ComputerToolset20260801 _ => null,
                ToolTextEditor20250124 _ => null,
                ToolTextEditor20250429 _ => null,
                ToolTextEditor20250728 _ => null,
                WebSearchTool20250305 _ => null,
                WebFetchTool20250910 x => x.UrlSources,
                WebSearchTool20260209 _ => null,
                WebFetchTool20260209 x => x.UrlSources,
                WebFetchTool20260309 x => x.UrlSources,
                WebSearchTool20260318 _ => null,
                WebFetchTool20260318 x => x.UrlSources,
                ToolSearchToolBm25_20251119 _ => null,
                ToolSearchToolRegex20251119 _ => null,
                WaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<WebFetchUrlSources>(
                    this.Json,
                    "url_sources"
                ),
            };
        }
    }

    public bool? UseCache
    {
        get
        {
            return this.Value switch
            {
                Tool _ => null,
                ToolBash20250124 _ => null,
                CodeExecutionTool20250522 _ => null,
                CodeExecutionTool20250825 _ => null,
                CodeExecutionTool20260120 _ => null,
                CodeExecutionTool20260521 _ => null,
                BrowserToolset20260801 _ => null,
                MemoryTool20250818 _ => null,
                ComputerToolset20260801 _ => null,
                ToolTextEditor20250124 _ => null,
                ToolTextEditor20250429 _ => null,
                ToolTextEditor20250728 _ => null,
                WebSearchTool20250305 _ => null,
                WebFetchTool20250910 _ => null,
                WebSearchTool20260209 _ => null,
                WebFetchTool20260209 _ => null,
                WebFetchTool20260309 x => x.UseCache,
                WebSearchTool20260318 _ => null,
                WebFetchTool20260318 x => x.UseCache,
                ToolSearchToolBm25_20251119 _ => null,
                ToolSearchToolRegex20251119 _ => null,
                WaitTool20261101 _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<bool>(this.Json, "use_cache"),
            };
        }
    }

    public MessageCountTokensTool(Tool value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(ToolBash20250124 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(CodeExecutionTool20250522 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(CodeExecutionTool20250825 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(CodeExecutionTool20260120 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(CodeExecutionTool20260521 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(BrowserToolset20260801 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(MemoryTool20250818 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(ComputerToolset20260801 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(ToolTextEditor20250124 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(ToolTextEditor20250429 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(ToolTextEditor20250728 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(WebSearchTool20250305 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(WebFetchTool20250910 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(WebSearchTool20260209 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(WebFetchTool20260209 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(WebFetchTool20260309 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(WebSearchTool20260318 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(WebFetchTool20260318 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(ToolSearchToolBm25_20251119 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(ToolSearchToolRegex20251119 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(WaitTool20261101 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MessageCountTokensTool(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Tool"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTool(out var value)) {
    ///     // `value` is of type `Tool`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTool([NotNullWhen(true)] out Tool? value)
    {
        value = this.Value as Tool;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ToolBash20250124"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolBash20250124(out var value)) {
    ///     // `value` is of type `ToolBash20250124`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolBash20250124([NotNullWhen(true)] out ToolBash20250124? value)
    {
        value = this.Value as ToolBash20250124;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CodeExecutionTool20250522"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCodeExecutionTool20250522(out var value)) {
    ///     // `value` is of type `CodeExecutionTool20250522`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCodeExecutionTool20250522(
        [NotNullWhen(true)] out CodeExecutionTool20250522? value
    )
    {
        value = this.Value as CodeExecutionTool20250522;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CodeExecutionTool20250825"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCodeExecutionTool20250825(out var value)) {
    ///     // `value` is of type `CodeExecutionTool20250825`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCodeExecutionTool20250825(
        [NotNullWhen(true)] out CodeExecutionTool20250825? value
    )
    {
        value = this.Value as CodeExecutionTool20250825;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CodeExecutionTool20260120"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCodeExecutionTool20260120(out var value)) {
    ///     // `value` is of type `CodeExecutionTool20260120`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCodeExecutionTool20260120(
        [NotNullWhen(true)] out CodeExecutionTool20260120? value
    )
    {
        value = this.Value as CodeExecutionTool20260120;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CodeExecutionTool20260521"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCodeExecutionTool20260521(out var value)) {
    ///     // `value` is of type `CodeExecutionTool20260521`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCodeExecutionTool20260521(
        [NotNullWhen(true)] out CodeExecutionTool20260521? value
    )
    {
        value = this.Value as CodeExecutionTool20260521;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BrowserToolset20260801"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBrowserToolset20260801(out var value)) {
    ///     // `value` is of type `BrowserToolset20260801`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBrowserToolset20260801([NotNullWhen(true)] out BrowserToolset20260801? value)
    {
        value = this.Value as BrowserToolset20260801;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="MemoryTool20250818"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMemoryTool20250818(out var value)) {
    ///     // `value` is of type `MemoryTool20250818`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMemoryTool20250818([NotNullWhen(true)] out MemoryTool20250818? value)
    {
        value = this.Value as MemoryTool20250818;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ComputerToolset20260801"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickComputerToolset20260801(out var value)) {
    ///     // `value` is of type `ComputerToolset20260801`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickComputerToolset20260801(
        [NotNullWhen(true)] out ComputerToolset20260801? value
    )
    {
        value = this.Value as ComputerToolset20260801;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ToolTextEditor20250124"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolTextEditor20250124(out var value)) {
    ///     // `value` is of type `ToolTextEditor20250124`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolTextEditor20250124([NotNullWhen(true)] out ToolTextEditor20250124? value)
    {
        value = this.Value as ToolTextEditor20250124;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ToolTextEditor20250429"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolTextEditor20250429(out var value)) {
    ///     // `value` is of type `ToolTextEditor20250429`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolTextEditor20250429([NotNullWhen(true)] out ToolTextEditor20250429? value)
    {
        value = this.Value as ToolTextEditor20250429;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ToolTextEditor20250728"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolTextEditor20250728(out var value)) {
    ///     // `value` is of type `ToolTextEditor20250728`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolTextEditor20250728([NotNullWhen(true)] out ToolTextEditor20250728? value)
    {
        value = this.Value as ToolTextEditor20250728;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WebSearchTool20250305"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWebSearchTool20250305(out var value)) {
    ///     // `value` is of type `WebSearchTool20250305`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWebSearchTool20250305([NotNullWhen(true)] out WebSearchTool20250305? value)
    {
        value = this.Value as WebSearchTool20250305;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WebFetchTool20250910"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWebFetchTool20250910(out var value)) {
    ///     // `value` is of type `WebFetchTool20250910`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWebFetchTool20250910([NotNullWhen(true)] out WebFetchTool20250910? value)
    {
        value = this.Value as WebFetchTool20250910;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WebSearchTool20260209"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWebSearchTool20260209(out var value)) {
    ///     // `value` is of type `WebSearchTool20260209`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWebSearchTool20260209([NotNullWhen(true)] out WebSearchTool20260209? value)
    {
        value = this.Value as WebSearchTool20260209;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WebFetchTool20260209"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWebFetchTool20260209(out var value)) {
    ///     // `value` is of type `WebFetchTool20260209`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWebFetchTool20260209([NotNullWhen(true)] out WebFetchTool20260209? value)
    {
        value = this.Value as WebFetchTool20260209;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WebFetchTool20260309"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWebFetchTool20260309(out var value)) {
    ///     // `value` is of type `WebFetchTool20260309`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWebFetchTool20260309([NotNullWhen(true)] out WebFetchTool20260309? value)
    {
        value = this.Value as WebFetchTool20260309;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WebSearchTool20260318"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWebSearchTool20260318(out var value)) {
    ///     // `value` is of type `WebSearchTool20260318`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWebSearchTool20260318([NotNullWhen(true)] out WebSearchTool20260318? value)
    {
        value = this.Value as WebSearchTool20260318;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WebFetchTool20260318"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWebFetchTool20260318(out var value)) {
    ///     // `value` is of type `WebFetchTool20260318`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWebFetchTool20260318([NotNullWhen(true)] out WebFetchTool20260318? value)
    {
        value = this.Value as WebFetchTool20260318;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ToolSearchToolBm25_20251119"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolSearchToolBm25_20251119(out var value)) {
    ///     // `value` is of type `ToolSearchToolBm25_20251119`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolSearchToolBm25_20251119(
        [NotNullWhen(true)] out ToolSearchToolBm25_20251119? value
    )
    {
        value = this.Value as ToolSearchToolBm25_20251119;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ToolSearchToolRegex20251119"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolSearchToolRegex20251119(out var value)) {
    ///     // `value` is of type `ToolSearchToolRegex20251119`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolSearchToolRegex20251119(
        [NotNullWhen(true)] out ToolSearchToolRegex20251119? value
    )
    {
        value = this.Value as ToolSearchToolRegex20251119;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WaitTool20261101"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWaitTool20261101(out var value)) {
    ///     // `value` is of type `WaitTool20261101`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWaitTool20261101([NotNullWhen(true)] out WaitTool20261101? value)
    {
        value = this.Value as WaitTool20261101;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (Tool value) =&gt; {...},
    ///     (ToolBash20250124 value) =&gt; {...},
    ///     (CodeExecutionTool20250522 value) =&gt; {...},
    ///     (CodeExecutionTool20250825 value) =&gt; {...},
    ///     (CodeExecutionTool20260120 value) =&gt; {...},
    ///     (CodeExecutionTool20260521 value) =&gt; {...},
    ///     (BrowserToolset20260801 value) =&gt; {...},
    ///     (MemoryTool20250818 value) =&gt; {...},
    ///     (ComputerToolset20260801 value) =&gt; {...},
    ///     (ToolTextEditor20250124 value) =&gt; {...},
    ///     (ToolTextEditor20250429 value) =&gt; {...},
    ///     (ToolTextEditor20250728 value) =&gt; {...},
    ///     (WebSearchTool20250305 value) =&gt; {...},
    ///     (WebFetchTool20250910 value) =&gt; {...},
    ///     (WebSearchTool20260209 value) =&gt; {...},
    ///     (WebFetchTool20260209 value) =&gt; {...},
    ///     (WebFetchTool20260309 value) =&gt; {...},
    ///     (WebSearchTool20260318 value) =&gt; {...},
    ///     (WebFetchTool20260318 value) =&gt; {...},
    ///     (ToolSearchToolBm25_20251119 value) =&gt; {...},
    ///     (ToolSearchToolRegex20251119 value) =&gt; {...},
    ///     (WaitTool20261101 value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<Tool> tool,
        System::Action<ToolBash20250124> toolBash20250124,
        System::Action<CodeExecutionTool20250522> codeExecutionTool20250522,
        System::Action<CodeExecutionTool20250825> codeExecutionTool20250825,
        System::Action<CodeExecutionTool20260120> codeExecutionTool20260120,
        System::Action<CodeExecutionTool20260521> codeExecutionTool20260521,
        System::Action<BrowserToolset20260801> browserToolset20260801,
        System::Action<MemoryTool20250818> memoryTool20250818,
        System::Action<ComputerToolset20260801> computerToolset20260801,
        System::Action<ToolTextEditor20250124> toolTextEditor20250124,
        System::Action<ToolTextEditor20250429> toolTextEditor20250429,
        System::Action<ToolTextEditor20250728> toolTextEditor20250728,
        System::Action<WebSearchTool20250305> webSearchTool20250305,
        System::Action<WebFetchTool20250910> webFetchTool20250910,
        System::Action<WebSearchTool20260209> webSearchTool20260209,
        System::Action<WebFetchTool20260209> webFetchTool20260209,
        System::Action<WebFetchTool20260309> webFetchTool20260309,
        System::Action<WebSearchTool20260318> webSearchTool20260318,
        System::Action<WebFetchTool20260318> webFetchTool20260318,
        System::Action<ToolSearchToolBm25_20251119> toolSearchToolBm25_20251119,
        System::Action<ToolSearchToolRegex20251119> toolSearchToolRegex20251119,
        System::Action<WaitTool20261101> waitTool20261101
    )
    {
        switch (this.Value)
        {
            case Tool value:
                tool(value);
                break;
            case ToolBash20250124 value:
                toolBash20250124(value);
                break;
            case CodeExecutionTool20250522 value:
                codeExecutionTool20250522(value);
                break;
            case CodeExecutionTool20250825 value:
                codeExecutionTool20250825(value);
                break;
            case CodeExecutionTool20260120 value:
                codeExecutionTool20260120(value);
                break;
            case CodeExecutionTool20260521 value:
                codeExecutionTool20260521(value);
                break;
            case BrowserToolset20260801 value:
                browserToolset20260801(value);
                break;
            case MemoryTool20250818 value:
                memoryTool20250818(value);
                break;
            case ComputerToolset20260801 value:
                computerToolset20260801(value);
                break;
            case ToolTextEditor20250124 value:
                toolTextEditor20250124(value);
                break;
            case ToolTextEditor20250429 value:
                toolTextEditor20250429(value);
                break;
            case ToolTextEditor20250728 value:
                toolTextEditor20250728(value);
                break;
            case WebSearchTool20250305 value:
                webSearchTool20250305(value);
                break;
            case WebFetchTool20250910 value:
                webFetchTool20250910(value);
                break;
            case WebSearchTool20260209 value:
                webSearchTool20260209(value);
                break;
            case WebFetchTool20260209 value:
                webFetchTool20260209(value);
                break;
            case WebFetchTool20260309 value:
                webFetchTool20260309(value);
                break;
            case WebSearchTool20260318 value:
                webSearchTool20260318(value);
                break;
            case WebFetchTool20260318 value:
                webFetchTool20260318(value);
                break;
            case ToolSearchToolBm25_20251119 value:
                toolSearchToolBm25_20251119(value);
                break;
            case ToolSearchToolRegex20251119 value:
                toolSearchToolRegex20251119(value);
                break;
            case WaitTool20261101 value:
                waitTool20261101(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of MessageCountTokensTool"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (Tool value) =&gt; {...},
    ///     (ToolBash20250124 value) =&gt; {...},
    ///     (CodeExecutionTool20250522 value) =&gt; {...},
    ///     (CodeExecutionTool20250825 value) =&gt; {...},
    ///     (CodeExecutionTool20260120 value) =&gt; {...},
    ///     (CodeExecutionTool20260521 value) =&gt; {...},
    ///     (BrowserToolset20260801 value) =&gt; {...},
    ///     (MemoryTool20250818 value) =&gt; {...},
    ///     (ComputerToolset20260801 value) =&gt; {...},
    ///     (ToolTextEditor20250124 value) =&gt; {...},
    ///     (ToolTextEditor20250429 value) =&gt; {...},
    ///     (ToolTextEditor20250728 value) =&gt; {...},
    ///     (WebSearchTool20250305 value) =&gt; {...},
    ///     (WebFetchTool20250910 value) =&gt; {...},
    ///     (WebSearchTool20260209 value) =&gt; {...},
    ///     (WebFetchTool20260209 value) =&gt; {...},
    ///     (WebFetchTool20260309 value) =&gt; {...},
    ///     (WebSearchTool20260318 value) =&gt; {...},
    ///     (WebFetchTool20260318 value) =&gt; {...},
    ///     (ToolSearchToolBm25_20251119 value) =&gt; {...},
    ///     (ToolSearchToolRegex20251119 value) =&gt; {...},
    ///     (WaitTool20261101 value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<Tool, T> tool,
        System::Func<ToolBash20250124, T> toolBash20250124,
        System::Func<CodeExecutionTool20250522, T> codeExecutionTool20250522,
        System::Func<CodeExecutionTool20250825, T> codeExecutionTool20250825,
        System::Func<CodeExecutionTool20260120, T> codeExecutionTool20260120,
        System::Func<CodeExecutionTool20260521, T> codeExecutionTool20260521,
        System::Func<BrowserToolset20260801, T> browserToolset20260801,
        System::Func<MemoryTool20250818, T> memoryTool20250818,
        System::Func<ComputerToolset20260801, T> computerToolset20260801,
        System::Func<ToolTextEditor20250124, T> toolTextEditor20250124,
        System::Func<ToolTextEditor20250429, T> toolTextEditor20250429,
        System::Func<ToolTextEditor20250728, T> toolTextEditor20250728,
        System::Func<WebSearchTool20250305, T> webSearchTool20250305,
        System::Func<WebFetchTool20250910, T> webFetchTool20250910,
        System::Func<WebSearchTool20260209, T> webSearchTool20260209,
        System::Func<WebFetchTool20260209, T> webFetchTool20260209,
        System::Func<WebFetchTool20260309, T> webFetchTool20260309,
        System::Func<WebSearchTool20260318, T> webSearchTool20260318,
        System::Func<WebFetchTool20260318, T> webFetchTool20260318,
        System::Func<ToolSearchToolBm25_20251119, T> toolSearchToolBm25_20251119,
        System::Func<ToolSearchToolRegex20251119, T> toolSearchToolRegex20251119,
        System::Func<WaitTool20261101, T> waitTool20261101
    )
    {
        return this.Value switch
        {
            Tool value => tool(value),
            ToolBash20250124 value => toolBash20250124(value),
            CodeExecutionTool20250522 value => codeExecutionTool20250522(value),
            CodeExecutionTool20250825 value => codeExecutionTool20250825(value),
            CodeExecutionTool20260120 value => codeExecutionTool20260120(value),
            CodeExecutionTool20260521 value => codeExecutionTool20260521(value),
            BrowserToolset20260801 value => browserToolset20260801(value),
            MemoryTool20250818 value => memoryTool20250818(value),
            ComputerToolset20260801 value => computerToolset20260801(value),
            ToolTextEditor20250124 value => toolTextEditor20250124(value),
            ToolTextEditor20250429 value => toolTextEditor20250429(value),
            ToolTextEditor20250728 value => toolTextEditor20250728(value),
            WebSearchTool20250305 value => webSearchTool20250305(value),
            WebFetchTool20250910 value => webFetchTool20250910(value),
            WebSearchTool20260209 value => webSearchTool20260209(value),
            WebFetchTool20260209 value => webFetchTool20260209(value),
            WebFetchTool20260309 value => webFetchTool20260309(value),
            WebSearchTool20260318 value => webSearchTool20260318(value),
            WebFetchTool20260318 value => webFetchTool20260318(value),
            ToolSearchToolBm25_20251119 value => toolSearchToolBm25_20251119(value),
            ToolSearchToolRegex20251119 value => toolSearchToolRegex20251119(value),
            WaitTool20261101 value => waitTool20261101(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of MessageCountTokensTool"
            ),
        };
    }

    public static implicit operator MessageCountTokensTool(Tool value) => new(value);

    public static implicit operator MessageCountTokensTool(ToolBash20250124 value) => new(value);

    public static implicit operator MessageCountTokensTool(CodeExecutionTool20250522 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(CodeExecutionTool20250825 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(CodeExecutionTool20260120 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(CodeExecutionTool20260521 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(BrowserToolset20260801 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(MemoryTool20250818 value) => new(value);

    public static implicit operator MessageCountTokensTool(ComputerToolset20260801 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(ToolTextEditor20250124 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(ToolTextEditor20250429 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(ToolTextEditor20250728 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(WebSearchTool20250305 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(WebFetchTool20250910 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(WebSearchTool20260209 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(WebFetchTool20260209 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(WebFetchTool20260309 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(WebSearchTool20260318 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(WebFetchTool20260318 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(ToolSearchToolBm25_20251119 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(ToolSearchToolRegex20251119 value) =>
        new(value);

    public static implicit operator MessageCountTokensTool(WaitTool20261101 value) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new AnthropicInvalidDataException(
                "Data did not match any variant of MessageCountTokensTool"
            );
        }
        this.Switch(
            (tool) => tool.Validate(),
            (toolBash20250124) => toolBash20250124.Validate(),
            (codeExecutionTool20250522) => codeExecutionTool20250522.Validate(),
            (codeExecutionTool20250825) => codeExecutionTool20250825.Validate(),
            (codeExecutionTool20260120) => codeExecutionTool20260120.Validate(),
            (codeExecutionTool20260521) => codeExecutionTool20260521.Validate(),
            (browserToolset20260801) => browserToolset20260801.Validate(),
            (memoryTool20250818) => memoryTool20250818.Validate(),
            (computerToolset20260801) => computerToolset20260801.Validate(),
            (toolTextEditor20250124) => toolTextEditor20250124.Validate(),
            (toolTextEditor20250429) => toolTextEditor20250429.Validate(),
            (toolTextEditor20250728) => toolTextEditor20250728.Validate(),
            (webSearchTool20250305) => webSearchTool20250305.Validate(),
            (webFetchTool20250910) => webFetchTool20250910.Validate(),
            (webSearchTool20260209) => webSearchTool20260209.Validate(),
            (webFetchTool20260209) => webFetchTool20260209.Validate(),
            (webFetchTool20260309) => webFetchTool20260309.Validate(),
            (webSearchTool20260318) => webSearchTool20260318.Validate(),
            (webFetchTool20260318) => webFetchTool20260318.Validate(),
            (toolSearchToolBm25_20251119) => toolSearchToolBm25_20251119.Validate(),
            (toolSearchToolRegex20251119) => toolSearchToolRegex20251119.Validate(),
            (waitTool20261101) => waitTool20261101.Validate()
        );
    }

    public virtual bool Equals(MessageCountTokensTool? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    internal override bool OwnsJson() => this._element.OwnsJson(this.Value);

    internal void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options) =>
        this._element.WriteTo(this.Value, writer, options);

    int VariantIndex()
    {
        return this.Value switch
        {
            Tool _ => 0,
            ToolBash20250124 _ => 1,
            CodeExecutionTool20250522 _ => 2,
            CodeExecutionTool20250825 _ => 3,
            CodeExecutionTool20260120 _ => 4,
            CodeExecutionTool20260521 _ => 5,
            BrowserToolset20260801 _ => 6,
            MemoryTool20250818 _ => 7,
            ComputerToolset20260801 _ => 8,
            ToolTextEditor20250124 _ => 9,
            ToolTextEditor20250429 _ => 10,
            ToolTextEditor20250728 _ => 11,
            WebSearchTool20250305 _ => 12,
            WebFetchTool20250910 _ => 13,
            WebSearchTool20260209 _ => 14,
            WebFetchTool20260209 _ => 15,
            WebFetchTool20260309 _ => 16,
            WebSearchTool20260318 _ => 17,
            WebFetchTool20260318 _ => 18,
            ToolSearchToolBm25_20251119 _ => 19,
            ToolSearchToolRegex20251119 _ => 20,
            WaitTool20261101 _ => 21,
            _ => -1,
        };
    }
}

sealed class MessageCountTokensToolConverter : JsonConverter<MessageCountTokensTool>
{
    public override MessageCountTokensTool? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonElement.ParseValue(ref reader);
        try
        {
            var deserialized = JsonSerializer.Deserialize<Tool>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ToolBash20250124>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<CodeExecutionTool20250522>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<CodeExecutionTool20250825>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<CodeExecutionTool20260120>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<CodeExecutionTool20260521>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<BrowserToolset20260801>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<MemoryTool20250818>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ComputerToolset20260801>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ToolTextEditor20250124>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ToolTextEditor20250429>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ToolTextEditor20250728>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<WebSearchTool20250305>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<WebFetchTool20250910>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<WebSearchTool20260209>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<WebFetchTool20260209>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<WebFetchTool20260309>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<WebSearchTool20260318>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<WebFetchTool20260318>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ToolSearchToolBm25_20251119>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<ToolSearchToolRegex20251119>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<WaitTool20261101>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        MessageCountTokensTool value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}
