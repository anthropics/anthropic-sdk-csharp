using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ApiKeys;

namespace Anthropic.Tests.Models.Beta.Organization.ApiKeys;

public class BetaDeletedApiKeyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaDeletedApiKey { ApiKeyID = "admin_api_key_01BcDeFgHjKmNpQrStUvWxYz" };

        string expectedApiKeyID = "admin_api_key_01BcDeFgHjKmNpQrStUvWxYz";
        JsonElement expectedType = JsonSerializer.SerializeToElement("api_key_deleted");

        Assert.Equal(expectedApiKeyID, model.ApiKeyID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaDeletedApiKey { ApiKeyID = "admin_api_key_01BcDeFgHjKmNpQrStUvWxYz" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaDeletedApiKey>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaDeletedApiKey { ApiKeyID = "admin_api_key_01BcDeFgHjKmNpQrStUvWxYz" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaDeletedApiKey>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedApiKeyID = "admin_api_key_01BcDeFgHjKmNpQrStUvWxYz";
        JsonElement expectedType = JsonSerializer.SerializeToElement("api_key_deleted");

        Assert.Equal(expectedApiKeyID, deserialized.ApiKeyID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaDeletedApiKey { ApiKeyID = "admin_api_key_01BcDeFgHjKmNpQrStUvWxYz" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaDeletedApiKey { ApiKeyID = "admin_api_key_01BcDeFgHjKmNpQrStUvWxYz" };

        BetaDeletedApiKey copied = new(model);

        Assert.Equal(model, copied);
    }
}
