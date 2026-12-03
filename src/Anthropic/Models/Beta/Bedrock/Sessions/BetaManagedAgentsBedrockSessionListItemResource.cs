using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// A resource of a `session`, as the list of sessions on Amazon Bedrock returns it.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsBedrockSessionListItemResourceConverter))]
public record class BetaManagedAgentsBedrockSessionListItemResource : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaManagedAgentsBedrockSessionListItemResourceType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBedrockSessionListItemMemoryStoreResource _ =>
                    BetaManagedAgentsBedrockSessionListItemResourceType.MemoryStore,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaManagedAgentsBedrockSessionListItemResourceType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaManagedAgentsBedrockSessionListItemResource(
        BetaManagedAgentsBedrockSessionListItemMemoryStoreResource value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaManagedAgentsBedrockSessionListItemResource(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBedrockSessionListItemMemoryStoreResource"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMemoryStore(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBedrockSessionListItemMemoryStoreResource`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMemoryStore(
        [NotNullWhen(true)] out BetaManagedAgentsBedrockSessionListItemMemoryStoreResource? value
    )
    {
        value = this.Value as BetaManagedAgentsBedrockSessionListItemMemoryStoreResource;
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
    ///     (BetaManagedAgentsBedrockSessionListItemMemoryStoreResource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsBedrockSessionListItemMemoryStoreResource> memoryStore
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsBedrockSessionListItemMemoryStoreResource value:
                memoryStore(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaManagedAgentsBedrockSessionListItemResource"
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
    ///     (BetaManagedAgentsBedrockSessionListItemMemoryStoreResource value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsBedrockSessionListItemMemoryStoreResource, T> memoryStore
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsBedrockSessionListItemMemoryStoreResource value => memoryStore(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaManagedAgentsBedrockSessionListItemResource"
            ),
        };
    }

    public static implicit operator BetaManagedAgentsBedrockSessionListItemResource(
        BetaManagedAgentsBedrockSessionListItemMemoryStoreResource value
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
                "Data did not match any variant of BetaManagedAgentsBedrockSessionListItemResource"
            );
        }
        this.Switch((memoryStore) => memoryStore.Validate());
    }

    public virtual bool Equals(BetaManagedAgentsBedrockSessionListItemResource? other) =>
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
            BetaManagedAgentsBedrockSessionListItemMemoryStoreResource _ => 0,
            _ => -1,
        };
    }
}

sealed class BetaManagedAgentsBedrockSessionListItemResourceConverter
    : JsonConverter<BetaManagedAgentsBedrockSessionListItemResource>
{
    public override BetaManagedAgentsBedrockSessionListItemResource? Read(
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
                        JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionListItemMemoryStoreResource>(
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
                return new BetaManagedAgentsBedrockSessionListItemResource(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockSessionListItemResource value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaManagedAgentsBedrockSessionListItemResourceTypeConverter))]
public enum BetaManagedAgentsBedrockSessionListItemResourceType
{
    MemoryStore = 350288229,
}

sealed class BetaManagedAgentsBedrockSessionListItemResourceTypeConverter
    : JsonConverter<BetaManagedAgentsBedrockSessionListItemResourceType>
{
    public override BetaManagedAgentsBedrockSessionListItemResourceType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "memory_store" => BetaManagedAgentsBedrockSessionListItemResourceType.MemoryStore,
            _ => (BetaManagedAgentsBedrockSessionListItemResourceType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsBedrockSessionListItemResourceType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsBedrockSessionListItemResourceType.MemoryStore => "memory_store",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
