using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.ConnectorRequests;

namespace Anthropic.Tests.Models.Beta.Organization.ConnectorRequests;

public class ConnectorRequestDenyParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new ConnectorRequestDenyParams
        {
            DirectoryConnectorID = "directory_connector_id",
            Block = true,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedDirectoryConnectorID = "directory_connector_id";
        bool expectedBlock = true;
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedDirectoryConnectorID, parameters.DirectoryConnectorID);
        Assert.Equal(expectedBlock, parameters.Block);
        Assert.NotNull(parameters.Betas);
        Assert.Equal(expectedBetas.Count, parameters.Betas.Count);
        for (int i = 0; i < expectedBetas.Count; i++)
        {
            Assert.Equal(expectedBetas[i], parameters.Betas[i]);
        }
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new ConnectorRequestDenyParams
        {
            DirectoryConnectorID = "directory_connector_id",
        };

        Assert.Null(parameters.Block);
        Assert.False(parameters.RawBodyData.ContainsKey("block"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new ConnectorRequestDenyParams
        {
            DirectoryConnectorID = "directory_connector_id",

            // Null should be interpreted as omitted for these properties
            Block = null,
            Betas = null,
        };

        Assert.Null(parameters.Block);
        Assert.False(parameters.RawBodyData.ContainsKey("block"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new ConnectorRequestDenyParams
        {
            DirectoryConnectorID = "directory_connector_id",
            Block = true,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            Block = null,
            Betas = null,
        };

        Assert.Null(parameters.Block);
        Assert.False(parameters.RawBodyData.ContainsKey("block"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void Url_Works()
    {
        ConnectorRequestDenyParams parameters = new()
        {
            DirectoryConnectorID = "directory_connector_id",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/connector_requests/directory_connector_id/deny"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        ConnectorRequestDenyParams parameters = new()
        {
            DirectoryConnectorID = "directory_connector_id",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "my-anthropic-api-key" });

        Assert.Equal(
            ["computer-use-2024-10-22,ce-connectors-2026-09-16"],
            requestMessage.Headers.GetValues("anthropic-beta")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new ConnectorRequestDenyParams
        {
            DirectoryConnectorID = "directory_connector_id",
            Block = true,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        ConnectorRequestDenyParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
