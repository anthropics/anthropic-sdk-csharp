using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class BetaClaudeTagBundleCredentialMcpOAuthAuthTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialMcpOAuthAuth { };

        JsonElement expectedType = JsonSerializer.SerializeToElement("mcp_oauth");

        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialMcpOAuthAuth { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialMcpOAuthAuth>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagBundleCredentialMcpOAuthAuth { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialMcpOAuthAuth>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedType = JsonSerializer.SerializeToElement("mcp_oauth");

        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialMcpOAuthAuth { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagBundleCredentialMcpOAuthAuth { };

        BetaClaudeTagBundleCredentialMcpOAuthAuth copied = new(model);

        Assert.Equal(model, copied);
    }
}
