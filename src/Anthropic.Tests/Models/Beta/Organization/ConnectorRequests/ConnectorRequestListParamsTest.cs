using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.ConnectorRequests;

namespace Anthropic.Tests.Models.Beta.Organization.ConnectorRequests;

public class ConnectorRequestListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new ConnectorRequestListParams
        {
            ActorIds = ["string"],
            DirectoryConnectorIds = ["string"],
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
            Status = [BetaConnectorRequestStatus.Approved],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        List<string> expectedActorIds = ["string"];
        List<string> expectedDirectoryConnectorIds = ["string"];
        long expectedLimit = 1;
        string expectedOrganizationID = "organization_id";
        string expectedPage = "page";
        List<ApiEnum<string, BetaConnectorRequestStatus>> expectedStatus =
        [
            BetaConnectorRequestStatus.Approved,
        ];
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.NotNull(parameters.ActorIds);
        Assert.Equal(expectedActorIds.Count, parameters.ActorIds.Count);
        for (int i = 0; i < expectedActorIds.Count; i++)
        {
            Assert.Equal(expectedActorIds[i], parameters.ActorIds[i]);
        }
        Assert.NotNull(parameters.DirectoryConnectorIds);
        Assert.Equal(expectedDirectoryConnectorIds.Count, parameters.DirectoryConnectorIds.Count);
        for (int i = 0; i < expectedDirectoryConnectorIds.Count; i++)
        {
            Assert.Equal(expectedDirectoryConnectorIds[i], parameters.DirectoryConnectorIds[i]);
        }
        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
        Assert.Equal(expectedPage, parameters.Page);
        Assert.NotNull(parameters.Status);
        Assert.Equal(expectedStatus.Count, parameters.Status.Count);
        for (int i = 0; i < expectedStatus.Count; i++)
        {
            Assert.Equal(expectedStatus[i], parameters.Status[i]);
        }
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
        var parameters = new ConnectorRequestListParams
        {
            ActorIds = ["string"],
            DirectoryConnectorIds = ["string"],
            OrganizationID = "organization_id",
            Page = "page",
            Status = [BetaConnectorRequestStatus.Approved],
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new ConnectorRequestListParams
        {
            ActorIds = ["string"],
            DirectoryConnectorIds = ["string"],
            OrganizationID = "organization_id",
            Page = "page",
            Status = [BetaConnectorRequestStatus.Approved],

            // Null should be interpreted as omitted for these properties
            Limit = null,
            Betas = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new ConnectorRequestListParams
        {
            ActorIds = ["string"],
            DirectoryConnectorIds = ["string"],
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
            Status = [BetaConnectorRequestStatus.Approved],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            Limit = null,
            Betas = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new ConnectorRequestListParams
        {
            Limit = 1,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        Assert.Null(parameters.ActorIds);
        Assert.False(parameters.RawQueryData.ContainsKey("actor_ids"));
        Assert.Null(parameters.DirectoryConnectorIds);
        Assert.False(parameters.RawQueryData.ContainsKey("directory_connector_ids"));
        Assert.Null(parameters.OrganizationID);
        Assert.False(parameters.RawQueryData.ContainsKey("organization_id"));
        Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.Status);
        Assert.False(parameters.RawQueryData.ContainsKey("status"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new ConnectorRequestListParams
        {
            Limit = 1,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],

            ActorIds = null,
            DirectoryConnectorIds = null,
            OrganizationID = null,
            Page = null,
            Status = null,
        };

        Assert.Null(parameters.ActorIds);
        Assert.True(parameters.RawQueryData.ContainsKey("actor_ids"));
        Assert.Null(parameters.DirectoryConnectorIds);
        Assert.True(parameters.RawQueryData.ContainsKey("directory_connector_ids"));
        Assert.Null(parameters.OrganizationID);
        Assert.True(parameters.RawQueryData.ContainsKey("organization_id"));
        Assert.Null(parameters.Page);
        Assert.True(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.Status);
        Assert.True(parameters.RawQueryData.ContainsKey("status"));
    }

    [Fact]
    public void Url_Works()
    {
        ConnectorRequestListParams parameters = new()
        {
            ActorIds = ["string"],
            DirectoryConnectorIds = ["string"],
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
            Status = [BetaConnectorRequestStatus.Approved],
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/connector_requests?actor_ids%5B%5D=string&directory_connector_ids%5B%5D=string&limit=1&organization_id=organization_id&page=page&status%5B%5D=approved"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        ConnectorRequestListParams parameters = new()
        {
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
        var parameters = new ConnectorRequestListParams
        {
            ActorIds = ["string"],
            DirectoryConnectorIds = ["string"],
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
            Status = [BetaConnectorRequestStatus.Approved],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        ConnectorRequestListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
