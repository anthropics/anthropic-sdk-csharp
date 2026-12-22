using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class BetaClaudeTagBundleCredentialAwsSigV4AuthTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialAwsSigV4Auth { };

        JsonElement expectedType = JsonSerializer.SerializeToElement("aws_sigv4");

        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialAwsSigV4Auth { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAwsSigV4Auth>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagBundleCredentialAwsSigV4Auth { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialAwsSigV4Auth>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedType = JsonSerializer.SerializeToElement("aws_sigv4");

        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialAwsSigV4Auth { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagBundleCredentialAwsSigV4Auth { };

        BetaClaudeTagBundleCredentialAwsSigV4Auth copied = new(model);

        Assert.Equal(model, copied);
    }
}
