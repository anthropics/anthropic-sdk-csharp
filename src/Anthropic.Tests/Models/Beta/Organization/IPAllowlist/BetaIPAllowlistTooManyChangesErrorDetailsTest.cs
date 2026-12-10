using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.IPAllowlist;

namespace Anthropic.Tests.Models.Beta.Organization.IPAllowlist;

public class BetaIPAllowlistTooManyChangesErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaIPAllowlistTooManyChangesErrorDetails
        {
            Added = 0,
            MaxChanges = 0,
            Removed = 0,
        };

        long expectedAdded = 0;
        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "ip_allowlist_too_many_changes"
        );
        long expectedMaxChanges = 0;
        long expectedRemoved = 0;

        Assert.Equal(expectedAdded, model.Added);
        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
        Assert.Equal(expectedMaxChanges, model.MaxChanges);
        Assert.Equal(expectedRemoved, model.Removed);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaIPAllowlistTooManyChangesErrorDetails
        {
            Added = 0,
            MaxChanges = 0,
            Removed = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistTooManyChangesErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaIPAllowlistTooManyChangesErrorDetails
        {
            Added = 0,
            MaxChanges = 0,
            Removed = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistTooManyChangesErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        long expectedAdded = 0;
        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "ip_allowlist_too_many_changes"
        );
        long expectedMaxChanges = 0;
        long expectedRemoved = 0;

        Assert.Equal(expectedAdded, deserialized.Added);
        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
        Assert.Equal(expectedMaxChanges, deserialized.MaxChanges);
        Assert.Equal(expectedRemoved, deserialized.Removed);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaIPAllowlistTooManyChangesErrorDetails
        {
            Added = 0,
            MaxChanges = 0,
            Removed = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaIPAllowlistTooManyChangesErrorDetails
        {
            Added = 0,
            MaxChanges = 0,
            Removed = 0,
        };

        BetaIPAllowlistTooManyChangesErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
