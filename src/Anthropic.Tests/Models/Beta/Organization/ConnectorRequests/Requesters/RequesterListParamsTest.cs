using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.ConnectorRequests;
using Anthropic.Models.Beta.Organization.ConnectorRequests.Requesters;

namespace Anthropic.Tests.Models.Beta.Organization.ConnectorRequests.Requesters;

public class RequesterListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new RequesterListParams
        {
            DirectoryConnectorID = "directory_connector_id",
            ActorIds = ["string"],
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
            ResolutionIds = ["string"],
            Status = [BetaConnectorRequestStatus.Approved],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedDirectoryConnectorID = "directory_connector_id";
        List<string> expectedActorIds = ["string"];
        long expectedLimit = 1;
        string expectedOrganizationID = "organization_id";
        string expectedPage = "page";
        List<string> expectedResolutionIds = ["string"];
        List<ApiEnum<string, BetaConnectorRequestStatus>> expectedStatus =
        [
            BetaConnectorRequestStatus.Approved,
        ];
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedDirectoryConnectorID, parameters.DirectoryConnectorID);
        Assert.NotNull(parameters.ActorIds);
        Assert.Equal(expectedActorIds.Count, parameters.ActorIds.Count);
        for (int i = 0; i < expectedActorIds.Count; i++)
        {
            Assert.Equal(expectedActorIds[i], parameters.ActorIds[i]);
        }
        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
        Assert.Equal(expectedPage, parameters.Page);
        Assert.NotNull(parameters.ResolutionIds);
        Assert.Equal(expectedResolutionIds.Count, parameters.ResolutionIds.Count);
        for (int i = 0; i < expectedResolutionIds.Count; i++)
        {
            Assert.Equal(expectedResolutionIds[i], parameters.ResolutionIds[i]);
        }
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
        var parameters = new RequesterListParams
        {
            DirectoryConnectorID = "directory_connector_id",
            ActorIds = ["string"],
            OrganizationID = "organization_id",
            Page = "page",
            ResolutionIds = ["string"],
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
        var parameters = new RequesterListParams
        {
            DirectoryConnectorID = "directory_connector_id",
            ActorIds = ["string"],
            OrganizationID = "organization_id",
            Page = "page",
            ResolutionIds = ["string"],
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
        var parameters = new RequesterListParams
        {
            DirectoryConnectorID = "directory_connector_id",
            ActorIds = ["string"],
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
            ResolutionIds = ["string"],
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
        var parameters = new RequesterListParams
        {
            DirectoryConnectorID = "directory_connector_id",
            Limit = 1,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        Assert.Null(parameters.ActorIds);
        Assert.False(parameters.RawQueryData.ContainsKey("actor_ids"));
        Assert.Null(parameters.OrganizationID);
        Assert.False(parameters.RawQueryData.ContainsKey("organization_id"));
        Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.ResolutionIds);
        Assert.False(parameters.RawQueryData.ContainsKey("resolution_ids"));
        Assert.Null(parameters.Status);
        Assert.False(parameters.RawQueryData.ContainsKey("status"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new RequesterListParams
        {
            DirectoryConnectorID = "directory_connector_id",
            Limit = 1,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],

            ActorIds = null,
            OrganizationID = null,
            Page = null,
            ResolutionIds = null,
            Status = null,
        };

        Assert.Null(parameters.ActorIds);
        Assert.True(parameters.RawQueryData.ContainsKey("actor_ids"));
        Assert.Null(parameters.OrganizationID);
        Assert.True(parameters.RawQueryData.ContainsKey("organization_id"));
        Assert.Null(parameters.Page);
        Assert.True(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.ResolutionIds);
        Assert.True(parameters.RawQueryData.ContainsKey("resolution_ids"));
        Assert.Null(parameters.Status);
        Assert.True(parameters.RawQueryData.ContainsKey("status"));
    }

    [Fact]
    public void Url_Works()
    {
        RequesterListParams parameters = new()
        {
            DirectoryConnectorID = "directory_connector_id",
            ActorIds = ["string"],
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
            ResolutionIds = ["string"],
            Status = [BetaConnectorRequestStatus.Approved],
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/connector_requests/directory_connector_id/requesters?actor_ids%5B%5D=string&limit=1&organization_id=organization_id&page=page&resolution_ids%5B%5D=string&status%5B%5D=approved"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        RequesterListParams parameters = new()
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
        var parameters = new RequesterListParams
        {
            DirectoryConnectorID = "directory_connector_id",
            ActorIds = ["string"],
            Limit = 1,
            OrganizationID = "organization_id",
            Page = "page",
            ResolutionIds = ["string"],
            Status = [BetaConnectorRequestStatus.Approved],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        RequesterListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
