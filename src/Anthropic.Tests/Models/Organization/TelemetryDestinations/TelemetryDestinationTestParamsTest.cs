using System;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationTestParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new TelemetryDestinationTestParams { DestinationID = "destination_id" };

        string expectedDestinationID = "destination_id";

        Assert.Equal(expectedDestinationID, parameters.DestinationID);
    }

    [Fact]
    public void Url_Works()
    {
        TelemetryDestinationTestParams parameters = new() { DestinationID = "destination_id" };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/telemetry_destinations/destination_id/test"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new TelemetryDestinationTestParams { DestinationID = "destination_id" };

        TelemetryDestinationTestParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
