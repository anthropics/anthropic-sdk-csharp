using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class BetaClaudeTagBundleCredentialBasicAuthParamTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialBasicAuthParam
        {
            Password = "password",
            Username = "username",
        };

        string expectedPassword = "password";
        JsonElement expectedType = JsonSerializer.SerializeToElement("basic");
        string expectedUsername = "username";

        Assert.Equal(expectedPassword, model.Password);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUsername, model.Username);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialBasicAuthParam
        {
            Password = "password",
            Username = "username",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialBasicAuthParam>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagBundleCredentialBasicAuthParam
        {
            Password = "password",
            Username = "username",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialBasicAuthParam>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedPassword = "password";
        JsonElement expectedType = JsonSerializer.SerializeToElement("basic");
        string expectedUsername = "username";

        Assert.Equal(expectedPassword, deserialized.Password);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUsername, deserialized.Username);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialBasicAuthParam
        {
            Password = "password",
            Username = "username",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagBundleCredentialBasicAuthParam
        {
            Password = "password",
            Username = "username",
        };

        BetaClaudeTagBundleCredentialBasicAuthParam copied = new(model);

        Assert.Equal(model, copied);
    }
}
