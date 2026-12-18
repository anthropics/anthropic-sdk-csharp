using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Academy.Enrollments;

[JsonConverter(typeof(BetaAcademyEnrollmentStatusConverter))]
public record class BetaAcademyEnrollmentStatus : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaAcademyEnrollmentStatusType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaAcademyEnrollmentEnrolledStatus _ => BetaAcademyEnrollmentStatusType.Enrolled,
                BetaAcademyEnrollmentInProgressStatus _ =>
                    BetaAcademyEnrollmentStatusType.InProgress,
                BetaAcademyEnrollmentCompletedStatus _ => BetaAcademyEnrollmentStatusType.Completed,
                BetaAcademyEnrollmentWithdrawnStatus _ => BetaAcademyEnrollmentStatusType.Withdrawn,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaAcademyEnrollmentStatusType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaAcademyEnrollmentStatus(
        BetaAcademyEnrollmentEnrolledStatus value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaAcademyEnrollmentStatus(
        BetaAcademyEnrollmentInProgressStatus value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaAcademyEnrollmentStatus(
        BetaAcademyEnrollmentCompletedStatus value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaAcademyEnrollmentStatus(
        BetaAcademyEnrollmentWithdrawnStatus value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaAcademyEnrollmentStatus(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaAcademyEnrollmentEnrolledStatus"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEnrolled(out var value)) {
    ///     // `value` is of type `BetaAcademyEnrollmentEnrolledStatus`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEnrolled([NotNullWhen(true)] out BetaAcademyEnrollmentEnrolledStatus? value)
    {
        value = this.Value as BetaAcademyEnrollmentEnrolledStatus;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaAcademyEnrollmentInProgressStatus"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInProgress(out var value)) {
    ///     // `value` is of type `BetaAcademyEnrollmentInProgressStatus`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInProgress(
        [NotNullWhen(true)] out BetaAcademyEnrollmentInProgressStatus? value
    )
    {
        value = this.Value as BetaAcademyEnrollmentInProgressStatus;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaAcademyEnrollmentCompletedStatus"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCompleted(out var value)) {
    ///     // `value` is of type `BetaAcademyEnrollmentCompletedStatus`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCompleted(
        [NotNullWhen(true)] out BetaAcademyEnrollmentCompletedStatus? value
    )
    {
        value = this.Value as BetaAcademyEnrollmentCompletedStatus;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaAcademyEnrollmentWithdrawnStatus"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWithdrawn(out var value)) {
    ///     // `value` is of type `BetaAcademyEnrollmentWithdrawnStatus`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWithdrawn(
        [NotNullWhen(true)] out BetaAcademyEnrollmentWithdrawnStatus? value
    )
    {
        value = this.Value as BetaAcademyEnrollmentWithdrawnStatus;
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
    ///     (BetaAcademyEnrollmentEnrolledStatus value) =&gt; {...},
    ///     (BetaAcademyEnrollmentInProgressStatus value) =&gt; {...},
    ///     (BetaAcademyEnrollmentCompletedStatus value) =&gt; {...},
    ///     (BetaAcademyEnrollmentWithdrawnStatus value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaAcademyEnrollmentEnrolledStatus> enrolled,
        Action<BetaAcademyEnrollmentInProgressStatus> inProgress,
        Action<BetaAcademyEnrollmentCompletedStatus> completed,
        Action<BetaAcademyEnrollmentWithdrawnStatus> withdrawn
    )
    {
        switch (this.Value)
        {
            case BetaAcademyEnrollmentEnrolledStatus value:
                enrolled(value);
                break;
            case BetaAcademyEnrollmentInProgressStatus value:
                inProgress(value);
                break;
            case BetaAcademyEnrollmentCompletedStatus value:
                completed(value);
                break;
            case BetaAcademyEnrollmentWithdrawnStatus value:
                withdrawn(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaAcademyEnrollmentStatus"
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
    ///     (BetaAcademyEnrollmentEnrolledStatus value) =&gt; {...},
    ///     (BetaAcademyEnrollmentInProgressStatus value) =&gt; {...},
    ///     (BetaAcademyEnrollmentCompletedStatus value) =&gt; {...},
    ///     (BetaAcademyEnrollmentWithdrawnStatus value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaAcademyEnrollmentEnrolledStatus, T> enrolled,
        Func<BetaAcademyEnrollmentInProgressStatus, T> inProgress,
        Func<BetaAcademyEnrollmentCompletedStatus, T> completed,
        Func<BetaAcademyEnrollmentWithdrawnStatus, T> withdrawn
    )
    {
        return this.Value switch
        {
            BetaAcademyEnrollmentEnrolledStatus value => enrolled(value),
            BetaAcademyEnrollmentInProgressStatus value => inProgress(value),
            BetaAcademyEnrollmentCompletedStatus value => completed(value),
            BetaAcademyEnrollmentWithdrawnStatus value => withdrawn(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaAcademyEnrollmentStatus"
            ),
        };
    }

    public static implicit operator BetaAcademyEnrollmentStatus(
        BetaAcademyEnrollmentEnrolledStatus value
    ) => new(value);

    public static implicit operator BetaAcademyEnrollmentStatus(
        BetaAcademyEnrollmentInProgressStatus value
    ) => new(value);

    public static implicit operator BetaAcademyEnrollmentStatus(
        BetaAcademyEnrollmentCompletedStatus value
    ) => new(value);

    public static implicit operator BetaAcademyEnrollmentStatus(
        BetaAcademyEnrollmentWithdrawnStatus value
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
                "Data did not match any variant of BetaAcademyEnrollmentStatus"
            );
        }
        this.Switch(
            (enrolled) => enrolled.Validate(),
            (inProgress) => inProgress.Validate(),
            (completed) => completed.Validate(),
            (withdrawn) => withdrawn.Validate()
        );
    }

    public virtual bool Equals(BetaAcademyEnrollmentStatus? other) =>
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
            BetaAcademyEnrollmentEnrolledStatus _ => 0,
            BetaAcademyEnrollmentInProgressStatus _ => 1,
            BetaAcademyEnrollmentCompletedStatus _ => 2,
            BetaAcademyEnrollmentWithdrawnStatus _ => 3,
            _ => -1,
        };
    }
}

sealed class BetaAcademyEnrollmentStatusConverter : JsonConverter<BetaAcademyEnrollmentStatus>
{
    public override BetaAcademyEnrollmentStatus? Read(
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
                    var deserialized =
                        JsonSerializer.Deserialize<BetaAcademyEnrollmentEnrolledStatus>(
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
                        JsonSerializer.Deserialize<BetaAcademyEnrollmentInProgressStatus>(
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
                    var deserialized =
                        JsonSerializer.Deserialize<BetaAcademyEnrollmentCompletedStatus>(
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
                    var deserialized =
                        JsonSerializer.Deserialize<BetaAcademyEnrollmentWithdrawnStatus>(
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
                return new BetaAcademyEnrollmentStatus(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaAcademyEnrollmentStatus value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaAcademyEnrollmentStatusTypeConverter))]
public enum BetaAcademyEnrollmentStatusType
{
    Enrolled = 156804940,
    InProgress = 1863705547,
    Completed = 944373460,
    Withdrawn = 1245119872,
}

sealed class BetaAcademyEnrollmentStatusTypeConverter
    : JsonConverter<BetaAcademyEnrollmentStatusType>
{
    public override BetaAcademyEnrollmentStatusType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "enrolled" => BetaAcademyEnrollmentStatusType.Enrolled,
            "in_progress" => BetaAcademyEnrollmentStatusType.InProgress,
            "completed" => BetaAcademyEnrollmentStatusType.Completed,
            "withdrawn" => BetaAcademyEnrollmentStatusType.Withdrawn,
            _ => (BetaAcademyEnrollmentStatusType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaAcademyEnrollmentStatusType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaAcademyEnrollmentStatusType.Enrolled => "enrolled",
                BetaAcademyEnrollmentStatusType.InProgress => "in_progress",
                BetaAcademyEnrollmentStatusType.Completed => "completed",
                BetaAcademyEnrollmentStatusType.Withdrawn => "withdrawn",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
