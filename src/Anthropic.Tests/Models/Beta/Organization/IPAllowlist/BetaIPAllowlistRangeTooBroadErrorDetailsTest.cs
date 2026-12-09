using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.IPAllowlist;

namespace Anthropic.Tests.Models.Beta.Organization.IPAllowlist;

public class BetaIPAllowlistRangeTooBroadErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaIPAllowlistRangeTooBroadErrorDetails
        {
            IPRange = "ip_range",
            MinPrefixLength = 0,
        };

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "ip_allowlist_range_too_broad"
        );
        string expectedIPRange = "ip_range";
        long expectedMinPrefixLength = 0;

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
        Assert.Equal(expectedIPRange, model.IPRange);
        Assert.Equal(expectedMinPrefixLength, model.MinPrefixLength);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaIPAllowlistRangeTooBroadErrorDetails
        {
            IPRange = "ip_range",
            MinPrefixLength = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistRangeTooBroadErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaIPAllowlistRangeTooBroadErrorDetails
        {
            IPRange = "ip_range",
            MinPrefixLength = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistRangeTooBroadErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "ip_allowlist_range_too_broad"
        );
        string expectedIPRange = "ip_range";
        long expectedMinPrefixLength = 0;

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
        Assert.Equal(expectedIPRange, deserialized.IPRange);
        Assert.Equal(expectedMinPrefixLength, deserialized.MinPrefixLength);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaIPAllowlistRangeTooBroadErrorDetails
        {
            IPRange = "ip_range",
            MinPrefixLength = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaIPAllowlistRangeTooBroadErrorDetails
        {
            IPRange = "ip_range",
            MinPrefixLength = 0,
        };

        BetaIPAllowlistRangeTooBroadErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
