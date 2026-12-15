using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Webhooks;

namespace Anthropic.Tests.Models.Beta.Webhooks;

public class BetaWebhookExternalKeyRecoveredEventDataTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaWebhookExternalKeyRecoveredEventData
        {
            ID = "id",
            ExternalKeyID = "external_key_id",
            OrganizationID = "organization_id",
        };

        string expectedID = "id";
        string expectedExternalKeyID = "external_key_id";
        string expectedOrganizationID = "organization_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("external_key.recovered");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedExternalKeyID, model.ExternalKeyID);
        Assert.Equal(expectedOrganizationID, model.OrganizationID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaWebhookExternalKeyRecoveredEventData
        {
            ID = "id",
            ExternalKeyID = "external_key_id",
            OrganizationID = "organization_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookExternalKeyRecoveredEventData>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaWebhookExternalKeyRecoveredEventData
        {
            ID = "id",
            ExternalKeyID = "external_key_id",
            OrganizationID = "organization_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookExternalKeyRecoveredEventData>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedExternalKeyID = "external_key_id";
        string expectedOrganizationID = "organization_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("external_key.recovered");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedExternalKeyID, deserialized.ExternalKeyID);
        Assert.Equal(expectedOrganizationID, deserialized.OrganizationID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaWebhookExternalKeyRecoveredEventData
        {
            ID = "id",
            ExternalKeyID = "external_key_id",
            OrganizationID = "organization_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaWebhookExternalKeyRecoveredEventData
        {
            ID = "id",
            ExternalKeyID = "external_key_id",
            OrganizationID = "organization_id",
        };

        BetaWebhookExternalKeyRecoveredEventData copied = new(model);

        Assert.Equal(model, copied);
    }
}
