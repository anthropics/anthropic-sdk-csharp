using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Agents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// An IAM role that a session runs as, as shown in API responses.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockExecutionIdentityConverter))]
public record class BetaManagedAgentsBedrockExecutionIdentity : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockExecutionIdentityType> Type
    {
        get
        {
            return this.Value switch
            {
                Agents::BetaManagedAgentsAwsRoleExecutionIdentity _ =>
                    BetaManagedAgentsBedrockExecutionIdentityType.AwsRole,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockExecutionIdentityType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsBedrockExecutionIdentity(
        Agents::BetaManagedAgentsAwsRoleExecutionIdentity value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockExecutionIdentity(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Agents::BetaManagedAgentsAwsRoleExecutionIdentity"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAwsRole(out var value)) {
    ///     // `value` is of type `Agents::BetaManagedAgentsAwsRoleExecutionIdentity`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAwsRole(
        [NotNullWhen(true)] out Agents::BetaManagedAgentsAwsRoleExecutionIdentity? value
    )
    {
        value = this.Value as Agents::BetaManagedAgentsAwsRoleExecutionIdentity;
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
    ///     (Agents::BetaManagedAgentsAwsRoleExecutionIdentity value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(Action<Agents::BetaManagedAgentsAwsRoleExecutionIdentity> awsRole)
    {
        switch (this.Value)
        {
            case Agents::BetaManagedAgentsAwsRoleExecutionIdentity value:
                awsRole(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockExecutionIdentity"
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
    ///     (Agents::BetaManagedAgentsAwsRoleExecutionIdentity value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(Func<Agents::BetaManagedAgentsAwsRoleExecutionIdentity, T> awsRole)
    {
        return this.Value switch
        {
            Agents::BetaManagedAgentsAwsRoleExecutionIdentity value => awsRole(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockExecutionIdentity"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockExecutionIdentity(
        Agents::BetaManagedAgentsAwsRoleExecutionIdentity value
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
                "Data did not match any variant of BetaManagedAgentsBedrockExecutionIdentity"
            );
        }
        this.Switch((awsRole) => awsRole.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsBedrockExecutionIdentity? other) =>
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
            Agents::BetaManagedAgentsAwsRoleExecutionIdentity _ => 0,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockExecutionIdentityConverter
    : JsonConverter<BetaManagedAgentsBedrockExecutionIdentity>
{
    public override BetaManagedAgentsBedrockExecutionIdentity? Read(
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
                        JsonSerializer.Deserialize<Agents::BetaManagedAgentsAwsRoleExecutionIdentity>(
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
                return new BetaManagedAgentsBedrockExecutionIdentity(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockExecutionIdentity value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockExecutionIdentityTypeConverter))]
public enum BetaManagedAgentsBedrockExecutionIdentityType
{
    AwsRole = 2068985274,
}

sealed class BetaManagedAgentsBedrockExecutionIdentityTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockExecutionIdentityType>
{
    public override BetaManagedAgentsBedrockExecutionIdentityType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "aws_role" => BetaManagedAgentsBedrockExecutionIdentityType.AwsRole,
            _ => (BetaManagedAgentsBedrockExecutionIdentityType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockExecutionIdentityType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockExecutionIdentityType.AwsRole => "aws_role",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
