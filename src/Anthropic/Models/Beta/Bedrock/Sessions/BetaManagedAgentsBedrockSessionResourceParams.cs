using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Sessions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// A resource for a session's sandbox on Amazon Bedrock. With any type but `memory_store`,
/// the session's agent must have the `read` tool enabled, or the create-session
/// request fails with a 400 error.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockSessionResourceParamsConverter))]
public record class BetaManagedAgentsBedrockSessionResourceParams : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockSessionResourceParamsType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsMemoryStoreResourceParam _ =>
                    BetaManagedAgentsBedrockSessionResourceParamsType.MemoryStore,
                BetaManagedAgentsS3MountResourceParams _ =>
                    BetaManagedAgentsBedrockSessionResourceParamsType.S3Mount,
                BetaManagedAgentsS3ObjectResourceParams _ =>
                    BetaManagedAgentsBedrockSessionResourceParamsType.S3Object,
                BetaManagedAgentsSandboxPathResourceParams _ =>
                    BetaManagedAgentsBedrockSessionResourceParamsType.SandboxPath,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockSessionResourceParamsType>
                >(this.Json, "type"),
            };
        }
    }

    public string? Instructions
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsMemoryStoreResourceParam x => x.Instructions,
                BetaManagedAgentsS3MountResourceParams x => x.Instructions,
                BetaManagedAgentsS3ObjectResourceParams x => x.Instructions,
                BetaManagedAgentsSandboxPathResourceParams x => x.Instructions,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "instructions"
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
                BetaManagedAgentsMemoryStoreResourceParam _ => null,
                BetaManagedAgentsS3MountResourceParams x => x.MountPath,
                BetaManagedAgentsS3ObjectResourceParams x => x.MountPath,
                BetaManagedAgentsSandboxPathResourceParams _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "mount_path"
                ),
            };
        }
    }

    public string? Region
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsMemoryStoreResourceParam _ => null,
                BetaManagedAgentsS3MountResourceParams x => x.Region,
                BetaManagedAgentsS3ObjectResourceParams x => x.Region,
                BetaManagedAgentsSandboxPathResourceParams _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "region"),
            };
        }
    }

    public string? S3Uri
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsMemoryStoreResourceParam _ => null,
                BetaManagedAgentsS3MountResourceParams x => x.S3Uri,
                BetaManagedAgentsS3ObjectResourceParams x => x.S3Uri,
                BetaManagedAgentsSandboxPathResourceParams _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "s3_uri"),
            };
        }
    }

    public string? Description
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsMemoryStoreResourceParam _ => null,
                BetaManagedAgentsS3MountResourceParams x => x.Description,
                BetaManagedAgentsS3ObjectResourceParams x => x.Description,
                BetaManagedAgentsSandboxPathResourceParams x => x.Description,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "description"
                ),
            };
        }
    }

    public bool? IsOutput
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsMemoryStoreResourceParam _ => null,
                BetaManagedAgentsS3MountResourceParams x => x.IsOutput,
                BetaManagedAgentsS3ObjectResourceParams _ => null,
                BetaManagedAgentsSandboxPathResourceParams x => x.IsOutput,
                _ => WrappedJsonSerializer.GetNullableStructProperty<bool>(this.Json, "is_output"),
            };
        }
    }

    public BetaManagedAgentsBedrockSessionResourceParams(
        BetaManagedAgentsMemoryStoreResourceParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionResourceParams(
        BetaManagedAgentsS3MountResourceParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionResourceParams(
        BetaManagedAgentsS3ObjectResourceParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionResourceParams(
        BetaManagedAgentsSandboxPathResourceParams value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionResourceParams(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMemoryStoreResourceParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMemoryStoreResourceParam(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMemoryStoreResourceParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMemoryStoreResourceParam(
        [NotNullWhen(true)] out BetaManagedAgentsMemoryStoreResourceParam? value
    )
    {
        value = this.Value as BetaManagedAgentsMemoryStoreResourceParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsS3MountResourceParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickS3Mount(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsS3MountResourceParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickS3Mount(
        [NotNullWhen(true)] out BetaManagedAgentsS3MountResourceParams? value
    )
    {
        value = this.Value as BetaManagedAgentsS3MountResourceParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsS3ObjectResourceParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickS3Object(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsS3ObjectResourceParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickS3Object(
        [NotNullWhen(true)] out BetaManagedAgentsS3ObjectResourceParams? value
    )
    {
        value = this.Value as BetaManagedAgentsS3ObjectResourceParams;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSandboxPathResourceParams"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSandboxPath(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSandboxPathResourceParams`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSandboxPath(
        [NotNullWhen(true)] out BetaManagedAgentsSandboxPathResourceParams? value
    )
    {
        value = this.Value as BetaManagedAgentsSandboxPathResourceParams;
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
    ///     (BetaManagedAgentsMemoryStoreResourceParam value) =&gt; {...},
    ///     (BetaManagedAgentsS3MountResourceParams value) =&gt; {...},
    ///     (BetaManagedAgentsS3ObjectResourceParams value) =&gt; {...},
    ///     (BetaManagedAgentsSandboxPathResourceParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsMemoryStoreResourceParam> memoryStoreResourceParam,
        Action<BetaManagedAgentsS3MountResourceParams> s3Mount,
        Action<BetaManagedAgentsS3ObjectResourceParams> s3Object,
        Action<BetaManagedAgentsSandboxPathResourceParams> sandboxPath
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsMemoryStoreResourceParam value:
                memoryStoreResourceParam(value);
                break;
            case BetaManagedAgentsS3MountResourceParams value:
                s3Mount(value);
                break;
            case BetaManagedAgentsS3ObjectResourceParams value:
                s3Object(value);
                break;
            case BetaManagedAgentsSandboxPathResourceParams value:
                sandboxPath(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockSessionResourceParams"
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
    ///     (BetaManagedAgentsMemoryStoreResourceParam value) =&gt; {...},
    ///     (BetaManagedAgentsS3MountResourceParams value) =&gt; {...},
    ///     (BetaManagedAgentsS3ObjectResourceParams value) =&gt; {...},
    ///     (BetaManagedAgentsSandboxPathResourceParams value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsMemoryStoreResourceParam, T> memoryStoreResourceParam,
        Func<BetaManagedAgentsS3MountResourceParams, T> s3Mount,
        Func<BetaManagedAgentsS3ObjectResourceParams, T> s3Object,
        Func<BetaManagedAgentsSandboxPathResourceParams, T> sandboxPath
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsMemoryStoreResourceParam value => memoryStoreResourceParam(value),
            BetaManagedAgentsS3MountResourceParams value => s3Mount(value),
            BetaManagedAgentsS3ObjectResourceParams value => s3Object(value),
            BetaManagedAgentsSandboxPathResourceParams value => sandboxPath(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockSessionResourceParams"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockSessionResourceParams(
        BetaManagedAgentsMemoryStoreResourceParam value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionResourceParams(
        BetaManagedAgentsS3MountResourceParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionResourceParams(
        BetaManagedAgentsS3ObjectResourceParams value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionResourceParams(
        BetaManagedAgentsSandboxPathResourceParams value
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
                "Data did not match any variant of BetaManagedAgentsBedrockSessionResourceParams"
            );
        }
        this.Switch(
            (memoryStoreResourceParam) => memoryStoreResourceParam.Validate(),
            (s3Mount) => s3Mount.Validate(),
            (s3Object) => s3Object.Validate(),
            (sandboxPath) => sandboxPath.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsBedrockSessionResourceParams? other) =>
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
            BetaManagedAgentsMemoryStoreResourceParam _ => 0,
            BetaManagedAgentsS3MountResourceParams _ => 1,
            BetaManagedAgentsS3ObjectResourceParams _ => 2,
            BetaManagedAgentsSandboxPathResourceParams _ => 3,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockSessionResourceParamsConverter
    : JsonConverter<BetaManagedAgentsBedrockSessionResourceParams>
{
    public override BetaManagedAgentsBedrockSessionResourceParams? Read(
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
            case "s3_mount":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsS3MountResourceParams>(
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
            case "s3_object":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsS3ObjectResourceParams>(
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
            case "sandbox_path":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsSandboxPathResourceParams>(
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
                return new BetaManagedAgentsBedrockSessionResourceParams(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockSessionResourceParams value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockSessionResourceParamsTypeConverter))]
public enum BetaManagedAgentsBedrockSessionResourceParamsType
{
    MemoryStore = 350288229,
    S3Mount = 962974538,
    S3Object = 1291557257,
    SandboxPath = 729255067,
}

sealed class BetaManagedAgentsBedrockSessionResourceParamsTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockSessionResourceParamsType>
{
    public override BetaManagedAgentsBedrockSessionResourceParamsType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "memory_store" => BetaManagedAgentsBedrockSessionResourceParamsType.MemoryStore,
            "s3_mount" => BetaManagedAgentsBedrockSessionResourceParamsType.S3Mount,
            "s3_object" => BetaManagedAgentsBedrockSessionResourceParamsType.S3Object,
            "sandbox_path" => BetaManagedAgentsBedrockSessionResourceParamsType.SandboxPath,
            _ => (BetaManagedAgentsBedrockSessionResourceParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockSessionResourceParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockSessionResourceParamsType.MemoryStore => "memory_store",
                BetaManagedAgentsBedrockSessionResourceParamsType.S3Mount => "s3_mount",
                BetaManagedAgentsBedrockSessionResourceParamsType.S3Object => "s3_object",
                BetaManagedAgentsBedrockSessionResourceParamsType.SandboxPath => "sandbox_path",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
