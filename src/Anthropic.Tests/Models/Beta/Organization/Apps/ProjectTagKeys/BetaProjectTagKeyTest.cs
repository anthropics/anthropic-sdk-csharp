using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

namespace Anthropic.Tests.Models.Beta.Organization.Apps.ProjectTagKeys;

public class BetaProjectTagKeyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaProjectTagKey
        {
            ID = "id",
            AllowAnyValue = true,
            AllowOnChatsAndSessions = true,
            ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Key = "key",
        };

        string expectedID = "id";
        bool expectedAllowAnyValue = true;
        bool expectedAllowOnChatsAndSessions = true;
        DateTimeOffset expectedArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedKey = "key";
        JsonElement expectedType = JsonSerializer.SerializeToElement("project_tag_key");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAllowAnyValue, model.AllowAnyValue);
        Assert.Equal(expectedAllowOnChatsAndSessions, model.AllowOnChatsAndSessions);
        Assert.Equal(expectedArchivedAt, model.ArchivedAt);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedKey, model.Key);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaProjectTagKey
        {
            ID = "id",
            AllowAnyValue = true,
            AllowOnChatsAndSessions = true,
            ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Key = "key",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaProjectTagKey>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaProjectTagKey
        {
            ID = "id",
            AllowAnyValue = true,
            AllowOnChatsAndSessions = true,
            ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Key = "key",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaProjectTagKey>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        bool expectedAllowAnyValue = true;
        bool expectedAllowOnChatsAndSessions = true;
        DateTimeOffset expectedArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedKey = "key";
        JsonElement expectedType = JsonSerializer.SerializeToElement("project_tag_key");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAllowAnyValue, deserialized.AllowAnyValue);
        Assert.Equal(expectedAllowOnChatsAndSessions, deserialized.AllowOnChatsAndSessions);
        Assert.Equal(expectedArchivedAt, deserialized.ArchivedAt);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedKey, deserialized.Key);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaProjectTagKey
        {
            ID = "id",
            AllowAnyValue = true,
            AllowOnChatsAndSessions = true,
            ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Key = "key",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaProjectTagKey
        {
            ID = "id",
            AllowAnyValue = true,
            AllowOnChatsAndSessions = true,
            ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Key = "key",
        };

        BetaProjectTagKey copied = new(model);

        Assert.Equal(model, copied);
    }
}
