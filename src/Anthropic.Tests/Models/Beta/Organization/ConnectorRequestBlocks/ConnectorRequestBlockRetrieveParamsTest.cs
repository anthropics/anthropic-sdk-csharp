using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;

namespace Anthropic.Tests.Models.Beta.Organization.ConnectorRequestBlocks;

public class ConnectorRequestBlockRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new ConnectorRequestBlockRetrieveParams
        {
            DirectoryConnectorID = "directory_connector_id",
            OrganizationID = "organization_id",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedDirectoryConnectorID = "directory_connector_id";
        string expectedOrganizationID = "organization_id";
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedDirectoryConnectorID, parameters.DirectoryConnectorID);
        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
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
        var parameters = new ConnectorRequestBlockRetrieveParams
        {
            DirectoryConnectorID = "directory_connector_id",
            OrganizationID = "organization_id",
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new ConnectorRequestBlockRetrieveParams
        {
            DirectoryConnectorID = "directory_connector_id",
            OrganizationID = "organization_id",

            // Null should be interpreted as omitted for these properties
            Betas = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new ConnectorRequestBlockRetrieveParams
        {
            DirectoryConnectorID = "directory_connector_id",
            OrganizationID = "organization_id",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            Betas = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new ConnectorRequestBlockRetrieveParams
        {
            DirectoryConnectorID = "directory_connector_id",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        Assert.Null(parameters.OrganizationID);
        Assert.False(parameters.RawQueryData.ContainsKey("organization_id"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new ConnectorRequestBlockRetrieveParams
        {
            DirectoryConnectorID = "directory_connector_id",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],

            OrganizationID = null,
        };

        Assert.Null(parameters.OrganizationID);
        Assert.True(parameters.RawQueryData.ContainsKey("organization_id"));
    }

    [Fact]
    public void Url_Works()
    {
        ConnectorRequestBlockRetrieveParams parameters = new()
        {
            DirectoryConnectorID = "directory_connector_id",
            OrganizationID = "organization_id",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/connector_request_blocks/directory_connector_id?organization_id=organization_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        ConnectorRequestBlockRetrieveParams parameters = new()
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
        var parameters = new ConnectorRequestBlockRetrieveParams
        {
            DirectoryConnectorID = "directory_connector_id",
            OrganizationID = "organization_id",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        ConnectorRequestBlockRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
