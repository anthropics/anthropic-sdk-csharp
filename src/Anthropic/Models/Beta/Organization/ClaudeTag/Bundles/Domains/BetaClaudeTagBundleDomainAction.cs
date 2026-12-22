using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

/// <summary>
/// What happens to the requests. More types can be added.
/// </summary>
[JsonConverter(typeof(BetaClaudeTagBundleDomainActionConverter))]
public record class BetaClaudeTagBundleDomainAction : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaClaudeTagBundleDomainActionType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaClaudeTagBundleDomainAllow _ => BetaClaudeTagBundleDomainActionType.Allow,
                BetaClaudeTagBundleDomainBlock _ => BetaClaudeTagBundleDomainActionType.Block,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaClaudeTagBundleDomainActionType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaClaudeTagBundleDomainAction(
        BetaClaudeTagBundleDomainAllow value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleDomainAction(
        BetaClaudeTagBundleDomainBlock value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleDomainAction(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleDomainAllow"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAllow(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleDomainAllow`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAllow([NotNullWhen(true)] out BetaClaudeTagBundleDomainAllow? value)
    {
        value = this.Value as BetaClaudeTagBundleDomainAllow;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleDomainBlock"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBlock(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleDomainBlock`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBlock([NotNullWhen(true)] out BetaClaudeTagBundleDomainBlock? value)
    {
        value = this.Value as BetaClaudeTagBundleDomainBlock;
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
    ///     (BetaClaudeTagBundleDomainAllow value) =&gt; {...},
    ///     (BetaClaudeTagBundleDomainBlock value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaClaudeTagBundleDomainAllow> allow,
        Action<BetaClaudeTagBundleDomainBlock> block
    )
    {
        switch (this.Value)
        {
            case BetaClaudeTagBundleDomainAllow value:
                allow(value);
                break;
            case BetaClaudeTagBundleDomainBlock value:
                block(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaClaudeTagBundleDomainAction"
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
    ///     (BetaClaudeTagBundleDomainAllow value) =&gt; {...},
    ///     (BetaClaudeTagBundleDomainBlock value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaClaudeTagBundleDomainAllow, T> allow,
        Func<BetaClaudeTagBundleDomainBlock, T> block
    )
    {
        return this.Value switch
        {
            BetaClaudeTagBundleDomainAllow value => allow(value),
            BetaClaudeTagBundleDomainBlock value => block(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaClaudeTagBundleDomainAction"
            ),
        };
    }

    public static implicit operator BetaClaudeTagBundleDomainAction(
        BetaClaudeTagBundleDomainAllow value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleDomainAction(
        BetaClaudeTagBundleDomainBlock value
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
                "Data did not match any variant of BetaClaudeTagBundleDomainAction"
            );
        }
        this.Switch((allow) => allow.Validate(), (block) => block.Validate());
    }

    public virtual bool Equals(BetaClaudeTagBundleDomainAction? other) =>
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
            BetaClaudeTagBundleDomainAllow _ => 0,
            BetaClaudeTagBundleDomainBlock _ => 1,
            _ => -1,
        };
    }
}

sealed class BetaClaudeTagBundleDomainActionConverter
    : JsonConverter<BetaClaudeTagBundleDomainAction>
{
    public override BetaClaudeTagBundleDomainAction? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonElement.ParseValue(ref reader);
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
            case "allow":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleDomainAllow>(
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
            case "block":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleDomainBlock>(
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
                return new BetaClaudeTagBundleDomainAction(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaClaudeTagBundleDomainAction value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaClaudeTagBundleDomainActionTypeConverter))]
public enum BetaClaudeTagBundleDomainActionType
{
    Allow = 745158065,
    Block = 1944423634,
}

sealed class BetaClaudeTagBundleDomainActionTypeConverter
    : JsonConverter<BetaClaudeTagBundleDomainActionType>
{
    public override BetaClaudeTagBundleDomainActionType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "allow" => BetaClaudeTagBundleDomainActionType.Allow,
            "block" => BetaClaudeTagBundleDomainActionType.Block,
            _ => (BetaClaudeTagBundleDomainActionType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaClaudeTagBundleDomainActionType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaClaudeTagBundleDomainActionType.Allow => "allow",
                BetaClaudeTagBundleDomainActionType.Block => "block",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
