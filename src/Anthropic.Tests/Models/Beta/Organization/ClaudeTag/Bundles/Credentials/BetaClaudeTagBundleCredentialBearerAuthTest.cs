using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class BetaClaudeTagBundleCredentialBearerAuthTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialBearerAuth { Headers = [new("name")] };

        List<BetaClaudeTagBundleCredentialHeader> expectedHeaders = [new("name")];
        JsonElement expectedType = JsonSerializer.SerializeToElement("bearer");

        Assert.Equal(expectedHeaders.Count, model.Headers.Count);
        for (int i = 0; i < expectedHeaders.Count; i++)
        {
            Assert.Equal(expectedHeaders[i], model.Headers[i]);
        }
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialBearerAuth { Headers = [new("name")] };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialBearerAuth>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagBundleCredentialBearerAuth { Headers = [new("name")] };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialBearerAuth>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaClaudeTagBundleCredentialHeader> expectedHeaders = [new("name")];
        JsonElement expectedType = JsonSerializer.SerializeToElement("bearer");

        Assert.Equal(expectedHeaders.Count, deserialized.Headers.Count);
        for (int i = 0; i < expectedHeaders.Count; i++)
        {
            Assert.Equal(expectedHeaders[i], deserialized.Headers[i]);
        }
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialBearerAuth { Headers = [new("name")] };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagBundleCredentialBearerAuth { Headers = [new("name")] };

        BetaClaudeTagBundleCredentialBearerAuth copied = new(model);

        Assert.Equal(model, copied);
    }
}
