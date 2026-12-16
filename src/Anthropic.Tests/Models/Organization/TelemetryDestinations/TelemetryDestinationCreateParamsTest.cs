using System;
using System.Collections.Generic;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new TelemetryDestinationCreateParams
        {
            EndpointUrl = "https://gateway.example.com",
            Workspaces = new TelemetryDestinationWorkspacesAllParams(),
            DisplayName = "display_name",
            Headers = new Dictionary<string, string>() { { "foo", "string" } },
            Traces = new()
            {
                ContentMode = TelemetryDestinationContentMode.MetadataOnly,
                Enabled = true,
                EndpointUrl = "endpoint_url",
                MaxContentBytes = 0,
            },
        };

        string expectedEndpointUrl = "https://gateway.example.com";
        TelemetryDestinationWorkspacesParams expectedWorkspaces =
            new TelemetryDestinationWorkspacesAllParams();
        string expectedDisplayName = "display_name";
        Dictionary<string, string> expectedHeaders = new() { { "foo", "string" } };
        TelemetryDestinationTracesParams expectedTraces = new()
        {
            ContentMode = TelemetryDestinationContentMode.MetadataOnly,
            Enabled = true,
            EndpointUrl = "endpoint_url",
            MaxContentBytes = 0,
        };

        Assert.Equal(expectedEndpointUrl, parameters.EndpointUrl);
        Assert.Equal(expectedWorkspaces, parameters.Workspaces);
        Assert.Equal(expectedDisplayName, parameters.DisplayName);
        Assert.NotNull(parameters.Headers);
        Assert.Equal(expectedHeaders.Count, parameters.Headers.Count);
        foreach (var item in expectedHeaders)
        {
            Assert.True(parameters.Headers.TryGetValue(item.Key, out var value));

            Assert.Equal(item.Value, value);
        }
        Assert.Equal(expectedTraces, parameters.Traces);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new TelemetryDestinationCreateParams
        {
            EndpointUrl = "https://gateway.example.com",
            Workspaces = new TelemetryDestinationWorkspacesAllParams(),
            DisplayName = "display_name",
            Traces = new()
            {
                ContentMode = TelemetryDestinationContentMode.MetadataOnly,
                Enabled = true,
                EndpointUrl = "endpoint_url",
                MaxContentBytes = 0,
            },
        };

        Assert.Null(parameters.Headers);
        Assert.False(parameters.RawBodyData.ContainsKey("headers"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new TelemetryDestinationCreateParams
        {
            EndpointUrl = "https://gateway.example.com",
            Workspaces = new TelemetryDestinationWorkspacesAllParams(),
            DisplayName = "display_name",
            Traces = new()
            {
                ContentMode = TelemetryDestinationContentMode.MetadataOnly,
                Enabled = true,
                EndpointUrl = "endpoint_url",
                MaxContentBytes = 0,
            },

            // Null should be interpreted as omitted for these properties
            Headers = null,
        };

        Assert.Null(parameters.Headers);
        Assert.False(parameters.RawBodyData.ContainsKey("headers"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new TelemetryDestinationCreateParams
        {
            EndpointUrl = "https://gateway.example.com",
            Workspaces = new TelemetryDestinationWorkspacesAllParams(),
            DisplayName = "display_name",
            Headers = new Dictionary<string, string>() { { "foo", "string" } },
            Traces = new()
            {
                ContentMode = TelemetryDestinationContentMode.MetadataOnly,
                Enabled = true,
                EndpointUrl = "endpoint_url",
                MaxContentBytes = 0,
            },
        } with
        {
            // Null should be interpreted as omitted for these properties
            Headers = null,
        };

        Assert.Null(parameters.Headers);
        Assert.False(parameters.RawBodyData.ContainsKey("headers"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new TelemetryDestinationCreateParams
        {
            EndpointUrl = "https://gateway.example.com",
            Workspaces = new TelemetryDestinationWorkspacesAllParams(),
            Headers = new Dictionary<string, string>() { { "foo", "string" } },
        };

        Assert.Null(parameters.DisplayName);
        Assert.False(parameters.RawBodyData.ContainsKey("display_name"));
        Assert.Null(parameters.Traces);
        Assert.False(parameters.RawBodyData.ContainsKey("traces"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new TelemetryDestinationCreateParams
        {
            EndpointUrl = "https://gateway.example.com",
            Workspaces = new TelemetryDestinationWorkspacesAllParams(),
            Headers = new Dictionary<string, string>() { { "foo", "string" } },

            DisplayName = null,
            Traces = null,
        };

        Assert.Null(parameters.DisplayName);
        Assert.True(parameters.RawBodyData.ContainsKey("display_name"));
        Assert.Null(parameters.Traces);
        Assert.True(parameters.RawBodyData.ContainsKey("traces"));
    }

    [Fact]
    public void Url_Works()
    {
        TelemetryDestinationCreateParams parameters = new()
        {
            EndpointUrl = "https://gateway.example.com",
            Workspaces = new TelemetryDestinationWorkspacesAllParams(),
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.anthropic.com/v1/organizations/telemetry_destinations"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new TelemetryDestinationCreateParams
        {
            EndpointUrl = "https://gateway.example.com",
            Workspaces = new TelemetryDestinationWorkspacesAllParams(),
            DisplayName = "display_name",
            Headers = new Dictionary<string, string>() { { "foo", "string" } },
            Traces = new()
            {
                ContentMode = TelemetryDestinationContentMode.MetadataOnly,
                Enabled = true,
                EndpointUrl = "endpoint_url",
                MaxContentBytes = 0,
            },
        };

        TelemetryDestinationCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
