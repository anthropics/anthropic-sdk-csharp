using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Bedrock.MemoryStores.MemoryVersions;
using Anthropic.Models.Beta.MemoryStores.Memories;

namespace Anthropic.Tests.Models.Beta.Bedrock.MemoryStores.MemoryVersions;

public class BedrockMemoryVersionRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BedrockMemoryVersionRetrieveParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryVersionID = "memver_011CZkZBJq5dWxk9fVLNcPht",
            View = BetaManagedAgentsMemoryView.Basic,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedMemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd";
        string expectedMemoryVersionID = "memver_011CZkZBJq5dWxk9fVLNcPht";
        ApiEnum<string, BetaManagedAgentsMemoryView> expectedView =
            BetaManagedAgentsMemoryView.Basic;
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedMemoryStoreID, parameters.MemoryStoreID);
        Assert.Equal(expectedMemoryVersionID, parameters.MemoryVersionID);
        Assert.Equal(expectedView, parameters.View);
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
        var parameters = new BedrockMemoryVersionRetrieveParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryVersionID = "memver_011CZkZBJq5dWxk9fVLNcPht",
        };

        Assert.Null(parameters.View);
        Assert.False(parameters.RawQueryData.ContainsKey("view"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new BedrockMemoryVersionRetrieveParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryVersionID = "memver_011CZkZBJq5dWxk9fVLNcPht",

            // Null should be interpreted as omitted for these properties
            View = null,
            Betas = null,
        };

        Assert.Null(parameters.View);
        Assert.False(parameters.RawQueryData.ContainsKey("view"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new BedrockMemoryVersionRetrieveParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryVersionID = "memver_011CZkZBJq5dWxk9fVLNcPht",
            View = BetaManagedAgentsMemoryView.Basic,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            View = null,
            Betas = null,
        };

        Assert.Null(parameters.View);
        Assert.False(parameters.RawQueryData.ContainsKey("view"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void Url_Works()
    {
        BedrockMemoryVersionRetrieveParams parameters = new()
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryVersionID = "memver_011CZkZBJq5dWxk9fVLNcPht",
            View = BetaManagedAgentsMemoryView.Basic,
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/memory_stores/memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd/memory_versions/memver_011CZkZBJq5dWxk9fVLNcPht?view=basic"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        BedrockMemoryVersionRetrieveParams parameters = new()
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryVersionID = "memver_011CZkZBJq5dWxk9fVLNcPht",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "my-anthropic-api-key" });

        Assert.Equal(
            ["computer-use-2024-10-22,managed-agents-2026-04-01"],
            requestMessage.Headers.GetValues("anthropic-beta")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new BedrockMemoryVersionRetrieveParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryVersionID = "memver_011CZkZBJq5dWxk9fVLNcPht",
            View = BetaManagedAgentsMemoryView.Basic,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        BedrockMemoryVersionRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
