using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Agents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// An IAM role that a session runs as on Amazon Bedrock.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockExecutionIdentityParamsConverter))]
public record class BetaManagedAgentsBedrockExecutionIdentityParams : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockExecutionIdentityParamsType> Type
    {
        get
        {
            return this.Value switch
            {
                Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams _ =>
                    BetaManagedAgentsBedrockExecutionIdentityParamsType.AwsRole,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockExecutionIdentityParamsType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsBedrockExecutionIdentityParams(
        Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockExecutionIdentityParams(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAwsRole(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAwsRole(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams;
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
    ///     (Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(Action<Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams> awsRole)
    {
        switch (this.Value)
        {
            case Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams value:
                awsRole(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockExecutionIdentityParams"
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
    ///     (Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(Func<Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams, T> awsRole)
    {
        return this.Value switch
        {
            Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams value => awsRole(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockExecutionIdentityParams"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockExecutionIdentityParams(
        Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams value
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
                "Data did not match any variant of BetaManagedAgentsBedrockExecutionIdentityParams"
            );
        }
        this.Switch((awsRole) => awsRole.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsBedrockExecutionIdentityParams? other) =>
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
            Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams _ => 0,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockExecutionIdentityParamsConverter
    : JsonConverter<BetaManagedAgentsBedrockExecutionIdentityParams>
{
    public override BetaManagedAgentsBedrockExecutionIdentityParams? Read(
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
            case "aws_role":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsAwsRoleExecutionIdentityParams>(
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
                return new BetaManagedAgentsBedrockExecutionIdentityParams(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockExecutionIdentityParams value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockExecutionIdentityParamsTypeConverter))]
public enum BetaManagedAgentsBedrockExecutionIdentityParamsType
{
    AwsRole = 2068985274,
}

sealed class BetaManagedAgentsBedrockExecutionIdentityParamsTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockExecutionIdentityParamsType>
{
    public override BetaManagedAgentsBedrockExecutionIdentityParamsType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "aws_role" => BetaManagedAgentsBedrockExecutionIdentityParamsType.AwsRole,
            _ => (BetaManagedAgentsBedrockExecutionIdentityParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockExecutionIdentityParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockExecutionIdentityParamsType.AwsRole => "aws_role",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
