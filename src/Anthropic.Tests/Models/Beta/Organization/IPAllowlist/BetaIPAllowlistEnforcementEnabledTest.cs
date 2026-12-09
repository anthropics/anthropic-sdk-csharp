using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.IPAllowlist;

namespace Anthropic.Tests.Models.Beta.Organization.IPAllowlist;

public class BetaIPAllowlistEnforcementEnabledTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaIPAllowlistEnforcementEnabled
        {
            AdminAccess = new BetaIPAllowlistAdminAccessAnyAddress(),
        };

        BetaIPAllowlistAdminAccess expectedAdminAccess = new BetaIPAllowlistAdminAccessAnyAddress();
        JsonElement expectedType = JsonSerializer.SerializeToElement("enabled");

        Assert.Equal(expectedAdminAccess, model.AdminAccess);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaIPAllowlistEnforcementEnabled
        {
            AdminAccess = new BetaIPAllowlistAdminAccessAnyAddress(),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistEnforcementEnabled>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaIPAllowlistEnforcementEnabled
        {
            AdminAccess = new BetaIPAllowlistAdminAccessAnyAddress(),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistEnforcementEnabled>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        BetaIPAllowlistAdminAccess expectedAdminAccess = new BetaIPAllowlistAdminAccessAnyAddress();
        JsonElement expectedType = JsonSerializer.SerializeToElement("enabled");

        Assert.Equal(expectedAdminAccess, deserialized.AdminAccess);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaIPAllowlistEnforcementEnabled
        {
            AdminAccess = new BetaIPAllowlistAdminAccessAnyAddress(),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaIPAllowlistEnforcementEnabled
        {
            AdminAccess = new BetaIPAllowlistAdminAccessAnyAddress(),
        };

        BetaIPAllowlistEnforcementEnabled copied = new(model);

        Assert.Equal(model, copied);
    }
}
