using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// How the credential authenticates.
/// </summary>
[JsonConverter(typeof(BetaClaudeTagBundleCredentialAuthUpdateConverter))]
public record class BetaClaudeTagBundleCredentialAuthUpdate : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaClaudeTagBundleCredentialAuthUpdateType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaClaudeTagBundleCredentialBearerAuthParam _ =>
                    BetaClaudeTagBundleCredentialAuthUpdateType.Bearer,
                BetaClaudeTagBundleCredentialBasicAuthParam _ =>
                    BetaClaudeTagBundleCredentialAuthUpdateType.Basic,
                BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate _ =>
                    BetaClaudeTagBundleCredentialAuthUpdateType.GcpServiceAccountKey,
                BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate _ =>
                    BetaClaudeTagBundleCredentialAuthUpdateType.OAuth2JwtBearer,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaClaudeTagBundleCredentialAuthUpdateType>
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
                BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate x => x.Scope,
                BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate x => x.Scope,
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
                BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate x => x.Subject,
                BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate x => x.Subject,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "subject"),
            };
        }
    }

    public BetaClaudeTagBundleCredentialAuthUpdate(
        BetaClaudeTagBundleCredentialBearerAuthParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuthUpdate(
        BetaClaudeTagBundleCredentialBasicAuthParam value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuthUpdate(
        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuthUpdate(
        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuthUpdate(JsonElement element)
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
    /// if (instance.TryPickBearerAuthParam(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialBearerAuthParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBearerAuthParam(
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
    /// if (instance.TryPickBasicAuthParam(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialBasicAuthParam`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBasicAuthParam(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialBasicAuthParam? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialBasicAuthParam;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickGcpServiceAccountKey(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickGcpServiceAccountKey(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickOAuth2JwtBearer(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickOAuth2JwtBearer(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate;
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
    ///     (BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaClaudeTagBundleCredentialBearerAuthParam> bearerAuthParam,
        Action<BetaClaudeTagBundleCredentialBasicAuthParam> basicAuthParam,
        Action<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate> gcpServiceAccountKey,
        Action<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate> oauth2JwtBearer
    )
    {
        switch (this.Value)
        {
            case BetaClaudeTagBundleCredentialBearerAuthParam value:
                bearerAuthParam(value);
                break;
            case BetaClaudeTagBundleCredentialBasicAuthParam value:
                basicAuthParam(value);
                break;
            case BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate value:
                gcpServiceAccountKey(value);
                break;
            case BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate value:
                oauth2JwtBearer(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaClaudeTagBundleCredentialAuthUpdate"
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
    ///     (BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaClaudeTagBundleCredentialBearerAuthParam, T> bearerAuthParam,
        Func<BetaClaudeTagBundleCredentialBasicAuthParam, T> basicAuthParam,
        Func<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate, T> gcpServiceAccountKey,
        Func<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate, T> oauth2JwtBearer
    )
    {
        return this.Value switch
        {
            BetaClaudeTagBundleCredentialBearerAuthParam value => bearerAuthParam(value),
            BetaClaudeTagBundleCredentialBasicAuthParam value => basicAuthParam(value),
            BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate value =>
                gcpServiceAccountKey(value),
            BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate value => oauth2JwtBearer(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaClaudeTagBundleCredentialAuthUpdate"
            ),
        };
    }

    public static implicit operator BetaClaudeTagBundleCredentialAuthUpdate(
        BetaClaudeTagBundleCredentialBearerAuthParam value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleCredentialAuthUpdate(
        BetaClaudeTagBundleCredentialBasicAuthParam value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleCredentialAuthUpdate(
        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleCredentialAuthUpdate(
        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate value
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
                "Data did not match any variant of BetaClaudeTagBundleCredentialAuthUpdate"
            );
        }
        this.Switch(
            (bearerAuthParam) => bearerAuthParam.Validate(),
            (basicAuthParam) => basicAuthParam.Validate(),
            (gcpServiceAccountKey) => gcpServiceAccountKey.Validate(),
            (oauth2JwtBearer) => oauth2JwtBearer.Validate()
        );
    }

    public virtual bool Equals(BetaClaudeTagBundleCredentialAuthUpdate? other) =>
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
            BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate _ => 2,
            BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate _ => 3,
            _ => -1,
        };
    }
}

sealed class BetaClaudeTagBundleCredentialAuthUpdateConverter
    : JsonConverter<BetaClaudeTagBundleCredentialAuthUpdate>
{
    public override BetaClaudeTagBundleCredentialAuthUpdate? Read(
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
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate>(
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
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate>(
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
                return new BetaClaudeTagBundleCredentialAuthUpdate(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaClaudeTagBundleCredentialAuthUpdate value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaClaudeTagBundleCredentialAuthUpdateTypeConverter))]
public enum BetaClaudeTagBundleCredentialAuthUpdateType
{
    Bearer = 339206884,
    Basic = 81235519,
    GcpServiceAccountKey = 2023587594,
    OAuth2JwtBearer = 1986752107,
}

sealed class BetaClaudeTagBundleCredentialAuthUpdateTypeConverter
    : JsonConverter<BetaClaudeTagBundleCredentialAuthUpdateType>
{
    public override BetaClaudeTagBundleCredentialAuthUpdateType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "bearer" => BetaClaudeTagBundleCredentialAuthUpdateType.Bearer,
            "basic" => BetaClaudeTagBundleCredentialAuthUpdateType.Basic,
            "gcp_service_account_key" =>
                BetaClaudeTagBundleCredentialAuthUpdateType.GcpServiceAccountKey,
            "oauth2_jwt_bearer" => BetaClaudeTagBundleCredentialAuthUpdateType.OAuth2JwtBearer,
            _ => (BetaClaudeTagBundleCredentialAuthUpdateType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaClaudeTagBundleCredentialAuthUpdateType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaClaudeTagBundleCredentialAuthUpdateType.Bearer => "bearer",
                BetaClaudeTagBundleCredentialAuthUpdateType.Basic => "basic",
                BetaClaudeTagBundleCredentialAuthUpdateType.GcpServiceAccountKey =>
                    "gcp_service_account_key",
                BetaClaudeTagBundleCredentialAuthUpdateType.OAuth2JwtBearer => "oauth2_jwt_bearer",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
