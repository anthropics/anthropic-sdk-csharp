using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Plugins;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Plugins;

public class PluginUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PluginUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            PluginIds = ["plugin_01JyHfbRkZvD1gW7oTqXc3Ne"],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedBundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq";
        List<string> expectedPluginIds = ["plugin_01JyHfbRkZvD1gW7oTqXc3Ne"];
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedBundleID, parameters.BundleID);
        Assert.NotNull(parameters.PluginIds);
        Assert.Equal(expectedPluginIds.Count, parameters.PluginIds.Count);
        for (int i = 0; i < expectedPluginIds.Count; i++)
        {
            Assert.Equal(expectedPluginIds[i], parameters.PluginIds[i]);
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
        var parameters = new PluginUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            PluginIds = ["plugin_01JyHfbRkZvD1gW7oTqXc3Ne"],
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new PluginUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            PluginIds = ["plugin_01JyHfbRkZvD1gW7oTqXc3Ne"],

            // Null should be interpreted as omitted for these properties
            Betas = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new PluginUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            PluginIds = ["plugin_01JyHfbRkZvD1gW7oTqXc3Ne"],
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
        var parameters = new PluginUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        Assert.Null(parameters.PluginIds);
        Assert.False(parameters.RawBodyData.ContainsKey("plugin_ids"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new PluginUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],

            PluginIds = null,
        };

        Assert.Null(parameters.PluginIds);
        Assert.True(parameters.RawBodyData.ContainsKey("plugin_ids"));
    }

    [Fact]
    public void Url_Works()
    {
        PluginUpdateParams parameters = new() { BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq" };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/claude_tag/bundles/capp_011CZkZjLP1cWxj5EtMmdgbq/plugins"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        PluginUpdateParams parameters = new()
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
        var parameters = new PluginUpdateParams
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            PluginIds = ["plugin_01JyHfbRkZvD1gW7oTqXc3Ne"],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        PluginUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
