using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Sessions.Events;
using Anthropic.Services.Beta;

namespace Anthropic.Models.Beta.Sessions;

/// <summary>
/// Create Session
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class SessionCreateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    /// <summary>
    /// Agent identifier. Accepts the `agent` ID string, which pins the latest version
    /// for the session, or an `agent` object with both id and version specified.
    /// </summary>
    public required Agent Agent
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<Agent>("agent");
        }
        init { this._rawBodyData.Set("agent", value); }
    }

    /// <summary>
    /// ID of the `environment` defining the container configuration for this session.
    /// </summary>
    public required string EnvironmentID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("environment_id");
        }
        init { this._rawBodyData.Set("environment_id", value); }
    }

    /// <summary>
    /// Whether the agent can keep working and respond to messages while its tool
    /// calls run. Defaults to disabled. Supported on select models; with `enabled`,
    /// session creation fails with an error if the model does not support async tools.
    /// </summary>
    public BetaManagedAgentsSessionAsyncToolsParams? AsyncTools
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaManagedAgentsSessionAsyncToolsParams>(
                "async_tools"
            );
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("async_tools");
                return;
            }

            this._rawBodyData.Set("async_tools", value);
        }
    }

    /// <summary>
    /// Enforced spend ceiling for the session. Omit to create an uncapped session.
    /// Every model the session can run — the agent's model and each callable agent's
    /// model — must have a public list price, or the request is rejected with reason `model_not_budgetable`.
    /// </summary>
    public BetaManagedAgentsBudgetLimit? Budget
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaManagedAgentsBudgetLimit>("budget");
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("budget");
                return;
            }

            this._rawBodyData.Set("budget", value);
        }
    }

    /// <summary>
    /// Initial events to send to the `session` at creation, processed in order.
    /// Supports `user.message` and `user.define_outcome` events. Maximum 50 events.
    /// </summary>
    public IReadOnlyList<InitialEvent>? InitialEvents
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<InitialEvent>>(
                "initial_events"
            );
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("initial_events");
                return;
            }

            this._rawBodyData.Set<ImmutableArray<InitialEvent>?>(
                "initial_events",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Arbitrary key-value metadata attached to the session. Maximum 16 pairs, keys
    /// up to 64 chars, values up to 512 chars.
    /// </summary>
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<FrozenDictionary<string, string>>("metadata");
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("metadata");
                return;
            }

            this._rawBodyData.Set<FrozenDictionary<string, string>?>(
                "metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Resources (e.g. repositories, files) to mount into the session's container.
    /// </summary>
    public IReadOnlyList<Resource>? Resources
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<Resource>>("resources");
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("resources");
                return;
            }

            this._rawBodyData.Set<ImmutableArray<Resource>?>(
                "resources",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Human-readable session title.
    /// </summary>
    public string? Title
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("title");
        }
        init { this._rawBodyData.Set("title", value); }
    }

    /// <summary>
    /// Vault IDs for stored credentials the agent can use during the session.
    /// </summary>
    public IReadOnlyList<string>? VaultIds
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<string>>("vault_ids");
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("vault_ids");
                return;
            }

            this._rawBodyData.Set<ImmutableArray<string>?>(
                "vault_ids",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// This endpoint is in beta: requests must send `managed-agents-2026-04-01` in
    /// this header.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, AnthropicBeta>>? Betas
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, AnthropicBeta>>
            >("anthropic-beta");
        }
        init
        {
            if (value == null)
            {
                this._rawHeaderData.Remove("anthropic-beta");
                return;
            }

            this._rawHeaderData.Set<ImmutableArray<ApiEnum<string, AnthropicBeta>>?>(
                "anthropic-beta",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Optional header to select the Workspace for this request. The value is a Workspace
    /// ID (for example, `wrkspc_011CZkZaBF1tNoB5wlCeusgy`).
    ///
    /// <para>Only needed for credentials that can act on more than one Workspace.
    /// A credential that belongs to a specific Workspace may omit it; if sent, it
    /// must match that Workspace.</para>
    /// </summary>
    public string? WorkspaceID
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>("anthropic-workspace-id");
        }
        init
        {
            if (value == null)
            {
                this._rawHeaderData.Remove("anthropic-workspace-id");
                return;
            }

            this._rawHeaderData.Set("anthropic-workspace-id", value);
        }
    }

    public SessionCreateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SessionCreateParams(SessionCreateParams sessionCreateParams)
        : base(sessionCreateParams)
    {
        this._rawBodyData = new(sessionCreateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public SessionCreateParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SessionCreateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static SessionCreateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData)
        );
    }

    public override string ToString() =>
        FriendlyJsonPrinter.Redact(
            JsonSerializer.Serialize(
                FriendlyJsonPrinter.PrintValue(
                    new Dictionary<string, JsonElement>()
                    {
                        ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                            JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                        ),
                        ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                            JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                        ),
                        ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                    }
                ),
                ModelBase.ToStringSerializerOptions
            ),
            "mcp_servers.url",
            "resources.authorization_token"
        );

    public virtual bool Equals(SessionCreateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/v1/sessions")
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/sessions";

    internal override IReadOnlyDictionary<string, JsonElement>? SpanBody => this.RawBodyData;

    internal override HttpContent? BodyContent()
    {
        return ParamsBase.JsonBodyContent(this.RawBodyData);
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        SessionService.AddDefaultHeaders(request);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// Agent identifier. Accepts the `agent` ID string, which pins the latest version
/// for the session, or an `agent` object with both id and version specified.
/// </summary>
[JsonConverter(typeof(AgentConverter))]
public record class Agent : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public string? ID
    {
        get
        {
            return this.Value switch
            {
                string _ => null,
                BetaManagedAgentsAgentParams x => x.ID,
                BetaManagedAgentsAgentWithOverridesParams x => x.ID,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "id"),
            };
        }
    }

    public JsonElement? Type
    {
        get
        {
            return this.Value switch
            {
                string _ => null,
                BetaManagedAgentsAgentParams x => x.Type,
                BetaManagedAgentsAgentWithOverridesParams x => x.Type,
                _ => WrappedJsonSerializer.GetNullableStructProperty<JsonElement>(
                    this.Json,
                    "type"
                ),
            };
        }
    }

    public int? Version
    {
        get
        {
            return this.Value switch
            {
                string _ => null,
                BetaManagedAgentsAgentParams x => x.Version,
                BetaManagedAgentsAgentWithOverridesParams x => x.Version,
                _ => WrappedJsonSerializer.GetNullableStructProperty<int>(this.Json, "version"),
            };
        }
    }

    public Agent(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Agent(BetaManagedAgentsAgentParams value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Agent(BetaManagedAgentsAgentWithOverridesParams value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Agent(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickString(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAgentParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsAgentParams(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsAgentParams(
        [NotNullWhen(true)] out BetaManagedAgentsAgentParams? value
    )
    {
        value = this.Value as BetaManagedAgentsAgentParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAgentWithOverridesParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsAgentWithOverridesParams(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAgentWithOverridesParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsAgentWithOverridesParams(
        [NotNullWhen(true)] out BetaManagedAgentsAgentWithOverridesParams? value
    )
    {
        value = this.Value as BetaManagedAgentsAgentWithOverridesParams;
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
    ///     (string value) =&gt; {...},
    ///     (BetaManagedAgentsAgentParams value) =&gt; {...},
    ///     (BetaManagedAgentsAgentWithOverridesParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<string> @string,
        Action<BetaManagedAgentsAgentParams> betaManagedAgentsAgentParams,
        Action<BetaManagedAgentsAgentWithOverridesParams> betaManagedAgentsAgentWithOverridesParams
    )
    {
        switch (this.Value)
        {
            case string value:
                @string(value);
                break;
            case BetaManagedAgentsAgentParams value:
                betaManagedAgentsAgentParams(value);
                break;
            case BetaManagedAgentsAgentWithOverridesParams value:
                betaManagedAgentsAgentWithOverridesParams(value);
                break;
            default:
                throw new AnthropicInvalidDataException("Data did not match any variant of Agent");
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
    ///     (string value) =&gt; {...},
    ///     (BetaManagedAgentsAgentParams value) =&gt; {...},
    ///     (BetaManagedAgentsAgentWithOverridesParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<string, T> @string,
        Func<BetaManagedAgentsAgentParams, T> betaManagedAgentsAgentParams,
        Func<BetaManagedAgentsAgentWithOverridesParams, T> betaManagedAgentsAgentWithOverridesParams
    )
    {
        return this.Value switch
        {
            string value => @string(value),
            BetaManagedAgentsAgentParams value => betaManagedAgentsAgentParams(value),
            BetaManagedAgentsAgentWithOverridesParams value =>
                betaManagedAgentsAgentWithOverridesParams(value),
            _ => throw new AnthropicInvalidDataException("Data did not match any variant of Agent"),
        };
    }

    public static implicit operator Agent(string value) => new(value);

    public static implicit operator Agent(BetaManagedAgentsAgentParams value) => new(value);

    public static implicit operator Agent(BetaManagedAgentsAgentWithOverridesParams value) =>
        new(value);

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
            throw new AnthropicInvalidDataException("Data did not match any variant of Agent");
        }
        this.Switch(
            (_) => { },
            (betaManagedAgentsAgentParams) => betaManagedAgentsAgentParams.Validate(),
            (betaManagedAgentsAgentWithOverridesParams) =>
                betaManagedAgentsAgentWithOverridesParams.Validate()
        );
    }

    public virtual bool Equals(Agent? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        FriendlyJsonPrinter.Redact(
            JsonSerializer.Serialize(
                FriendlyJsonPrinter.PrintValue(this.Json),
                ModelBase.ToStringSerializerOptions
            ),
            "mcp_servers.url"
        );

    internal override bool OwnsJson() => this._element.OwnsJson(this.Value);

    internal void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options) =>
        this._element.WriteTo(this.Value, writer, options);

    int VariantIndex()
    {
        return this.Value switch
        {
            string _ => 0,
            BetaManagedAgentsAgentParams _ => 1,
            BetaManagedAgentsAgentWithOverridesParams _ => 2,
            _ => -1,
        };
    }
}

sealed class AgentConverter : JsonConverter<Agent>
{
    public override Agent? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonElement.ParseValue(ref reader);
        string? type;
        try
        {
            type = element.GetProperty("type").GetString();
        }
        catch
        {
            type = null;
        }

        switch (type)
        {
            case "agent":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsAgentParams>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "agent_with_overrides":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsAgentWithOverridesParams>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<string>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
                {
                    // ignore
                }

                return new(element);
            }
        }
    }

    public override void Write(Utf8JsonWriter writer, Agent value, JsonSerializerOptions options)
    {
        value.WriteTo(writer, options);
    }
}

/// <summary>
/// An event sent to the `session` immediately after it is created. Supports `user.message`
/// and `user.define_outcome`.
/// </summary>
[JsonConverter(typeof(InitialEventConverter))]
public record class InitialEvent : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, InitialEventType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUserMessageEventParams _ => InitialEventType.UserMessage,
                BetaManagedAgentsUserDefineOutcomeEventParams _ =>
                    InitialEventType.UserDefineOutcome,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, InitialEventType>
                >(this.Json, "type"),
            };
        }
    }

    public InitialEvent(BetaManagedAgentsUserMessageEventParams value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public InitialEvent(
        BetaManagedAgentsUserDefineOutcomeEventParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public InitialEvent(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserMessageEventParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsUserMessageEventParams(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserMessageEventParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsUserMessageEventParams(
        [NotNullWhen(true)] out BetaManagedAgentsUserMessageEventParams? value
    )
    {
        value = this.Value as BetaManagedAgentsUserMessageEventParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUserDefineOutcomeEventParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsUserDefineOutcomeEventParams(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUserDefineOutcomeEventParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsUserDefineOutcomeEventParams(
        [NotNullWhen(true)] out BetaManagedAgentsUserDefineOutcomeEventParams? value
    )
    {
        value = this.Value as BetaManagedAgentsUserDefineOutcomeEventParams;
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
    ///     (BetaManagedAgentsUserMessageEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserDefineOutcomeEventParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsUserMessageEventParams> betaManagedAgentsUserMessageEventParams,
        Action<BetaManagedAgentsUserDefineOutcomeEventParams> betaManagedAgentsUserDefineOutcomeEventParams
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsUserMessageEventParams value:
                betaManagedAgentsUserMessageEventParams(value);
                break;
            case BetaManagedAgentsUserDefineOutcomeEventParams value:
                betaManagedAgentsUserDefineOutcomeEventParams(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of InitialEvent"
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
    ///     (BetaManagedAgentsUserMessageEventParams value) =&gt; {...},
    ///     (BetaManagedAgentsUserDefineOutcomeEventParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsUserMessageEventParams, T> betaManagedAgentsUserMessageEventParams,
        Func<
            BetaManagedAgentsUserDefineOutcomeEventParams,
            T
        > betaManagedAgentsUserDefineOutcomeEventParams
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsUserMessageEventParams value =>
                betaManagedAgentsUserMessageEventParams(value),
            BetaManagedAgentsUserDefineOutcomeEventParams value =>
                betaManagedAgentsUserDefineOutcomeEventParams(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of InitialEvent"
            ),
        };
    }

    public static implicit operator InitialEvent(BetaManagedAgentsUserMessageEventParams value) =>
        new(value);

    public static implicit operator InitialEvent(
        BetaManagedAgentsUserDefineOutcomeEventParams value
    ) => new(value);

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
                "Data did not match any variant of InitialEvent"
            );
        }
        this.Switch(
            (betaManagedAgentsUserMessageEventParams) =>
                betaManagedAgentsUserMessageEventParams.Validate(),
            (betaManagedAgentsUserDefineOutcomeEventParams) =>
                betaManagedAgentsUserDefineOutcomeEventParams.Validate()
        );
    }

    public virtual bool Equals(InitialEvent? other) =>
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
            BetaManagedAgentsUserMessageEventParams _ => 0,
            BetaManagedAgentsUserDefineOutcomeEventParams _ => 1,
            _ => -1,
        };
    }
}

sealed class InitialEventConverter : JsonConverter<InitialEvent>
{
    public override InitialEvent? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonElement.ParseValue(ref reader);
        string? type;
        try
        {
            type = element.GetProperty("type").GetString();
        }
        catch
        {
            type = null;
        }

        switch (type)
        {
            case "user.message":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsUserMessageEventParams>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "user.define_outcome":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsUserDefineOutcomeEventParams>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new InitialEvent(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        InitialEvent value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(InitialEventTypeConverter))]
public enum InitialEventType
{
    UserMessage = 0,
    UserDefineOutcome = 1,
}

sealed class InitialEventTypeConverter : JsonConverter<InitialEventType>
{
    public override InitialEventType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user.message" => InitialEventType.UserMessage,
            "user.define_outcome" => InitialEventType.UserDefineOutcome,
            _ => (InitialEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InitialEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InitialEventType.UserMessage => "user.message",
                InitialEventType.UserDefineOutcome => "user.define_outcome",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Union of resources that can be mounted into a session.
/// </summary>
[JsonConverter(typeof(ResourceConverter))]
public record class Resource : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, ResourceType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsGitHubRepositoryResourceParams _ => ResourceType.GitHubRepository,
                BetaManagedAgentsFileResourceParams _ => ResourceType.File,
                BetaManagedAgentsMemoryStoreResourceParam _ => ResourceType.MemoryStore,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<ApiEnum<string, ResourceType>>(
                    this.Json,
                    "type"
                ),
            };
        }
    }

    public string? MountPath
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsGitHubRepositoryResourceParams x => x.MountPath,
                BetaManagedAgentsFileResourceParams x => x.MountPath,
                BetaManagedAgentsMemoryStoreResourceParam _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "mount_path"
                ),
            };
        }
    }

    public Resource(
        BetaManagedAgentsGitHubRepositoryResourceParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public Resource(BetaManagedAgentsFileResourceParams value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Resource(BetaManagedAgentsMemoryStoreResourceParam value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Resource(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsGitHubRepositoryResourceParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsGitHubRepositoryResourceParams(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsGitHubRepositoryResourceParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsGitHubRepositoryResourceParams(
        [NotNullWhen(true)] out BetaManagedAgentsGitHubRepositoryResourceParams? value
    )
    {
        value = this.Value as BetaManagedAgentsGitHubRepositoryResourceParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsFileResourceParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsFileResourceParams(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsFileResourceParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsFileResourceParams(
        [NotNullWhen(true)] out BetaManagedAgentsFileResourceParams? value
    )
    {
        value = this.Value as BetaManagedAgentsFileResourceParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMemoryStoreResourceParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsMemoryStoreResourceParam(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMemoryStoreResourceParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsMemoryStoreResourceParam(
        [NotNullWhen(true)] out BetaManagedAgentsMemoryStoreResourceParam? value
    )
    {
        value = this.Value as BetaManagedAgentsMemoryStoreResourceParam;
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
    ///     (BetaManagedAgentsGitHubRepositoryResourceParams value) =&gt; {...},
    ///     (BetaManagedAgentsFileResourceParams value) =&gt; {...},
    ///     (BetaManagedAgentsMemoryStoreResourceParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsGitHubRepositoryResourceParams> betaManagedAgentsGitHubRepositoryResourceParams,
        Action<BetaManagedAgentsFileResourceParams> betaManagedAgentsFileResourceParams,
        Action<BetaManagedAgentsMemoryStoreResourceParam> betaManagedAgentsMemoryStoreResourceParam
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsGitHubRepositoryResourceParams value:
                betaManagedAgentsGitHubRepositoryResourceParams(value);
                break;
            case BetaManagedAgentsFileResourceParams value:
                betaManagedAgentsFileResourceParams(value);
                break;
            case BetaManagedAgentsMemoryStoreResourceParam value:
                betaManagedAgentsMemoryStoreResourceParam(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of Resource"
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
    ///     (BetaManagedAgentsGitHubRepositoryResourceParams value) =&gt; {...},
    ///     (BetaManagedAgentsFileResourceParams value) =&gt; {...},
    ///     (BetaManagedAgentsMemoryStoreResourceParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<
            BetaManagedAgentsGitHubRepositoryResourceParams,
            T
        > betaManagedAgentsGitHubRepositoryResourceParams,
        Func<BetaManagedAgentsFileResourceParams, T> betaManagedAgentsFileResourceParams,
        Func<BetaManagedAgentsMemoryStoreResourceParam, T> betaManagedAgentsMemoryStoreResourceParam
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsGitHubRepositoryResourceParams value =>
                betaManagedAgentsGitHubRepositoryResourceParams(value),
            BetaManagedAgentsFileResourceParams value => betaManagedAgentsFileResourceParams(value),
            BetaManagedAgentsMemoryStoreResourceParam value =>
                betaManagedAgentsMemoryStoreResourceParam(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of Resource"
            ),
        };
    }

    public static implicit operator Resource(
        BetaManagedAgentsGitHubRepositoryResourceParams value
    ) => new(value);

    public static implicit operator Resource(BetaManagedAgentsFileResourceParams value) =>
        new(value);

    public static implicit operator Resource(BetaManagedAgentsMemoryStoreResourceParam value) =>
        new(value);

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
            throw new AnthropicInvalidDataException("Data did not match any variant of Resource");
        }
        this.Switch(
            (betaManagedAgentsGitHubRepositoryResourceParams) =>
                betaManagedAgentsGitHubRepositoryResourceParams.Validate(),
            (betaManagedAgentsFileResourceParams) => betaManagedAgentsFileResourceParams.Validate(),
            (betaManagedAgentsMemoryStoreResourceParam) =>
                betaManagedAgentsMemoryStoreResourceParam.Validate()
        );
    }

    public virtual bool Equals(Resource? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        FriendlyJsonPrinter.Redact(
            JsonSerializer.Serialize(
                FriendlyJsonPrinter.PrintValue(this.Json),
                ModelBase.ToStringSerializerOptions
            ),
            "authorization_token"
        );

    internal override bool OwnsJson() => this._element.OwnsJson(this.Value);

    internal void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options) =>
        this._element.WriteTo(this.Value, writer, options);

    int VariantIndex()
    {
        return this.Value switch
        {
            BetaManagedAgentsGitHubRepositoryResourceParams _ => 0,
            BetaManagedAgentsFileResourceParams _ => 1,
            BetaManagedAgentsMemoryStoreResourceParam _ => 2,
            _ => -1,
        };
    }
}

sealed class ResourceConverter : JsonConverter<Resource>
{
    public override Resource? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonElement.ParseValue(ref reader);
        string? type;
        try
        {
            type = element.GetProperty("type").GetString();
        }
        catch
        {
            type = null;
        }

        switch (type)
        {
            case "github_repository":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsGitHubRepositoryResourceParams>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "file":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsFileResourceParams>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "memory_store":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsMemoryStoreResourceParam>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new Resource(element);
            }
        }
    }

    public override void Write(Utf8JsonWriter writer, Resource value, JsonSerializerOptions options)
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(ResourceTypeConverter))]
public enum ResourceType
{
    GitHubRepository = 0,
    File = 1,
    MemoryStore = 2,
}

sealed class ResourceTypeConverter : JsonConverter<ResourceType>
{
    public override ResourceType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "github_repository" => ResourceType.GitHubRepository,
            "file" => ResourceType.File,
            "memory_store" => ResourceType.MemoryStore,
            _ => (ResourceType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ResourceType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ResourceType.GitHubRepository => "github_repository",
                ResourceType.File => "file",
                ResourceType.MemoryStore => "memory_store",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
