using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

public class DomainCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new DomainCreateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            Action = new BetaClaudeTagBundleDomainAllow(),
            Match = new()
            {
                Hosts = ["example.com"],
                Methods = [BetaClaudeTagBundleDomainMethod.Get],
                PathPatterns = ["string"],
                Ports = [0],
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedBundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq";
        BetaClaudeTagBundleDomainAction expectedAction = new BetaClaudeTagBundleDomainAllow();
        BetaClaudeTagBundleDomainMatchParam expectedMatch = new()
        {
            Hosts = ["example.com"],
            Methods = [BetaClaudeTagBundleDomainMethod.Get],
            PathPatterns = ["string"],
            Ports = [0],
        };
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedBundleID, parameters.BundleID);
        Assert.Equal(expectedAction, parameters.Action);
        Assert.Equal(expectedMatch, parameters.Match);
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
        var parameters = new DomainCreateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            Action = new BetaClaudeTagBundleDomainAllow(),
            Match = new()
            {
                Hosts = ["example.com"],
                Methods = [BetaClaudeTagBundleDomainMethod.Get],
                PathPatterns = ["string"],
                Ports = [0],
            },
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new DomainCreateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            Action = new BetaClaudeTagBundleDomainAllow(),
            Match = new()
            {
                Hosts = ["example.com"],
                Methods = [BetaClaudeTagBundleDomainMethod.Get],
                PathPatterns = ["string"],
                Ports = [0],
            },

            // Null should be interpreted as omitted for these properties
            Betas = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new DomainCreateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            Action = new BetaClaudeTagBundleDomainAllow(),
            Match = new()
            {
                Hosts = ["example.com"],
                Methods = [BetaClaudeTagBundleDomainMethod.Get],
                PathPatterns = ["string"],
                Ports = [0],
            },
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
        DomainCreateParams parameters = new()
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            Action = new BetaClaudeTagBundleDomainAllow(),
            Match = new()
            {
                Hosts = ["example.com"],
                Methods = [BetaClaudeTagBundleDomainMethod.Get],
                PathPatterns = ["string"],
                Ports = [0],
            },
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/claude_tag/bundles/capp_011CZkZjLP1cWxj5EtMmdgbq/domains"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        DomainCreateParams parameters = new()
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            Action = new BetaClaudeTagBundleDomainAllow(),
            Match = new()
            {
                Hosts = ["example.com"],
                Methods = [BetaClaudeTagBundleDomainMethod.Get],
                PathPatterns = ["string"],
                Ports = [0],
            },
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
        var parameters = new DomainCreateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            Action = new BetaClaudeTagBundleDomainAllow(),
            Match = new()
            {
                Hosts = ["example.com"],
                Methods = [BetaClaudeTagBundleDomainMethod.Get],
                PathPatterns = ["string"],
                Ports = [0],
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        DomainCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
