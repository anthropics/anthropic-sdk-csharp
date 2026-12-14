using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.PluginMarketplaces;

namespace Anthropic.Tests.Models.Beta.Organization.PluginMarketplaces;

public class BetaPluginMarketplaceSourceTest : TestBase
{
    [Theory]
    [InlineData(BetaPluginMarketplaceSource.Directory)]
    [InlineData(BetaPluginMarketplaceSource.GitHub)]
    [InlineData(BetaPluginMarketplaceSource.GitLab)]
    [InlineData(BetaPluginMarketplaceSource.Manual)]
    [InlineData(BetaPluginMarketplaceSource.PublicGit)]
    public void Validation_Works(BetaPluginMarketplaceSource rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaPluginMarketplaceSource> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginMarketplaceSource>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaPluginMarketplaceSource.Directory, 0, "directory")]
    [InlineData(BetaPluginMarketplaceSource.GitHub, 1, "github")]
    [InlineData(BetaPluginMarketplaceSource.GitLab, 2, "gitlab")]
    [InlineData(BetaPluginMarketplaceSource.Manual, 3, "manual")]
    [InlineData(BetaPluginMarketplaceSource.PublicGit, 4, "public_git")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaPluginMarketplaceSource rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaPluginMarketplaceSource> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginMarketplaceSource>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginMarketplaceSource>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginMarketplaceSource>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
