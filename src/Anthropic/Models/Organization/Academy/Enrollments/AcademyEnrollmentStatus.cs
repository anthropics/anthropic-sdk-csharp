using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Academy.Enrollments;

[JsonConverter(typeof(AcademyEnrollmentStatusConverter))]
public record class AcademyEnrollmentStatus : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, AcademyEnrollmentStatusType> Type
    {
        get
        {
            return this.Value switch
            {
                AcademyEnrollmentEnrolledStatus _ => AcademyEnrollmentStatusType.Enrolled,
                AcademyEnrollmentInProgressStatus _ => AcademyEnrollmentStatusType.InProgress,
                AcademyEnrollmentCompletedStatus _ => AcademyEnrollmentStatusType.Completed,
                AcademyEnrollmentWithdrawnStatus _ => AcademyEnrollmentStatusType.Withdrawn,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, AcademyEnrollmentStatusType>
                >(this.Json, "type"),
            };
        }
    }

    public AcademyEnrollmentStatus(
        AcademyEnrollmentEnrolledStatus value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public AcademyEnrollmentStatus(
        AcademyEnrollmentInProgressStatus value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public AcademyEnrollmentStatus(
        AcademyEnrollmentCompletedStatus value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public AcademyEnrollmentStatus(
        AcademyEnrollmentWithdrawnStatus value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public AcademyEnrollmentStatus(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="AcademyEnrollmentEnrolledStatus"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEnrolled(out var value)) {
    ///     // `value` is of type `AcademyEnrollmentEnrolledStatus`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEnrolled([NotNullWhen(true)] out AcademyEnrollmentEnrolledStatus? value)
    {
        value = this.Value as AcademyEnrollmentEnrolledStatus;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="AcademyEnrollmentInProgressStatus"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInProgress(out var value)) {
    ///     // `value` is of type `AcademyEnrollmentInProgressStatus`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInProgress([NotNullWhen(true)] out AcademyEnrollmentInProgressStatus? value)
    {
        value = this.Value as AcademyEnrollmentInProgressStatus;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="AcademyEnrollmentCompletedStatus"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCompleted(out var value)) {
    ///     // `value` is of type `AcademyEnrollmentCompletedStatus`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCompleted([NotNullWhen(true)] out AcademyEnrollmentCompletedStatus? value)
    {
        value = this.Value as AcademyEnrollmentCompletedStatus;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="AcademyEnrollmentWithdrawnStatus"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWithdrawn(out var value)) {
    ///     // `value` is of type `AcademyEnrollmentWithdrawnStatus`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWithdrawn([NotNullWhen(true)] out AcademyEnrollmentWithdrawnStatus? value)
    {
        value = this.Value as AcademyEnrollmentWithdrawnStatus;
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
    ///     (AcademyEnrollmentEnrolledStatus value) =&gt; {...},
    ///     (AcademyEnrollmentInProgressStatus value) =&gt; {...},
    ///     (AcademyEnrollmentCompletedStatus value) =&gt; {...},
    ///     (AcademyEnrollmentWithdrawnStatus value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<AcademyEnrollmentEnrolledStatus> enrolled,
        Action<AcademyEnrollmentInProgressStatus> inProgress,
        Action<AcademyEnrollmentCompletedStatus> completed,
        Action<AcademyEnrollmentWithdrawnStatus> withdrawn
    )
    {
        switch (this.Value)
        {
            case AcademyEnrollmentEnrolledStatus value:
                enrolled(value);
                break;
            case AcademyEnrollmentInProgressStatus value:
                inProgress(value);
                break;
            case AcademyEnrollmentCompletedStatus value:
                completed(value);
                break;
            case AcademyEnrollmentWithdrawnStatus value:
                withdrawn(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of AcademyEnrollmentStatus"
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
    ///     (AcademyEnrollmentEnrolledStatus value) =&gt; {...},
    ///     (AcademyEnrollmentInProgressStatus value) =&gt; {...},
    ///     (AcademyEnrollmentCompletedStatus value) =&gt; {...},
    ///     (AcademyEnrollmentWithdrawnStatus value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<AcademyEnrollmentEnrolledStatus, T> enrolled,
        Func<AcademyEnrollmentInProgressStatus, T> inProgress,
        Func<AcademyEnrollmentCompletedStatus, T> completed,
        Func<AcademyEnrollmentWithdrawnStatus, T> withdrawn
    )
    {
        return this.Value switch
        {
            AcademyEnrollmentEnrolledStatus value => enrolled(value),
            AcademyEnrollmentInProgressStatus value => inProgress(value),
            AcademyEnrollmentCompletedStatus value => completed(value),
            AcademyEnrollmentWithdrawnStatus value => withdrawn(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of AcademyEnrollmentStatus"
            ),
        };
    }

    public static implicit operator AcademyEnrollmentStatus(
        AcademyEnrollmentEnrolledStatus value
    ) => new(value);

    public static implicit operator AcademyEnrollmentStatus(
        AcademyEnrollmentInProgressStatus value
    ) => new(value);

    public static implicit operator AcademyEnrollmentStatus(
        AcademyEnrollmentCompletedStatus value
    ) => new(value);

    public static implicit operator AcademyEnrollmentStatus(
        AcademyEnrollmentWithdrawnStatus value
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
                "Data did not match any variant of AcademyEnrollmentStatus"
            );
        }
        this.Switch(
            (enrolled) => enrolled.Validate(),
            (inProgress) => inProgress.Validate(),
            (completed) => completed.Validate(),
            (withdrawn) => withdrawn.Validate()
        );
    }

    public virtual bool Equals(AcademyEnrollmentStatus? other) =>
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
            AcademyEnrollmentEnrolledStatus _ => 0,
            AcademyEnrollmentInProgressStatus _ => 1,
            AcademyEnrollmentCompletedStatus _ => 2,
            AcademyEnrollmentWithdrawnStatus _ => 3,
            _ => -1,
        };
    }
}

sealed class AcademyEnrollmentStatusConverter : JsonConverter<AcademyEnrollmentStatus>
{
    public override AcademyEnrollmentStatus? Read(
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
            case "enrolled":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<AcademyEnrollmentEnrolledStatus>(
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
            case "in_progress":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<AcademyEnrollmentInProgressStatus>(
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
            case "completed":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<AcademyEnrollmentCompletedStatus>(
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
            case "withdrawn":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<AcademyEnrollmentWithdrawnStatus>(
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
                return new AcademyEnrollmentStatus(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        AcademyEnrollmentStatus value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(AcademyEnrollmentStatusTypeConverter))]
public enum AcademyEnrollmentStatusType
{
    Enrolled = 156804940,
    InProgress = 1863705547,
    Completed = 944373460,
    Withdrawn = 1245119872,
}

sealed class AcademyEnrollmentStatusTypeConverter : JsonConverter<AcademyEnrollmentStatusType>
{
    public override AcademyEnrollmentStatusType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "enrolled" => AcademyEnrollmentStatusType.Enrolled,
            "in_progress" => AcademyEnrollmentStatusType.InProgress,
            "completed" => AcademyEnrollmentStatusType.Completed,
            "withdrawn" => AcademyEnrollmentStatusType.Withdrawn,
            _ => (AcademyEnrollmentStatusType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AcademyEnrollmentStatusType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AcademyEnrollmentStatusType.Enrolled => "enrolled",
                AcademyEnrollmentStatusType.InProgress => "in_progress",
                AcademyEnrollmentStatusType.Completed => "completed",
                AcademyEnrollmentStatusType.Withdrawn => "withdrawn",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
