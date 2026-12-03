using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(typeof(BetaMemoryTool20250818CommandConverter))]
public record class BetaMemoryTool20250818Command : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaMemoryTool20250818CommandCommand> Command
    {
        get
        {
            return this.Value switch
            {
                BetaMemoryTool20250818ViewCommand _ => BetaMemoryTool20250818CommandCommand.View,
                BetaMemoryTool20250818CreateCommand _ =>
                    BetaMemoryTool20250818CommandCommand.Create,
                BetaMemoryTool20250818StrReplaceCommand _ =>
                    BetaMemoryTool20250818CommandCommand.StrReplace,
                BetaMemoryTool20250818InsertCommand _ =>
                    BetaMemoryTool20250818CommandCommand.Insert,
                BetaMemoryTool20250818DeleteCommand _ =>
                    BetaMemoryTool20250818CommandCommand.Delete,
                BetaMemoryTool20250818RenameCommand _ =>
                    BetaMemoryTool20250818CommandCommand.Rename,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaMemoryTool20250818CommandCommand>
                >(this.Json, "command"),
            };
        }
    }

    public string? Path
    {
        get
        {
            return this.Value switch
            {
                BetaMemoryTool20250818ViewCommand x => x.Path,
                BetaMemoryTool20250818CreateCommand x => x.Path,
                BetaMemoryTool20250818StrReplaceCommand x => x.Path,
                BetaMemoryTool20250818InsertCommand x => x.Path,
                BetaMemoryTool20250818DeleteCommand x => x.Path,
                BetaMemoryTool20250818RenameCommand _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "path"),
            };
        }
    }

    public BetaMemoryTool20250818Command(
        BetaMemoryTool20250818ViewCommand value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaMemoryTool20250818Command(
        BetaMemoryTool20250818CreateCommand value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaMemoryTool20250818Command(
        BetaMemoryTool20250818StrReplaceCommand value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaMemoryTool20250818Command(
        BetaMemoryTool20250818InsertCommand value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaMemoryTool20250818Command(
        BetaMemoryTool20250818DeleteCommand value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaMemoryTool20250818Command(
        BetaMemoryTool20250818RenameCommand value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaMemoryTool20250818Command(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMemoryTool20250818ViewCommand"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTool20250818View(out var value)) {
    ///     // `value` is of type `BetaMemoryTool20250818ViewCommand`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTool20250818View(
        [NotNullWhen(true)] out BetaMemoryTool20250818ViewCommand? value
    )
    {
        value = this.Value as BetaMemoryTool20250818ViewCommand;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMemoryTool20250818CreateCommand"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTool20250818Create(out var value)) {
    ///     // `value` is of type `BetaMemoryTool20250818CreateCommand`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTool20250818Create(
        [NotNullWhen(true)] out BetaMemoryTool20250818CreateCommand? value
    )
    {
        value = this.Value as BetaMemoryTool20250818CreateCommand;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMemoryTool20250818StrReplaceCommand"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTool20250818StrReplace(out var value)) {
    ///     // `value` is of type `BetaMemoryTool20250818StrReplaceCommand`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTool20250818StrReplace(
        [NotNullWhen(true)] out BetaMemoryTool20250818StrReplaceCommand? value
    )
    {
        value = this.Value as BetaMemoryTool20250818StrReplaceCommand;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMemoryTool20250818InsertCommand"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTool20250818Insert(out var value)) {
    ///     // `value` is of type `BetaMemoryTool20250818InsertCommand`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTool20250818Insert(
        [NotNullWhen(true)] out BetaMemoryTool20250818InsertCommand? value
    )
    {
        value = this.Value as BetaMemoryTool20250818InsertCommand;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMemoryTool20250818DeleteCommand"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTool20250818Delete(out var value)) {
    ///     // `value` is of type `BetaMemoryTool20250818DeleteCommand`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTool20250818Delete(
        [NotNullWhen(true)] out BetaMemoryTool20250818DeleteCommand? value
    )
    {
        value = this.Value as BetaMemoryTool20250818DeleteCommand;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMemoryTool20250818RenameCommand"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTool20250818Rename(out var value)) {
    ///     // `value` is of type `BetaMemoryTool20250818RenameCommand`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTool20250818Rename(
        [NotNullWhen(true)] out BetaMemoryTool20250818RenameCommand? value
    )
    {
        value = this.Value as BetaMemoryTool20250818RenameCommand;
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
    ///     (BetaMemoryTool20250818ViewCommand value) =&gt; {...},
    ///     (BetaMemoryTool20250818CreateCommand value) =&gt; {...},
    ///     (BetaMemoryTool20250818StrReplaceCommand value) =&gt; {...},
    ///     (BetaMemoryTool20250818InsertCommand value) =&gt; {...},
    ///     (BetaMemoryTool20250818DeleteCommand value) =&gt; {...},
    ///     (BetaMemoryTool20250818RenameCommand value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BetaMemoryTool20250818ViewCommand> tool20250818View,
        System::Action<BetaMemoryTool20250818CreateCommand> tool20250818Create,
        System::Action<BetaMemoryTool20250818StrReplaceCommand> tool20250818StrReplace,
        System::Action<BetaMemoryTool20250818InsertCommand> tool20250818Insert,
        System::Action<BetaMemoryTool20250818DeleteCommand> tool20250818Delete,
        System::Action<BetaMemoryTool20250818RenameCommand> tool20250818Rename
    )
    {
        switch (this.Value)
        {
            case BetaMemoryTool20250818ViewCommand value:
                tool20250818View(value);
                break;
            case BetaMemoryTool20250818CreateCommand value:
                tool20250818Create(value);
                break;
            case BetaMemoryTool20250818StrReplaceCommand value:
                tool20250818StrReplace(value);
                break;
            case BetaMemoryTool20250818InsertCommand value:
                tool20250818Insert(value);
                break;
            case BetaMemoryTool20250818DeleteCommand value:
                tool20250818Delete(value);
                break;
            case BetaMemoryTool20250818RenameCommand value:
                tool20250818Rename(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaMemoryTool20250818Command"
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
    ///     (BetaMemoryTool20250818ViewCommand value) =&gt; {...},
    ///     (BetaMemoryTool20250818CreateCommand value) =&gt; {...},
    ///     (BetaMemoryTool20250818StrReplaceCommand value) =&gt; {...},
    ///     (BetaMemoryTool20250818InsertCommand value) =&gt; {...},
    ///     (BetaMemoryTool20250818DeleteCommand value) =&gt; {...},
    ///     (BetaMemoryTool20250818RenameCommand value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BetaMemoryTool20250818ViewCommand, T> tool20250818View,
        System::Func<BetaMemoryTool20250818CreateCommand, T> tool20250818Create,
        System::Func<BetaMemoryTool20250818StrReplaceCommand, T> tool20250818StrReplace,
        System::Func<BetaMemoryTool20250818InsertCommand, T> tool20250818Insert,
        System::Func<BetaMemoryTool20250818DeleteCommand, T> tool20250818Delete,
        System::Func<BetaMemoryTool20250818RenameCommand, T> tool20250818Rename
    )
    {
        return this.Value switch
        {
            BetaMemoryTool20250818ViewCommand value => tool20250818View(value),
            BetaMemoryTool20250818CreateCommand value => tool20250818Create(value),
            BetaMemoryTool20250818StrReplaceCommand value => tool20250818StrReplace(value),
            BetaMemoryTool20250818InsertCommand value => tool20250818Insert(value),
            BetaMemoryTool20250818DeleteCommand value => tool20250818Delete(value),
            BetaMemoryTool20250818RenameCommand value => tool20250818Rename(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaMemoryTool20250818Command"
            ),
        };
    }

    public static implicit operator BetaMemoryTool20250818Command(
        BetaMemoryTool20250818ViewCommand value
    ) => new(value);

    public static implicit operator BetaMemoryTool20250818Command(
        BetaMemoryTool20250818CreateCommand value
    ) => new(value);

    public static implicit operator BetaMemoryTool20250818Command(
        BetaMemoryTool20250818StrReplaceCommand value
    ) => new(value);

    public static implicit operator BetaMemoryTool20250818Command(
        BetaMemoryTool20250818InsertCommand value
    ) => new(value);

    public static implicit operator BetaMemoryTool20250818Command(
        BetaMemoryTool20250818DeleteCommand value
    ) => new(value);

    public static implicit operator BetaMemoryTool20250818Command(
        BetaMemoryTool20250818RenameCommand value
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
                "Data did not match any variant of BetaMemoryTool20250818Command"
            );
        }
        this.Switch(
            (tool20250818View) => tool20250818View.Validate(),
            (tool20250818Create) => tool20250818Create.Validate(),
            (tool20250818StrReplace) => tool20250818StrReplace.Validate(),
            (tool20250818Insert) => tool20250818Insert.Validate(),
            (tool20250818Delete) => tool20250818Delete.Validate(),
            (tool20250818Rename) => tool20250818Rename.Validate()
        );
    }

    public virtual bool Equals(BetaMemoryTool20250818Command? other) =>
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
            BetaMemoryTool20250818ViewCommand _ => 0,
            BetaMemoryTool20250818CreateCommand _ => 1,
            BetaMemoryTool20250818StrReplaceCommand _ => 2,
            BetaMemoryTool20250818InsertCommand _ => 3,
            BetaMemoryTool20250818DeleteCommand _ => 4,
            BetaMemoryTool20250818RenameCommand _ => 5,
            _ => -1,
        };
    }
}

sealed class BetaMemoryTool20250818CommandConverter : JsonConverter<BetaMemoryTool20250818Command>
{
    public override BetaMemoryTool20250818Command? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? command;
        try
        {
            command = element.GetProperty("command").GetString();
        }
        catch
        {
            command = null;
        }

        switch (command)
        {
            case "view":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaMemoryTool20250818ViewCommand>(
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
            case "create":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaMemoryTool20250818CreateCommand>(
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
            case "str_replace":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaMemoryTool20250818StrReplaceCommand>(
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
            case "insert":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaMemoryTool20250818InsertCommand>(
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
            case "delete":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaMemoryTool20250818DeleteCommand>(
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
            case "rename":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaMemoryTool20250818RenameCommand>(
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
                return new BetaMemoryTool20250818Command(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaMemoryTool20250818Command value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaMemoryTool20250818CommandCommandConverter))]
public enum BetaMemoryTool20250818CommandCommand
{
    View = 0,
    Create = 1,
    StrReplace = 2,
    Insert = 3,
    Delete = 4,
    Rename = 5,
}

sealed class BetaMemoryTool20250818CommandCommandConverter
    : JsonConverter<BetaMemoryTool20250818CommandCommand>
{
    public override BetaMemoryTool20250818CommandCommand Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "view" => BetaMemoryTool20250818CommandCommand.View,
            "create" => BetaMemoryTool20250818CommandCommand.Create,
            "str_replace" => BetaMemoryTool20250818CommandCommand.StrReplace,
            "insert" => BetaMemoryTool20250818CommandCommand.Insert,
            "delete" => BetaMemoryTool20250818CommandCommand.Delete,
            "rename" => BetaMemoryTool20250818CommandCommand.Rename,
            _ => (BetaMemoryTool20250818CommandCommand)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaMemoryTool20250818CommandCommand value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaMemoryTool20250818CommandCommand.View => "view",
                BetaMemoryTool20250818CommandCommand.Create => "create",
                BetaMemoryTool20250818CommandCommand.StrReplace => "str_replace",
                BetaMemoryTool20250818CommandCommand.Insert => "insert",
                BetaMemoryTool20250818CommandCommand.Delete => "delete",
                BetaMemoryTool20250818CommandCommand.Rename => "rename",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
