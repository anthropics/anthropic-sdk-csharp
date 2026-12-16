using System;
using System.Collections.Generic;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new TelemetryDestinationUpdateParams
        {
            DestinationID = "destination_id",
            DisplayName = "display_name",
            EndpointUrl = "endpoint_url",
            Headers = new Dictionary<string, string?>() { { "foo", "string" } },
            State = new TelemetryDestinationStateEnabledParams(),
            Traces = new()
            {
                ContentMode = TelemetryDestinationContentMode.MetadataOnly,
                Enabled = true,
                EndpointUrl = "endpoint_url",
                MaxContentBytes = 0,
            },
            Workspaces = new TelemetryDestinationWorkspacesAllParams(),
        };

        string expectedDestinationID = "destination_id";
        string expectedDisplayName = "display_name";
        string expectedEndpointUrl = "endpoint_url";
        Dictionary<string, string?> expectedHeaders = new() { { "foo", "string" } };
        TelemetryDestinationStateParams expectedState =
            new TelemetryDestinationStateEnabledParams();
        TelemetryDestinationTracesParams expectedTraces = new()
        {
            ContentMode = TelemetryDestinationContentMode.MetadataOnly,
            Enabled = true,
            EndpointUrl = "endpoint_url",
            MaxContentBytes = 0,
        };
        TelemetryDestinationWorkspacesParams expectedWorkspaces =
            new TelemetryDestinationWorkspacesAllParams();

        Assert.Equal(expectedDestinationID, parameters.DestinationID);
        Assert.Equal(expectedDisplayName, parameters.DisplayName);
        Assert.Equal(expectedEndpointUrl, parameters.EndpointUrl);
        Assert.NotNull(parameters.Headers);
        Assert.Equal(expectedHeaders.Count, parameters.Headers.Count);
        foreach (var item in expectedHeaders)
        {
            Assert.True(parameters.Headers.TryGetValue(item.Key, out var value));

            Assert.Equal(item.Value, value);
        }
        Assert.Equal(expectedState, parameters.State);
        Assert.Equal(expectedTraces, parameters.Traces);
        Assert.Equal(expectedWorkspaces, parameters.Workspaces);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new TelemetryDestinationUpdateParams
        {
            DestinationID = "destination_id",
            DisplayName = "display_name",
            Headers = new Dictionary<string, string?>() { { "foo", "string" } },
            Traces = new()
            {
                ContentMode = TelemetryDestinationContentMode.MetadataOnly,
                Enabled = true,
                EndpointUrl = "endpoint_url",
                MaxContentBytes = 0,
            },
        };

        Assert.Null(parameters.EndpointUrl);
        Assert.False(parameters.RawBodyData.ContainsKey("endpoint_url"));
        Assert.Null(parameters.State);
        Assert.False(parameters.RawBodyData.ContainsKey("state"));
        Assert.Null(parameters.Workspaces);
        Assert.False(parameters.RawBodyData.ContainsKey("workspaces"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new TelemetryDestinationUpdateParams
        {
            DestinationID = "destination_id",
            DisplayName = "display_name",
            Headers = new Dictionary<string, string?>() { { "foo", "string" } },
            Traces = new()
            {
                ContentMode = TelemetryDestinationContentMode.MetadataOnly,
                Enabled = true,
                EndpointUrl = "endpoint_url",
                MaxContentBytes = 0,
            },

            // Null should be interpreted as omitted for these properties
            EndpointUrl = null,
            State = null,
            Workspaces = null,
        };

        Assert.Null(parameters.EndpointUrl);
        Assert.False(parameters.RawBodyData.ContainsKey("endpoint_url"));
        Assert.Null(parameters.State);
        Assert.False(parameters.RawBodyData.ContainsKey("state"));
        Assert.Null(parameters.Workspaces);
        Assert.False(parameters.RawBodyData.ContainsKey("workspaces"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new TelemetryDestinationUpdateParams
        {
            DestinationID = "destination_id",
            DisplayName = "display_name",
            EndpointUrl = "endpoint_url",
            Headers = new Dictionary<string, string?>() { { "foo", "string" } },
            State = new TelemetryDestinationStateEnabledParams(),
            Traces = new()
            {
                ContentMode = TelemetryDestinationContentMode.MetadataOnly,
                Enabled = true,
                EndpointUrl = "endpoint_url",
                MaxContentBytes = 0,
            },
            Workspaces = new TelemetryDestinationWorkspacesAllParams(),
        } with
        {
            // Null should be interpreted as omitted for these properties
            EndpointUrl = null,
            State = null,
            Workspaces = null,
        };

        Assert.Null(parameters.EndpointUrl);
        Assert.False(parameters.RawBodyData.ContainsKey("endpoint_url"));
        Assert.Null(parameters.State);
        Assert.False(parameters.RawBodyData.ContainsKey("state"));
        Assert.Null(parameters.Workspaces);
        Assert.False(parameters.RawBodyData.ContainsKey("workspaces"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new TelemetryDestinationUpdateParams
        {
            DestinationID = "destination_id",
            EndpointUrl = "endpoint_url",
            State = new TelemetryDestinationStateEnabledParams(),
            Workspaces = new TelemetryDestinationWorkspacesAllParams(),
        };

        Assert.Null(parameters.DisplayName);
        Assert.False(parameters.RawBodyData.ContainsKey("display_name"));
        Assert.Null(parameters.Headers);
        Assert.False(parameters.RawBodyData.ContainsKey("headers"));
        Assert.Null(parameters.Traces);
        Assert.False(parameters.RawBodyData.ContainsKey("traces"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new TelemetryDestinationUpdateParams
        {
            DestinationID = "destination_id",
            EndpointUrl = "endpoint_url",
            State = new TelemetryDestinationStateEnabledParams(),
            Workspaces = new TelemetryDestinationWorkspacesAllParams(),

            DisplayName = null,
            Headers = null,
            Traces = null,
        };

        Assert.Null(parameters.DisplayName);
        Assert.True(parameters.RawBodyData.ContainsKey("display_name"));
        Assert.Null(parameters.Headers);
        Assert.True(parameters.RawBodyData.ContainsKey("headers"));
        Assert.Null(parameters.Traces);
        Assert.True(parameters.RawBodyData.ContainsKey("traces"));
    }

    [Fact]
    public void Url_Works()
    {
        TelemetryDestinationUpdateParams parameters = new() { DestinationID = "destination_id" };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/telemetry_destinations/destination_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new TelemetryDestinationUpdateParams
        {
            DestinationID = "destination_id",
            DisplayName = "display_name",
            EndpointUrl = "endpoint_url",
            Headers = new Dictionary<string, string?>() { { "foo", "string" } },
            State = new TelemetryDestinationStateEnabledParams(),
            Traces = new()
            {
                ContentMode = TelemetryDestinationContentMode.MetadataOnly,
                Enabled = true,
                EndpointUrl = "endpoint_url",
                MaxContentBytes = 0,
            },
            Workspaces = new TelemetryDestinationWorkspacesAllParams(),
        };

        TelemetryDestinationUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
