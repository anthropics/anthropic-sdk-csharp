using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Repositories;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Repositories;

public class RepositoryUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new RepositoryUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            ReadOnlyRepositories = ["acme/docs"],
            Repositories = ["acme/api", "acme-labs/*"],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedBundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq";
        List<string> expectedReadOnlyRepositories = ["acme/docs"];
        List<string> expectedRepositories = ["acme/api", "acme-labs/*"];
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedBundleID, parameters.BundleID);
        Assert.NotNull(parameters.ReadOnlyRepositories);
        Assert.Equal(expectedReadOnlyRepositories.Count, parameters.ReadOnlyRepositories.Count);
        for (int i = 0; i < expectedReadOnlyRepositories.Count; i++)
        {
            Assert.Equal(expectedReadOnlyRepositories[i], parameters.ReadOnlyRepositories[i]);
        }
        Assert.NotNull(parameters.Repositories);
        Assert.Equal(expectedRepositories.Count, parameters.Repositories.Count);
        for (int i = 0; i < expectedRepositories.Count; i++)
        {
            Assert.Equal(expectedRepositories[i], parameters.Repositories[i]);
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
        var parameters = new RepositoryUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            ReadOnlyRepositories = ["acme/docs"],
            Repositories = ["acme/api", "acme-labs/*"],
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new RepositoryUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            ReadOnlyRepositories = ["acme/docs"],
            Repositories = ["acme/api", "acme-labs/*"],

            // Null should be interpreted as omitted for these properties
            Betas = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new RepositoryUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            ReadOnlyRepositories = ["acme/docs"],
            Repositories = ["acme/api", "acme-labs/*"],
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
        var parameters = new RepositoryUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        Assert.Null(parameters.ReadOnlyRepositories);
        Assert.False(parameters.RawBodyData.ContainsKey("read_only_repositories"));
        Assert.Null(parameters.Repositories);
        Assert.False(parameters.RawBodyData.ContainsKey("repositories"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new RepositoryUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],

            ReadOnlyRepositories = null,
            Repositories = null,
        };

        Assert.Null(parameters.ReadOnlyRepositories);
        Assert.True(parameters.RawBodyData.ContainsKey("read_only_repositories"));
        Assert.Null(parameters.Repositories);
        Assert.True(parameters.RawBodyData.ContainsKey("repositories"));
    }

    [Fact]
    public void Url_Works()
    {
        RepositoryUpdateParams parameters = new() { BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq" };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/claude_tag/bundles/capp_011CZkZjLP1cWxj5EtMmdgbq/repositories"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        RepositoryUpdateParams parameters = new()
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "my-anthropic-api-key" });

        Assert.Equal(
            ["computer-use-2024-10-22,experimental-claude-tag-2026-10-21"],
            requestMessage.Headers.GetValues("anthropic-beta")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new RepositoryUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            ReadOnlyRepositories = ["acme/docs"],
            Repositories = ["acme/api", "acme-labs/*"],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        RepositoryUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
