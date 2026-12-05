using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// Reference to an `agent` plus optional configuration overrides. Each provided
/// field replaces the agent's value for this session; the agent resource is unchanged.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockAgentWithOverridesParams,
        BetaManagedAgentsBedrockAgentWithOverridesParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockAgentWithOverridesParams : JsonModel
{
    /// <summary>
    /// The `agent` ID.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Replacement MCP server list. Full replacement: the provided array becomes
    /// the MCP servers. Send an empty array or null to clear; omit to preserve the
    /// agent's servers. Maximum 20.
    /// </summary>
    public IReadOnlyList<BetaManagedAgentsGatewayMcpServerParams>? McpServers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<BetaManagedAgentsGatewayMcpServerParams>
            >("mcp_servers");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsGatewayMcpServerParams>?>(
                "mcp_servers",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Replacement model. Amazon Bedrock takes an inference profile ID, such as `us.anthropic.claude-sonnet-5-5`.
    /// The prefix of the ID, such as `us.`, `eu.` or `global.`, decides where the
    /// model runs. Amazon Bedrock refuses these with a 400 error: a Claude model
    /// name (`claude-sonnet-5-5`), an ID with no geography prefix (`anthropic.claude-sonnet-5-5`)
    /// and an inference profile ARN. Send the inference profile ID as a string, or
    /// as `id` in an object. Omit to use the agent's model.
    /// </summary>
    public global::Anthropic.Models.Beta.Bedrock.Sessions.Model? Model
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<global::Anthropic.Models.Beta.Bedrock.Sessions.Model>(
                "model"
            );
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("model");
                return;
            }

            this._rawData.Set("model", value);
        }
    }

    /// <summary>
    /// Replacement list of skills folders. Full replacement: the provided array
    /// becomes the skills. Send an empty array or null to clear; omit to preserve
    /// the agent's skills. Maximum 20.
    /// </summary>
    public IReadOnlyList<BetaManagedAgentsSandboxSkillParams>? Skills
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<BetaManagedAgentsSandboxSkillParams>
            >("skills");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsSandboxSkillParams>?>(
                "skills",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Replacement system prompt. Up to 100,000 characters. Set to null to clear
    /// the agent's system prompt; omit to preserve it.
    /// </summary>
    public string? System
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("system");
        }
        init { this._rawData.Set("system", value); }
    }

    /// <summary>
    /// Replacement tool list. Full replacement: the provided array becomes the tool
    /// configuration. Send an empty array or null to clear; omit to preserve the
    /// agent's tools. Maximum 128. `web_fetch` and `web_search` are not supported
    /// on Amazon Bedrock: a `configs` entry that names either fails with a 400 error.
    /// </summary>
    public IReadOnlyList<BetaManagedAgentsBedrockAgentToolParams>? Tools
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<BetaManagedAgentsBedrockAgentToolParams>
            >("tools");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaManagedAgentsBedrockAgentToolParams>?>(
                "tools",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The specific `agent` version to use. Omit, or send null, to use the latest version.
    /// </summary>
    public int? Version
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("version");
        }
        init { this._rawData.Set("version", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("agent_with_overrides")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        foreach (var item in this.McpServers ?? [])
        {
            item.Validate();
        }
        this.Model?.Validate();
        foreach (var item in this.Skills ?? [])
        {
            item.Validate();
        }
        _ = this.System;
        foreach (var item in this.Tools ?? [])
        {
            item.Validate();
        }
        _ = this.Version;
    }

    public BetaManagedAgentsBedrockAgentWithOverridesParams()
    {
        this.Type = JsonSerializer.SerializeToElement("agent_with_overrides");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockAgentWithOverridesParams(
        BetaManagedAgentsBedrockAgentWithOverridesParams betaManagedAgentsBedrockAgentWithOverridesParams
    )
        : base(betaManagedAgentsBedrockAgentWithOverridesParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockAgentWithOverridesParams(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("agent_with_overrides");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockAgentWithOverridesParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockAgentWithOverridesParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockAgentWithOverridesParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockAgentWithOverridesParams(string id)
        : this()
    {
        this.ID = id;
    }
}

class BetaManagedAgentsBedrockAgentWithOverridesParamsFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockAgentWithOverridesParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockAgentWithOverridesParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockAgentWithOverridesParams.FromRawUnchecked(rawData);
}

/// <summary>
/// Replacement model. Amazon Bedrock takes an inference profile ID, such as `us.anthropic.claude-sonnet-5-5`.
/// The prefix of the ID, such as `us.`, `eu.` or `global.`, decides where the model
/// runs. Amazon Bedrock refuses these with a 400 error: a Claude model name (`claude-sonnet-5-5`),
/// an ID with no geography prefix (`anthropic.claude-sonnet-5-5`) and an inference
/// profile ARN. Send the inference profile ID as a string, or as `id` in an object.
/// Omit to use the agent's model.
/// </summary>
[JsonConverter(typeof(global::Anthropic.Models.Beta.Bedrock.Sessions.ModelConverter))]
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

    public static implicit operator global::Anthropic.Models.Beta.Bedrock.Sessions.Model(
        string value
    ) => new(value);

    public static implicit operator global::Anthropic.Models.Beta.Bedrock.Sessions.Model(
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
            throw new AnthropicInvalidDataException("Data did not match any variant of Model");
        }
        this.Switch(
            (_) => { },
            (betaManagedAgentsBedrockModelConfigParams) =>
                betaManagedAgentsBedrockModelConfigParams.Validate()
        );
    }

    public virtual bool Equals(global::Anthropic.Models.Beta.Bedrock.Sessions.Model? other) =>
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

sealed class ModelConverter : JsonConverter<global::Anthropic.Models.Beta.Bedrock.Sessions.Model>
{
    public override global::Anthropic.Models.Beta.Bedrock.Sessions.Model? Read(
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
        global::Anthropic.Models.Beta.Bedrock.Sessions.Model value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}
