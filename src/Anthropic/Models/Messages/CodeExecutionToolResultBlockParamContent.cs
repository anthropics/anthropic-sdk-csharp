using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Messages;

[JsonConverter(typeof(CodeExecutionToolResultBlockParamContentConverter))]
public record class CodeExecutionToolResultBlockParamContent : ModelBase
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
                CodeExecutionToolResultErrorParam x => x.Type,
                CodeExecutionResultBlockParam x => x.Type,
                EncryptedCodeExecutionResultBlockParam x => x.Type,
                _ => WrappedJsonSerializer.GetNotNullStructProperty<JsonElement>(this.Json, "type"),
            };
        }
    }

    public IReadOnlyList<CodeExecutionOutputBlockParam>? Content
    {
        get
        {
            return this.Value switch
            {
                CodeExecutionToolResultErrorParam _ => null,
                CodeExecutionResultBlockParam x => x.Content,
                EncryptedCodeExecutionResultBlockParam x => x.Content,
                _ => WrappedJsonSerializer.GetNullableClassProperty<
                    IReadOnlyList<CodeExecutionOutputBlockParam>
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
                CodeExecutionToolResultErrorParam _ => null,
                CodeExecutionResultBlockParam x => x.ReturnCode,
                EncryptedCodeExecutionResultBlockParam x => x.ReturnCode,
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
                CodeExecutionToolResultErrorParam _ => null,
                CodeExecutionResultBlockParam x => x.Stderr,
                EncryptedCodeExecutionResultBlockParam x => x.Stderr,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "stderr"),
            };
        }
    }

    public CodeExecutionToolResultBlockParamContent(
        CodeExecutionToolResultErrorParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public CodeExecutionToolResultBlockParamContent(
        CodeExecutionResultBlockParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public CodeExecutionToolResultBlockParamContent(
        EncryptedCodeExecutionResultBlockParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public CodeExecutionToolResultBlockParamContent(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CodeExecutionToolResultErrorParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickErrorParam(out var value)) {
    ///     // `value` is of type `CodeExecutionToolResultErrorParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickErrorParam([NotNullWhen(true)] out CodeExecutionToolResultErrorParam? value)
    {
        value = this.Value as CodeExecutionToolResultErrorParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CodeExecutionResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickResultBlockParam(out var value)) {
    ///     // `value` is of type `CodeExecutionResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickResultBlockParam(
        [NotNullWhen(true)] out CodeExecutionResultBlockParam? value
    )
    {
        value = this.Value as CodeExecutionResultBlockParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="EncryptedCodeExecutionResultBlockParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEncryptedCodeExecutionResultBlockParam(out var value)) {
    ///     // `value` is of type `EncryptedCodeExecutionResultBlockParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEncryptedCodeExecutionResultBlockParam(
        [NotNullWhen(true)] out EncryptedCodeExecutionResultBlockParam? value
    )
    {
        value = this.Value as EncryptedCodeExecutionResultBlockParam;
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
    ///     (CodeExecutionToolResultErrorParam value) =&gt; {...},
    ///     (CodeExecutionResultBlockParam value) =&gt; {...},
    ///     (EncryptedCodeExecutionResultBlockParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<CodeExecutionToolResultErrorParam> errorParam,
        System::Action<CodeExecutionResultBlockParam> resultBlockParam,
        System::Action<EncryptedCodeExecutionResultBlockParam> encryptedCodeExecutionResultBlockParam
    )
    {
        switch (this.Value)
        {
            case CodeExecutionToolResultErrorParam value:
                errorParam(value);
                break;
            case CodeExecutionResultBlockParam value:
                resultBlockParam(value);
                break;
            case EncryptedCodeExecutionResultBlockParam value:
                encryptedCodeExecutionResultBlockParam(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of CodeExecutionToolResultBlockParamContent"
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
    ///     (CodeExecutionToolResultErrorParam value) =&gt; {...},
    ///     (CodeExecutionResultBlockParam value) =&gt; {...},
    ///     (EncryptedCodeExecutionResultBlockParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<CodeExecutionToolResultErrorParam, T> errorParam,
        System::Func<CodeExecutionResultBlockParam, T> resultBlockParam,
        System::Func<
            EncryptedCodeExecutionResultBlockParam,
            T
        > encryptedCodeExecutionResultBlockParam
    )
    {
        return this.Value switch
        {
            CodeExecutionToolResultErrorParam value => errorParam(value),
            CodeExecutionResultBlockParam value => resultBlockParam(value),
            EncryptedCodeExecutionResultBlockParam value => encryptedCodeExecutionResultBlockParam(
                value
            ),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of CodeExecutionToolResultBlockParamContent"
            ),
        };
    }

    public static implicit operator CodeExecutionToolResultBlockParamContent(
        CodeExecutionToolResultErrorParam value
    ) => new(value);

    public static implicit operator CodeExecutionToolResultBlockParamContent(
        CodeExecutionResultBlockParam value
    ) => new(value);

    public static implicit operator CodeExecutionToolResultBlockParamContent(
        EncryptedCodeExecutionResultBlockParam value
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
                "Data did not match any variant of CodeExecutionToolResultBlockParamContent"
            );
        }
        this.Switch(
            (errorParam) => errorParam.Validate(),
            (resultBlockParam) => resultBlockParam.Validate(),
            (encryptedCodeExecutionResultBlockParam) =>
                encryptedCodeExecutionResultBlockParam.Validate()
        );
    }

    public virtual bool Equals(CodeExecutionToolResultBlockParamContent? other) =>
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
            CodeExecutionToolResultErrorParam _ => 0,
            CodeExecutionResultBlockParam _ => 1,
            EncryptedCodeExecutionResultBlockParam _ => 2,
            _ => -1,
        };
    }
}

sealed class CodeExecutionToolResultBlockParamContentConverter
    : JsonConverter<CodeExecutionToolResultBlockParamContent>
{
    public override CodeExecutionToolResultBlockParamContent? Read(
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
                        JsonSerializer.Deserialize<CodeExecutionToolResultErrorParam>(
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
                    var deserialized = JsonSerializer.Deserialize<CodeExecutionResultBlockParam>(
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
                        JsonSerializer.Deserialize<EncryptedCodeExecutionResultBlockParam>(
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
                return new CodeExecutionToolResultBlockParamContent(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        CodeExecutionToolResultBlockParamContent value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}
