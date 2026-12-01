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

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// Update Agent
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class BedrockAgentUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? AgentID { get; init; }

    /// <summary>
    /// Description. Omit to preserve; send null to clear.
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
    /// MCP servers. Full replacement. Omit to preserve; send empty array or `null`
    /// to clear. Names must be unique. Maximum 20. Every server must be referenced
    /// by an `mcp_toolset` in the agent's resulting `tools`; unreferenced servers
    /// are rejected.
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
    /// Changes to the metadata. Set a key to a string to add or replace it, or to
    /// null to delete it. Omit this field to keep the metadata as it is. Do not set
    /// the whole field to null. It does not clear the metadata: the service either
    /// ignores the null or fails the request with a 400 error and saves nothing.
    /// To clear the metadata, set each key to null. The stored metadata is limited
    /// to 16 keys (up to 64 characters each) with values up to 512 characters.
    /// </summary>
    public IReadOnlyDictionary<string, string?>? Metadata
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<FrozenDictionary<string, string?>>(
                "metadata"
            );
        }
        init
        {
            this._rawBodyData.Set<FrozenDictionary<string, string?>?>(
                "metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Model identifier. Amazon Bedrock takes an inference profile ID, such as `us.anthropic.claude-sonnet-5-5`.
    /// The prefix of the ID, such as `us.`, `eu.` or `global.`, decides where the
    /// model runs. Amazon Bedrock refuses these with a 400 error: a Claude model
    /// name (`claude-sonnet-5-5`), an ID with no geography prefix (`anthropic.claude-sonnet-5-5`)
    /// and an inference profile ARN. Send the inference profile ID as a string, or
    /// as `id` in an object. Full replacement. Omit to preserve. Cannot be cleared.
    /// </summary>
    public BedrockAgentUpdateParamsModel? Model
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BedrockAgentUpdateParamsModel>("model");
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("model");
                return;
            }

            this._rawBodyData.Set("model", value);
        }
    }

    /// <summary>
    /// Multiagent orchestration configuration. Amazon Bedrock supports only the
    /// `coordinator` type: a request with any other type fails with a 400 error.
    /// Full replacement. Omit to preserve; send null to clear.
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
    /// Human-readable name. Must be non-empty. Omit to preserve. Cannot be cleared.
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("name");
        }
        init
        {
            if (value == null)
            {
                this._rawBodyData.Remove("name");
                return;
            }

            this._rawBodyData.Set("name", value);
        }
    }

    /// <summary>
    /// Folders of skills. Full replacement. Omit to preserve; send empty array or
    /// null to clear. Maximum 20.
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
    /// System prompt. Omit to preserve; send null to clear.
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
    /// Tool configurations available to the agent. Full replacement. Omit to preserve;
    /// send empty array or null to clear. Maximum 128. `web_fetch` and `web_search`
    /// are not supported on Amazon Bedrock: a `configs` entry that names either fails
    /// with a 400 error.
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
    /// The agent's current version, used to prevent concurrent overwrites. Obtain
    /// this value from a create or retrieve response. Must be at least 1 if specified.
    /// When supplied, the request fails if it does not match the server's current
    /// version; omit, or send null, to apply the update unconditionally.
    /// </summary>
    public int? Version
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<int>("version");
        }
        init { this._rawBodyData.Set("version", value); }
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

    public BedrockAgentUpdateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BedrockAgentUpdateParams(BedrockAgentUpdateParams bedrockAgentUpdateParams)
        : base(bedrockAgentUpdateParams)
    {
        this.AgentID = bedrockAgentUpdateParams.AgentID;

        this._rawBodyData = new(bedrockAgentUpdateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public BedrockAgentUpdateParams(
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
    BedrockAgentUpdateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string agentID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.AgentID = agentID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static BedrockAgentUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string agentID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            agentID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["AgentID"] = JsonSerializer.SerializeToElement(this.AgentID),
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

    public virtual bool Equals(BedrockAgentUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.AgentID?.Equals(other.AgentID) ?? other.AgentID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/v1/agents/{0}",
                    ParamsBase.EncodePathSegment(this.AgentID, nameof(this.AgentID))
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/agents/{agent_id}";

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
/// Full replacement. Omit to preserve. Cannot be cleared.
/// </summary>
[JsonConverter(typeof(BedrockAgentUpdateParamsModelConverter))]
public record class BedrockAgentUpdateParamsModel : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public BedrockAgentUpdateParamsModel(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BedrockAgentUpdateParamsModel(
        BetaManagedAgentsBedrockModelConfigParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BedrockAgentUpdateParamsModel(JsonElement element)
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
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BedrockAgentUpdateParamsModel"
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
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BedrockAgentUpdateParamsModel"
            ),
        };
    }

    public static implicit operator BedrockAgentUpdateParamsModel(string value) => new(value);

    public static implicit operator BedrockAgentUpdateParamsModel(
        BetaManagedAgentsBedrockModelConfigParams value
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
                "Data did not match any variant of BedrockAgentUpdateParamsModel"
            );
        }
        this.Switch(
            (_) => { },
            (betaManagedAgentsBedrockModelConfigParams) =>
                betaManagedAgentsBedrockModelConfigParams.Validate()
        );
    }

    public virtual bool Equals(BedrockAgentUpdateParamsModel? other) =>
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

sealed class BedrockAgentUpdateParamsModelConverter : JsonConverter<BedrockAgentUpdateParamsModel>
{
    public override BedrockAgentUpdateParamsModel? Read(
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

    public override void Write(
        Utf8JsonWriter writer,
        BedrockAgentUpdateParamsModel value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}
