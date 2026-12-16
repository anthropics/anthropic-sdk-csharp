using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TelemetryDestination
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DeliveryHealth = new(
                new TelemetryDestinationSignalDeliveryHealth()
                {
                    LastError = "last_error",
                    LastErrorAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    LastSuccessAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                }
            ),
            DisplayName = "display_name",
            EndpointUrl = "endpoint_url",
            HeaderNames = ["string"],
            State = new TelemetryDestinationStateEnabled(),
            Traces = new()
            {
                ContentMode = TelemetryDestinationContentMode.MetadataOnly,
                Enabled = true,
                EndpointUrl = "endpoint_url",
                MaxContentBytes = 0,
            },
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Workspaces = new TelemetryDestinationWorkspacesAll(),
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        TelemetryDestinationDeliveryHealth expectedDeliveryHealth = new(
            new TelemetryDestinationSignalDeliveryHealth()
            {
                LastError = "last_error",
                LastErrorAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LastSuccessAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            }
        );
        string expectedDisplayName = "display_name";
        string expectedEndpointUrl = "endpoint_url";
        List<string> expectedHeaderNames = ["string"];
        TelemetryDestinationState expectedState = new TelemetryDestinationStateEnabled();
        TelemetryDestinationTraces expectedTraces = new()
        {
            ContentMode = TelemetryDestinationContentMode.MetadataOnly,
            Enabled = true,
            EndpointUrl = "endpoint_url",
            MaxContentBytes = 0,
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("telemetry_destination");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        TelemetryDestinationWorkspaces expectedWorkspaces = new TelemetryDestinationWorkspacesAll();

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedDeliveryHealth, model.DeliveryHealth);
        Assert.Equal(expectedDisplayName, model.DisplayName);
        Assert.Equal(expectedEndpointUrl, model.EndpointUrl);
        Assert.Equal(expectedHeaderNames.Count, model.HeaderNames.Count);
        for (int i = 0; i < expectedHeaderNames.Count; i++)
        {
            Assert.Equal(expectedHeaderNames[i], model.HeaderNames[i]);
        }
        Assert.Equal(expectedState, model.State);
        Assert.Equal(expectedTraces, model.Traces);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedWorkspaces, model.Workspaces);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TelemetryDestination
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DeliveryHealth = new(
                new TelemetryDestinationSignalDeliveryHealth()
                {
                    LastError = "last_error",
                    LastErrorAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    LastSuccessAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                }
            ),
            DisplayName = "display_name",
            EndpointUrl = "endpoint_url",
            HeaderNames = ["string"],
            State = new TelemetryDestinationStateEnabled(),
            Traces = new()
            {
                ContentMode = TelemetryDestinationContentMode.MetadataOnly,
                Enabled = true,
                EndpointUrl = "endpoint_url",
                MaxContentBytes = 0,
            },
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Workspaces = new TelemetryDestinationWorkspacesAll(),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestination>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TelemetryDestination
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DeliveryHealth = new(
                new TelemetryDestinationSignalDeliveryHealth()
                {
                    LastError = "last_error",
                    LastErrorAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    LastSuccessAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                }
            ),
            DisplayName = "display_name",
            EndpointUrl = "endpoint_url",
            HeaderNames = ["string"],
            State = new TelemetryDestinationStateEnabled(),
            Traces = new()
            {
                ContentMode = TelemetryDestinationContentMode.MetadataOnly,
                Enabled = true,
                EndpointUrl = "endpoint_url",
                MaxContentBytes = 0,
            },
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Workspaces = new TelemetryDestinationWorkspacesAll(),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestination>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        TelemetryDestinationDeliveryHealth expectedDeliveryHealth = new(
            new TelemetryDestinationSignalDeliveryHealth()
            {
                LastError = "last_error",
                LastErrorAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LastSuccessAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            }
        );
        string expectedDisplayName = "display_name";
        string expectedEndpointUrl = "endpoint_url";
        List<string> expectedHeaderNames = ["string"];
        TelemetryDestinationState expectedState = new TelemetryDestinationStateEnabled();
        TelemetryDestinationTraces expectedTraces = new()
        {
            ContentMode = TelemetryDestinationContentMode.MetadataOnly,
            Enabled = true,
            EndpointUrl = "endpoint_url",
            MaxContentBytes = 0,
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("telemetry_destination");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        TelemetryDestinationWorkspaces expectedWorkspaces = new TelemetryDestinationWorkspacesAll();

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedDeliveryHealth, deserialized.DeliveryHealth);
        Assert.Equal(expectedDisplayName, deserialized.DisplayName);
        Assert.Equal(expectedEndpointUrl, deserialized.EndpointUrl);
        Assert.Equal(expectedHeaderNames.Count, deserialized.HeaderNames.Count);
        for (int i = 0; i < expectedHeaderNames.Count; i++)
        {
            Assert.Equal(expectedHeaderNames[i], deserialized.HeaderNames[i]);
        }
        Assert.Equal(expectedState, deserialized.State);
        Assert.Equal(expectedTraces, deserialized.Traces);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedWorkspaces, deserialized.Workspaces);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TelemetryDestination
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DeliveryHealth = new(
                new TelemetryDestinationSignalDeliveryHealth()
                {
                    LastError = "last_error",
                    LastErrorAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    LastSuccessAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                }
            ),
            DisplayName = "display_name",
            EndpointUrl = "endpoint_url",
            HeaderNames = ["string"],
            State = new TelemetryDestinationStateEnabled(),
            Traces = new()
            {
                ContentMode = TelemetryDestinationContentMode.MetadataOnly,
                Enabled = true,
                EndpointUrl = "endpoint_url",
                MaxContentBytes = 0,
            },
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Workspaces = new TelemetryDestinationWorkspacesAll(),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TelemetryDestination
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DeliveryHealth = new(
                new TelemetryDestinationSignalDeliveryHealth()
                {
                    LastError = "last_error",
                    LastErrorAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    LastSuccessAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                }
            ),
            DisplayName = "display_name",
            EndpointUrl = "endpoint_url",
            HeaderNames = ["string"],
            State = new TelemetryDestinationStateEnabled(),
            Traces = new()
            {
                ContentMode = TelemetryDestinationContentMode.MetadataOnly,
                Enabled = true,
                EndpointUrl = "endpoint_url",
                MaxContentBytes = 0,
            },
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Workspaces = new TelemetryDestinationWorkspacesAll(),
        };

        TelemetryDestination copied = new(model);

        Assert.Equal(model, copied);
    }
}
