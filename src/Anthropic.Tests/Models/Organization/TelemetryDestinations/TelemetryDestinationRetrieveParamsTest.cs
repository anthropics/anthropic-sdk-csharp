using System;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new TelemetryDestinationRetrieveParams
        {
            DestinationID = "destination_id",
        };

        string expectedDestinationID = "destination_id";

        Assert.Equal(expectedDestinationID, parameters.DestinationID);
    }

    [Fact]
    public void Url_Works()
    {
        TelemetryDestinationRetrieveParams parameters = new() { DestinationID = "destination_id" };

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
        var parameters = new TelemetryDestinationRetrieveParams
        {
            DestinationID = "destination_id",
        };

        TelemetryDestinationRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
