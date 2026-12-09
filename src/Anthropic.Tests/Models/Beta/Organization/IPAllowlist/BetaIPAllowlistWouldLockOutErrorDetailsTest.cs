using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.IPAllowlist;

namespace Anthropic.Tests.Models.Beta.Organization.IPAllowlist;

public class BetaIPAllowlistWouldLockOutErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaIPAllowlistWouldLockOutErrorDetails { CurrentIP = "current_ip" };

        string expectedCurrentIP = "current_ip";
        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "ip_allowlist_would_lock_out"
        );

        Assert.Equal(expectedCurrentIP, model.CurrentIP);
        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaIPAllowlistWouldLockOutErrorDetails { CurrentIP = "current_ip" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistWouldLockOutErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaIPAllowlistWouldLockOutErrorDetails { CurrentIP = "current_ip" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistWouldLockOutErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCurrentIP = "current_ip";
        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "ip_allowlist_would_lock_out"
        );

        Assert.Equal(expectedCurrentIP, deserialized.CurrentIP);
        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaIPAllowlistWouldLockOutErrorDetails { CurrentIP = "current_ip" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaIPAllowlistWouldLockOutErrorDetails { CurrentIP = "current_ip" };

        BetaIPAllowlistWouldLockOutErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
