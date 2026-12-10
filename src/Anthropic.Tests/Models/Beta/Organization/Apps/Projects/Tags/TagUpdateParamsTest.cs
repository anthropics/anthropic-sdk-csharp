using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.Apps.Projects.Tags;

namespace Anthropic.Tests.Models.Beta.Organization.Apps.Projects.Tags;

public class TagUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new TagUpdateParams
        {
            ClaudeProjectID = "claude_project_id",
            Tags = new Dictionary<string, string?>() { { "foo", "x" } },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedClaudeProjectID = "claude_project_id";
        Dictionary<string, string?> expectedTags = new() { { "foo", "x" } };
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedClaudeProjectID, parameters.ClaudeProjectID);
        Assert.Equal(expectedTags.Count, parameters.Tags.Count);
        foreach (var item in expectedTags)
        {
            Assert.True(parameters.Tags.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Tags[item.Key]);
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
        var parameters = new TagUpdateParams
        {
            ClaudeProjectID = "claude_project_id",
            Tags = new Dictionary<string, string?>() { { "foo", "x" } },
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new TagUpdateParams
        {
            ClaudeProjectID = "claude_project_id",
            Tags = new Dictionary<string, string?>() { { "foo", "x" } },

            // Null should be interpreted as omitted for these properties
            Betas = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new TagUpdateParams
        {
            ClaudeProjectID = "claude_project_id",
            Tags = new Dictionary<string, string?>() { { "foo", "x" } },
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
        TagUpdateParams parameters = new()
        {
            ClaudeProjectID = "claude_project_id",
            Tags = new Dictionary<string, string?>() { { "foo", "x" } },
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/apps/projects/claude_project_id/tags"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        TagUpdateParams parameters = new()
        {
            ClaudeProjectID = "claude_project_id",
            Tags = new Dictionary<string, string?>() { { "foo", "x" } },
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
        var parameters = new TagUpdateParams
        {
            ClaudeProjectID = "claude_project_id",
            Tags = new Dictionary<string, string?>() { { "foo", "x" } },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        TagUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
