using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// How a credential authenticates. A response can have a type that is not listed here.
/// </summary>
[JsonConverter(typeof(BetaClaudeTagBundleCredentialAuthConverter))]
public record class BetaClaudeTagBundleCredentialAuth : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, BetaClaudeTagBundleCredentialAuthType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaClaudeTagBundleCredentialBearerAuth _ =>
                    BetaClaudeTagBundleCredentialAuthType.Bearer,
                BetaClaudeTagBundleCredentialBasicAuth _ =>
                    BetaClaudeTagBundleCredentialAuthType.Basic,
                BetaClaudeTagBundleCredentialAnthropicOidcAuth _ =>
                    BetaClaudeTagBundleCredentialAuthType.AnthropicOidc,
                BetaClaudeTagBundleCredentialAwsSigV4Auth _ =>
                    BetaClaudeTagBundleCredentialAuthType.AwsSigV4,
                BetaClaudeTagBundleCredentialBodyParamAuth _ =>
                    BetaClaudeTagBundleCredentialAuthType.BodyParam,
                BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth _ =>
                    BetaClaudeTagBundleCredentialAuthType.GcpServiceAccountKey,
                BetaClaudeTagBundleCredentialMcpOAuthAuth _ =>
                    BetaClaudeTagBundleCredentialAuthType.McpOAuth,
                BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth _ =>
                    BetaClaudeTagBundleCredentialAuthType.OAuth2AuthorizationCode,
                BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth _ =>
                    BetaClaudeTagBundleCredentialAuthType.OAuth2ClientCredentials,
                BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth _ =>
                    BetaClaudeTagBundleCredentialAuthType.OAuth2JwtBearer,
                BetaClaudeTagBundleCredentialGcpIapAuth _ =>
                    BetaClaudeTagBundleCredentialAuthType.GcpIap,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, BetaClaudeTagBundleCredentialAuthType>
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
                BetaClaudeTagBundleCredentialBearerAuth _ => null,
                BetaClaudeTagBundleCredentialBasicAuth _ => null,
                BetaClaudeTagBundleCredentialAnthropicOidcAuth _ => null,
                BetaClaudeTagBundleCredentialAwsSigV4Auth _ => null,
                BetaClaudeTagBundleCredentialBodyParamAuth _ => null,
                BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth x => x.Scope,
                BetaClaudeTagBundleCredentialMcpOAuthAuth _ => null,
                BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth _ => null,
                BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth _ => null,
                BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth x => x.Scope,
                BetaClaudeTagBundleCredentialGcpIapAuth _ => null,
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
                BetaClaudeTagBundleCredentialBearerAuth _ => null,
                BetaClaudeTagBundleCredentialBasicAuth _ => null,
                BetaClaudeTagBundleCredentialAnthropicOidcAuth _ => null,
                BetaClaudeTagBundleCredentialAwsSigV4Auth _ => null,
                BetaClaudeTagBundleCredentialBodyParamAuth _ => null,
                BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth x => x.Subject,
                BetaClaudeTagBundleCredentialMcpOAuthAuth _ => null,
                BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth _ => null,
                BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth _ => null,
                BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth x => x.Subject,
                BetaClaudeTagBundleCredentialGcpIapAuth _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "subject"),
            };
        }
    }

    public BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialBearerAuth value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialBasicAuth value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialAnthropicOidcAuth value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialAwsSigV4Auth value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialBodyParamAuth value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialMcpOAuthAuth value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialGcpIapAuth value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BetaClaudeTagBundleCredentialAuth(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialBearerAuth"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBearer(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialBearerAuth`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBearer(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialBearerAuth? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialBearerAuth;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialBasicAuth"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBasic(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialBasicAuth`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBasic([NotNullWhen(true)] out BetaClaudeTagBundleCredentialBasicAuth? value)
    {
        value = this.Value as BetaClaudeTagBundleCredentialBasicAuth;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialAnthropicOidcAuth"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAnthropicOidc(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialAnthropicOidcAuth`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAnthropicOidc(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialAnthropicOidcAuth? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialAnthropicOidcAuth;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialAwsSigV4Auth"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAwsSigV4(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialAwsSigV4Auth`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAwsSigV4(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialAwsSigV4Auth? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialAwsSigV4Auth;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialBodyParamAuth"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBodyParam(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialBodyParamAuth`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBodyParam(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialBodyParamAuth? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialBodyParamAuth;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickGcpServiceAccountKey(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickGcpServiceAccountKey(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialMcpOAuthAuth"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMcpOAuth(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialMcpOAuthAuth`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMcpOAuth(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialMcpOAuthAuth? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialMcpOAuthAuth;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickOAuth2AuthorizationCode(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickOAuth2AuthorizationCode(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickOAuth2ClientCredentials(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickOAuth2ClientCredentials(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickOAuth2JwtBearer(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickOAuth2JwtBearer(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagBundleCredentialGcpIapAuth"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickGcpIap(out var value)) {
    ///     // `value` is of type `BetaClaudeTagBundleCredentialGcpIapAuth`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickGcpIap(
        [NotNullWhen(true)] out BetaClaudeTagBundleCredentialGcpIapAuth? value
    )
    {
        value = this.Value as BetaClaudeTagBundleCredentialGcpIapAuth;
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
    ///     (BetaClaudeTagBundleCredentialBearerAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialBasicAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialAnthropicOidcAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialAwsSigV4Auth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialBodyParamAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialMcpOAuthAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialGcpIapAuth value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaClaudeTagBundleCredentialBearerAuth> bearer,
        Action<BetaClaudeTagBundleCredentialBasicAuth> basic,
        Action<BetaClaudeTagBundleCredentialAnthropicOidcAuth> anthropicOidc,
        Action<BetaClaudeTagBundleCredentialAwsSigV4Auth> awsSigV4,
        Action<BetaClaudeTagBundleCredentialBodyParamAuth> bodyParam,
        Action<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth> gcpServiceAccountKey,
        Action<BetaClaudeTagBundleCredentialMcpOAuthAuth> mcpOAuth,
        Action<BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth> oauth2AuthorizationCode,
        Action<BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth> oauth2ClientCredentials,
        Action<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth> oauth2JwtBearer,
        Action<BetaClaudeTagBundleCredentialGcpIapAuth> gcpIap
    )
    {
        switch (this.Value)
        {
            case BetaClaudeTagBundleCredentialBearerAuth value:
                bearer(value);
                break;
            case BetaClaudeTagBundleCredentialBasicAuth value:
                basic(value);
                break;
            case BetaClaudeTagBundleCredentialAnthropicOidcAuth value:
                anthropicOidc(value);
                break;
            case BetaClaudeTagBundleCredentialAwsSigV4Auth value:
                awsSigV4(value);
                break;
            case BetaClaudeTagBundleCredentialBodyParamAuth value:
                bodyParam(value);
                break;
            case BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth value:
                gcpServiceAccountKey(value);
                break;
            case BetaClaudeTagBundleCredentialMcpOAuthAuth value:
                mcpOAuth(value);
                break;
            case BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth value:
                oauth2AuthorizationCode(value);
                break;
            case BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth value:
                oauth2ClientCredentials(value);
                break;
            case BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth value:
                oauth2JwtBearer(value);
                break;
            case BetaClaudeTagBundleCredentialGcpIapAuth value:
                gcpIap(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of BetaClaudeTagBundleCredentialAuth"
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
    ///     (BetaClaudeTagBundleCredentialBearerAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialBasicAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialAnthropicOidcAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialAwsSigV4Auth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialBodyParamAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialMcpOAuthAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth value) =&gt; {...},
    ///     (BetaClaudeTagBundleCredentialGcpIapAuth value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaClaudeTagBundleCredentialBearerAuth, T> bearer,
        Func<BetaClaudeTagBundleCredentialBasicAuth, T> basic,
        Func<BetaClaudeTagBundleCredentialAnthropicOidcAuth, T> anthropicOidc,
        Func<BetaClaudeTagBundleCredentialAwsSigV4Auth, T> awsSigV4,
        Func<BetaClaudeTagBundleCredentialBodyParamAuth, T> bodyParam,
        Func<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth, T> gcpServiceAccountKey,
        Func<BetaClaudeTagBundleCredentialMcpOAuthAuth, T> mcpOAuth,
        Func<BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth, T> oauth2AuthorizationCode,
        Func<BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth, T> oauth2ClientCredentials,
        Func<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth, T> oauth2JwtBearer,
        Func<BetaClaudeTagBundleCredentialGcpIapAuth, T> gcpIap
    )
    {
        return this.Value switch
        {
            BetaClaudeTagBundleCredentialBearerAuth value => bearer(value),
            BetaClaudeTagBundleCredentialBasicAuth value => basic(value),
            BetaClaudeTagBundleCredentialAnthropicOidcAuth value => anthropicOidc(value),
            BetaClaudeTagBundleCredentialAwsSigV4Auth value => awsSigV4(value),
            BetaClaudeTagBundleCredentialBodyParamAuth value => bodyParam(value),
            BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth value => gcpServiceAccountKey(
                value
            ),
            BetaClaudeTagBundleCredentialMcpOAuthAuth value => mcpOAuth(value),
            BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth value =>
                oauth2AuthorizationCode(value),
            BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth value =>
                oauth2ClientCredentials(value),
            BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth value => oauth2JwtBearer(value),
            BetaClaudeTagBundleCredentialGcpIapAuth value => gcpIap(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of BetaClaudeTagBundleCredentialAuth"
            ),
        };
    }

    public static implicit operator BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialBearerAuth value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialBasicAuth value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialAnthropicOidcAuth value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialAwsSigV4Auth value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialBodyParamAuth value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialMcpOAuthAuth value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth value
    ) => new(value);

    public static implicit operator BetaClaudeTagBundleCredentialAuth(
        BetaClaudeTagBundleCredentialGcpIapAuth value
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
                "Data did not match any variant of BetaClaudeTagBundleCredentialAuth"
            );
        }
        this.Switch(
            (bearer) => bearer.Validate(),
            (basic) => basic.Validate(),
            (anthropicOidc) => anthropicOidc.Validate(),
            (awsSigV4) => awsSigV4.Validate(),
            (bodyParam) => bodyParam.Validate(),
            (gcpServiceAccountKey) => gcpServiceAccountKey.Validate(),
            (mcpOAuth) => mcpOAuth.Validate(),
            (oauth2AuthorizationCode) => oauth2AuthorizationCode.Validate(),
            (oauth2ClientCredentials) => oauth2ClientCredentials.Validate(),
            (oauth2JwtBearer) => oauth2JwtBearer.Validate(),
            (gcpIap) => gcpIap.Validate()
        );
    }

    public virtual bool Equals(BetaClaudeTagBundleCredentialAuth? other) =>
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
            "token_endpoint"
        );

    internal override bool OwnsJson() => this._element.OwnsJson(this.Value);

    internal void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options) =>
        this._element.WriteTo(this.Value, writer, options);

    int VariantIndex()
    {
        return this.Value switch
        {
            BetaClaudeTagBundleCredentialBearerAuth _ => 0,
            BetaClaudeTagBundleCredentialBasicAuth _ => 1,
            BetaClaudeTagBundleCredentialAnthropicOidcAuth _ => 2,
            BetaClaudeTagBundleCredentialAwsSigV4Auth _ => 3,
            BetaClaudeTagBundleCredentialBodyParamAuth _ => 4,
            BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth _ => 5,
            BetaClaudeTagBundleCredentialMcpOAuthAuth _ => 6,
            BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth _ => 7,
            BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth _ => 8,
            BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth _ => 9,
            BetaClaudeTagBundleCredentialGcpIapAuth _ => 10,
            _ => -1,
        };
    }
}

sealed class BetaClaudeTagBundleCredentialAuthConverter
    : JsonConverter<BetaClaudeTagBundleCredentialAuth>
{
    public override BetaClaudeTagBundleCredentialAuth? Read(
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
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialBearerAuth>(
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
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialBasicAuth>(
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
            case "anthropic_oidc":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAnthropicOidcAuth>(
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
            case "aws_sigv4":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAwsSigV4Auth>(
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
            case "body_param":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialBodyParamAuth>(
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
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth>(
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
            case "mcp_oauth":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialMcpOAuthAuth>(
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
            case "oauth2_authorization_code":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth>(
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
            case "oauth2_client_credentials":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth>(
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
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth>(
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
            case "gcp_iap":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialGcpIapAuth>(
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
                return new BetaClaudeTagBundleCredentialAuth(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaClaudeTagBundleCredentialAuth value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(BetaClaudeTagBundleCredentialAuthTypeConverter))]
public enum BetaClaudeTagBundleCredentialAuthType
{
    Bearer = 339206884,
    Basic = 81235519,
    AnthropicOidc = 1962554157,
    AwsSigV4 = 1868465734,
    BodyParam = 1771814308,
    GcpServiceAccountKey = 2023587594,
    McpOAuth = 175818694,
    OAuth2AuthorizationCode = 68270792,
    OAuth2ClientCredentials = 22214531,
    OAuth2JwtBearer = 1986752107,
    GcpIap = 18217480,
}

sealed class BetaClaudeTagBundleCredentialAuthTypeConverter
    : JsonConverter<BetaClaudeTagBundleCredentialAuthType>
{
    public override BetaClaudeTagBundleCredentialAuthType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "bearer" => BetaClaudeTagBundleCredentialAuthType.Bearer,
            "basic" => BetaClaudeTagBundleCredentialAuthType.Basic,
            "anthropic_oidc" => BetaClaudeTagBundleCredentialAuthType.AnthropicOidc,
            "aws_sigv4" => BetaClaudeTagBundleCredentialAuthType.AwsSigV4,
            "body_param" => BetaClaudeTagBundleCredentialAuthType.BodyParam,
            "gcp_service_account_key" => BetaClaudeTagBundleCredentialAuthType.GcpServiceAccountKey,
            "mcp_oauth" => BetaClaudeTagBundleCredentialAuthType.McpOAuth,
            "oauth2_authorization_code" =>
                BetaClaudeTagBundleCredentialAuthType.OAuth2AuthorizationCode,
            "oauth2_client_credentials" =>
                BetaClaudeTagBundleCredentialAuthType.OAuth2ClientCredentials,
            "oauth2_jwt_bearer" => BetaClaudeTagBundleCredentialAuthType.OAuth2JwtBearer,
            "gcp_iap" => BetaClaudeTagBundleCredentialAuthType.GcpIap,
            _ => (BetaClaudeTagBundleCredentialAuthType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaClaudeTagBundleCredentialAuthType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaClaudeTagBundleCredentialAuthType.Bearer => "bearer",
                BetaClaudeTagBundleCredentialAuthType.Basic => "basic",
                BetaClaudeTagBundleCredentialAuthType.AnthropicOidc => "anthropic_oidc",
                BetaClaudeTagBundleCredentialAuthType.AwsSigV4 => "aws_sigv4",
                BetaClaudeTagBundleCredentialAuthType.BodyParam => "body_param",
                BetaClaudeTagBundleCredentialAuthType.GcpServiceAccountKey =>
                    "gcp_service_account_key",
                BetaClaudeTagBundleCredentialAuthType.McpOAuth => "mcp_oauth",
                BetaClaudeTagBundleCredentialAuthType.OAuth2AuthorizationCode =>
                    "oauth2_authorization_code",
                BetaClaudeTagBundleCredentialAuthType.OAuth2ClientCredentials =>
                    "oauth2_client_credentials",
                BetaClaudeTagBundleCredentialAuthType.OAuth2JwtBearer => "oauth2_jwt_bearer",
                BetaClaudeTagBundleCredentialAuthType.GcpIap => "gcp_iap",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
