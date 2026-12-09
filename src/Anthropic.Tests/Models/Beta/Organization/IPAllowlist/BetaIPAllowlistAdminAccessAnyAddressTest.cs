using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.IPAllowlist;

namespace Anthropic.Tests.Models.Beta.Organization.IPAllowlist;

public class BetaIPAllowlistAdminAccessAnyAddressTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaIPAllowlistAdminAccessAnyAddress { };

        JsonElement expectedType = JsonSerializer.SerializeToElement("any_address");

        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaIPAllowlistAdminAccessAnyAddress { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistAdminAccessAnyAddress>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaIPAllowlistAdminAccessAnyAddress { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistAdminAccessAnyAddress>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedType = JsonSerializer.SerializeToElement("any_address");

        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaIPAllowlistAdminAccessAnyAddress { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaIPAllowlistAdminAccessAnyAddress { };

        BetaIPAllowlistAdminAccessAnyAddress copied = new(model);

        Assert.Equal(model, copied);
    }
}
