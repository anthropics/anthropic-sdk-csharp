using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class BetaClaudeTagBundleCredentialAuthTest : TestBase
{
    [Fact]
    public void BearerValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialBearerAuth(
            [new("name")]
        );
        value.Validate();
    }

    [Fact]
    public void BasicValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialBasicAuth();
        value.Validate();
    }

    [Fact]
    public void AnthropicOidcValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuth value =
            new BetaClaudeTagBundleCredentialAnthropicOidcAuth();
        value.Validate();
    }

    [Fact]
    public void AwsSigV4ValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialAwsSigV4Auth();
        value.Validate();
    }

    [Fact]
    public void BodyParamValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialBodyParamAuth();
        value.Validate();
    }

    [Fact]
    public void GcpServiceAccountKeyValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuth value =
            new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth()
            {
                Scope = "scope",
                Subject = "subject",
            };
        value.Validate();
    }

    [Fact]
    public void McpOAuthValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialMcpOAuthAuth();
        value.Validate();
    }

    [Fact]
    public void OAuth2AuthorizationCodeValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuth value =
            new BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth();
        value.Validate();
    }

    [Fact]
    public void OAuth2ClientCredentialsValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuth value =
            new BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth();
        value.Validate();
    }

    [Fact]
    public void OAuth2JwtBearerValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuth value =
            new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth()
            {
                Audience = "audience",
                Issuer = "issuer",
                JwtLifetimeSeconds = 0,
                Scope = "scope",
                Subject = "subject",
                TokenEndpoint = "token_endpoint",
            };
        value.Validate();
    }

    [Fact]
    public void GcpIapValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialGcpIapAuth();
        value.Validate();
    }

    [Fact]
    public void BearerSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialBearerAuth(
            [new("name")]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuth>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BasicSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialBasicAuth();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuth>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AnthropicOidcSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuth value =
            new BetaClaudeTagBundleCredentialAnthropicOidcAuth();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuth>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AwsSigV4SerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialAwsSigV4Auth();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuth>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BodyParamSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialBodyParamAuth();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuth>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void GcpServiceAccountKeySerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuth value =
            new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth()
            {
                Scope = "scope",
                Subject = "subject",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuth>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void McpOAuthSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialMcpOAuthAuth();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuth>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void OAuth2AuthorizationCodeSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuth value =
            new BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuth>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void OAuth2ClientCredentialsSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuth value =
            new BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuth>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void OAuth2JwtBearerSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuth value =
            new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth()
            {
                Audience = "audience",
                Issuer = "issuer",
                JwtLifetimeSeconds = 0,
                Scope = "scope",
                Subject = "subject",
                TokenEndpoint = "token_endpoint",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuth>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void GcpIapSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialGcpIapAuth();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuth>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BearerTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialBearerAuth(
            [new("name")]
        );
        Assert.Equal(BetaClaudeTagBundleCredentialAuthType.Bearer, value.Type.Value());
    }

    [Fact]
    public void BasicTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialBasicAuth();
        Assert.Equal(BetaClaudeTagBundleCredentialAuthType.Basic, value.Type.Value());
    }

    [Fact]
    public void AnthropicOidcTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuth value =
            new BetaClaudeTagBundleCredentialAnthropicOidcAuth();
        Assert.Equal(BetaClaudeTagBundleCredentialAuthType.AnthropicOidc, value.Type.Value());
    }

    [Fact]
    public void AwsSigV4TypeWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialAwsSigV4Auth();
        Assert.Equal(BetaClaudeTagBundleCredentialAuthType.AwsSigV4, value.Type.Value());
    }

    [Fact]
    public void BodyParamTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialBodyParamAuth();
        Assert.Equal(BetaClaudeTagBundleCredentialAuthType.BodyParam, value.Type.Value());
    }

    [Fact]
    public void GcpServiceAccountKeyTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuth value =
            new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth()
            {
                Scope = "scope",
                Subject = "subject",
            };
        Assert.Equal(
            BetaClaudeTagBundleCredentialAuthType.GcpServiceAccountKey,
            value.Type.Value()
        );
    }

    [Fact]
    public void McpOAuthTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialMcpOAuthAuth();
        Assert.Equal(BetaClaudeTagBundleCredentialAuthType.McpOAuth, value.Type.Value());
    }

    [Fact]
    public void OAuth2AuthorizationCodeTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuth value =
            new BetaClaudeTagBundleCredentialOAuth2AuthorizationCodeAuth();
        Assert.Equal(
            BetaClaudeTagBundleCredentialAuthType.OAuth2AuthorizationCode,
            value.Type.Value()
        );
    }

    [Fact]
    public void OAuth2ClientCredentialsTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuth value =
            new BetaClaudeTagBundleCredentialOAuth2ClientCredentialsAuth();
        Assert.Equal(
            BetaClaudeTagBundleCredentialAuthType.OAuth2ClientCredentials,
            value.Type.Value()
        );
    }

    [Fact]
    public void OAuth2JwtBearerTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuth value =
            new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth()
            {
                Audience = "audience",
                Issuer = "issuer",
                JwtLifetimeSeconds = 0,
                Scope = "scope",
                Subject = "subject",
                TokenEndpoint = "token_endpoint",
            };
        Assert.Equal(BetaClaudeTagBundleCredentialAuthType.OAuth2JwtBearer, value.Type.Value());
    }

    [Fact]
    public void GcpIapTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuth value = new BetaClaudeTagBundleCredentialGcpIapAuth();
        Assert.Equal(BetaClaudeTagBundleCredentialAuthType.GcpIap, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaClaudeTagBundleCredentialAuth value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "bearer",
                  "scope": "scope",
                  "subject": "subject"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaClaudeTagBundleCredentialAuthType> expectedType =
            BetaClaudeTagBundleCredentialAuthType.Bearer;
        string expectedScope = "scope";
        string expectedSubject = "subject";

        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedScope, value.Scope);
        Assert.Equal(expectedSubject, value.Subject);

        BetaClaudeTagBundleCredentialAuth emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.Scope);
        Assert.Null(emptyValue.Subject);

        BetaClaudeTagBundleCredentialAuth mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "scope": [
                    "invalid"
                  ],
                  "subject": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.Scope);
        Assert.Null(mismatchedValue.Subject);
    }
}

public class BetaClaudeTagBundleCredentialAuthTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.Bearer)]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.Basic)]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.AnthropicOidc)]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.AwsSigV4)]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.BodyParam)]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.GcpServiceAccountKey)]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.McpOAuth)]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.OAuth2AuthorizationCode)]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.OAuth2ClientCredentials)]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.OAuth2JwtBearer)]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.GcpIap)]
    public void Validation_Works(BetaClaudeTagBundleCredentialAuthType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaClaudeTagBundleCredentialAuthType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaClaudeTagBundleCredentialAuthType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.Bearer, 339206884, "bearer")]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.Basic, 81235519, "basic")]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.AnthropicOidc, 1962554157, "anthropic_oidc")]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.AwsSigV4, 1868465734, "aws_sigv4")]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.BodyParam, 1771814308, "body_param")]
    [InlineData(
        BetaClaudeTagBundleCredentialAuthType.GcpServiceAccountKey,
        2023587594,
        "gcp_service_account_key"
    )]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.McpOAuth, 175818694, "mcp_oauth")]
    [InlineData(
        BetaClaudeTagBundleCredentialAuthType.OAuth2AuthorizationCode,
        68270792,
        "oauth2_authorization_code"
    )]
    [InlineData(
        BetaClaudeTagBundleCredentialAuthType.OAuth2ClientCredentials,
        22214531,
        "oauth2_client_credentials"
    )]
    [InlineData(
        BetaClaudeTagBundleCredentialAuthType.OAuth2JwtBearer,
        1986752107,
        "oauth2_jwt_bearer"
    )]
    [InlineData(BetaClaudeTagBundleCredentialAuthType.GcpIap, 18217480, "gcp_iap")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaClaudeTagBundleCredentialAuthType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaClaudeTagBundleCredentialAuthType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaClaudeTagBundleCredentialAuthType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaClaudeTagBundleCredentialAuthType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaClaudeTagBundleCredentialAuthType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
