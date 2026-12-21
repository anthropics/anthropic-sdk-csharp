using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdateTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate
        {
            Audience = "audience",
            Issuer = "issuer",
            JwtLifetimeSeconds = 0,
            PrivateKey = "private_key",
            Scope = "scope",
            Subject = "subject",
            TokenEndpoint = "token_endpoint",
        };

        JsonElement expectedType = JsonSerializer.SerializeToElement("oauth2_jwt_bearer");
        string expectedAudience = "audience";
        string expectedIssuer = "issuer";
        int expectedJwtLifetimeSeconds = 0;
        string expectedPrivateKey = "private_key";
        string expectedScope = "scope";
        string expectedSubject = "subject";
        string expectedTokenEndpoint = "token_endpoint";

        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedAudience, model.Audience);
        Assert.Equal(expectedIssuer, model.Issuer);
        Assert.Equal(expectedJwtLifetimeSeconds, model.JwtLifetimeSeconds);
        Assert.Equal(expectedPrivateKey, model.PrivateKey);
        Assert.Equal(expectedScope, model.Scope);
        Assert.Equal(expectedSubject, model.Subject);
        Assert.Equal(expectedTokenEndpoint, model.TokenEndpoint);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate
        {
            Audience = "audience",
            Issuer = "issuer",
            JwtLifetimeSeconds = 0,
            PrivateKey = "private_key",
            Scope = "scope",
            Subject = "subject",
            TokenEndpoint = "token_endpoint",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate
        {
            Audience = "audience",
            Issuer = "issuer",
            JwtLifetimeSeconds = 0,
            PrivateKey = "private_key",
            Scope = "scope",
            Subject = "subject",
            TokenEndpoint = "token_endpoint",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        JsonElement expectedType = JsonSerializer.SerializeToElement("oauth2_jwt_bearer");
        string expectedAudience = "audience";
        string expectedIssuer = "issuer";
        int expectedJwtLifetimeSeconds = 0;
        string expectedPrivateKey = "private_key";
        string expectedScope = "scope";
        string expectedSubject = "subject";
        string expectedTokenEndpoint = "token_endpoint";

        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedAudience, deserialized.Audience);
        Assert.Equal(expectedIssuer, deserialized.Issuer);
        Assert.Equal(expectedJwtLifetimeSeconds, deserialized.JwtLifetimeSeconds);
        Assert.Equal(expectedPrivateKey, deserialized.PrivateKey);
        Assert.Equal(expectedScope, deserialized.Scope);
        Assert.Equal(expectedSubject, deserialized.Subject);
        Assert.Equal(expectedTokenEndpoint, deserialized.TokenEndpoint);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate
        {
            Audience = "audience",
            Issuer = "issuer",
            JwtLifetimeSeconds = 0,
            PrivateKey = "private_key",
            Scope = "scope",
            Subject = "subject",
            TokenEndpoint = "token_endpoint",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate
        {
            JwtLifetimeSeconds = 0,
            Scope = "scope",
            Subject = "subject",
        };

        Assert.Null(model.Audience);
        Assert.False(model.RawData.ContainsKey("audience"));
        Assert.Null(model.Issuer);
        Assert.False(model.RawData.ContainsKey("issuer"));
        Assert.Null(model.PrivateKey);
        Assert.False(model.RawData.ContainsKey("private_key"));
        Assert.Null(model.TokenEndpoint);
        Assert.False(model.RawData.ContainsKey("token_endpoint"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate
        {
            JwtLifetimeSeconds = 0,
            Scope = "scope",
            Subject = "subject",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate
        {
            JwtLifetimeSeconds = 0,
            Scope = "scope",
            Subject = "subject",

            // Null should be interpreted as omitted for these properties
            Audience = null,
            Issuer = null,
            PrivateKey = null,
            TokenEndpoint = null,
        };

        Assert.Null(model.Audience);
        Assert.False(model.RawData.ContainsKey("audience"));
        Assert.Null(model.Issuer);
        Assert.False(model.RawData.ContainsKey("issuer"));
        Assert.Null(model.PrivateKey);
        Assert.False(model.RawData.ContainsKey("private_key"));
        Assert.Null(model.TokenEndpoint);
        Assert.False(model.RawData.ContainsKey("token_endpoint"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate
        {
            Audience = "audience",
            Issuer = "issuer",
            JwtLifetimeSeconds = 0,
            PrivateKey = "private_key",
            Scope = "scope",
            Subject = "subject",
            TokenEndpoint = "token_endpoint",
        } with
        {
            // Null should be interpreted as omitted for these properties
            Audience = null,
            Issuer = null,
            PrivateKey = null,
            TokenEndpoint = null,
        };

        Assert.Null(model.Audience);
        Assert.False(model.RawData.ContainsKey("audience"));
        Assert.Null(model.Issuer);
        Assert.False(model.RawData.ContainsKey("issuer"));
        Assert.Null(model.PrivateKey);
        Assert.False(model.RawData.ContainsKey("private_key"));
        Assert.Null(model.TokenEndpoint);
        Assert.False(model.RawData.ContainsKey("token_endpoint"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate
        {
            JwtLifetimeSeconds = 0,
            Scope = "scope",
            Subject = "subject",

            // Null should be interpreted as omitted for these properties
            Audience = null,
            Issuer = null,
            PrivateKey = null,
            TokenEndpoint = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate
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
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate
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
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate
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
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate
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
        var model = new BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate
        {
            Audience = "audience",
            Issuer = "issuer",
            JwtLifetimeSeconds = 0,
            PrivateKey = "private_key",
            Scope = "scope",
            Subject = "subject",
            TokenEndpoint = "token_endpoint",
        };

        BetaClaudeTagBundleCredentialOAuth2JwtBearerAuthUpdate copied = new(model);

        Assert.Equal(model, copied);
    }
}
