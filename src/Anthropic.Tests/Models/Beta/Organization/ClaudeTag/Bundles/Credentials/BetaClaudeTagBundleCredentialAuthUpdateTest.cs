using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class BetaClaudeTagBundleCredentialAuthUpdateTest : TestBase
{
    [Fact]
    public void BearerAuthParamValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuthUpdate value =
            new BetaClaudeTagBundleCredentialBearerAuthParam(
                [new() { Name = "name", Value = "value" }]
            );
        value.Validate();
    }

    [Fact]
    public void BasicAuthParamValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuthUpdate value =
            new BetaClaudeTagBundleCredentialBasicAuthParam()
            {
                Password = "password",
                Username = "username",
            };
        value.Validate();
    }

    [Fact]
    public void GcpServiceAccountKeyValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuthUpdate value =
            new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate()
            {
                Key = "key",
                Scope = "scope",
                Subject = "subject",
            };
        value.Validate();
    }

    [Fact]
    public void OAuth2JwtBearerValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuthUpdate value =
            new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate()
            {
                Audience = "audience",
                Issuer = "issuer",
                JwtLifetimeSeconds = 0,
                PrivateKey = "private_key",
                Scope = "scope",
                Subject = "subject",
                TokenEndpoint = "token_endpoint",
            };
        value.Validate();
    }

    [Fact]
    public void BearerAuthParamSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuthUpdate value =
            new BetaClaudeTagBundleCredentialBearerAuthParam(
                [new() { Name = "name", Value = "value" }]
            );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuthUpdate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BasicAuthParamSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuthUpdate value =
            new BetaClaudeTagBundleCredentialBasicAuthParam()
            {
                Password = "password",
                Username = "username",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuthUpdate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void GcpServiceAccountKeySerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuthUpdate value =
            new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate()
            {
                Key = "key",
                Scope = "scope",
                Subject = "subject",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuthUpdate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void OAuth2JwtBearerSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuthUpdate value =
            new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate()
            {
                Audience = "audience",
                Issuer = "issuer",
                JwtLifetimeSeconds = 0,
                PrivateKey = "private_key",
                Scope = "scope",
                Subject = "subject",
                TokenEndpoint = "token_endpoint",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuthUpdate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BearerAuthParamTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuthUpdate value =
            new BetaClaudeTagBundleCredentialBearerAuthParam(
                [new() { Name = "name", Value = "value" }]
            );
        Assert.Equal(BetaClaudeTagBundleCredentialAuthUpdateType.Bearer, value.Type.Value());
    }

    [Fact]
    public void BasicAuthParamTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuthUpdate value =
            new BetaClaudeTagBundleCredentialBasicAuthParam()
            {
                Password = "password",
                Username = "username",
            };
        Assert.Equal(BetaClaudeTagBundleCredentialAuthUpdateType.Basic, value.Type.Value());
    }

    [Fact]
    public void GcpServiceAccountKeyTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuthUpdate value =
            new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate()
            {
                Key = "key",
                Scope = "scope",
                Subject = "subject",
            };
        Assert.Equal(
            BetaClaudeTagBundleCredentialAuthUpdateType.GcpServiceAccountKey,
            value.Type.Value()
        );
    }

    [Fact]
    public void OAuth2JwtBearerTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuthUpdate value =
            new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate()
            {
                Audience = "audience",
                Issuer = "issuer",
                JwtLifetimeSeconds = 0,
                PrivateKey = "private_key",
                Scope = "scope",
                Subject = "subject",
                TokenEndpoint = "token_endpoint",
            };
        Assert.Equal(
            BetaClaudeTagBundleCredentialAuthUpdateType.OAuth2JwtBearer,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaClaudeTagBundleCredentialAuthUpdate value = new(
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

        ApiEnum<string, BetaClaudeTagBundleCredentialAuthUpdateType> expectedType =
            BetaClaudeTagBundleCredentialAuthUpdateType.Bearer;
        string expectedScope = "scope";
        string expectedSubject = "subject";

        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedScope, value.Scope);
        Assert.Equal(expectedSubject, value.Subject);

        BetaClaudeTagBundleCredentialAuthUpdate emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.Scope);
        Assert.Null(emptyValue.Subject);

        BetaClaudeTagBundleCredentialAuthUpdate mismatchedValue = new(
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

public class BetaClaudeTagBundleCredentialAuthUpdateTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaClaudeTagBundleCredentialAuthUpdateType.Bearer)]
    [InlineData(BetaClaudeTagBundleCredentialAuthUpdateType.Basic)]
    [InlineData(BetaClaudeTagBundleCredentialAuthUpdateType.GcpServiceAccountKey)]
    [InlineData(BetaClaudeTagBundleCredentialAuthUpdateType.OAuth2JwtBearer)]
    public void Validation_Works(BetaClaudeTagBundleCredentialAuthUpdateType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaClaudeTagBundleCredentialAuthUpdateType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaClaudeTagBundleCredentialAuthUpdateType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaClaudeTagBundleCredentialAuthUpdateType.Bearer, 339206884, "bearer")]
    [InlineData(BetaClaudeTagBundleCredentialAuthUpdateType.Basic, 81235519, "basic")]
    [InlineData(
        BetaClaudeTagBundleCredentialAuthUpdateType.GcpServiceAccountKey,
        2023587594,
        "gcp_service_account_key"
    )]
    [InlineData(
        BetaClaudeTagBundleCredentialAuthUpdateType.OAuth2JwtBearer,
        1986752107,
        "oauth2_jwt_bearer"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaClaudeTagBundleCredentialAuthUpdateType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaClaudeTagBundleCredentialAuthUpdateType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaClaudeTagBundleCredentialAuthUpdateType>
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
            ApiEnum<string, BetaClaudeTagBundleCredentialAuthUpdateType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaClaudeTagBundleCredentialAuthUpdateType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
