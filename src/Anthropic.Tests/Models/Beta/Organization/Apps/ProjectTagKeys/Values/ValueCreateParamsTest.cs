using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys.Values;

namespace Anthropic.Tests.Models.Beta.Organization.Apps.ProjectTagKeys.Values;

public class ValueCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new ValueCreateParams
        {
            ProjectTagKeyID = "project_tag_key_id",
            Value = "x",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedProjectTagKeyID = "project_tag_key_id";
        string expectedValue = "x";
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedProjectTagKeyID, parameters.ProjectTagKeyID);
        Assert.Equal(expectedValue, parameters.Value);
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
        var parameters = new ValueCreateParams
        {
            ProjectTagKeyID = "project_tag_key_id",
            Value = "x",
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new ValueCreateParams
        {
            ProjectTagKeyID = "project_tag_key_id",
            Value = "x",

            // Null should be interpreted as omitted for these properties
            Betas = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new ValueCreateParams
        {
            ProjectTagKeyID = "project_tag_key_id",
            Value = "x",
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
        ValueCreateParams parameters = new()
        {
            ProjectTagKeyID = "project_tag_key_id",
            Value = "x",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/apps/project_tag_keys/project_tag_key_id/values"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        ValueCreateParams parameters = new()
        {
            ProjectTagKeyID = "project_tag_key_id",
            Value = "x",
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
        var parameters = new ValueCreateParams
        {
            ProjectTagKeyID = "project_tag_key_id",
            Value = "x",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        ValueCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
