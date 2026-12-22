using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

public class DomainUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new DomainUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            DomainID = "apr_01SvpyRQK3nN6eH9uhRA7n1q",
            Action = new BetaClaudeTagBundleDomainAllow(),
            Match = new()
            {
                Hosts = ["example.com", "*.example.com"],
                Methods = [BetaClaudeTagBundleDomainMethod.Get],
                PathPatterns = ["string"],
                Ports = [0],
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedBundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq";
        string expectedDomainID = "apr_01SvpyRQK3nN6eH9uhRA7n1q";
        BetaClaudeTagBundleDomainAction expectedAction = new BetaClaudeTagBundleDomainAllow();
        BetaClaudeTagBundleDomainMatchUpdate expectedMatch = new()
        {
            Hosts = ["example.com", "*.example.com"],
            Methods = [BetaClaudeTagBundleDomainMethod.Get],
            PathPatterns = ["string"],
            Ports = [0],
        };
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedBundleID, parameters.BundleID);
        Assert.Equal(expectedDomainID, parameters.DomainID);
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
        var parameters = new DomainUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            DomainID = "apr_01SvpyRQK3nN6eH9uhRA7n1q",
        };

        Assert.Null(parameters.Action);
        Assert.False(parameters.RawBodyData.ContainsKey("action"));
        Assert.Null(parameters.Match);
        Assert.False(parameters.RawBodyData.ContainsKey("match"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new DomainUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            DomainID = "apr_01SvpyRQK3nN6eH9uhRA7n1q",

            // Null should be interpreted as omitted for these properties
            Action = null,
            Match = null,
            Betas = null,
        };

        Assert.Null(parameters.Action);
        Assert.False(parameters.RawBodyData.ContainsKey("action"));
        Assert.Null(parameters.Match);
        Assert.False(parameters.RawBodyData.ContainsKey("match"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new DomainUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            DomainID = "apr_01SvpyRQK3nN6eH9uhRA7n1q",
            Action = new BetaClaudeTagBundleDomainAllow(),
            Match = new()
            {
                Hosts = ["example.com", "*.example.com"],
                Methods = [BetaClaudeTagBundleDomainMethod.Get],
                PathPatterns = ["string"],
                Ports = [0],
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            Action = null,
            Match = null,
            Betas = null,
        };

        Assert.Null(parameters.Action);
        Assert.False(parameters.RawBodyData.ContainsKey("action"));
        Assert.Null(parameters.Match);
        Assert.False(parameters.RawBodyData.ContainsKey("match"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void Url_Works()
    {
        DomainUpdateParams parameters = new()
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            DomainID = "apr_01SvpyRQK3nN6eH9uhRA7n1q",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/claude_tag/bundles/capp_011CZkZjLP1cWxj5EtMmdgbq/domains/apr_01SvpyRQK3nN6eH9uhRA7n1q"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        DomainUpdateParams parameters = new()
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            DomainID = "apr_01SvpyRQK3nN6eH9uhRA7n1q",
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
        var parameters = new DomainUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            DomainID = "apr_01SvpyRQK3nN6eH9uhRA7n1q",
            Action = new BetaClaudeTagBundleDomainAllow(),
            Match = new()
            {
                Hosts = ["example.com", "*.example.com"],
                Methods = [BetaClaudeTagBundleDomainMethod.Get],
                PathPatterns = ["string"],
                Ports = [0],
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        DomainUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
