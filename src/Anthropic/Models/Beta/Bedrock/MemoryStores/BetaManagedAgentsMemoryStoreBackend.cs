using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.MemoryStores;

/// <summary>
/// Where a memory store's memories are kept. Set on create and never changed.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsMemoryStoreBackendConverter))]
public record class BetaManagedAgentsMemoryStoreBackend : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsMemoryStoreBackendType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsManagedMemoryStoreBackend _ =>
                    BetaManagedAgentsMemoryStoreBackendType.Managed,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsMemoryStoreBackendType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsMemoryStoreBackend(
        BetaManagedAgentsManagedMemoryStoreBackend value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsMemoryStoreBackend(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsManagedMemoryStoreBackend"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickManaged(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsManagedMemoryStoreBackend`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickManaged(
        [NotNullWhen(true)] out BetaManagedAgentsManagedMemoryStoreBackend? value
    )
    {
        value = this.Value as BetaManagedAgentsManagedMemoryStoreBackend;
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
    ///     (BetaManagedAgentsManagedMemoryStoreBackend value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(Action<BetaManagedAgentsManagedMemoryStoreBackend> managed)
    {
        switch (this.Value)
        {
            case BetaManagedAgentsManagedMemoryStoreBackend value:
                managed(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsMemoryStoreBackend"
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
    ///     (BetaManagedAgentsManagedMemoryStoreBackend value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(Func<BetaManagedAgentsManagedMemoryStoreBackend, T> managed)
    {
        return this.Value switch
        {
            BetaManagedAgentsManagedMemoryStoreBackend value => managed(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsMemoryStoreBackend"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsMemoryStoreBackend(
        BetaManagedAgentsManagedMemoryStoreBackend value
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
                "Data did not match any variant of BetaManagedAgentsMemoryStoreBackend"
            );
        }
        this.Switch((managed) => managed.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsMemoryStoreBackend? other) =>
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
            BetaManagedAgentsManagedMemoryStoreBackend _ => 0,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsMemoryStoreBackendConverter
    : JsonConverter<BetaManagedAgentsMemoryStoreBackend>
{
    public override BetaManagedAgentsMemoryStoreBackend? Read(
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
            case "managed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsManagedMemoryStoreBackend>(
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
                return new BetaManagedAgentsMemoryStoreBackend(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMemoryStoreBackend value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsMemoryStoreBackendTypeConverter))]
public enum BetaManagedAgentsMemoryStoreBackendType
{
    Managed = 1312388411,
}

sealed class BetaManagedAgentsMemoryStoreBackendTypeConverter
    : JsonConverter<BetaManagedAgentsMemoryStoreBackendType>
{
    public override BetaManagedAgentsMemoryStoreBackendType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "managed" => BetaManagedAgentsMemoryStoreBackendType.Managed,
            _ => (BetaManagedAgentsMemoryStoreBackendType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMemoryStoreBackendType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsMemoryStoreBackendType.Managed => "managed",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
