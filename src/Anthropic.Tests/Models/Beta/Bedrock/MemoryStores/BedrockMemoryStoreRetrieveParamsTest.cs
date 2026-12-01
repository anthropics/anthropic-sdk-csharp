using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Bedrock.MemoryStores;

namespace Anthropic.Tests.Models.Beta.Bedrock.MemoryStores;

public class BedrockMemoryStoreRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BedrockMemoryStoreRetrieveParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedMemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd";
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedMemoryStoreID, parameters.MemoryStoreID);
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
        var parameters = new BedrockMemoryStoreRetrieveParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new BedrockMemoryStoreRetrieveParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",

            // Null should be interpreted as omitted for these properties
            Betas = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new BedrockMemoryStoreRetrieveParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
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
        BedrockMemoryStoreRetrieveParams parameters = new()
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/memory_stores/memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        BedrockMemoryStoreRetrieveParams parameters = new()
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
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
        var parameters = new BedrockMemoryStoreRetrieveParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        BedrockMemoryStoreRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
