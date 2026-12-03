using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// A folder of skills for the session's sandbox. If the folder holds a `SKILL.md`
/// file, it is one skill. Otherwise, each direct subfolder that holds a `SKILL.md`
/// file is a skill. The model gets a list of the skills only if the session's agent
/// has the `bash` tool enabled. The service runs a fixed command in the sandbox
/// to make the list, and it never asks the client to confirm that command. If the
/// `bash` tool's permission policy is `auto`, the list can be missing. Only the settings
/// on the session's agent count, and they apply to every agent in that agent's `multiagent`
/// roster. The list can also be missing when the sandbox is slow to start, or when
/// those settings change to allow it only after the session's first model request.
/// Without the list of skills, the model gets only the folder's path, and it must
/// find the skills itself.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsSandboxSkillParamsConverter))]
public record class BetaManagedAgentsSandboxSkillParams : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsSandboxSkillParamsType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsSandboxPathSkillParams _ =>
                    BetaManagedAgentsSandboxSkillParamsType.SandboxPath,
                BetaManagedAgentsS3MountSkillParams _ =>
                    BetaManagedAgentsSandboxSkillParamsType.S3Mount,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsSandboxSkillParamsType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsSandboxSkillParams(
        BetaManagedAgentsSandboxPathSkillParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsSandboxSkillParams(
        BetaManagedAgentsS3MountSkillParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsSandboxSkillParams(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSandboxPathSkillParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPath(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSandboxPathSkillParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPath([NotNullWhen(true)] out BetaManagedAgentsSandboxPathSkillParams? value)
    {
        value = this.Value as BetaManagedAgentsSandboxPathSkillParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsS3MountSkillParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickS3Mount(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsS3MountSkillParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickS3Mount([NotNullWhen(true)] out BetaManagedAgentsS3MountSkillParams? value)
    {
        value = this.Value as BetaManagedAgentsS3MountSkillParams;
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
    ///     (BetaManagedAgentsSandboxPathSkillParams value) =&gt; {...},
    ///     (BetaManagedAgentsS3MountSkillParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsSandboxPathSkillParams> path,
        Action<BetaManagedAgentsS3MountSkillParams> s3Mount
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsSandboxPathSkillParams value:
                path(value);
                break;
            case BetaManagedAgentsS3MountSkillParams value:
                s3Mount(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsSandboxSkillParams"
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
    ///     (BetaManagedAgentsSandboxPathSkillParams value) =&gt; {...},
    ///     (BetaManagedAgentsS3MountSkillParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsSandboxPathSkillParams, T> path,
        Func<BetaManagedAgentsS3MountSkillParams, T> s3Mount
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsSandboxPathSkillParams value => path(value),
            BetaManagedAgentsS3MountSkillParams value => s3Mount(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsSandboxSkillParams"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsSandboxSkillParams(
        BetaManagedAgentsSandboxPathSkillParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsSandboxSkillParams(
        BetaManagedAgentsS3MountSkillParams value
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
                "Data did not match any variant of BetaManagedAgentsSandboxSkillParams"
            );
        }
        this.Switch((path) => path.Validate(), (s3Mount) => s3Mount.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsSandboxSkillParams? other) =>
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
            BetaManagedAgentsSandboxPathSkillParams _ => 0,
            BetaManagedAgentsS3MountSkillParams _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsSandboxSkillParamsConverter
    : JsonConverter<BetaManagedAgentsSandboxSkillParams>
{
    public override BetaManagedAgentsSandboxSkillParams? Read(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsSandboxPathSkillParams>(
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
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsS3MountSkillParams>(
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
                return new BetaManagedAgentsSandboxSkillParams(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsSandboxSkillParams value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsSandboxSkillParamsTypeConverter))]
public enum BetaManagedAgentsSandboxSkillParamsType
{
    SandboxPath = 729255067,
    S3Mount = 962974538,
}

sealed class BetaManagedAgentsSandboxSkillParamsTypeConverter
    : JsonConverter<BetaManagedAgentsSandboxSkillParamsType>
{
    public override BetaManagedAgentsSandboxSkillParamsType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "sandbox_path" => BetaManagedAgentsSandboxSkillParamsType.SandboxPath,
            "s3_mount" => BetaManagedAgentsSandboxSkillParamsType.S3Mount,
            _ => (BetaManagedAgentsSandboxSkillParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsSandboxSkillParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsSandboxSkillParamsType.SandboxPath => "sandbox_path",
                BetaManagedAgentsSandboxSkillParamsType.S3Mount => "s3_mount",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
