using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Resources;

[JsonConverter(typeof(BetaManagedAgentsSessionResourceConverter))]
public record class BetaManagedAgentsSessionResource : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public string? ID
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsGitHubRepositoryResource x => x.ID,
                BetaManagedAgentsFileResource x => x.ID,
                BetaManagedAgentsMemoryStoreResource _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "id"),
            };
        }
    }

    public DateTimeOffset? CreatedAt
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsGitHubRepositoryResource x => x.CreatedAt,
                BetaManagedAgentsFileResource x => x.CreatedAt,
                BetaManagedAgentsMemoryStoreResource _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<DateTimeOffset>(
                    this.Json,
                    "created_at"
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
                BetaManagedAgentsGitHubRepositoryResource x => x.MountPath,
                BetaManagedAgentsFileResource x => x.MountPath,
                BetaManagedAgentsMemoryStoreResource x => x.MountPath,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "mount_path"
                ),
            };
        }
    }

    public ApiEnum<string, BetaManagedAgentsSessionResourceType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsGitHubRepositoryResource _ =>
                    BetaManagedAgentsSessionResourceType.GitHubRepository,
                BetaManagedAgentsFileResource _ => BetaManagedAgentsSessionResourceType.File,
                BetaManagedAgentsMemoryStoreResource _ =>
                    BetaManagedAgentsSessionResourceType.MemoryStore,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsSessionResourceType>
                >(this.Json, "type"),
            };
        }
    }

    public DateTimeOffset? UpdatedAt
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsGitHubRepositoryResource x => x.UpdatedAt,
                BetaManagedAgentsFileResource x => x.UpdatedAt,
                BetaManagedAgentsMemoryStoreResource _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<DateTimeOffset>(
                    this.Json,
                    "updated_at"
                ),
            };
        }
    }

    public BetaManagedAgentsSessionResource(
        BetaManagedAgentsGitHubRepositoryResource value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsSessionResource(
        BetaManagedAgentsFileResource value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsSessionResource(
        BetaManagedAgentsMemoryStoreResource value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsSessionResource(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsGitHubRepositoryResource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickGitHubRepository(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsGitHubRepositoryResource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickGitHubRepository(
        [NotNullWhen(true)] out BetaManagedAgentsGitHubRepositoryResource? value
    )
    {
        value = this.Value as BetaManagedAgentsGitHubRepositoryResource;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsFileResource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFile(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsFileResource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFile([NotNullWhen(true)] out BetaManagedAgentsFileResource? value)
    {
        value = this.Value as BetaManagedAgentsFileResource;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMemoryStoreResource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMemoryStore(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMemoryStoreResource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMemoryStore(
        [NotNullWhen(true)] out BetaManagedAgentsMemoryStoreResource? value
    )
    {
        value = this.Value as BetaManagedAgentsMemoryStoreResource;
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
    ///     (BetaManagedAgentsGitHubRepositoryResource value) =&gt; {...},
    ///     (BetaManagedAgentsFileResource value) =&gt; {...},
    ///     (BetaManagedAgentsMemoryStoreResource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsGitHubRepositoryResource> githubRepository,
        Action<BetaManagedAgentsFileResource> file,
        Action<BetaManagedAgentsMemoryStoreResource> memoryStore
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsGitHubRepositoryResource value:
                githubRepository(value);
                break;
            case BetaManagedAgentsFileResource value:
                file(value);
                break;
            case BetaManagedAgentsMemoryStoreResource value:
                memoryStore(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsSessionResource"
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
    ///     (BetaManagedAgentsGitHubRepositoryResource value) =&gt; {...},
    ///     (BetaManagedAgentsFileResource value) =&gt; {...},
    ///     (BetaManagedAgentsMemoryStoreResource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsGitHubRepositoryResource, T> githubRepository,
        Func<BetaManagedAgentsFileResource, T> file,
        Func<BetaManagedAgentsMemoryStoreResource, T> memoryStore
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsGitHubRepositoryResource value => githubRepository(value),
            BetaManagedAgentsFileResource value => file(value),
            BetaManagedAgentsMemoryStoreResource value => memoryStore(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsSessionResource"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsSessionResource(
        BetaManagedAgentsGitHubRepositoryResource value
    ) => new(value);

    public static implicit operator BetaManagedAgentsSessionResource(
        BetaManagedAgentsFileResource value
    ) => new(value);

    public static implicit operator BetaManagedAgentsSessionResource(
        BetaManagedAgentsMemoryStoreResource value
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
                "Data did not match any variant of BetaManagedAgentsSessionResource"
            );
        }
        this.Switch(
            (githubRepository) => githubRepository.Validate(),
            (file) => file.Validate(),
            (memoryStore) => memoryStore.Validate()
        );
    }

    public virtual bool Equals(BetaManagedAgentsSessionResource? other) =>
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
            BetaManagedAgentsGitHubRepositoryResource _ => 0,
            BetaManagedAgentsFileResource _ => 1,
            BetaManagedAgentsMemoryStoreResource _ => 2,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsSessionResourceConverter
    : JsonConverter<BetaManagedAgentsSessionResource>
{
    public override BetaManagedAgentsSessionResource? Read(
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
            case "github_repository":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsGitHubRepositoryResource>(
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
            case "file":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsFileResource>(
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
            case "memory_store":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsMemoryStoreResource>(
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
                return new BetaManagedAgentsSessionResource(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsSessionResource value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsSessionResourceTypeConverter))]
public enum BetaManagedAgentsSessionResourceType
{
    GitHubRepository = 0,
    File = 1,
    MemoryStore = 2,
}

sealed class BetaManagedAgentsSessionResourceTypeConverter
    : JsonConverter<BetaManagedAgentsSessionResourceType>
{
    public override BetaManagedAgentsSessionResourceType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "github_repository" => BetaManagedAgentsSessionResourceType.GitHubRepository,
            "file" => BetaManagedAgentsSessionResourceType.File,
            "memory_store" => BetaManagedAgentsSessionResourceType.MemoryStore,
            _ => (BetaManagedAgentsSessionResourceType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsSessionResourceType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsSessionResourceType.GitHubRepository => "github_repository",
                BetaManagedAgentsSessionResourceType.File => "file",
                BetaManagedAgentsSessionResourceType.MemoryStore => "memory_store",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
