using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// A folder of skills for the session's sandbox, as returned in API responses.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsSandboxSkillConverter))]
public record class BetaManagedAgentsSandboxSkill : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsSandboxSkillType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsSandboxPathSkill _ =>
                    BetaManagedAgentsSandboxSkillType.SandboxPath,
                BetaManagedAgentsS3MountSkill _ => BetaManagedAgentsSandboxSkillType.S3Mount,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsSandboxSkillType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsSandboxSkill(
        BetaManagedAgentsSandboxPathSkill value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsSandboxSkill(
        BetaManagedAgentsS3MountSkill value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsSandboxSkill(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSandboxPathSkill"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPath(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSandboxPathSkill`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPath([NotNullWhen(true)] out BetaManagedAgentsSandboxPathSkill? value)
    {
        value = this.Value as BetaManagedAgentsSandboxPathSkill;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsS3MountSkill"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickS3Mount(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsS3MountSkill`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickS3Mount([NotNullWhen(true)] out BetaManagedAgentsS3MountSkill? value)
    {
        value = this.Value as BetaManagedAgentsS3MountSkill;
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
    ///     (BetaManagedAgentsSandboxPathSkill value) =&gt; {...},
    ///     (BetaManagedAgentsS3MountSkill value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsSandboxPathSkill> path,
        Action<BetaManagedAgentsS3MountSkill> s3Mount
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsSandboxPathSkill value:
                path(value);
                break;
            case BetaManagedAgentsS3MountSkill value:
                s3Mount(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsSandboxSkill"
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
    ///     (BetaManagedAgentsSandboxPathSkill value) =&gt; {...},
    ///     (BetaManagedAgentsS3MountSkill value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsSandboxPathSkill, T> path,
        Func<BetaManagedAgentsS3MountSkill, T> s3Mount
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsSandboxPathSkill value => path(value),
            BetaManagedAgentsS3MountSkill value => s3Mount(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsSandboxSkill"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsSandboxSkill(
        BetaManagedAgentsSandboxPathSkill value
    ) => new(value);

    public static implicit operator BetaManagedAgentsSandboxSkill(
        BetaManagedAgentsS3MountSkill value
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
                "Data did not match any variant of BetaManagedAgentsSandboxSkill"
            );
        }
        this.Switch((path) => path.Validate(), (s3Mount) => s3Mount.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsSandboxSkill? other) =>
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
            BetaManagedAgentsSandboxPathSkill _ => 0,
            BetaManagedAgentsS3MountSkill _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsSandboxSkillConverter : JsonConverter<BetaManagedAgentsSandboxSkill>
{
    public override BetaManagedAgentsSandboxSkill? Read(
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
            case "sandbox_path":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSandboxPathSkill>(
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
            case "s3_mount":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsS3MountSkill>(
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
                return new BetaManagedAgentsSandboxSkill(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsSandboxSkill value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsSandboxSkillTypeConverter))]
public enum BetaManagedAgentsSandboxSkillType
{
    SandboxPath = 729255067,
    S3Mount = 962974538,
}

sealed class BetaManagedAgentsSandboxSkillTypeConverter
    : JsonConverter<BetaManagedAgentsSandboxSkillType>
{
    public override BetaManagedAgentsSandboxSkillType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "sandbox_path" => BetaManagedAgentsSandboxSkillType.SandboxPath,
            "s3_mount" => BetaManagedAgentsSandboxSkillType.S3Mount,
            _ => (BetaManagedAgentsSandboxSkillType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsSandboxSkillType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsSandboxSkillType.SandboxPath => "sandbox_path",
                BetaManagedAgentsSandboxSkillType.S3Mount => "s3_mount",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
