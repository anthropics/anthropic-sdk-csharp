using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class BetaClaudeTagBundleCredentialBearerAuthParamTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialBearerAuthParam
        {
            Headers = [new() { Name = "name", Value = "value" }],
        };

        List<BetaClaudeTagBundleCredentialHeaderParam> expectedHeaders =
        [
            new() { Name = "name", Value = "value" },
        ];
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
        var model = new BetaClaudeTagBundleCredentialBearerAuthParam
        {
            Headers = [new() { Name = "name", Value = "value" }],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialBearerAuthParam>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagBundleCredentialBearerAuthParam
        {
            Headers = [new() { Name = "name", Value = "value" }],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialBearerAuthParam>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaClaudeTagBundleCredentialHeaderParam> expectedHeaders =
        [
            new() { Name = "name", Value = "value" },
        ];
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
        var model = new BetaClaudeTagBundleCredentialBearerAuthParam
        {
            Headers = [new() { Name = "name", Value = "value" }],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagBundleCredentialBearerAuthParam
        {
            Headers = [new() { Name = "name", Value = "value" }],
        };

        BetaClaudeTagBundleCredentialBearerAuthParam copied = new(model);

        Assert.Equal(model, copied);
    }
}
