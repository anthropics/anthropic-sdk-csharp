using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Bedrock.MemoryStores.Memories;
using Anthropic.Models.Beta.MemoryStores.Memories;

namespace Anthropic.Tests.Models.Beta.Bedrock.MemoryStores.Memories;

public class BedrockMemoryUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BedrockMemoryUpdateParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
            View = BetaManagedAgentsMemoryView.Basic,
            Content = "content",
            Path = "/P",
            Precondition = new()
            {
                ContentSha256 = "210b9798eb53baa4e69d31c1071cf03d212b8ad0ca30cf321e0ea82e120aac26",
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedMemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd";
        string expectedMemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e";
        ApiEnum<string, BetaManagedAgentsMemoryView> expectedView =
            BetaManagedAgentsMemoryView.Basic;
        string expectedContent = "content";
        string expectedPath = "/P";
        BetaManagedAgentsPrecondition expectedPrecondition = new()
        {
            ContentSha256 = "210b9798eb53baa4e69d31c1071cf03d212b8ad0ca30cf321e0ea82e120aac26",
        };
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedMemoryStoreID, parameters.MemoryStoreID);
        Assert.Equal(expectedMemoryID, parameters.MemoryID);
        Assert.Equal(expectedView, parameters.View);
        Assert.Equal(expectedContent, parameters.Content);
        Assert.Equal(expectedPath, parameters.Path);
        Assert.Equal(expectedPrecondition, parameters.Precondition);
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
        var parameters = new BedrockMemoryUpdateParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
            Content = "content",
            Path = "/P",
        };

        Assert.Null(parameters.View);
        Assert.False(parameters.RawQueryData.ContainsKey("view"));
        Assert.Null(parameters.Precondition);
        Assert.False(parameters.RawBodyData.ContainsKey("precondition"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new BedrockMemoryUpdateParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
            Content = "content",
            Path = "/P",

            // Null should be interpreted as omitted for these properties
            View = null,
            Precondition = null,
            Betas = null,
        };

        Assert.Null(parameters.View);
        Assert.False(parameters.RawQueryData.ContainsKey("view"));
        Assert.Null(parameters.Precondition);
        Assert.False(parameters.RawBodyData.ContainsKey("precondition"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new BedrockMemoryUpdateParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
            View = BetaManagedAgentsMemoryView.Basic,
            Content = "content",
            Path = "/P",
            Precondition = new()
            {
                ContentSha256 = "210b9798eb53baa4e69d31c1071cf03d212b8ad0ca30cf321e0ea82e120aac26",
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            View = null,
            Precondition = null,
            Betas = null,
        };

        Assert.Null(parameters.View);
        Assert.False(parameters.RawQueryData.ContainsKey("view"));
        Assert.Null(parameters.Precondition);
        Assert.False(parameters.RawBodyData.ContainsKey("precondition"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new BedrockMemoryUpdateParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
            View = BetaManagedAgentsMemoryView.Basic,
            Precondition = new()
            {
                ContentSha256 = "210b9798eb53baa4e69d31c1071cf03d212b8ad0ca30cf321e0ea82e120aac26",
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        Assert.Null(parameters.Content);
        Assert.False(parameters.RawBodyData.ContainsKey("content"));
        Assert.Null(parameters.Path);
        Assert.False(parameters.RawBodyData.ContainsKey("path"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new BedrockMemoryUpdateParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
            View = BetaManagedAgentsMemoryView.Basic,
            Precondition = new()
            {
                ContentSha256 = "210b9798eb53baa4e69d31c1071cf03d212b8ad0ca30cf321e0ea82e120aac26",
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],

            Content = null,
            Path = null,
        };

        Assert.Null(parameters.Content);
        Assert.True(parameters.RawBodyData.ContainsKey("content"));
        Assert.Null(parameters.Path);
        Assert.True(parameters.RawBodyData.ContainsKey("path"));
    }

    [Fact]
    public void Url_Works()
    {
        BedrockMemoryUpdateParams parameters = new()
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
            View = BetaManagedAgentsMemoryView.Basic,
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/memory_stores/memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd/memories/mem_011CZkZ9X2dpNyB6YbtxvB6e?view=basic"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        BedrockMemoryUpdateParams parameters = new()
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
        var parameters = new BedrockMemoryUpdateParams
        {
            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
            View = BetaManagedAgentsMemoryView.Basic,
            Content = "content",
            Path = "/P",
            Precondition = new()
            {
                ContentSha256 = "210b9798eb53baa4e69d31c1071cf03d212b8ad0ca30cf321e0ea82e120aac26",
            },
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        BedrockMemoryUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
