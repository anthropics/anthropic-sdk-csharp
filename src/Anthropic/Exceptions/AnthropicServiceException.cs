using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Encodings.Web;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models;

namespace Anthropic.Exceptions;

public class AnthropicServiceException : AnthropicException
{
    public AnthropicServiceException(string message, Exception? innerException = null)
        : base(message, innerException) { }

    protected AnthropicServiceException(HttpRequestException? innerException)
        : base(innerException) { }

    /// <summary>
    /// The JSON the service described the error with, or <c>default</c> if it sent none.
    /// </summary>
    public JsonElement Body { get; init; }

    /// <summary>
    /// A human-readable explanation of the error. Its wording can change, so don't
    /// match on it.
    ///
    /// <para><c>error.message</c> of <see cref="AnthropicServiceException.Body"/>, or null if it can't be read as this type.</para>
    /// </summary>
    public string? ApiMessage
    {
        get
        {
            return WrappedJsonSerializer.GetNullableClassProperty<string>(
                this.ErrorJson,
                "message"
            );
        }
    }

    /// <summary>
    /// The broad category of the error.
    ///
    /// <para><c>error.type</c> of <see cref="AnthropicServiceException.Body"/>, or null if it can't be read as this type.</para>
    /// </summary>
    public ApiEnum<string, ErrorType>? Type
    {
        get
        {
            return WrappedJsonSerializer.GetNullableClassProperty<ApiEnum<string, ErrorType>>(
                this.ErrorJson,
                "type"
            );
        }
    }

    /// <summary>
    /// A stable code that names the cause.
    ///
    /// <para><c>error.details.error_code</c> of <see cref="AnthropicServiceException.Body"/>, or null if it can't be read as this type.</para>
    /// </summary>
    public string? ErrorCode
    {
        get
        {
            return WrappedJsonSerializer.GetNullableClassProperty<string>(
                this.ErrorDetailsJson,
                "error_code"
            );
        }
    }

    /// <summary>
    /// Machine-readable detail about the cause of the error. `error_code` names the
    /// cause; branch on it rather than on `message`. Absent when the error has no code.
    /// Treat an unrecognized `error_code` as the bare `type`.
    ///
    /// <para><c>error.details</c> of <see cref="AnthropicServiceException.Body"/>, or null if it can't be read as this type.</para>
    /// </summary>
    public ErrorDetails? Details
    {
        get
        {
            return WrappedJsonSerializer.GetNullableClassProperty<ErrorDetails>(
                this.ErrorJson,
                "details"
            );
        }
    }

    [Obsolete("Use Type instead.")]
    public ErrorType? ErrorType
    {
        get
        {
            var type =
                _errorType
                ?? (
                    this.Type is { Json.ValueKind: JsonValueKind.String } sent
                        ? sent.Value()
                        : (ErrorType?)null
                );
            return type is { } value && Enum.IsDefined(typeof(ErrorType), value) ? value : null;
        }
        init { _errorType = value; }
    }

    readonly ErrorType? _errorType;

    private protected JsonElement ErrorJson
    {
        get
        {
            return WrappedJsonSerializer.GetNullableStructProperty<JsonElement>(this.Body, "error")
                ?? default;
        }
    }

    private protected JsonElement ErrorDetailsJson
    {
        get
        {
            return WrappedJsonSerializer.GetNullableStructProperty<JsonElement>(
                    this.ErrorJson,
                    "details"
                ) ?? default;
        }
    }

    internal static string FormatMessage(
        int? statusCode,
        JsonElement body,
        string responseBody,
        string? requestID,
        string? path
    )
    {
        var apiMessage = NonEmpty(
            WrappedJsonSerializer.GetNullableClassProperty<string>(
                WrappedJsonSerializer.GetNullableStructProperty<JsonElement>(body, "error")
                    ?? default,
                "message"
            )
        );
        var text = apiMessage ?? NonEmpty(responseBody) ?? "status code (no body)";
        var statusAndText = statusCode == null ? text : string.Format("{0} {1}", statusCode, text);

        var items = new List<string>();
        foreach (
            var (label, value) in new (string, string?)[]
            {
                (
                    "error_code",
                    NonEmpty(
                        WrappedJsonSerializer.GetNullableClassProperty<string>(
                            WrappedJsonSerializer.GetNullableStructProperty<JsonElement>(
                                WrappedJsonSerializer.GetNullableStructProperty<JsonElement>(
                                    body,
                                    "error"
                                ) ?? default,
                                "details"
                            ) ?? default,
                            "error_code"
                        )
                    )
                ),
                (
                    "request_id",
                    NonEmpty(requestID)
                        ?? NonEmpty(
                            WrappedJsonSerializer.GetNullableClassProperty<string>(
                                body,
                                "request_id"
                            )
                        )
                ),
                ("path", path),
                (
                    "type",
                    NonEmpty(
                        WrappedJsonSerializer.GetNullableClassProperty<string>(
                            WrappedJsonSerializer.GetNullableStructProperty<JsonElement>(
                                body,
                                "error"
                            ) ?? default,
                            "type"
                        )
                    )
                ),
            }
        )
        {
            if (value != null)
            {
                items.Add(string.Format("{0}: {1}", label, value));
            }
        }

        var message =
            items.Count == 0
                ? statusAndText
                : string.Format("{0} ({1})", statusAndText, string.Join(", ", items));

        var details =
            WrappedJsonSerializer.GetNullableStructProperty<JsonElement>(
                WrappedJsonSerializer.GetNullableStructProperty<JsonElement>(body, "error")
                    ?? default,
                "details"
            ) ?? default;
        return
            apiMessage != null
            && details.ValueKind != JsonValueKind.Undefined
            && (
                details.ValueKind != JsonValueKind.Object
                || Enumerable.Any(
                    details.EnumerateObject(),
                    (property) => !property.NameEquals("error_code")
                )
            )
            ? string.Format(
                "{0}\n\n{1}",
                message,
                JsonSerializer.Serialize(details, DetailsSerializerOptions)
            )
            : message;
    }

    static readonly JsonSerializerOptions DetailsSerializerOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        NewLine = "\n",
        WriteIndented = true,
    };

    static string? NonEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;
}
