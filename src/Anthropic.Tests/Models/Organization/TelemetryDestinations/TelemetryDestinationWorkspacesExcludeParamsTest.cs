using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationWorkspacesExcludeParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TelemetryDestinationWorkspacesExcludeParams { WorkspaceIds = ["string"] };

        JsonElement expectedType = JsonSerializer.SerializeToElement("exclude");
        List<string> expectedWorkspaceIds = ["string"];

        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.NotNull(model.WorkspaceIds);
        Assert.Equal(expectedWorkspaceIds.Count, model.WorkspaceIds.Count);
        for (int i = 0; i < expectedWorkspaceIds.Count; i++)
        {
            Assert.Equal(expectedWorkspaceIds[i], model.WorkspaceIds[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TelemetryDestinationWorkspacesExcludeParams { WorkspaceIds = ["string"] };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationWorkspacesExcludeParams>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TelemetryDestinationWorkspacesExcludeParams { WorkspaceIds = ["string"] };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationWorkspacesExcludeParams>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedType = JsonSerializer.SerializeToElement("exclude");
        List<string> expectedWorkspaceIds = ["string"];

        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.NotNull(deserialized.WorkspaceIds);
        Assert.Equal(expectedWorkspaceIds.Count, deserialized.WorkspaceIds.Count);
        for (int i = 0; i < expectedWorkspaceIds.Count; i++)
        {
            Assert.Equal(expectedWorkspaceIds[i], deserialized.WorkspaceIds[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TelemetryDestinationWorkspacesExcludeParams { WorkspaceIds = ["string"] };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TelemetryDestinationWorkspacesExcludeParams { };

        Assert.Null(model.WorkspaceIds);
        Assert.False(model.RawData.ContainsKey("workspace_ids"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TelemetryDestinationWorkspacesExcludeParams { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TelemetryDestinationWorkspacesExcludeParams
        {
            // Null should be interpreted as omitted for these properties
            WorkspaceIds = null,
        };

        Assert.Null(model.WorkspaceIds);
        Assert.False(model.RawData.ContainsKey("workspace_ids"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new TelemetryDestinationWorkspacesExcludeParams
        {
            WorkspaceIds = ["string"],
        } with
        {
            // Null should be interpreted as omitted for these properties
            WorkspaceIds = null,
        };

        Assert.Null(model.WorkspaceIds);
        Assert.False(model.RawData.ContainsKey("workspace_ids"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TelemetryDestinationWorkspacesExcludeParams
        {
            // Null should be interpreted as omitted for these properties
            WorkspaceIds = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TelemetryDestinationWorkspacesExcludeParams { WorkspaceIds = ["string"] };

        TelemetryDestinationWorkspacesExcludeParams copied = new(model);

        Assert.Equal(model, copied);
    }
}
