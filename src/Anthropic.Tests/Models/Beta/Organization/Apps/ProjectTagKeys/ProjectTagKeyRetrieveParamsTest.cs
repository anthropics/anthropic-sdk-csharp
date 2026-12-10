using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

namespace Anthropic.Tests.Models.Beta.Organization.Apps.ProjectTagKeys;

public class ProjectTagKeyRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new ProjectTagKeyRetrieveParams
        {
            ProjectTagKeyID = "project_tag_key_id",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedProjectTagKeyID = "project_tag_key_id";
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedProjectTagKeyID, parameters.ProjectTagKeyID);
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
        var parameters = new ProjectTagKeyRetrieveParams { ProjectTagKeyID = "project_tag_key_id" };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new ProjectTagKeyRetrieveParams
        {
            ProjectTagKeyID = "project_tag_key_id",

            // Null should be interpreted as omitted for these properties
            Betas = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new ProjectTagKeyRetrieveParams
        {
            ProjectTagKeyID = "project_tag_key_id",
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
    public void Url_Works()
    {
        ProjectTagKeyRetrieveParams parameters = new() { ProjectTagKeyID = "project_tag_key_id" };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/apps/project_tag_keys/project_tag_key_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        ProjectTagKeyRetrieveParams parameters = new()
        {
            ProjectTagKeyID = "project_tag_key_id",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "my-anthropic-api-key" });

        Assert.Equal(
            ["computer-use-2024-10-22,ce-project-tags-2026-10-09"],
            requestMessage.Headers.GetValues("anthropic-beta")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new ProjectTagKeyRetrieveParams
        {
            ProjectTagKeyID = "project_tag_key_id",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        ProjectTagKeyRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
