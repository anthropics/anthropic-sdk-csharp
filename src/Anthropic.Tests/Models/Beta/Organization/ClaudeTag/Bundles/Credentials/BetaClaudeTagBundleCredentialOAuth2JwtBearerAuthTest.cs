using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth
        {
            Audience = "audience",
            Issuer = "issuer",
            JwtLifetimeSeconds = 0,
            Scope = "scope",
            Subject = "subject",
            TokenEndpoint = "token_endpoint",
        };

        string expectedAudience = "audience";
        string expectedIssuer = "issuer";
        int expectedJwtLifetimeSeconds = 0;
        string expectedScope = "scope";
        string expectedSubject = "subject";
        string expectedTokenEndpoint = "token_endpoint";
        JsonElement expectedType = JsonSerializer.SerializeToElement("oauth2_jwt_bearer");

        Assert.Equal(expectedAudience, model.Audience);
        Assert.Equal(expectedIssuer, model.Issuer);
        Assert.Equal(expectedJwtLifetimeSeconds, model.JwtLifetimeSeconds);
        Assert.Equal(expectedScope, model.Scope);
        Assert.Equal(expectedSubject, model.Subject);
        Assert.Equal(expectedTokenEndpoint, model.TokenEndpoint);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth
        {
            Audience = "audience",
            Issuer = "issuer",
            JwtLifetimeSeconds = 0,
            Scope = "scope",
            Subject = "subject",
            TokenEndpoint = "token_endpoint",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth
        {
            Audience = "audience",
            Issuer = "issuer",
            JwtLifetimeSeconds = 0,
            Scope = "scope",
            Subject = "subject",
            TokenEndpoint = "token_endpoint",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedAudience = "audience";
        string expectedIssuer = "issuer";
        int expectedJwtLifetimeSeconds = 0;
        string expectedScope = "scope";
        string expectedSubject = "subject";
        string expectedTokenEndpoint = "token_endpoint";
        JsonElement expectedType = JsonSerializer.SerializeToElement("oauth2_jwt_bearer");

        Assert.Equal(expectedAudience, deserialized.Audience);
        Assert.Equal(expectedIssuer, deserialized.Issuer);
        Assert.Equal(expectedJwtLifetimeSeconds, deserialized.JwtLifetimeSeconds);
        Assert.Equal(expectedScope, deserialized.Scope);
        Assert.Equal(expectedSubject, deserialized.Subject);
        Assert.Equal(expectedTokenEndpoint, deserialized.TokenEndpoint);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth
        {
            Audience = "audience",
            Issuer = "issuer",
            JwtLifetimeSeconds = 0,
            Scope = "scope",
            Subject = "subject",
            TokenEndpoint = "token_endpoint",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth
        {
            Audience = "audience",
            Issuer = "issuer",
            JwtLifetimeSeconds = 0,
            Scope = "scope",
            Subject = "subject",
            TokenEndpoint = "token_endpoint",
        };

        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuth copied = new(model);

        Assert.Equal(model, copied);
    }
}
