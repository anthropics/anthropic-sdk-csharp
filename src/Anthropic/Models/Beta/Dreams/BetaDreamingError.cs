using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Dreams;

[JsonConverter(typeof(BetaDreamingErrorConverter))]
public record class BetaDreamingError : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public string? Message
    {
        get
        {
            return this.Value switch
            {
                BetaInvalidRequestError x => x.Message,
                BetaAuthenticationError x => x.Message,
                BetaBillingError x => x.Message,
                BetaPermissionError x => x.Message,
                BetaNotFoundError x => x.Message,
                BetaRateLimitError x => x.Message,
                BetaGatewayTimeoutError x => x.Message,
                BetaApiError x => x.Message,
                BetaOverloadedError x => x.Message,
                BetaTargetStoreHeldError x => x.Message,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "message"),
            };
        }
    }

    public ApiEnum<string, BetaDreamingErrorType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaInvalidRequestError _ => BetaDreamingErrorType.InvalidRequestError,
                BetaAuthenticationError _ => BetaDreamingErrorType.AuthenticationError,
                BetaBillingError _ => BetaDreamingErrorType.BillingError,
                BetaPermissionError _ => BetaDreamingErrorType.PermissionError,
                BetaNotFoundError _ => BetaDreamingErrorType.NotFoundError,
                BetaRateLimitError _ => BetaDreamingErrorType.RateLimitError,
                BetaGatewayTimeoutError _ => BetaDreamingErrorType.TimeoutError,
                BetaApiError _ => BetaDreamingErrorType.ApiError,
                BetaOverloadedError _ => BetaDreamingErrorType.OverloadedError,
                BetaTargetStoreHeldError _ => BetaDreamingErrorType.ConflictError,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaDreamingErrorType>
                >(this.Json, "type"),
            };
        }
    }

    public BetaDreamingError(BetaInvalidRequestError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaDreamingError(BetaAuthenticationError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaDreamingError(BetaBillingError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaDreamingError(BetaPermissionError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaDreamingError(BetaNotFoundError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaDreamingError(BetaRateLimitError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaDreamingError(BetaGatewayTimeoutError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaDreamingError(BetaApiError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaDreamingError(BetaOverloadedError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaDreamingError(BetaTargetStoreHeldError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public BetaDreamingError(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaInvalidRequestError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvalidRequest(out var value)) {
    ///     // `value` is of type `BetaInvalidRequestError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvalidRequest([NotNullWhen(true)] out BetaInvalidRequestError? value)
    {
        value = this.Value as BetaInvalidRequestError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaAuthenticationError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAuthentication(out var value)) {
    ///     // `value` is of type `BetaAuthenticationError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAuthentication([NotNullWhen(true)] out BetaAuthenticationError? value)
    {
        value = this.Value as BetaAuthenticationError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaBillingError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBilling(out var value)) {
    ///     // `value` is of type `BetaBillingError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBilling([NotNullWhen(true)] out BetaBillingError? value)
    {
        value = this.Value as BetaBillingError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaPermissionError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPermission(out var value)) {
    ///     // `value` is of type `BetaPermissionError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPermission([NotNullWhen(true)] out BetaPermissionError? value)
    {
        value = this.Value as BetaPermissionError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaNotFoundError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickNotFound(out var value)) {
    ///     // `value` is of type `BetaNotFoundError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickNotFound([NotNullWhen(true)] out BetaNotFoundError? value)
    {
        value = this.Value as BetaNotFoundError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRateLimitError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRateLimit(out var value)) {
    ///     // `value` is of type `BetaRateLimitError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRateLimit([NotNullWhen(true)] out BetaRateLimitError? value)
    {
        value = this.Value as BetaRateLimitError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaGatewayTimeoutError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickGatewayTimeout(out var value)) {
    ///     // `value` is of type `BetaGatewayTimeoutError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickGatewayTimeout([NotNullWhen(true)] out BetaGatewayTimeoutError? value)
    {
        value = this.Value as BetaGatewayTimeoutError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaApiError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickApi(out var value)) {
    ///     // `value` is of type `BetaApiError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickApi([NotNullWhen(true)] out BetaApiError? value)
    {
        value = this.Value as BetaApiError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaOverloadedError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickOverloaded(out var value)) {
    ///     // `value` is of type `BetaOverloadedError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickOverloaded([NotNullWhen(true)] out BetaOverloadedError? value)
    {
        value = this.Value as BetaOverloadedError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTargetStoreHeldError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTargetStoreHeld(out var value)) {
    ///     // `value` is of type `BetaTargetStoreHeldError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTargetStoreHeld([NotNullWhen(true)] out BetaTargetStoreHeldError? value)
    {
        value = this.Value as BetaTargetStoreHeldError;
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
    ///     (BetaInvalidRequestError value) =&gt; {...},
    ///     (BetaAuthenticationError value) =&gt; {...},
    ///     (BetaBillingError value) =&gt; {...},
    ///     (BetaPermissionError value) =&gt; {...},
    ///     (BetaNotFoundError value) =&gt; {...},
    ///     (BetaRateLimitError value) =&gt; {...},
    ///     (BetaGatewayTimeoutError value) =&gt; {...},
    ///     (BetaApiError value) =&gt; {...},
    ///     (BetaOverloadedError value) =&gt; {...},
    ///     (BetaTargetStoreHeldError value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaInvalidRequestError> invalidRequest,
        Action<BetaAuthenticationError> authentication,
        Action<BetaBillingError> billing,
        Action<BetaPermissionError> permission,
        Action<BetaNotFoundError> notFound,
        Action<BetaRateLimitError> rateLimit,
        Action<BetaGatewayTimeoutError> gatewayTimeout,
        Action<BetaApiError> api,
        Action<BetaOverloadedError> overloaded,
        Action<BetaTargetStoreHeldError> targetStoreHeld
    )
    {
        switch (this.Value)
        {
            case BetaInvalidRequestError value:
                invalidRequest(value);
                break;
            case BetaAuthenticationError value:
                authentication(value);
                break;
            case BetaBillingError value:
                billing(value);
                break;
            case BetaPermissionError value:
                permission(value);
                break;
            case BetaNotFoundError value:
                notFound(value);
                break;
            case BetaRateLimitError value:
                rateLimit(value);
                break;
            case BetaGatewayTimeoutError value:
                gatewayTimeout(value);
                break;
            case BetaApiError value:
                api(value);
                break;
            case BetaOverloadedError value:
                overloaded(value);
                break;
            case BetaTargetStoreHeldError value:
                targetStoreHeld(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaDreamingError"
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
    ///     (BetaInvalidRequestError value) =&gt; {...},
    ///     (BetaAuthenticationError value) =&gt; {...},
    ///     (BetaBillingError value) =&gt; {...},
    ///     (BetaPermissionError value) =&gt; {...},
    ///     (BetaNotFoundError value) =&gt; {...},
    ///     (BetaRateLimitError value) =&gt; {...},
    ///     (BetaGatewayTimeoutError value) =&gt; {...},
    ///     (BetaApiError value) =&gt; {...},
    ///     (BetaOverloadedError value) =&gt; {...},
    ///     (BetaTargetStoreHeldError value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaInvalidRequestError, T> invalidRequest,
        Func<BetaAuthenticationError, T> authentication,
        Func<BetaBillingError, T> billing,
        Func<BetaPermissionError, T> permission,
        Func<BetaNotFoundError, T> notFound,
        Func<BetaRateLimitError, T> rateLimit,
        Func<BetaGatewayTimeoutError, T> gatewayTimeout,
        Func<BetaApiError, T> api,
        Func<BetaOverloadedError, T> overloaded,
        Func<BetaTargetStoreHeldError, T> targetStoreHeld
    )
    {
        return this.Value switch
        {
            BetaInvalidRequestError value => invalidRequest(value),
            BetaAuthenticationError value => authentication(value),
            BetaBillingError value => billing(value),
            BetaPermissionError value => permission(value),
            BetaNotFoundError value => notFound(value),
            BetaRateLimitError value => rateLimit(value),
            BetaGatewayTimeoutError value => gatewayTimeout(value),
            BetaApiError value => api(value),
            BetaOverloadedError value => overloaded(value),
            BetaTargetStoreHeldError value => targetStoreHeld(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaDreamingError"
            ),
        };
    }

    public static implicit operator BetaDreamingError(BetaInvalidRequestError value) => new(value);

    public static implicit operator BetaDreamingError(BetaAuthenticationError value) => new(value);

    public static implicit operator BetaDreamingError(BetaBillingError value) => new(value);

    public static implicit operator BetaDreamingError(BetaPermissionError value) => new(value);

    public static implicit operator BetaDreamingError(BetaNotFoundError value) => new(value);

    public static implicit operator BetaDreamingError(BetaRateLimitError value) => new(value);

    public static implicit operator BetaDreamingError(BetaGatewayTimeoutError value) => new(value);

    public static implicit operator BetaDreamingError(BetaApiError value) => new(value);

    public static implicit operator BetaDreamingError(BetaOverloadedError value) => new(value);

    public static implicit operator BetaDreamingError(BetaTargetStoreHeldError value) => new(value);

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
                "Data did not match any variant of BetaDreamingError"
            );
        }
        this.Switch(
            (invalidRequest) => invalidRequest.Validate(),
            (authentication) => authentication.Validate(),
            (billing) => billing.Validate(),
            (permission) => permission.Validate(),
            (notFound) => notFound.Validate(),
            (rateLimit) => rateLimit.Validate(),
            (gatewayTimeout) => gatewayTimeout.Validate(),
            (api) => api.Validate(),
            (overloaded) => overloaded.Validate(),
            (targetStoreHeld) => targetStoreHeld.Validate()
        );
    }

    public virtual bool Equals(BetaDreamingError? other) =>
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
            BetaInvalidRequestError _ => 0,
            BetaAuthenticationError _ => 1,
            BetaBillingError _ => 2,
            BetaPermissionError _ => 3,
            BetaNotFoundError _ => 4,
            BetaRateLimitError _ => 5,
            BetaGatewayTimeoutError _ => 6,
            BetaApiError _ => 7,
            BetaOverloadedError _ => 8,
            BetaTargetStoreHeldError _ => 9,
            _ => -1,
        };
    }
}

sealed class BetaDreamingErrorConverter : JsonConverter<BetaDreamingError>
{
    public override BetaDreamingError? Read(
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
            case "invalid_request_error":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaInvalidRequestError>(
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
            case "authentication_error":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaAuthenticationError>(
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
            case "billing_error":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaBillingError>(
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
            case "permission_error":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaPermissionError>(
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
            case "not_found_error":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaNotFoundError>(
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
            case "rate_limit_error":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaRateLimitError>(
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
            case "timeout_error":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaGatewayTimeoutError>(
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
            case "api_error":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaApiError>(element, options);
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
            case "overloaded_error":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaOverloadedError>(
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
            case "conflict_error":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaTargetStoreHeldError>(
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
                return new BetaDreamingError(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaDreamingError value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaDreamingErrorTypeConverter))]
public enum BetaDreamingErrorType
{
    InvalidRequestError = 0,
    AuthenticationError = 1,
    BillingError = 2,
    PermissionError = 3,
    NotFoundError = 4,
    RateLimitError = 5,
    TimeoutError = 6,
    ApiError = 7,
    OverloadedError = 8,
    ConflictError = 9,
}

sealed class BetaDreamingErrorTypeConverter : JsonConverter<BetaDreamingErrorType>
{
    public override BetaDreamingErrorType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invalid_request_error" => BetaDreamingErrorType.InvalidRequestError,
            "authentication_error" => BetaDreamingErrorType.AuthenticationError,
            "billing_error" => BetaDreamingErrorType.BillingError,
            "permission_error" => BetaDreamingErrorType.PermissionError,
            "not_found_error" => BetaDreamingErrorType.NotFoundError,
            "rate_limit_error" => BetaDreamingErrorType.RateLimitError,
            "timeout_error" => BetaDreamingErrorType.TimeoutError,
            "api_error" => BetaDreamingErrorType.ApiError,
            "overloaded_error" => BetaDreamingErrorType.OverloadedError,
            "conflict_error" => BetaDreamingErrorType.ConflictError,
            _ => (BetaDreamingErrorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaDreamingErrorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaDreamingErrorType.InvalidRequestError => "invalid_request_error",
                BetaDreamingErrorType.AuthenticationError => "authentication_error",
                BetaDreamingErrorType.BillingError => "billing_error",
                BetaDreamingErrorType.PermissionError => "permission_error",
                BetaDreamingErrorType.NotFoundError => "not_found_error",
                BetaDreamingErrorType.RateLimitError => "rate_limit_error",
                BetaDreamingErrorType.TimeoutError => "timeout_error",
                BetaDreamingErrorType.ApiError => "api_error",
                BetaDreamingErrorType.OverloadedError => "overloaded_error",
                BetaDreamingErrorType.ConflictError => "conflict_error",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
