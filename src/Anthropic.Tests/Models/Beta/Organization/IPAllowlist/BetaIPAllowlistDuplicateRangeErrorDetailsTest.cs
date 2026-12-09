using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.IPAllowlist;

namespace Anthropic.Tests.Models.Beta.Organization.IPAllowlist;

public class BetaIPAllowlistDuplicateRangeErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaIPAllowlistDuplicateRangeErrorDetails { IPRange = "ip_range" };

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "ip_allowlist_duplicate_range"
        );
        string expectedIPRange = "ip_range";

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
        Assert.Equal(expectedIPRange, model.IPRange);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaIPAllowlistDuplicateRangeErrorDetails { IPRange = "ip_range" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistDuplicateRangeErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaIPAllowlistDuplicateRangeErrorDetails { IPRange = "ip_range" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistDuplicateRangeErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "ip_allowlist_duplicate_range"
        );
        string expectedIPRange = "ip_range";

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
        Assert.Equal(expectedIPRange, deserialized.IPRange);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaIPAllowlistDuplicateRangeErrorDetails { IPRange = "ip_range" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaIPAllowlistDuplicateRangeErrorDetails { IPRange = "ip_range" };

        BetaIPAllowlistDuplicateRangeErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
