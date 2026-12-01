using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.MemoryStores;

namespace Anthropic.Tests.Models.Beta.Bedrock.MemoryStores;

public class BedrockMemoryStoreListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BedrockMemoryStoreListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedByMe = true,
                    Name = "User Preferences",
                    ResourceArn = null,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
            NextPage = "page_N",
        };

        List<BetaManagedAgentsBedrockMemoryStoreListItem> expectedData =
        [
            new()
            {
                ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                ArchivedAt = null,
                CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                CreatedByMe = true,
                Name = "User Preferences",
                ResourceArn = null,
                UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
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
        var model = new BedrockMemoryStoreListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedByMe = true,
                    Name = "User Preferences",
                    ResourceArn = null,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
            NextPage = "page_N",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BedrockMemoryStoreListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BedrockMemoryStoreListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedByMe = true,
                    Name = "User Preferences",
                    ResourceArn = null,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
            NextPage = "page_N",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BedrockMemoryStoreListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaManagedAgentsBedrockMemoryStoreListItem> expectedData =
        [
            new()
            {
                ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                ArchivedAt = null,
                CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                CreatedByMe = true,
                Name = "User Preferences",
                ResourceArn = null,
                UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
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
        var model = new BedrockMemoryStoreListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedByMe = true,
                    Name = "User Preferences",
                    ResourceArn = null,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
            NextPage = "page_N",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BedrockMemoryStoreListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedByMe = true,
                    Name = "User Preferences",
                    ResourceArn = null,
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
            NextPage = "page_N",
        };

        BedrockMemoryStoreListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
