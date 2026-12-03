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
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Anthropic.Services.Beta.Bedrock;
using Agents = Anthropic.Models.Beta.Agents;
using Sessions = Anthropic.Models.Beta.Sessions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// Creates a session. In a session that has an `s3_mount` or `s3_object` resource,
/// `initial_events` start the sandbox, and the request does not wait for it: if
/// the sandbox does not start, the session is still created. In such a session,
/// `session.error` events report a failed mount or copy, or a `working_directory`
/// that cannot be created, and can report other causes. Messages the session accepted
/// in `initial_events` are kept if the sandbox does not start, so do not send them
/// again. In a session with no S3 resource and no S3 skills folder, a request with
/// `initial_events` can wait for the sandbox and fail if it does not start.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class BedrockSessionCreateParams : ParamsBase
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
    /// ARN of the sandbox where the session's built-in tools run. Up to 2048 printable
    /// ASCII characters, with no space and no `#`.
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
    /// Enforced spend ceiling for the session. Omit to create an uncapped session.
    /// Every model the session can run (the agent's model and the model of each
    /// agent in its `multiagent` roster) must have a list price, or the request fails
    /// with a 400 error. If the service does not support this field, the request
    /// fails with a 400 error that says `budget` is an unknown field, and the session
    /// is not created. A retry does not help. A session created without this field
    /// has no spend ceiling, so send the request again without it only if you accept that.
    /// </summary>
    public Sessions::BetaManagedAgentsBudgetLimit? Budget
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<Sessions::BetaManagedAgentsBudgetLimit>(
                "budget"
            );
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
    /// The IAM role that the session runs as, in your account, as an object: `{"type":
    /// "aws_role", "role_arn": "&lt;role ARN&gt;"}`. It is not the execution role
    /// of the sandbox that `environment_id` names. `role_arn` is the older name
    /// for this field. New code uses this field. A request with both fails with
    /// a 400 error. If the agent has a list of allowed roles, which no response shows,
    /// the role must be in that list, also when the session takes the agent's role,
    /// or the request fails with a 400 error. If that happens, use a new agent,
    /// which has no list.
    ///
    /// <para>If you sign in as an IAM role, name the role here. If you leave out
    /// this field and `role_arn`, Amazon Bedrock can add a role, the session can
    /// take the agent's `execution_identity`, or the request can fail with a 400
    /// error. To be sure of the role, name it.</para>
    ///
    /// <para>If you signed in through an identity provider (`person_actor`), you
    /// cannot name a role: a request that holds this field or `role_arn` fails. Amazon
    /// Bedrock can also refuse every agent operation, such as create agent and list
    /// agents. Leave out this field and `role_arn`, and send in `agent` only the
    /// ID of an agent that has an `execution_identity`. Only a caller that signs
    /// in as an IAM role can create that agent and give you its ID. The session runs
    /// as the agent's role. A create-session request on an agent with no role fails
    /// with a 400 error.</para>
    /// </summary>
    public Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams? ExecutionIdentity
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams>(
                "execution_identity"
            );
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("execution_identity");
                return;
            }

            this._rawBodyData.Set("execution_identity", value);
        }
    }

    /// <summary>
    /// Initial events to send to the `session` at creation, processed in order.
    /// Supports only `user.message` events. Maximum 50 events. Null is treated as absent.
    /// </summary>
    public IReadOnlyList<BetaManagedAgentsBedrockUserMessageEventParams>? InitialEvents
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<
                ImmutableArray<BetaManagedAgentsBedrockUserMessageEventParams>
            >("initial_events");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<BetaManagedAgentsBedrockUserMessageEventParams>?>(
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
    /// Resources for the session's sandbox. Maximum 8 `memory_store` entries, and
    /// 20 of the other types together. Null is treated as absent.
    /// </summary>
    public IReadOnlyList<BetaManagedAgentsBedrockSessionResourceParams>? Resources
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<
                ImmutableArray<BetaManagedAgentsBedrockSessionResourceParams>
            >("resources");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<BetaManagedAgentsBedrockSessionResourceParams>?>(
                "resources",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// IAM role the session runs as, in your account. Up to 2048 characters. This
    /// is the older name for `execution_identity`, and every rule in that field's
    /// text applies to it. A request with both fields fails with a 400 error. An
    /// empty string does not leave this field out: the request fails with a 400 error.
    /// </summary>
    public string? RoleArn
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("role_arn");
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("role_arn");
                return;
            }

            this._rawBodyData.Set("role_arn", value);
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
    /// Absolute path in the sandbox where the session's built-in tools start. Up
    /// to 1024 printable ASCII characters, with no ".." segment. Defaults to `/mnt/workspace`,
    /// which null and an empty string also select.
    /// </summary>
    public string? WorkingDirectory
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("working_directory");
        }
        init { this._rawBodyData.Set("working_directory", value); }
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

    public BedrockSessionCreateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BedrockSessionCreateParams(BedrockSessionCreateParams bedrockSessionCreateParams)
        : base(bedrockSessionCreateParams)
    {
        this._rawBodyData = new(bedrockSessionCreateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public BedrockSessionCreateParams(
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
    BedrockSessionCreateParams(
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
    public static BedrockSessionCreateParams FromRawUnchecked(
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
        );

    public virtual bool Equals(BedrockSessionCreateParams? other)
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
        BedrockSessionService.AddDefaultHeaders(request);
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
                Sessions::BetaManagedAgentsAgentParams x => x.ID,
                BetaManagedAgentsBedrockAgentWithOverridesParams x => x.ID,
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
                Sessions::BetaManagedAgentsAgentParams x => x.Type,
                BetaManagedAgentsBedrockAgentWithOverridesParams x => x.Type,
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
                Sessions::BetaManagedAgentsAgentParams x => x.Version,
                BetaManagedAgentsBedrockAgentWithOverridesParams x => x.Version,
                _ => WrappedJsonSerializer.GetNullableStructProperty<int>(this.Json, "version"),
            };
        }
    }

    public Agent(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Agent(Sessions::BetaManagedAgentsAgentParams value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Agent(
        BetaManagedAgentsBedrockAgentWithOverridesParams value,
        JsonElement? element = null
    )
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
    /// type <see cref="Sessions::BetaManagedAgentsAgentParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsAgentParams(out var value)) {
    ///     // `value` is of type `Sessions::BetaManagedAgentsAgentParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsAgentParams(
        [NotNullWhen(true)] out Sessions::BetaManagedAgentsAgentParams? value
    )
    {
        value = this.Value as Sessions::BetaManagedAgentsAgentParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockAgentWithOverridesParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsBedrockAgentWithOverridesParams(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockAgentWithOverridesParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsBedrockAgentWithOverridesParams(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockAgentWithOverridesParams? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockAgentWithOverridesParams;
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
    ///     (Sessions::BetaManagedAgentsAgentParams value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockAgentWithOverridesParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<string> @string,
        Action<Sessions::BetaManagedAgentsAgentParams> betaManagedAgentsAgentParams,
        Action<BetaManagedAgentsBedrockAgentWithOverridesParams> betaManagedAgentsBedrockAgentWithOverridesParams
    )
    {
        switch (this.Value)
        {
            case string value:
                @string(value);
                break;
            case Sessions::BetaManagedAgentsAgentParams value:
                betaManagedAgentsAgentParams(value);
                break;
            case BetaManagedAgentsBedrockAgentWithOverridesParams value:
                betaManagedAgentsBedrockAgentWithOverridesParams(value);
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
    ///     (Sessions::BetaManagedAgentsAgentParams value) =&gt; {...},
    ///     (BetaManagedAgentsBedrockAgentWithOverridesParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<string, T> @string,
        Func<Sessions::BetaManagedAgentsAgentParams, T> betaManagedAgentsAgentParams,
        Func<
            BetaManagedAgentsBedrockAgentWithOverridesParams,
            T
        > betaManagedAgentsBedrockAgentWithOverridesParams
    )
    {
        return this.Value switch
        {
            string value => @string(value),
            Sessions::BetaManagedAgentsAgentParams value => betaManagedAgentsAgentParams(value),
            BetaManagedAgentsBedrockAgentWithOverridesParams value =>
                betaManagedAgentsBedrockAgentWithOverridesParams(value),
            _ => throw new AnthropicInvalidDataException("Data did not match any variant of Agent"),
        };
    }

    public static implicit operator Agent(string value) => new(value);

    public static implicit operator Agent(Sessions::BetaManagedAgentsAgentParams value) =>
        new(value);

    public static implicit operator Agent(BetaManagedAgentsBedrockAgentWithOverridesParams value) =>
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
            (betaManagedAgentsBedrockAgentWithOverridesParams) =>
                betaManagedAgentsBedrockAgentWithOverridesParams.Validate()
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
            string _ => 0,
            Sessions::BetaManagedAgentsAgentParams _ => 1,
            BetaManagedAgentsBedrockAgentWithOverridesParams _ => 2,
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
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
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
                    var deserialized =
                        JsonSerializer.Deserialize<Sessions::BetaManagedAgentsAgentParams>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockAgentWithOverridesParams>(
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
