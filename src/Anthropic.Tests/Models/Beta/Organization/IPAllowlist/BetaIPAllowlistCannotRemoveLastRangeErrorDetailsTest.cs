using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.IPAllowlist;

namespace Anthropic.Tests.Models.Beta.Organization.IPAllowlist;

public class BetaIPAllowlistCannotRemoveLastRangeErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaIPAllowlistCannotRemoveLastRangeErrorDetails { };

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "ip_allowlist_cannot_remove_last_range"
        );

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaIPAllowlistCannotRemoveLastRangeErrorDetails { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaIPAllowlistCannotRemoveLastRangeErrorDetails>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaIPAllowlistCannotRemoveLastRangeErrorDetails { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaIPAllowlistCannotRemoveLastRangeErrorDetails>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "ip_allowlist_cannot_remove_last_range"
        );

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaIPAllowlistCannotRemoveLastRangeErrorDetails { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaIPAllowlistCannotRemoveLastRangeErrorDetails { };

        BetaIPAllowlistCannotRemoveLastRangeErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
