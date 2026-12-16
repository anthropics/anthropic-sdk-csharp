using System;
using System.Collections.Generic;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new TelemetryDestinationListParams
        {
            Limit = 0,
            Page = "page",
            WorkspaceIds = ["string"],
        };

        int expectedLimit = 0;
        string expectedPage = "page";
        List<string> expectedWorkspaceIds = ["string"];

        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedPage, parameters.Page);
        Assert.NotNull(parameters.WorkspaceIds);
        Assert.Equal(expectedWorkspaceIds.Count, parameters.WorkspaceIds.Count);
        for (int i = 0; i < expectedWorkspaceIds.Count; i++)
        {
            Assert.Equal(expectedWorkspaceIds[i], parameters.WorkspaceIds[i]);
        }
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new TelemetryDestinationListParams { };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.WorkspaceIds);
        Assert.False(parameters.RawQueryData.ContainsKey("workspace_ids"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new TelemetryDestinationListParams
        {
            // Null should be interpreted as omitted for these properties
            Limit = null,
            Page = null,
            WorkspaceIds = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.WorkspaceIds);
        Assert.False(parameters.RawQueryData.ContainsKey("workspace_ids"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new TelemetryDestinationListParams
        {
            Limit = 0,
            Page = "page",
            WorkspaceIds = ["string"],
        } with
        {
            // Null should be interpreted as omitted for these properties
            Limit = null,
            Page = null,
            WorkspaceIds = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.WorkspaceIds);
        Assert.False(parameters.RawQueryData.ContainsKey("workspace_ids"));
    }

    [Fact]
    public void Url_Works()
    {
        TelemetryDestinationListParams parameters = new()
        {
            Limit = 0,
            Page = "page",
            WorkspaceIds = ["string"],
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/telemetry_destinations?limit=0&page=page&workspace_ids%5B%5D=string"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new TelemetryDestinationListParams
        {
            Limit = 0,
            Page = "page",
            WorkspaceIds = ["string"],
        };

        TelemetryDestinationListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
