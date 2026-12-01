using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(typeof(BetaCodeExecutionToolResultBlockParamContentConverter))]
public record class BetaCodeExecutionToolResultBlockParamContent : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public JsonElement Type
    {
        get
        {
            return this.Value switch
            {
                BetaCodeExecutionToolResultErrorParam x => x.Type,
                BetaCodeExecutionResultBlockParam x => x.Type,
                BetaEncryptedCodeExecutionResultBlockParam x => x.Type,
                _ => WrappedJsonSerializer.GetNotNullStructProperty<JsonElement>(this.Json, "type"),
            };
        }
    }

    public IReadOnlyList<BetaCodeExecutionOutputBlockParam>? Content
    {
        get
        {
            return this.Value switch
            {
                BetaCodeExecutionToolResultErrorParam _ => null,
                BetaCodeExecutionResultBlockParam x => x.Content,
                BetaEncryptedCodeExecutionResultBlockParam x => x.Content,
                _ => WrappedJsonSerializer.GetNullableClassProperty<
                    IReadOnlyList<BetaCodeExecutionOutputBlockParam>
                >(this.Json, "content"),
            };
        }
    }

    public long? ReturnCode
    {
        get
        {
            return this.Value switch
            {
                BetaCodeExecutionToolResultErrorParam _ => null,
                BetaCodeExecutionResultBlockParam x => x.ReturnCode,
                BetaEncryptedCodeExecutionResultBlockParam x => x.ReturnCode,
                _ => WrappedJsonSerializer.GetNullableStructProperty<long>(
                    this.Json,
                    "return_code"
                ),
            };
        }
    }

    public string? Stderr
    {
        get
        {
            return this.Value switch
            {
                BetaCodeExecutionToolResultErrorParam _ => null,
                BetaCodeExecutionResultBlockParam x => x.Stderr,
                BetaEncryptedCodeExecutionResultBlockParam x => x.Stderr,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "stderr"),
            };
        }
    }

    public BetaCodeExecutionToolResultBlockParamContent(
        BetaCodeExecutionToolResultErrorParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaCodeExecutionToolResultBlockParamContent(
        BetaCodeExecutionResultBlockParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaCodeExecutionToolResultBlockParamContent(
        BetaEncryptedCodeExecutionResultBlockParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaCodeExecutionToolResultBlockParamContent(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCodeExecutionToolResultErrorParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickErrorParam(out var value)) {
    ///     // `value` is of type `BetaCodeExecutionToolResultErrorParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickErrorParam(
        [NotNullWhen(true)] out BetaCodeExecutionToolResultErrorParam? value
    )
    {
        value = this.Value as BetaCodeExecutionToolResultErrorParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCodeExecutionResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickResultBlockParam(out var value)) {
    ///     // `value` is of type `BetaCodeExecutionResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickResultBlockParam(
        [NotNullWhen(true)] out BetaCodeExecutionResultBlockParam? value
    )
    {
        value = this.Value as BetaCodeExecutionResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaEncryptedCodeExecutionResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEncryptedCodeExecutionResultBlockParam(out var value)) {
    ///     // `value` is of type `BetaEncryptedCodeExecutionResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEncryptedCodeExecutionResultBlockParam(
        [NotNullWhen(true)] out BetaEncryptedCodeExecutionResultBlockParam? value
    )
    {
        value = this.Value as BetaEncryptedCodeExecutionResultBlockParam;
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
    ///     (BetaCodeExecutionToolResultErrorParam value) =&gt; {...},
    ///     (BetaCodeExecutionResultBlockParam value) =&gt; {...},
    ///     (BetaEncryptedCodeExecutionResultBlockParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaCodeExecutionToolResultErrorParam> errorParam,
        System::Action<BetaCodeExecutionResultBlockParam> resultBlockParam,
        System::Action<BetaEncryptedCodeExecutionResultBlockParam> encryptedCodeExecutionResultBlockParam
    )
    {
        switch (this.Value)
        {
            case BetaCodeExecutionToolResultErrorParam value:
                errorParam(value);
                break;
            case BetaCodeExecutionResultBlockParam value:
                resultBlockParam(value);
                break;
            case BetaEncryptedCodeExecutionResultBlockParam value:
                encryptedCodeExecutionResultBlockParam(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaCodeExecutionToolResultBlockParamContent"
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
    ///     (BetaCodeExecutionToolResultErrorParam value) =&gt; {...},
    ///     (BetaCodeExecutionResultBlockParam value) =&gt; {...},
    ///     (BetaEncryptedCodeExecutionResultBlockParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaCodeExecutionToolResultErrorParam, T> errorParam,
        System::Func<BetaCodeExecutionResultBlockParam, T> resultBlockParam,
        System::Func<
            BetaEncryptedCodeExecutionResultBlockParam,
            T
        > encryptedCodeExecutionResultBlockParam
    )
    {
        return this.Value switch
        {
            BetaCodeExecutionToolResultErrorParam value => errorParam(value),
            BetaCodeExecutionResultBlockParam value => resultBlockParam(value),
            BetaEncryptedCodeExecutionResultBlockParam value =>
                encryptedCodeExecutionResultBlockParam(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaCodeExecutionToolResultBlockParamContent"
            ),
        };
    }

    public static implicit operator BetaCodeExecutionToolResultBlockParamContent(
        BetaCodeExecutionToolResultErrorParam value
    ) => new(value);

    public static implicit operator BetaCodeExecutionToolResultBlockParamContent(
        BetaCodeExecutionResultBlockParam value
    ) => new(value);

    public static implicit operator BetaCodeExecutionToolResultBlockParamContent(
        BetaEncryptedCodeExecutionResultBlockParam value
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
                "Data did not match any variant of BetaCodeExecutionToolResultBlockParamContent"
            );
        }
        this.Switch(
            (errorParam) => errorParam.Validate(),
            (resultBlockParam) => resultBlockParam.Validate(),
            (encryptedCodeExecutionResultBlockParam) =>
                encryptedCodeExecutionResultBlockParam.Validate()
        );
    }

    public virtual bool Equals(BetaCodeExecutionToolResultBlockParamContent? other) =>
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
            BetaCodeExecutionToolResultErrorParam _ => 0,
            BetaCodeExecutionResultBlockParam _ => 1,
            BetaEncryptedCodeExecutionResultBlockParam _ => 2,
            _ => -1,
        };
    }
}

sealed class BetaCodeExecutionToolResultBlockParamContentConverter
    : JsonConverter<BetaCodeExecutionToolResultBlockParamContent>
{
    public override BetaCodeExecutionToolResultBlockParamContent? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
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
            case "code_execution_tool_result_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCodeExecutionToolResultErrorParam>(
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
            case "code_execution_result":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCodeExecutionResultBlockParam>(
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
            case "encrypted_code_execution_result":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaEncryptedCodeExecutionResultBlockParam>(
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
                return new BetaCodeExecutionToolResultBlockParamContent(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaCodeExecutionToolResultBlockParamContent value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}
