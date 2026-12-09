using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.IPAllowlist;

namespace Anthropic.Tests.Models.Beta.Organization.IPAllowlist;

public class BetaIPAllowlistTooManyRangesErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaIPAllowlistTooManyRangesErrorDetails { MaxRanges = 0 };

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "ip_allowlist_too_many_ranges"
        );
        long expectedMaxRanges = 0;

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
        Assert.Equal(expectedMaxRanges, model.MaxRanges);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaIPAllowlistTooManyRangesErrorDetails { MaxRanges = 0 };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistTooManyRangesErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaIPAllowlistTooManyRangesErrorDetails { MaxRanges = 0 };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistTooManyRangesErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "ip_allowlist_too_many_ranges"
        );
        long expectedMaxRanges = 0;

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
        Assert.Equal(expectedMaxRanges, deserialized.MaxRanges);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaIPAllowlistTooManyRangesErrorDetails { MaxRanges = 0 };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaIPAllowlistTooManyRangesErrorDetails { MaxRanges = 0 };

        BetaIPAllowlistTooManyRangesErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
