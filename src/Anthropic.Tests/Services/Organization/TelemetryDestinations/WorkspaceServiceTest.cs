using System.Threading.Tasks;

namespace Anthropic.Tests.Services.Organization.TelemetryDestinations;

public class WorkspaceServiceTest : TestBase
{
    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Organization.TelemetryDestinations.Workspaces.List(
            "destination_id",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task Add_Works()
    {
        var telemetryDestinationWorkspace =
            await this.client.Organization.TelemetryDestinations.Workspaces.Add(
                "workspace_id",
                new() { DestinationID = "destination_id" },
                TestContext.Current.CancellationToken
            );
        telemetryDestinationWorkspace.Validate();
    }

    [Fact]
    public async Task Remove_Works()
    {
        var deletedTelemetryDestinationWorkspace =
            await this.client.Organization.TelemetryDestinations.Workspaces.Remove(
                "workspace_id",
                new() { DestinationID = "destination_id" },
                TestContext.Current.CancellationToken
            );
        deletedTelemetryDestinationWorkspace.Validate();
    }
}
