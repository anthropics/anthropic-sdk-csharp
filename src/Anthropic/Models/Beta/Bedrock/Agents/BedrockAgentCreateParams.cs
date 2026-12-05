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
using Anthropic.Services.Beta.Bedrock;
using Agents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// Create Agent
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class BedrockAgentCreateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    /// <summary>
    /// The IAM role, in your account, that a session of this agent can take when
    /// its create-session request names no role (see the text of `execution_identity`
    /// on create session), as an object: `{"type": "aws_role", "role_arn": "&lt;role
    /// ARN&gt;"}`. This field is required: if a create-agent request names no role,
    /// or an empty one, Amazon Bedrock refuses it with a 400 error. The role cannot
    /// be set, changed or removed after the agent is created: a different role needs
    /// a new agent. This field does not limit the roles of the agent's sessions:
    /// a create-session request can name another role. It is not the execution role
    /// of the session's sandbox. Only a caller that signs in as an IAM role can send
    /// a role, so only such a caller can create an agent.
    /// </summary>
    public required Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams ExecutionIdentity
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams>(
                "execution_identity"
            );
        }
        init { this._rawBodyData.Set("execution_identity", value); }
    }

    /// <summary>
    /// Model identifier. Amazon Bedrock takes an inference profile ID, such as `us.anthropic.claude-sonnet-5-5`.
    /// The prefix of the ID, such as `us.`, `eu.` or `global.`, decides where the
    /// model runs. Amazon Bedrock refuses these with a 400 error: a Claude model
    /// name (`claude-sonnet-5-5`), an ID with no geography prefix (`anthropic.claude-sonnet-5-5`)
    /// and an inference profile ARN. Send the inference profile ID as a string, or
    /// as `id` in an object.
    /// </summary>
    public required Model Model
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<Model>("model");
        }
        init { this._rawBodyData.Set("model", value); }
    }

    /// <summary>
    /// Human-readable name for the agent.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("name");
        }
        init { this._rawBodyData.Set("name", value); }
    }

    /// <summary>
    /// Description of what the agent does.
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("description");
        }
        init { this._rawBodyData.Set("description", value); }
    }

    /// <summary>
    /// MCP servers this agent connects to. Maximum 20. Names must be unique within
    /// the array. Every server must be referenced by an `mcp_toolset` in `tools`;
    /// unreferenced servers are rejected. Null is treated as an empty array.
    /// </summary>
    public IReadOnlyList<BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams>? McpServers
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<
                ImmutableArray<BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams>
            >("mcp_servers");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams>?>(
                "mcp_servers",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Arbitrary key-value metadata. Maximum 16 pairs, keys up to 64 chars, values
    /// up to 512 chars.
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
    /// Multiagent orchestration configuration. Amazon Bedrock supports only the
    /// `coordinator` type: a request with any other type fails with a 400 error.
    /// </summary>
    public BetaManagedAgentsBedrockMultiagentCoordinatorParams? Multiagent
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaManagedAgentsBedrockMultiagentCoordinatorParams>(
                "multiagent"
            );
        }
        init { this._rawBodyData.Set("multiagent", value); }
    }

    /// <summary>
    /// Folders of skills available to the agent. Maximum 20. Null is treated as an
    /// empty array.
    /// </summary>
    public IReadOnlyList<BetaManagedAgentsSandboxSkillParams>? Skills
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<
                ImmutableArray<BetaManagedAgentsSandboxSkillParams>
            >("skills");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<BetaManagedAgentsSandboxSkillParams>?>(
                "skills",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// System prompt for the agent.
    /// </summary>
    public string? System
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("system");
        }
        init { this._rawBodyData.Set("system", value); }
    }

    /// <summary>
    /// Tool configurations available to the agent. Maximum 128. Null is treated as
    /// an empty array. `web_fetch` and `web_search` are not supported on Amazon Bedrock:
    /// a `configs` entry that names either fails with a 400 error.
    /// </summary>
    public IReadOnlyList<BetaManagedAgentsBedrockAgentToolParams>? Tools
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<
                ImmutableArray<BetaManagedAgentsBedrockAgentToolParams>
            >("tools");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<BetaManagedAgentsBedrockAgentToolParams>?>(
                "tools",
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

    public BedrockAgentCreateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BedrockAgentCreateParams(BedrockAgentCreateParams bedrockAgentCreateParams)
        : base(bedrockAgentCreateParams)
    {
        this._rawBodyData = new(bedrockAgentCreateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public BedrockAgentCreateParams(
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
    BedrockAgentCreateParams(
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
    public static BedrockAgentCreateParams FromRawUnchecked(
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

    public virtual bool Equals(BedrockAgentCreateParams? other)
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
        return new UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/v1/agents")
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/agents";

    internal override HttpContent? BodyContent()
    {
        return ParamsBase.JsonBodyContent(this.RawBodyData);
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        BedrockAgentService.AddDefaultHeaders(request);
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
/// Model identifier. Amazon Bedrock takes an inference profile ID, such as `us.anthropic.claude-sonnet-5-5`.
/// The prefix of the ID, such as `us.`, `eu.` or `global.`, decides where the model
/// runs. Amazon Bedrock refuses these with a 400 error: a Claude model name (`claude-sonnet-5-5`),
/// an ID with no geography prefix (`anthropic.claude-sonnet-5-5`) and an inference
/// profile ARN. Send the inference profile ID as a string, or as `id` in an object.
/// </summary>
[JsonConverter(typeof(ModelConverter))]
public record class Model : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public Model(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Model(BetaManagedAgentsBedrockModelConfigParams value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Model(JsonElement element)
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
    /// type <see cref="BetaManagedAgentsBedrockModelConfigParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsBedrockModelConfigParams(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockModelConfigParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsBedrockModelConfigParams(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockModelConfigParams? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockModelConfigParams;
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
    ///     (BetaManagedAgentsBedrockModelConfigParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<string> @string,
        Action<BetaManagedAgentsBedrockModelConfigParams> betaManagedAgentsBedrockModelConfigParams
    )
    {
        switch (this.Value)
        {
            case string value:
                @string(value);
                break;
            case BetaManagedAgentsBedrockModelConfigParams value:
                betaManagedAgentsBedrockModelConfigParams(value);
                break;
            default:
                throw new AnthropicInvalidDataException("Data did not match any variant of Model");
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
    ///     (BetaManagedAgentsBedrockModelConfigParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<string, T> @string,
        Func<BetaManagedAgentsBedrockModelConfigParams, T> betaManagedAgentsBedrockModelConfigParams
    )
    {
        return this.Value switch
        {
            string value => @string(value),
            BetaManagedAgentsBedrockModelConfigParams value =>
                betaManagedAgentsBedrockModelConfigParams(value),
            _ => throw new AnthropicInvalidDataException("Data did not match any variant of Model"),
        };
    }

    public static implicit operator Model(string value) => new(value);

    public static implicit operator Model(BetaManagedAgentsBedrockModelConfigParams value) =>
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
            throw new AnthropicInvalidDataException("Data did not match any variant of Model");
        }
        this.Switch(
            (_) => { },
            (betaManagedAgentsBedrockModelConfigParams) =>
                betaManagedAgentsBedrockModelConfigParams.Validate()
        );
    }

    public virtual bool Equals(Model? other) =>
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
            BetaManagedAgentsBedrockModelConfigParams _ => 1,
            _ => -1,
        };
    }
}

sealed class ModelConverter : JsonConverter<Model>
{
    public override Model? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized =
                JsonSerializer.Deserialize<BetaManagedAgentsBedrockModelConfigParams>(
                    element,
                    options
                );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e) when (e is JsonException || e is AnthropicInvalidDataException)
        {
            // ignore
        }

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

    public override void Write(Utf8JsonWriter writer, Model value, JsonSerializerOptions options)
    {
        value.WriteTo(writer, options);
    }
}
