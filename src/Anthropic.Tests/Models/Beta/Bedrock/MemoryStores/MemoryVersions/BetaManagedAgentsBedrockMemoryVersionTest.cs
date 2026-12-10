using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.MemoryStores.MemoryVersions;
using Anthropic.Models.Beta.MemoryStores.MemoryVersions;

namespace Anthropic.Tests.Models.Beta.Bedrock.MemoryStores.MemoryVersions;

public class BetaManagedAgentsBedrockMemoryVersionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryVersion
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
        };

        string expectedID = "memver_011CZkZBJq5dWxk9fVLNcPht";
        string expectedContentSha256 =
            "ba7936d94c84d948a2232088f78228f175df6a8353b2d5bc9228eee5794a0024";
        int expectedContentSizeBytes = 28;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        BetaManagedAgentsBedrockMemoryActor expectedCreatedBy =
            new BetaManagedAgentsBedrockSessionActor()
            {
                SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                ToolUseID = "sevt_011CZkZHLu7fYzm1hXNPeRjv",
            };
        string expectedMemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e";
        string expectedMemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd";
        ApiEnum<string, BetaManagedAgentsMemoryVersionOperation> expectedOperation =
            BetaManagedAgentsMemoryVersionOperation.Created;
        string expectedPath = "/preferences/formatting.md";
        JsonElement expectedType = JsonSerializer.SerializeToElement("memory_version");

        Assert.Equal(expectedID, model.ID);
        Assert.Null(model.Content);
        Assert.Equal(expectedContentSha256, model.ContentSha256);
        Assert.Equal(expectedContentSizeBytes, model.ContentSizeBytes);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreatedBy, model.CreatedBy);
        Assert.Equal(expectedMemoryID, model.MemoryID);
        Assert.Equal(expectedMemoryStoreID, model.MemoryStoreID);
        Assert.Equal(expectedOperation, model.Operation);
        Assert.Equal(expectedPath, model.Path);
        Assert.Null(model.RedactedAt);
        Assert.Null(model.RedactedBy);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryVersion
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockMemoryVersion>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryVersion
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockMemoryVersion>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "memver_011CZkZBJq5dWxk9fVLNcPht";
        string expectedContentSha256 =
            "ba7936d94c84d948a2232088f78228f175df6a8353b2d5bc9228eee5794a0024";
        int expectedContentSizeBytes = 28;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        BetaManagedAgentsBedrockMemoryActor expectedCreatedBy =
            new BetaManagedAgentsBedrockSessionActor()
            {
                SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                SessionThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
                ToolUseID = "sevt_011CZkZHLu7fYzm1hXNPeRjv",
            };
        string expectedMemoryID = "mem_011CZkZ9X2dpNyB6YbtxvB6e";
        string expectedMemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd";
        ApiEnum<string, BetaManagedAgentsMemoryVersionOperation> expectedOperation =
            BetaManagedAgentsMemoryVersionOperation.Created;
        string expectedPath = "/preferences/formatting.md";
        JsonElement expectedType = JsonSerializer.SerializeToElement("memory_version");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Null(deserialized.Content);
        Assert.Equal(expectedContentSha256, deserialized.ContentSha256);
        Assert.Equal(expectedContentSizeBytes, deserialized.ContentSizeBytes);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreatedBy, deserialized.CreatedBy);
        Assert.Equal(expectedMemoryID, deserialized.MemoryID);
        Assert.Equal(expectedMemoryStoreID, deserialized.MemoryStoreID);
        Assert.Equal(expectedOperation, deserialized.Operation);
        Assert.Equal(expectedPath, deserialized.Path);
        Assert.Null(deserialized.RedactedAt);
        Assert.Null(deserialized.RedactedBy);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryVersion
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
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockMemoryVersion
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
        };

        BetaManagedAgentsBedrockMemoryVersion copied = new(model);

        Assert.Equal(model, copied);
    }
}
