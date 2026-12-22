using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class BetaClaudeTagDeletedBundleCredentialTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagDeletedBundleCredential
        {
            BundleCredentialID = "bundle_credential_id",
        };

        string expectedBundleCredentialID = "bundle_credential_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("bundle_credential_deleted");

        Assert.Equal(expectedBundleCredentialID, model.BundleCredentialID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagDeletedBundleCredential
        {
            BundleCredentialID = "bundle_credential_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagDeletedBundleCredential>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagDeletedBundleCredential
        {
            BundleCredentialID = "bundle_credential_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagDeletedBundleCredential>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBundleCredentialID = "bundle_credential_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("bundle_credential_deleted");

        Assert.Equal(expectedBundleCredentialID, deserialized.BundleCredentialID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagDeletedBundleCredential
        {
            BundleCredentialID = "bundle_credential_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagDeletedBundleCredential
        {
            BundleCredentialID = "bundle_credential_id",
        };

        BetaClaudeTagDeletedBundleCredential copied = new(model);

        Assert.Equal(model, copied);
    }
}
