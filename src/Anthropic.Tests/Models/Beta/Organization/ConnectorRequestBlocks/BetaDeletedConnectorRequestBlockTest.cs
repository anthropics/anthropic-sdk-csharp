using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;

namespace Anthropic.Tests.Models.Beta.Organization.ConnectorRequestBlocks;

public class BetaDeletedConnectorRequestBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaDeletedConnectorRequestBlock
        {
            DirectoryConnectorID = "directory_connector_id",
        };

        string expectedDirectoryConnectorID = "directory_connector_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "connector_request_block_deleted"
        );

        Assert.Equal(expectedDirectoryConnectorID, model.DirectoryConnectorID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaDeletedConnectorRequestBlock
        {
            DirectoryConnectorID = "directory_connector_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaDeletedConnectorRequestBlock>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaDeletedConnectorRequestBlock
        {
            DirectoryConnectorID = "directory_connector_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaDeletedConnectorRequestBlock>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedDirectoryConnectorID = "directory_connector_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "connector_request_block_deleted"
        );

        Assert.Equal(expectedDirectoryConnectorID, deserialized.DirectoryConnectorID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaDeletedConnectorRequestBlock
        {
            DirectoryConnectorID = "directory_connector_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaDeletedConnectorRequestBlock
        {
            DirectoryConnectorID = "directory_connector_id",
        };

        BetaDeletedConnectorRequestBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}
