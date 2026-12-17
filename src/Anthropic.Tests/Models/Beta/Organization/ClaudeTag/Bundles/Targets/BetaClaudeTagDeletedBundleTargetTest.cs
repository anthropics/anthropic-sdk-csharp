using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Targets;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Targets;

public class BetaClaudeTagDeletedBundleTargetTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagDeletedBundleTarget
        {
            ID = "id",
            BundleTargetID = "bundle_target_id",
        };

        string expectedID = "id";
        string expectedBundleTargetID = "bundle_target_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("bundle_target_deleted");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedBundleTargetID, model.BundleTargetID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagDeletedBundleTarget
        {
            ID = "id",
            BundleTargetID = "bundle_target_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagDeletedBundleTarget>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagDeletedBundleTarget
        {
            ID = "id",
            BundleTargetID = "bundle_target_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagDeletedBundleTarget>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedBundleTargetID = "bundle_target_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("bundle_target_deleted");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedBundleTargetID, deserialized.BundleTargetID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagDeletedBundleTarget
        {
            ID = "id",
            BundleTargetID = "bundle_target_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagDeletedBundleTarget
        {
            ID = "id",
            BundleTargetID = "bundle_target_id",
        };

        BetaClaudeTagDeletedBundleTarget copied = new(model);

        Assert.Equal(model, copied);
    }
}
