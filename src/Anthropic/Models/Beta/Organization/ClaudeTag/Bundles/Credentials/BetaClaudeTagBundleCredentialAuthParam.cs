using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// How the credential authenticates, with its secret.
/// </summary>
[JsonConverter(typeof(BetaClaudeTagBundleCredentialAuthParamConverter))]
public record class BetaClaudeTagBundleCredentialAuthParam : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaClaudeTagBundleCredentialAuthParamType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaClaudeTagBundleCredentialBearerAuthParam _ =>
                    BetaClaudeTagBundleCredentialAuthParamType.Bearer,
                BetaClaudeTagBundleCredentialBasicAuthParam _ =>
                    BetaClaudeTagBundleCredentialAuthParamType.Basic,
                BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam _ =>
                    BetaClaudeTagBundleCredentialAuthParamType.GcpServiceAccountKey,
                BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam _ =>
                    BetaClaudeTagBundleCredentialAuthParamType.OAuth2JwtBearer,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaClaudeTagBundleCredentialAuthParamType>
                >(this.Json, "type"),
            };
        }
    }

    public string? Scope
    {
        get
        {
            return this.Value switch
            {
                BetaClaudeTagBundleCredentialBearerAuthParam _ => null,
                BetaClaudeTagBundleCredentialBasicAuthParam _ => null,
                BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam x => x.Scope,
                BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam x => x.Scope,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "scope"),
            };
        }
    }

    public string? Subject
    {
        get
        {
            return this.Value switch
            {
                BetaClaudeTagBundleCredentialBearerAuthParam _ => null,
                BetaClaudeTagBundleCredentialBasicAuthParam _ => null,
                BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam x => x.Subject,
                BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam x => x.Subject,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "subject"),
            };
        }
    }

    public BetaClaudeTagBundleCredentialAuthParam(
        BetaClaudeTagBundleCredentialBearerAuthParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuthParam(
        BetaClaudeTagBundleCredentialBasicAuthParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuthParam(
        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuthParam(
        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuthParam(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialBearerAuthParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBearer(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialBearerAuthParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBearer(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialBearerAuthParam? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialBearerAuthParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialBasicAuthParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBasic(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialBasicAuthParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBasic(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialBasicAuthParam? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialBasicAuthParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickGcpServiceAccountKey(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickGcpServiceAccountKey(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickOAuth2JwtBearer(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickOAuth2JwtBearer(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam;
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
    ///     (BetaClaudeTagBundleCredentialBearerAuthParam value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialBasicAuthParam value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaClaudeTagBundleCredentialBearerAuthParam> bearer,
        Action<BetaClaudeTagBundleCredentialBasicAuthParam> basic,
        Action<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam> gcpServiceAccountKey,
        Action<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam> oauth2JwtBearer
    )
    {
        switch (this.Value)
        {
            case BetaClaudeTagBundleCredentialBearerAuthParam value:
                bearer(value);
                break;
            case BetaClaudeTagBundleCredentialBasicAuthParam value:
                basic(value);
                break;
            case BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam value:
                gcpServiceAccountKey(value);
                break;
            case BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam value:
                oauth2JwtBearer(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaClaudeTagBundleCredentialAuthParam"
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
    ///     (BetaClaudeTagBundleCredentialBearerAuthParam value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialBasicAuthParam value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaClaudeTagBundleCredentialBearerAuthParam, T> bearer,
        Func<BetaClaudeTagBundleCredentialBasicAuthParam, T> basic,
        Func<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam, T> gcpServiceAccountKey,
        Func<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam, T> oauth2JwtBearer
    )
    {
        return this.Value switch
        {
            BetaClaudeTagBundleCredentialBearerAuthParam value => bearer(value),
            BetaClaudeTagBundleCredentialBasicAuthParam value => basic(value),
            BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam value =>
                gcpServiceAccountKey(value),
            BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam value => oauth2JwtBearer(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaClaudeTagBundleCredentialAuthParam"
            ),
        };
    }

    public static implicit operator BetaClaudeTagBundleCredentialAuthParam(
        BetaClaudeTagBundleCredentialBearerAuthParam value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleCredentialAuthParam(
        BetaClaudeTagBundleCredentialBasicAuthParam value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleCredentialAuthParam(
        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleCredentialAuthParam(
        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam value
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
                "Data did not match any variant of BetaClaudeTagBundleCredentialAuthParam"
            );
        }
        this.Switch(
            (bearer) => bearer.Validate(),
            (basic) => basic.Validate(),
            (gcpServiceAccountKey) => gcpServiceAccountKey.Validate(),
            (oauth2JwtBearer) => oauth2JwtBearer.Validate()
        );
    }

    public virtual bool Equals(BetaClaudeTagBundleCredentialAuthParam? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        FriendlyJsonPrinter.Redact(
            JsonSerializer.Serialize(
                FriendlyJsonPrinter.PrintValue(this.Json),
                ModelBase.ToStringSerializerOptions
            ),
            "headers.value",
            "password",
            "username",
            "key",
            "private_key",
            "token_endpoint"
        );

    internal override bool OwnsJson() => this._element.OwnsJson(this.Value);

    internal void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options) =>
        this._element.WriteTo(this.Value, writer, options);

    int VariantIndex()
    {
        return this.Value switch
        {
            BetaClaudeTagBundleCredentialBearerAuthParam _ => 0,
            BetaClaudeTagBundleCredentialBasicAuthParam _ => 1,
            BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam _ => 2,
            BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam _ => 3,
            _ => -1,
        };
    }
}

sealed class BetaClaudeTagBundleCredentialAuthParamConverter
    : JsonConverter<BetaClaudeTagBundleCredentialAuthParam>
{
    public override BetaClaudeTagBundleCredentialAuthParam? Read(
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
            case "bearer":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialBearerAuthParam>(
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
            case "basic":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialBasicAuthParam>(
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
            case "gcp_service_account_key":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam>(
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
            case "oauth2_jwt_bearer":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam>(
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
                return new BetaClaudeTagBundleCredentialAuthParam(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaClaudeTagBundleCredentialAuthParam value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaClaudeTagBundleCredentialAuthParamTypeConverter))]
public enum BetaClaudeTagBundleCredentialAuthParamType
{
    Bearer = 339206884,
    Basic = 81235519,
    GcpServiceAccountKey = 2023587594,
    OAuth2JwtBearer = 1986752107,
}

sealed class BetaClaudeTagBundleCredentialAuthParamTypeConverter
    : JsonConverter<BetaClaudeTagBundleCredentialAuthParamType>
{
    public override BetaClaudeTagBundleCredentialAuthParamType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "bearer" => BetaClaudeTagBundleCredentialAuthParamType.Bearer,
            "basic" => BetaClaudeTagBundleCredentialAuthParamType.Basic,
            "gcp_service_account_key" =>
                BetaClaudeTagBundleCredentialAuthParamType.GcpServiceAccountKey,
            "oauth2_jwt_bearer" => BetaClaudeTagBundleCredentialAuthParamType.OAuth2JwtBearer,
            _ => (BetaClaudeTagBundleCredentialAuthParamType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaClaudeTagBundleCredentialAuthParamType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaClaudeTagBundleCredentialAuthParamType.Bearer => "bearer",
                BetaClaudeTagBundleCredentialAuthParamType.Basic => "basic",
                BetaClaudeTagBundleCredentialAuthParamType.GcpServiceAccountKey =>
                    "gcp_service_account_key",
                BetaClaudeTagBundleCredentialAuthParamType.OAuth2JwtBearer => "oauth2_jwt_bearer",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
