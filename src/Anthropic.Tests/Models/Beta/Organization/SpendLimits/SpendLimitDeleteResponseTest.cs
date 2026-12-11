using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.SpendLimits;

namespace Anthropic.Tests.Models.Beta.Organization.SpendLimits;

public class SpendLimitDeleteResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SpendLimitDeleteResponse { ID = "id", SpendLimitID = "spend_limit_id" };

        string expectedID = "id";
        string expectedSpendLimitID = "spend_limit_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("spend_limit_deleted");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedSpendLimitID, model.SpendLimitID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SpendLimitDeleteResponse { ID = "id", SpendLimitID = "spend_limit_id" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SpendLimitDeleteResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SpendLimitDeleteResponse { ID = "id", SpendLimitID = "spend_limit_id" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SpendLimitDeleteResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedSpendLimitID = "spend_limit_id";
        JsonElement expectedType = JsonSerializer.SerializeToElement("spend_limit_deleted");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedSpendLimitID, deserialized.SpendLimitID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SpendLimitDeleteResponse { ID = "id", SpendLimitID = "spend_limit_id" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SpendLimitDeleteResponse { ID = "id", SpendLimitID = "spend_limit_id" };

        SpendLimitDeleteResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
