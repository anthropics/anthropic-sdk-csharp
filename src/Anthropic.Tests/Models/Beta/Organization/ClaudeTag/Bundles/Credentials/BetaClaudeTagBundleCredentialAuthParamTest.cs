using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class BetaClaudeTagBundleCredentialAuthParamTest : TestBase
{
    [Fact]
    public void BearerValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuthParam value =
            new BetaClaudeTagBundleCredentialBearerAuthParam(
                [new() { Name = "name", Value = "value" }]
            );
        value.Validate();
    }

    [Fact]
    public void BasicValidationWorks()
    {
        BetaClaudeTagBundleCredentialAuthParam value =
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
        BetaClaudeTagBundleCredentialAuthParam value =
            new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam()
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
        BetaClaudeTagBundleCredentialAuthParam value =
            new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam()
            {
                Audience = "audience",
                Issuer = "issuer",
                PrivateKey = "private_key",
                TokenEndpoint = "token_endpoint",
                JwtLifetimeSeconds = 0,
                Scope = "scope",
                Subject = "subject",
            };
        value.Validate();
    }

    [Fact]
    public void BearerSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuthParam value =
            new BetaClaudeTagBundleCredentialBearerAuthParam(
                [new() { Name = "name", Value = "value" }]
            );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuthParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BasicSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuthParam value =
            new BetaClaudeTagBundleCredentialBasicAuthParam()
            {
                Password = "password",
                Username = "username",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuthParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void GcpServiceAccountKeySerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuthParam value =
            new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam()
            {
                Key = "key",
                Scope = "scope",
                Subject = "subject",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuthParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void OAuth2JwtBearerSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleCredentialAuthParam value =
            new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam()
            {
                Audience = "audience",
                Issuer = "issuer",
                PrivateKey = "private_key",
                TokenEndpoint = "token_endpoint",
                JwtLifetimeSeconds = 0,
                Scope = "scope",
                Subject = "subject",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAuthParam>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BearerTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuthParam value =
            new BetaClaudeTagBundleCredentialBearerAuthParam(
                [new() { Name = "name", Value = "value" }]
            );
        Assert.Equal(BetaClaudeTagBundleCredentialAuthParamType.Bearer, value.Type.Value());
    }

    [Fact]
    public void BasicTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuthParam value =
            new BetaClaudeTagBundleCredentialBasicAuthParam()
            {
                Password = "password",
                Username = "username",
            };
        Assert.Equal(BetaClaudeTagBundleCredentialAuthParamType.Basic, value.Type.Value());
    }

    [Fact]
    public void GcpServiceAccountKeyTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuthParam value =
            new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam()
            {
                Key = "key",
                Scope = "scope",
                Subject = "subject",
            };
        Assert.Equal(
            BetaClaudeTagBundleCredentialAuthParamType.GcpServiceAccountKey,
            value.Type.Value()
        );
    }

    [Fact]
    public void OAuth2JwtBearerTypeWorks()
    {
        BetaClaudeTagBundleCredentialAuthParam value =
            new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam()
            {
                Audience = "audience",
                Issuer = "issuer",
                PrivateKey = "private_key",
                TokenEndpoint = "token_endpoint",
                JwtLifetimeSeconds = 0,
                Scope = "scope",
                Subject = "subject",
            };
        Assert.Equal(
            BetaClaudeTagBundleCredentialAuthParamType.OAuth2JwtBearer,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaClaudeTagBundleCredentialAuthParam value = new(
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

        ApiEnum<string, BetaClaudeTagBundleCredentialAuthParamType> expectedType =
            BetaClaudeTagBundleCredentialAuthParamType.Bearer;
        string expectedScope = "scope";
        string expectedSubject = "subject";

        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedScope, value.Scope);
        Assert.Equal(expectedSubject, value.Subject);

        BetaClaudeTagBundleCredentialAuthParam emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.Scope);
        Assert.Null(emptyValue.Subject);

        BetaClaudeTagBundleCredentialAuthParam mismatchedValue = new(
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

public class BetaClaudeTagBundleCredentialAuthParamTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaClaudeTagBundleCredentialAuthParamType.Bearer)]
    [InlineData(BetaClaudeTagBundleCredentialAuthParamType.Basic)]
    [InlineData(BetaClaudeTagBundleCredentialAuthParamType.GcpServiceAccountKey)]
    [InlineData(BetaClaudeTagBundleCredentialAuthParamType.OAuth2JwtBearer)]
    public void Validation_Works(BetaClaudeTagBundleCredentialAuthParamType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaClaudeTagBundleCredentialAuthParamType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaClaudeTagBundleCredentialAuthParamType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaClaudeTagBundleCredentialAuthParamType.Bearer, 339206884, "bearer")]
    [InlineData(BetaClaudeTagBundleCredentialAuthParamType.Basic, 81235519, "basic")]
    [InlineData(
        BetaClaudeTagBundleCredentialAuthParamType.GcpServiceAccountKey,
        2023587594,
        "gcp_service_account_key"
    )]
    [InlineData(
        BetaClaudeTagBundleCredentialAuthParamType.OAuth2JwtBearer,
        1986752107,
        "oauth2_jwt_bearer"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaClaudeTagBundleCredentialAuthParamType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaClaudeTagBundleCredentialAuthParamType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaClaudeTagBundleCredentialAuthParamType>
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
            ApiEnum<string, BetaClaudeTagBundleCredentialAuthParamType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaClaudeTagBundleCredentialAuthParamType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
