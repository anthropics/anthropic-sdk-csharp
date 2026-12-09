using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaWaitTool20261101Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaWaitTool20261101
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            MaxWaitSeconds = 1,
        };

        JsonElement expectedName = JsonSerializer.SerializeToElement("wait");
        JsonElement expectedType = JsonSerializer.SerializeToElement("wait_20261101");
        BetaCacheControlEphemeral expectedCacheControl = new() { Ttl = Ttl.Ttl5m };
        long expectedMaxWaitSeconds = 1;

        Assert.True(JsonElement.DeepEquals(expectedName, model.Name));
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedCacheControl, model.CacheControl);
        Assert.Equal(expectedMaxWaitSeconds, model.MaxWaitSeconds);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaWaitTool20261101
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            MaxWaitSeconds = 1,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWaitTool20261101>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaWaitTool20261101
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            MaxWaitSeconds = 1,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWaitTool20261101>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedName = JsonSerializer.SerializeToElement("wait");
        JsonElement expectedType = JsonSerializer.SerializeToElement("wait_20261101");
        BetaCacheControlEphemeral expectedCacheControl = new() { Ttl = Ttl.Ttl5m };
        long expectedMaxWaitSeconds = 1;

        Assert.True(JsonElement.DeepEquals(expectedName, deserialized.Name));
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedCacheControl, deserialized.CacheControl);
        Assert.Equal(expectedMaxWaitSeconds, deserialized.MaxWaitSeconds);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaWaitTool20261101
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            MaxWaitSeconds = 1,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaWaitTool20261101 { CacheControl = new() { Ttl = Ttl.Ttl5m } };

        Assert.Null(model.MaxWaitSeconds);
        Assert.False(model.RawData.ContainsKey("max_wait_seconds"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaWaitTool20261101 { CacheControl = new() { Ttl = Ttl.Ttl5m } };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BetaWaitTool20261101
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },

            // Null should be interpreted as omitted for these properties
            MaxWaitSeconds = null,
        };

        Assert.Null(model.MaxWaitSeconds);
        Assert.False(model.RawData.ContainsKey("max_wait_seconds"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new BetaWaitTool20261101
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            MaxWaitSeconds = 1,
        } with
        {
            // Null should be interpreted as omitted for these properties
            MaxWaitSeconds = null,
        };

        Assert.Null(model.MaxWaitSeconds);
        Assert.False(model.RawData.ContainsKey("max_wait_seconds"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaWaitTool20261101
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },

            // Null should be interpreted as omitted for these properties
            MaxWaitSeconds = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaWaitTool20261101 { MaxWaitSeconds = 1 };

        Assert.Null(model.CacheControl);
        Assert.False(model.RawData.ContainsKey("cache_control"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaWaitTool20261101 { MaxWaitSeconds = 1 };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaWaitTool20261101
        {
            MaxWaitSeconds = 1,

            CacheControl = null,
        };

        Assert.Null(model.CacheControl);
        Assert.True(model.RawData.ContainsKey("cache_control"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaWaitTool20261101
        {
            MaxWaitSeconds = 1,

            CacheControl = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaWaitTool20261101
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            MaxWaitSeconds = 1,
        };

        BetaWaitTool20261101 copied = new(model);

        Assert.Equal(model, copied);
    }
}
