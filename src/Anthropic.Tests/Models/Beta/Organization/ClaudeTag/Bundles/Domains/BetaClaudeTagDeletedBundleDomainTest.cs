using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

public class BetaClaudeTagDeletedBundleDomainTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagDeletedBundleDomain { BundleDomainID = "bundle_domain_id" };

        string expectedBundleDomainID = "bundle_domain_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("bundle_domain_deleted");

        Assert.Equal(expectedBundleDomainID, model.BundleDomainID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagDeletedBundleDomain { BundleDomainID = "bundle_domain_id" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagDeletedBundleDomain>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagDeletedBundleDomain { BundleDomainID = "bundle_domain_id" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagDeletedBundleDomain>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBundleDomainID = "bundle_domain_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("bundle_domain_deleted");

        Assert.Equal(expectedBundleDomainID, deserialized.BundleDomainID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagDeletedBundleDomain { BundleDomainID = "bundle_domain_id" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagDeletedBundleDomain { BundleDomainID = "bundle_domain_id" };

        BetaClaudeTagDeletedBundleDomain copied = new(model);

        Assert.Equal(model, copied);
    }
}
