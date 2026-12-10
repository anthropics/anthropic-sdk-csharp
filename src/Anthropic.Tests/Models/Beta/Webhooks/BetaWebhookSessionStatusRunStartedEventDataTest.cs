using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Webhooks;

namespace Anthropic.Tests.Models.Beta.Webhooks;

public class BetaWebhookSessionStatusRunStartedEventDataTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaWebhookSessionStatusRunStartedEventData
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };

        string expectedID = "id";
        string expectedOrganizationID = "organization_id";
        string expectedSessionID = "session_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("session.status_run_started");
        string expectedWorkspaceID = "workspace_id";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedOrganizationID, model.OrganizationID);
        Assert.Equal(expectedSessionID, model.SessionID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedWorkspaceID, model.WorkspaceID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaWebhookSessionStatusRunStartedEventData
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookSessionStatusRunStartedEventData>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaWebhookSessionStatusRunStartedEventData
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookSessionStatusRunStartedEventData>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedOrganizationID = "organization_id";
        string expectedSessionID = "session_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("session.status_run_started");
        string expectedWorkspaceID = "workspace_id";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedOrganizationID, deserialized.OrganizationID);
        Assert.Equal(expectedSessionID, deserialized.SessionID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedWorkspaceID, deserialized.WorkspaceID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaWebhookSessionStatusRunStartedEventData
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaWebhookSessionStatusRunStartedEventData
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };

        BetaWebhookSessionStatusRunStartedEventData copied = new(model);

        Assert.Equal(model, copied);
    }
}
