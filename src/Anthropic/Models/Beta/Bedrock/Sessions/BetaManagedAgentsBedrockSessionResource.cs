using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// A resource of a session's sandbox on Amazon Bedrock, as returned in API responses.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockSessionResourceConverter))]
public record class BetaManagedAgentsBedrockSessionResource : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public string ID
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockMemoryStoreResource x => x.ID,
                BetaManagedAgentsS3MountResource x => x.ID,
                BetaManagedAgentsS3ObjectResource x => x.ID,
                BetaManagedAgentsSandboxPathResource x => x.ID,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<string>(this.Json, "id"),
            };
        }
    }

    public DateTimeOffset CreatedAt
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockMemoryStoreResource x => x.CreatedAt,
                BetaManagedAgentsS3MountResource x => x.CreatedAt,
                BetaManagedAgentsS3ObjectResource x => x.CreatedAt,
                BetaManagedAgentsSandboxPathResource x => x.CreatedAt,
                _ => WrappedJsonSerializer.GetNotNullStructProperty<DateTimeOffset>(
                    this.Json,
                    "created_at"
                ),
            };
        }
    }

    public string? Description
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockMemoryStoreResource x => x.Description,
                BetaManagedAgentsS3MountResource x => x.Description,
                BetaManagedAgentsS3ObjectResource x => x.Description,
                BetaManagedAgentsSandboxPathResource x => x.Description,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "description"
                ),
            };
        }
    }

    public string? Instructions
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockMemoryStoreResource x => x.Instructions,
                BetaManagedAgentsS3MountResource x => x.Instructions,
                BetaManagedAgentsS3ObjectResource x => x.Instructions,
                BetaManagedAgentsSandboxPathResource x => x.Instructions,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "instructions"
                ),
            };
        }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockSessionResourceType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockMemoryStoreResource _ =>
                    BetaManagedAgentsBedrockSessionResourceType.MemoryStore,
                BetaManagedAgentsS3MountResource _ =>
                    BetaManagedAgentsBedrockSessionResourceType.S3Mount,
                BetaManagedAgentsS3ObjectResource _ =>
                    BetaManagedAgentsBedrockSessionResourceType.S3Object,
                BetaManagedAgentsSandboxPathResource _ =>
                    BetaManagedAgentsBedrockSessionResourceType.SandboxPath,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockSessionResourceType>
                >(this.Json, "type"),
            };
        }
    }

    public DateTimeOffset UpdatedAt
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockMemoryStoreResource x => x.UpdatedAt,
                BetaManagedAgentsS3MountResource x => x.UpdatedAt,
                BetaManagedAgentsS3ObjectResource x => x.UpdatedAt,
                BetaManagedAgentsSandboxPathResource x => x.UpdatedAt,
                _ => WrappedJsonSerializer.GetNotNullStructProperty<DateTimeOffset>(
                    this.Json,
                    "updated_at"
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
                BetaManagedAgentsBedrockMemoryStoreResource _ => null,
                BetaManagedAgentsS3MountResource x => x.IsOutput,
                BetaManagedAgentsS3ObjectResource _ => null,
                BetaManagedAgentsSandboxPathResource x => x.IsOutput,
                _ => WrappedJsonSerializer.GetNullableStructProperty<bool>(this.Json, "is_output"),
            };
        }
    }

    public string? MountPath
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockMemoryStoreResource _ => null,
                BetaManagedAgentsS3MountResource x => x.MountPath,
                BetaManagedAgentsS3ObjectResource x => x.MountPath,
                BetaManagedAgentsSandboxPathResource _ => null,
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
                BetaManagedAgentsBedrockMemoryStoreResource _ => null,
                BetaManagedAgentsS3MountResource x => x.Region,
                BetaManagedAgentsS3ObjectResource x => x.Region,
                BetaManagedAgentsSandboxPathResource _ => null,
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
                BetaManagedAgentsBedrockMemoryStoreResource _ => null,
                BetaManagedAgentsS3MountResource x => x.S3Uri,
                BetaManagedAgentsS3ObjectResource x => x.S3Uri,
                BetaManagedAgentsSandboxPathResource _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "s3_uri"),
            };
        }
    }

    public BetaManagedAgentsBedrockSessionResource(
        BetaManagedAgentsBedrockMemoryStoreResource value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionResource(
        BetaManagedAgentsS3MountResource value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionResource(
        BetaManagedAgentsS3ObjectResource value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionResource(
        BetaManagedAgentsSandboxPathResource value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionResource(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockMemoryStoreResource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMemoryStore(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockMemoryStoreResource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMemoryStore(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockMemoryStoreResource? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockMemoryStoreResource;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsS3MountResource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickS3Mount(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsS3MountResource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickS3Mount([NotNullWhen(true)] out BetaManagedAgentsS3MountResource? value)
    {
        value = this.Value as BetaManagedAgentsS3MountResource;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsS3ObjectResource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickS3Object(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsS3ObjectResource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickS3Object([NotNullWhen(true)] out BetaManagedAgentsS3ObjectResource? value)
    {
        value = this.Value as BetaManagedAgentsS3ObjectResource;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsSandboxPathResource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSandboxPath(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsSandboxPathResource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSandboxPath(
        [NotNullWhen(true)] out BetaManagedAgentsSandboxPathResource? value
    )
    {
        value = this.Value as BetaManagedAgentsSandboxPathResource;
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
    ///     (BetaManagedAgentsBedrockMemoryStoreResource value) =&gt; {...},
    ///     (BetaManagedAgentsS3MountResource value) =&gt; {...},
    ///     (BetaManagedAgentsS3ObjectResource value) =&gt; {...},
    ///     (BetaManagedAgentsSandboxPathResource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsBedrockMemoryStoreResource> memoryStore,
        Action<BetaManagedAgentsS3MountResource> s3Mount,
        Action<BetaManagedAgentsS3ObjectResource> s3Object,
        Action<BetaManagedAgentsSandboxPathResource> sandboxPath
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsBedrockMemoryStoreResource value:
                memoryStore(value);
                break;
            case BetaManagedAgentsS3MountResource value:
                s3Mount(value);
                break;
            case BetaManagedAgentsS3ObjectResource value:
                s3Object(value);
                break;
            case BetaManagedAgentsSandboxPathResource value:
                sandboxPath(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockSessionResource"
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
    ///     (BetaManagedAgentsBedrockMemoryStoreResource value) =&gt; {...},
    ///     (BetaManagedAgentsS3MountResource value) =&gt; {...},
    ///     (BetaManagedAgentsS3ObjectResource value) =&gt; {...},
    ///     (BetaManagedAgentsSandboxPathResource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsBedrockMemoryStoreResource, T> memoryStore,
        Func<BetaManagedAgentsS3MountResource, T> s3Mount,
        Func<BetaManagedAgentsS3ObjectResource, T> s3Object,
        Func<BetaManagedAgentsSandboxPathResource, T> sandboxPath
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsBedrockMemoryStoreResource value => memoryStore(value),
            BetaManagedAgentsS3MountResource value => s3Mount(value),
            BetaManagedAgentsS3ObjectResource value => s3Object(value),
            BetaManagedAgentsSandboxPathResource value => sandboxPath(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockSessionResource"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockSessionResource(
        BetaManagedAgentsBedrockMemoryStoreResource value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionResource(
        BetaManagedAgentsS3MountResource value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionResource(
        BetaManagedAgentsS3ObjectResource value
    ) => new(value);

    public static implicit operator BetaManagedAgentsBedrockSessionResource(
        BetaManagedAgentsSandboxPathResource value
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
                "Data did not match any variant of BetaManagedAgentsBedrockSessionResource"
            );
        }
        this.Switch(
            (memoryStore) => memoryStore.Validate(),
            (s3Mount) => s3Mount.Validate(),
            (s3Object) => s3Object.Validate(),
            (sandboxPath) => sandboxPath.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsBedrockSessionResource? other) =>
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
            BetaManagedAgentsBedrockMemoryStoreResource _ => 0,
            BetaManagedAgentsS3MountResource _ => 1,
            BetaManagedAgentsS3ObjectResource _ => 2,
            BetaManagedAgentsSandboxPathResource _ => 3,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockSessionResourceConverter
    : JsonConverter<BetaManagedAgentsBedrockSessionResource>
{
    public override BetaManagedAgentsBedrockSessionResource? Read(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockMemoryStoreResource>(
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
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsS3MountResource>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsS3ObjectResource>(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsSandboxPathResource>(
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
                return new BetaManagedAgentsBedrockSessionResource(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockSessionResource value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockSessionResourceTypeConverter))]
public enum BetaManagedAgentsBedrockSessionResourceType
{
    MemoryStore = 350288229,
    S3Mount = 962974538,
    S3Object = 1291557257,
    SandboxPath = 729255067,
}

sealed class BetaManagedAgentsBedrockSessionResourceTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockSessionResourceType>
{
    public override BetaManagedAgentsBedrockSessionResourceType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "memory_store" => BetaManagedAgentsBedrockSessionResourceType.MemoryStore,
            "s3_mount" => BetaManagedAgentsBedrockSessionResourceType.S3Mount,
            "s3_object" => BetaManagedAgentsBedrockSessionResourceType.S3Object,
            "sandbox_path" => BetaManagedAgentsBedrockSessionResourceType.SandboxPath,
            _ => (BetaManagedAgentsBedrockSessionResourceType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockSessionResourceType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockSessionResourceType.MemoryStore => "memory_store",
                BetaManagedAgentsBedrockSessionResourceType.S3Mount => "s3_mount",
                BetaManagedAgentsBedrockSessionResourceType.S3Object => "s3_object",
                BetaManagedAgentsBedrockSessionResourceType.SandboxPath => "sandbox_path",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
