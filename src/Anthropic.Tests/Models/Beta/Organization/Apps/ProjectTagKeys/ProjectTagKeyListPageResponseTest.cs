using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

namespace Anthropic.Tests.Models.Beta.Organization.Apps.ProjectTagKeys;

public class ProjectTagKeyListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ProjectTagKeyListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    AllowAnyValue = true,
                    AllowOnChatsAndSessions = true,
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Key = "key",
                },
            ],
            NextPage = "next_page",
        };

        List<BetaProjectTagKey> expectedData =
        [
            new()
            {
                ID = "id",
                AllowAnyValue = true,
                AllowOnChatsAndSessions = true,
                ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Key = "key",
            },
        ];
        string expectedNextPage = "next_page";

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
        var model = new ProjectTagKeyListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    AllowAnyValue = true,
                    AllowOnChatsAndSessions = true,
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Key = "key",
                },
            ],
            NextPage = "next_page",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProjectTagKeyListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ProjectTagKeyListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    AllowAnyValue = true,
                    AllowOnChatsAndSessions = true,
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Key = "key",
                },
            ],
            NextPage = "next_page",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProjectTagKeyListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaProjectTagKey> expectedData =
        [
            new()
            {
                ID = "id",
                AllowAnyValue = true,
                AllowOnChatsAndSessions = true,
                ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Key = "key",
            },
        ];
        string expectedNextPage = "next_page";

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
        var model = new ProjectTagKeyListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    AllowAnyValue = true,
                    AllowOnChatsAndSessions = true,
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Key = "key",
                },
            ],
            NextPage = "next_page",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ProjectTagKeyListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    AllowAnyValue = true,
                    AllowOnChatsAndSessions = true,
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Key = "key",
                },
            ],
            NextPage = "next_page",
        };

        ProjectTagKeyListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
