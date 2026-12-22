using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

public class BetaClaudeTagBundleDomainMethodTest : TestBase
{
    [Theory]
    [InlineData(BetaClaudeTagBundleDomainMethod.Get)]
    [InlineData(BetaClaudeTagBundleDomainMethod.Head)]
    [InlineData(BetaClaudeTagBundleDomainMethod.Post)]
    [InlineData(BetaClaudeTagBundleDomainMethod.Put)]
    [InlineData(BetaClaudeTagBundleDomainMethod.Patch)]
    [InlineData(BetaClaudeTagBundleDomainMethod.Delete)]
    [InlineData(BetaClaudeTagBundleDomainMethod.Options)]
    public void Validation_Works(BetaClaudeTagBundleDomainMethod rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaClaudeTagBundleDomainMethod> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaClaudeTagBundleDomainMethod>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaClaudeTagBundleDomainMethod.Get, 41522495, "GET")]
    [InlineData(BetaClaudeTagBundleDomainMethod.Head, 1869772933, "HEAD")]
    [InlineData(BetaClaudeTagBundleDomainMethod.Post, 1916181876, "POST")]
    [InlineData(BetaClaudeTagBundleDomainMethod.Put, 1200652073, "PUT")]
    [InlineData(BetaClaudeTagBundleDomainMethod.Patch, 1904865287, "PATCH")]
    [InlineData(BetaClaudeTagBundleDomainMethod.Delete, 1387442019, "DELETE")]
    [InlineData(BetaClaudeTagBundleDomainMethod.Options, 2069558025, "OPTIONS")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaClaudeTagBundleDomainMethod rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaClaudeTagBundleDomainMethod> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaClaudeTagBundleDomainMethod>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaClaudeTagBundleDomainMethod>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaClaudeTagBundleDomainMethod>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
