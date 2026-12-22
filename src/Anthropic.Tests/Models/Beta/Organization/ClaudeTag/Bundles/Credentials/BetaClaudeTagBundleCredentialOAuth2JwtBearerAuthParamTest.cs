using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParamTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam
        {
            Audience = "audience",
            Issuer = "issuer",
            PrivateKey = "private_key",
            TokenEndpoint = "token_endpoint",
            JwtLifetimeSeconds = 0,
            Scope = "scope",
            Subject = "subject",
        };

        string expectedAudience = "audience";
        string expectedIssuer = "issuer";
        string expectedPrivateKey = "private_key";
        string expectedTokenEndpoint = "token_endpoint";
        JsonElement expectedType = JsonSerializer.SerializeToElement("oauth2_jwt_bearer");
        int expectedJwtLifetimeSeconds = 0;
        string expectedScope = "scope";
        string expectedSubject = "subject";

        Assert.Equal(expectedAudience, model.Audience);
        Assert.Equal(expectedIssuer, model.Issuer);
        Assert.Equal(expectedPrivateKey, model.PrivateKey);
        Assert.Equal(expectedTokenEndpoint, model.TokenEndpoint);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedJwtLifetimeSeconds, model.JwtLifetimeSeconds);
        Assert.Equal(expectedScope, model.Scope);
        Assert.Equal(expectedSubject, model.Subject);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam
        {
            Audience = "audience",
            Issuer = "issuer",
            PrivateKey = "private_key",
            TokenEndpoint = "token_endpoint",
            JwtLifetimeSeconds = 0,
            Scope = "scope",
            Subject = "subject",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam
        {
            Audience = "audience",
            Issuer = "issuer",
            PrivateKey = "private_key",
            TokenEndpoint = "token_endpoint",
            JwtLifetimeSeconds = 0,
            Scope = "scope",
            Subject = "subject",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedAudience = "audience";
        string expectedIssuer = "issuer";
        string expectedPrivateKey = "private_key";
        string expectedTokenEndpoint = "token_endpoint";
        JsonElement expectedType = JsonSerializer.SerializeToElement("oauth2_jwt_bearer");
        int expectedJwtLifetimeSeconds = 0;
        string expectedScope = "scope";
        string expectedSubject = "subject";

        Assert.Equal(expectedAudience, deserialized.Audience);
        Assert.Equal(expectedIssuer, deserialized.Issuer);
        Assert.Equal(expectedPrivateKey, deserialized.PrivateKey);
        Assert.Equal(expectedTokenEndpoint, deserialized.TokenEndpoint);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedJwtLifetimeSeconds, deserialized.JwtLifetimeSeconds);
        Assert.Equal(expectedScope, deserialized.Scope);
        Assert.Equal(expectedSubject, deserialized.Subject);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam
        {
            Audience = "audience",
            Issuer = "issuer",
            PrivateKey = "private_key",
            TokenEndpoint = "token_endpoint",
            JwtLifetimeSeconds = 0,
            Scope = "scope",
            Subject = "subject",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam
        {
            Audience = "audience",
            Issuer = "issuer",
            PrivateKey = "private_key",
            TokenEndpoint = "token_endpoint",
        };

        Assert.Null(model.JwtLifetimeSeconds);
        Assert.False(model.RawData.ContainsKey("jwt_lifetime_seconds"));
        Assert.Null(model.Scope);
        Assert.False(model.RawData.ContainsKey("scope"));
        Assert.Null(model.Subject);
        Assert.False(model.RawData.ContainsKey("subject"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam
        {
            Audience = "audience",
            Issuer = "issuer",
            PrivateKey = "private_key",
            TokenEndpoint = "token_endpoint",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam
        {
            Audience = "audience",
            Issuer = "issuer",
            PrivateKey = "private_key",
            TokenEndpoint = "token_endpoint",

            JwtLifetimeSeconds = null,
            Scope = null,
            Subject = null,
        };

        Assert.Null(model.JwtLifetimeSeconds);
        Assert.True(model.RawData.ContainsKey("jwt_lifetime_seconds"));
        Assert.Null(model.Scope);
        Assert.True(model.RawData.ContainsKey("scope"));
        Assert.Null(model.Subject);
        Assert.True(model.RawData.ContainsKey("subject"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam
        {
            Audience = "audience",
            Issuer = "issuer",
            PrivateKey = "private_key",
            TokenEndpoint = "token_endpoint",

            JwtLifetimeSeconds = null,
            Scope = null,
            Subject = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam
        {
            Audience = "audience",
            Issuer = "issuer",
            PrivateKey = "private_key",
            TokenEndpoint = "token_endpoint",
            JwtLifetimeSeconds = 0,
            Scope = "scope",
            Subject = "subject",
        };

        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthParam copied = new(model);

        Assert.Equal(model, copied);
    }
}
