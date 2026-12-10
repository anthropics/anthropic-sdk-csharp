using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Connectors;

namespace Anthropic.Tests.Models.Beta.Organization.Connectors;

public class BetaDirectoryConnectorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaDirectoryConnector
        {
            ID = "id",
            Description = "description",
            DirectoryUrl = "directory_url",
            Name = "name",
            Url = "url",
        };

        string expectedID = "id";
        string expectedDescription = "description";
        string expectedDirectoryUrl = "directory_url";
        string expectedName = "name";
        JsonElement expectedType = JsonSerializer.SerializeToElement("directory_connector");
        string expectedUrl = "url";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedDirectoryUrl, model.DirectoryUrl);
        Assert.Equal(expectedName, model.Name);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUrl, model.Url);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaDirectoryConnector
        {
            ID = "id",
            Description = "description",
            DirectoryUrl = "directory_url",
            Name = "name",
            Url = "url",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaDirectoryConnector>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaDirectoryConnector
        {
            ID = "id",
            Description = "description",
            DirectoryUrl = "directory_url",
            Name = "name",
            Url = "url",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaDirectoryConnector>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedDescription = "description";
        string expectedDirectoryUrl = "directory_url";
        string expectedName = "name";
        JsonElement expectedType = JsonSerializer.SerializeToElement("directory_connector");
        string expectedUrl = "url";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedDirectoryUrl, deserialized.DirectoryUrl);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUrl, deserialized.Url);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaDirectoryConnector
        {
            ID = "id",
            Description = "description",
            DirectoryUrl = "directory_url",
            Name = "name",
            Url = "url",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaDirectoryConnector
        {
            ID = "id",
            Description = "description",
            DirectoryUrl = "directory_url",
            Name = "name",
            Url = "url",
        };

        BetaDirectoryConnector copied = new(model);

        Assert.Equal(model, copied);
    }
}
