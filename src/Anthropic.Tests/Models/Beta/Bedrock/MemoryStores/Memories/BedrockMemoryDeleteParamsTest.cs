using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Bedrock.MemoryStores.Memories;

namespace Anthropic.Tests.Models.Beta.Bedrock.MemoryStores.Memories;

public class BedrockMemoryDeleteParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BedrockMemoryDeleteParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
            ExpectedContentSha256 = "expected_content_sha256",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedMemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd";
        string expectedMemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e";
        string expectedExpectedContentSha256 = "expected_content_sha256";
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedMemoryStoreID, parameters.MemoryStoreID);
        Assert.Equal(expectedMemoryID, parameters.MemoryID);
        Assert.Equal(expectedExpectedContentSha256, parameters.ExpectedContentSha256);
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
        var parameters = new BedrockMemoryDeleteParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
        };

        Assert.Null(parameters.ExpectedContentSha256);
        Assert.False(parameters.RawQueryData.ContainsKey("expected_content_sha256"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new BedrockMemoryDeleteParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",

            // Null should be interpreted as omitted for these properties
            ExpectedContentSha256 = null,
            Betas = null,
        };

        Assert.Null(parameters.ExpectedContentSha256);
        Assert.False(parameters.RawQueryData.ContainsKey("expected_content_sha256"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new BedrockMemoryDeleteParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
            ExpectedContentSha256 = "expected_content_sha256",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            ExpectedContentSha256 = null,
            Betas = null,
        };

        Assert.Null(parameters.ExpectedContentSha256);
        Assert.False(parameters.RawQueryData.ContainsKey("expected_content_sha256"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void Url_Works()
    {
        BedrockMemoryDeleteParams parameters = new()
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
            ExpectedContentSha256 = "expected_content_sha256",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/memory_stores/memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd/memories/mem_011CZkZ9X2dpNyB6YbtxvB6e?expected_content_sha256=expected_content_sha256"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        BedrockMemoryDeleteParams parameters = new()
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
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
        var parameters = new BedrockMemoryDeleteParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
            ExpectedContentSha256 = "expected_content_sha256",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        BedrockMemoryDeleteParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
