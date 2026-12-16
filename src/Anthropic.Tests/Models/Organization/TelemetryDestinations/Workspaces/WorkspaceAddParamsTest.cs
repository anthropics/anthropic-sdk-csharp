using System;
using Anthropic.Models.Organization.TelemetryDestinations.Workspaces;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations.Workspaces;

public class WorkspaceAddParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new WorkspaceAddParams
        {
            DestinationID = "destination_id",
            WorkspaceID = "workspace_id",
        };

        string expectedDestinationID = "destination_id";
        string expectedWorkspaceID = "workspace_id";

        Assert.Equal(expectedDestinationID, parameters.DestinationID);
        Assert.Equal(expectedWorkspaceID, parameters.WorkspaceID);
    }

    [Fact]
    public void Url_Works()
    {
        WorkspaceAddParams parameters = new()
        {
            DestinationID = "destination_id",
            WorkspaceID = "workspace_id",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/telemetry_destinations/destination_id/workspaces/workspace_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new WorkspaceAddParams
        {
            DestinationID = "destination_id",
            WorkspaceID = "workspace_id",
        };

        WorkspaceAddParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
