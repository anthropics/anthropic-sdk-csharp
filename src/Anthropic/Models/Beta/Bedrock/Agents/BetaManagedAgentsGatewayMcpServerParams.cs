using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// MCP server connection through a gateway.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsGatewayMcpServerParamsConverter))]
public record class BetaManagedAgentsGatewayMcpServerParams : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsGatewayMcpServerParamsType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams _ =>
                    BetaManagedAgentsGatewayMcpServerParamsType.AwsAgentcoreGateway,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsGatewayMcpServerParamsType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsGatewayMcpServerParams(
        BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsGatewayMcpServerParams(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAwsAgentCore(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAwsAgentCore(
        [NotNullWhen(true)] out BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams? value
    )
    {
        value = this.Value as BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams;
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
    ///     (BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(Action<BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams> awsAgentCore)
    {
        switch (this.Value)
        {
            case BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams value:
                awsAgentCore(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsGatewayMcpServerParams"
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
    ///     (BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(Func<BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams, T> awsAgentCore)
    {
        return this.Value switch
        {
            BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams value => awsAgentCore(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsGatewayMcpServerParams"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsGatewayMcpServerParams(
        BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams value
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
                "Data did not match any variant of BetaManagedAgentsGatewayMcpServerParams"
            );
        }
        this.Switch((awsAgentCore) => awsAgentCore.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsGatewayMcpServerParams? other) =>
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
            BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams _ => 0,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsGatewayMcpServerParamsConverter
    : JsonConverter<BetaManagedAgentsGatewayMcpServerParams>
{
    public override BetaManagedAgentsGatewayMcpServerParams? Read(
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
            case "aws_agentcore_gateway":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsAwsAgentCoreGatewayMcpServerParams>(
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
                return new BetaManagedAgentsGatewayMcpServerParams(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsGatewayMcpServerParams value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsGatewayMcpServerParamsTypeConverter))]
public enum BetaManagedAgentsGatewayMcpServerParamsType
{
    AwsAgentcoreGateway = 520167895,
}

sealed class BetaManagedAgentsGatewayMcpServerParamsTypeConverter
    : JsonConverter<BetaManagedAgentsGatewayMcpServerParamsType>
{
    public override BetaManagedAgentsGatewayMcpServerParamsType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "aws_agentcore_gateway" =>
                BetaManagedAgentsGatewayMcpServerParamsType.AwsAgentcoreGateway,
            _ => (BetaManagedAgentsGatewayMcpServerParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsGatewayMcpServerParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsGatewayMcpServerParamsType.AwsAgentcoreGateway =>
                    "aws_agentcore_gateway",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
