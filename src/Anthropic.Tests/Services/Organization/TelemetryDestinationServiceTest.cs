using System.Threading.Tasks;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Services.Organization;

public class TelemetryDestinationServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var telemetryDestination = await this.client.Organization.TelemetryDestinations.Create(
            new()
            {
                EndpointUrl = "https://gateway.example.com",
                Workspaces = new TelemetryDestinationWorkspacesAllParams(),
            },
            TestContext.Current.CancellationToken
        );
        telemetryDestination.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var telemetryDestination = await this.client.Organization.TelemetryDestinations.Retrieve(
            "destination_id",
            new(),
            TestContext.Current.CancellationToken
        );
        telemetryDestination.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var telemetryDestination = await this.client.Organization.TelemetryDestinations.Update(
            "destination_id",
            new(),
            TestContext.Current.CancellationToken
        );
        telemetryDestination.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Organization.TelemetryDestinations.List(
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task Delete_Works()
    {
        var deletedTelemetryDestination =
            await this.client.Organization.TelemetryDestinations.Delete(
                "destination_id",
                new(),
                TestContext.Current.CancellationToken
            );
        deletedTelemetryDestination.Validate();
    }

    [Fact]
    public async Task Test_Works()
    {
        var telemetryDestinationTestResponse =
            await this.client.Organization.TelemetryDestinations.Test(
                "destination_id",
                new(),
                TestContext.Current.CancellationToken
            );
        telemetryDestinationTestResponse.Validate();
    }
}
