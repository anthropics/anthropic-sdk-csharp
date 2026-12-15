using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Webhooks;

namespace Anthropic.Tests.Models.Beta.Webhooks;

public class BetaWebhookMemoryStoreDeletedEventDataTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaWebhookMemoryStoreDeletedEventData
        {
            ID = "id",
            MemoryStoreID = "memory_store_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };

        string expectedID = "id";
        string expectedMemoryStoreID = "memory_store_id";
        string expectedOrganizationID = "organization_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("memory_store.deleted");
        string expectedWorkspaceID = "workspace_id";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedMemoryStoreID, model.MemoryStoreID);
        Assert.Equal(expectedOrganizationID, model.OrganizationID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedWorkspaceID, model.WorkspaceID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaWebhookMemoryStoreDeletedEventData
        {
            ID = "id",
            MemoryStoreID = "memory_store_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookMemoryStoreDeletedEventData>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaWebhookMemoryStoreDeletedEventData
        {
            ID = "id",
            MemoryStoreID = "memory_store_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookMemoryStoreDeletedEventData>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedMemoryStoreID = "memory_store_id";
        string expectedOrganizationID = "organization_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("memory_store.deleted");
        string expectedWorkspaceID = "workspace_id";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedMemoryStoreID, deserialized.MemoryStoreID);
        Assert.Equal(expectedOrganizationID, deserialized.OrganizationID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedWorkspaceID, deserialized.WorkspaceID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaWebhookMemoryStoreDeletedEventData
        {
            ID = "id",
            MemoryStoreID = "memory_store_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaWebhookMemoryStoreDeletedEventData
        {
            ID = "id",
            MemoryStoreID = "memory_store_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };

        BetaWebhookMemoryStoreDeletedEventData copied = new(model);

        Assert.Equal(model, copied);
    }
}
