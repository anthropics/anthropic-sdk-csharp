using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.PluginMarketplaces;

namespace Anthropic.Tests.Models.Organization.PluginMarketplaces;

public class PluginMarketplaceValidationPluginErrorObjectTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PluginMarketplaceValidationPluginErrorObject
        {
            Error = "error",
            ErrorCode = "marketplace_sync_plugin_missing_manifest",
            Name = "name",
        };

        string expectedError = "error";
        string expectedErrorCode = "marketplace_sync_plugin_missing_manifest";
        string expectedName = "name";

        Assert.Equal(expectedError, model.Error);
        Assert.Equal(expectedErrorCode, model.ErrorCode);
        Assert.Equal(expectedName, model.Name);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PluginMarketplaceValidationPluginErrorObject
        {
            Error = "error",
            ErrorCode = "marketplace_sync_plugin_missing_manifest",
            Name = "name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginMarketplaceValidationPluginErrorObject>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PluginMarketplaceValidationPluginErrorObject
        {
            Error = "error",
            ErrorCode = "marketplace_sync_plugin_missing_manifest",
            Name = "name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginMarketplaceValidationPluginErrorObject>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedError = "error";
        string expectedErrorCode = "marketplace_sync_plugin_missing_manifest";
        string expectedName = "name";

        Assert.Equal(expectedError, deserialized.Error);
        Assert.Equal(expectedErrorCode, deserialized.ErrorCode);
        Assert.Equal(expectedName, deserialized.Name);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PluginMarketplaceValidationPluginErrorObject
        {
            Error = "error",
            ErrorCode = "marketplace_sync_plugin_missing_manifest",
            Name = "name",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PluginMarketplaceValidationPluginErrorObject
        {
            Error = "error",
            ErrorCode = "marketplace_sync_plugin_missing_manifest",
            Name = "name",
        };

        PluginMarketplaceValidationPluginErrorObject copied = new(model);

        Assert.Equal(model, copied);
    }
}
