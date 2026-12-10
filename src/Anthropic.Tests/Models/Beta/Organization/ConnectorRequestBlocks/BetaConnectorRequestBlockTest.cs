using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;
using Anthropic.Models.Beta.Organization.Connectors;

namespace Anthropic.Tests.Models.Beta.Organization.ConnectorRequestBlocks;

public class BetaConnectorRequestBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaConnectorRequestBlock
        {
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DirectoryConnector = new()
            {
                ID = "id",
                Description = "description",
                DirectoryUrl = "directory_url",
                Name = "name",
                Url = "url",
            },
        };

        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaDirectoryConnector expectedDirectoryConnector = new()
        {
            ID = "id",
            Description = "description",
            DirectoryUrl = "directory_url",
            Name = "name",
            Url = "url",
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("connector_request_block");

        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedDirectoryConnector, model.DirectoryConnector);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaConnectorRequestBlock
        {
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DirectoryConnector = new()
            {
                ID = "id",
                Description = "description",
                DirectoryUrl = "directory_url",
                Name = "name",
                Url = "url",
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorRequestBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaConnectorRequestBlock
        {
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DirectoryConnector = new()
            {
                ID = "id",
                Description = "description",
                DirectoryUrl = "directory_url",
                Name = "name",
                Url = "url",
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorRequestBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        BetaDirectoryConnector expectedDirectoryConnector = new()
        {
            ID = "id",
            Description = "description",
            DirectoryUrl = "directory_url",
            Name = "name",
            Url = "url",
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("connector_request_block");

        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedDirectoryConnector, deserialized.DirectoryConnector);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaConnectorRequestBlock
        {
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DirectoryConnector = new()
            {
                ID = "id",
                Description = "description",
                DirectoryUrl = "directory_url",
                Name = "name",
                Url = "url",
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaConnectorRequestBlock
        {
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DirectoryConnector = new()
            {
                ID = "id",
                Description = "description",
                DirectoryUrl = "directory_url",
                Name = "name",
                Url = "url",
            },
        };

        BetaConnectorRequestBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}
