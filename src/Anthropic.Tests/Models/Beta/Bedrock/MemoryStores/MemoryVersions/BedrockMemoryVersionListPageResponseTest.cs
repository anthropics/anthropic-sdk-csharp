using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.MemoryStores.MemoryVersions;
using Anthropic.Models.Beta.MemoryStores.MemoryVersions;

namespace Anthropic.Tests.Models.Beta.Bedrock.MemoryStores.MemoryVersions;

public class BedrockMemoryVersionListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BedrockMemoryVersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "memver_011CZkZBJq5dWxk9fVLNcPht",
                    Content = null,
                    ContentSha256 =
                        "ba7936d94c84d948a2232088f78228f175df6a8353b2d5bc9228eee5794a0024",
                    ContentSizeBytes = 28,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedBy = new BetaManagedAgentsBedrockSessionActor()
                    {
                        SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                        SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                        ToolUseID = "sevt_011CZkZHLu7fYzm1hXNPeRjv",
                    },
                    MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
                    MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                    Operation = BetaManagedAgentsMemoryVersionOperation.Created,
                    Path = "/preferences/formatting.md",
                    RedactedAt = null,
                    RedactedBy = null,
                },
            ],
            NextPage = "page_N",
        };

        List<BetaManagedAgentsBedrockMemoryVersion> expectedData =
        [
            new()
            {
                ID = "memver_011CZkZBJq5dWxk9fVLNcPht",
                Content = null,
                ContentSha256 = "ba7936d94c84d948a2232088f78228f175df6a8353b2d5bc9228eee5794a0024",
                ContentSizeBytes = 28,
                CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                CreatedBy = new BetaManagedAgentsBedrockSessionActor()
                {
                    SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                    ToolUseID = "sevt_011CZkZHLu7fYzm1hXNPeRjv",
                },
                MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
                MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                Operation = BetaManagedAgentsMemoryVersionOperation.Created,
                Path = "/preferences/formatting.md",
                RedactedAt = null,
                RedactedBy = null,
            },
        ];
        string expectedNextPage = "page_N";

        Assert.Equal(expectedData.Count, model.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], model.Data[i]);
        }
        Assert.Equal(expectedNextPage, model.NextPage);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BedrockMemoryVersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "memver_011CZkZBJq5dWxk9fVLNcPht",
                    Content = null,
                    ContentSha256 =
                        "ba7936d94c84d948a2232088f78228f175df6a8353b2d5bc9228eee5794a0024",
                    ContentSizeBytes = 28,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedBy = new BetaManagedAgentsBedrockSessionActor()
                    {
                        SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                        SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                        ToolUseID = "sevt_011CZkZHLu7fYzm1hXNPeRjv",
                    },
                    MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
                    MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                    Operation = BetaManagedAgentsMemoryVersionOperation.Created,
                    Path = "/preferences/formatting.md",
                    RedactedAt = null,
                    RedactedBy = null,
                },
            ],
            NextPage = "page_N",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BedrockMemoryVersionListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BedrockMemoryVersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "memver_011CZkZBJq5dWxk9fVLNcPht",
                    Content = null,
                    ContentSha256 =
                        "ba7936d94c84d948a2232088f78228f175df6a8353b2d5bc9228eee5794a0024",
                    ContentSizeBytes = 28,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedBy = new BetaManagedAgentsBedrockSessionActor()
                    {
                        SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                        SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                        ToolUseID = "sevt_011CZkZHLu7fYzm1hXNPeRjv",
                    },
                    MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
                    MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                    Operation = BetaManagedAgentsMemoryVersionOperation.Created,
                    Path = "/preferences/formatting.md",
                    RedactedAt = null,
                    RedactedBy = null,
                },
            ],
            NextPage = "page_N",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BedrockMemoryVersionListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaManagedAgentsBedrockMemoryVersion> expectedData =
        [
            new()
            {
                ID = "memver_011CZkZBJq5dWxk9fVLNcPht",
                Content = null,
                ContentSha256 = "ba7936d94c84d948a2232088f78228f175df6a8353b2d5bc9228eee5794a0024",
                ContentSizeBytes = 28,
                CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                CreatedBy = new BetaManagedAgentsBedrockSessionActor()
                {
                    SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                    ToolUseID = "sevt_011CZkZHLu7fYzm1hXNPeRjv",
                },
                MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
                MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                Operation = BetaManagedAgentsMemoryVersionOperation.Created,
                Path = "/preferences/formatting.md",
                RedactedAt = null,
                RedactedBy = null,
            },
        ];
        string expectedNextPage = "page_N";

        Assert.Equal(expectedData.Count, deserialized.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], deserialized.Data[i]);
        }
        Assert.Equal(expectedNextPage, deserialized.NextPage);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BedrockMemoryVersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "memver_011CZkZBJq5dWxk9fVLNcPht",
                    Content = null,
                    ContentSha256 =
                        "ba7936d94c84d948a2232088f78228f175df6a8353b2d5bc9228eee5794a0024",
                    ContentSizeBytes = 28,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedBy = new BetaManagedAgentsBedrockSessionActor()
                    {
                        SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                        SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                        ToolUseID = "sevt_011CZkZHLu7fYzm1hXNPeRjv",
                    },
                    MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
                    MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                    Operation = BetaManagedAgentsMemoryVersionOperation.Created,
                    Path = "/preferences/formatting.md",
                    RedactedAt = null,
                    RedactedBy = null,
                },
            ],
            NextPage = "page_N",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BedrockMemoryVersionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "memver_011CZkZBJq5dWxk9fVLNcPht",
                    Content = null,
                    ContentSha256 =
                        "ba7936d94c84d948a2232088f78228f175df6a8353b2d5bc9228eee5794a0024",
                    ContentSizeBytes = 28,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedBy = new BetaManagedAgentsBedrockSessionActor()
                    {
                        SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                        SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                        ToolUseID = "sevt_011CZkZHLu7fYzm1hXNPeRjv",
                    },
                    MemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e",
                    MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                    Operation = BetaManagedAgentsMemoryVersionOperation.Created,
                    Path = "/preferences/formatting.md",
                    RedactedAt = null,
                    RedactedBy = null,
                },
            ],
            NextPage = "page_N",
        };

        BedrockMemoryVersionListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
