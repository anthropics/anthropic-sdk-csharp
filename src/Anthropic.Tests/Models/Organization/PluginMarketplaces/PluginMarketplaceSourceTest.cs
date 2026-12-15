using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.PluginMarketplaces;

namespace Anthropic.Tests.Models.Organization.PluginMarketplaces;

public class PluginMarketplaceSourceTest : TestBase
{
    [Theory]
    [InlineData(PluginMarketplaceSource.Directory)]
    [InlineData(PluginMarketplaceSource.GitHub)]
    [InlineData(PluginMarketplaceSource.GitLab)]
    [InlineData(PluginMarketplaceSource.Manual)]
    [InlineData(PluginMarketplaceSource.PublicGit)]
    public void Validation_Works(PluginMarketplaceSource rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginMarketplaceSource> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginMarketplaceSource>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PluginMarketplaceSource.Directory, 619648324, "directory")]
    [InlineData(PluginMarketplaceSource.GitHub, 1465133067, "github")]
    [InlineData(PluginMarketplaceSource.GitLab, 1134035564, "gitlab")]
    [InlineData(PluginMarketplaceSource.Manual, 971768543, "manual")]
    [InlineData(PluginMarketplaceSource.PublicGit, 1091417892, "public_git")]
    public void EnumMemberSerializationRoundtrip_Works(
        PluginMarketplaceSource rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginMarketplaceSource> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PluginMarketplaceSource>>(
            apiJson,
            ModelBase.SerializerOptions
        );

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginMarketplaceSource>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PluginMarketplaceSource>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
