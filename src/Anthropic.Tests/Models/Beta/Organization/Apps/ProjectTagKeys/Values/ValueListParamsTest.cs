using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys.Values;

namespace Anthropic.Tests.Models.Beta.Organization.Apps.ProjectTagKeys.Values;

public class ValueListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new ValueListParams
        {
            ProjectTagKeyID = "project_tag_key_id",
            IncludeArchived = true,
            Limit = 1,
            Page = "page",
            Prefix = "x",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedProjectTagKeyID = "project_tag_key_id";
        bool expectedIncludeArchived = true;
        long expectedLimit = 1;
        string expectedPage = "page";
        string expectedPrefix = "x";
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedProjectTagKeyID, parameters.ProjectTagKeyID);
        Assert.Equal(expectedIncludeArchived, parameters.IncludeArchived);
        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedPage, parameters.Page);
        Assert.Equal(expectedPrefix, parameters.Prefix);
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
        var parameters = new ValueListParams
        {
            ProjectTagKeyID = "project_tag_key_id",
            Page = "page",
            Prefix = "x",
        };

        Assert.Null(parameters.IncludeArchived);
        Assert.False(parameters.RawQueryData.ContainsKey("include_archived"));
        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new ValueListParams
        {
            ProjectTagKeyID = "project_tag_key_id",
            Page = "page",
            Prefix = "x",

            // Null should be interpreted as omitted for these properties
            IncludeArchived = null,
            Limit = null,
            Betas = null,
        };

        Assert.Null(parameters.IncludeArchived);
        Assert.False(parameters.RawQueryData.ContainsKey("include_archived"));
        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new ValueListParams
        {
            ProjectTagKeyID = "project_tag_key_id",
            IncludeArchived = true,
            Limit = 1,
            Page = "page",
            Prefix = "x",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            IncludeArchived = null,
            Limit = null,
            Betas = null,
        };

        Assert.Null(parameters.IncludeArchived);
        Assert.False(parameters.RawQueryData.ContainsKey("include_archived"));
        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new ValueListParams
        {
            ProjectTagKeyID = "project_tag_key_id",
            IncludeArchived = true,
            Limit = 1,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.Prefix);
        Assert.False(parameters.RawQueryData.ContainsKey("prefix"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new ValueListParams
        {
            ProjectTagKeyID = "project_tag_key_id",
            IncludeArchived = true,
            Limit = 1,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],

            Page = null,
            Prefix = null,
        };

        Assert.Null(parameters.Page);
        Assert.True(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.Prefix);
        Assert.True(parameters.RawQueryData.ContainsKey("prefix"));
    }

    [Fact]
    public void Url_Works()
    {
        ValueListParams parameters = new()
        {
            ProjectTagKeyID = "project_tag_key_id",
            IncludeArchived = true,
            Limit = 1,
            Page = "page",
            Prefix = "x",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/apps/project_tag_keys/project_tag_key_id/values?include_archived=true&limit=1&page=page&prefix=x"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        ValueListParams parameters = new()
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
        var parameters = new ValueListParams
        {
            ProjectTagKeyID = "project_tag_key_id",
            IncludeArchived = true,
            Limit = 1,
            Page = "page",
            Prefix = "x",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        ValueListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
