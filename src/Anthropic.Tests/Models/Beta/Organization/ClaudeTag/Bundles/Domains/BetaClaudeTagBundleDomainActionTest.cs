using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

public class BetaClaudeTagBundleDomainActionTest : TestBase
{
    [Fact]
    public void AllowValidationWorks()
    {
        BetaClaudeTagBundleDomainAction value = new BetaClaudeTagBundleDomainAllow();
        value.Validate();
    }

    [Fact]
    public void BlockValidationWorks()
    {
        BetaClaudeTagBundleDomainAction value = new BetaClaudeTagBundleDomainBlock();
        value.Validate();
    }

    [Fact]
    public void AllowSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleDomainAction value = new BetaClaudeTagBundleDomainAllow();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleDomainAction>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BlockSerializationRoundtripWorks()
    {
        BetaClaudeTagBundleDomainAction value = new BetaClaudeTagBundleDomainBlock();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleDomainAction>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AllowTypeWorks()
    {
        BetaClaudeTagBundleDomainAction value = new BetaClaudeTagBundleDomainAllow();
        Assert.Equal(BetaClaudeTagBundleDomainActionType.Allow, value.Type.Value());
    }

    [Fact]
    public void BlockTypeWorks()
    {
        BetaClaudeTagBundleDomainAction value = new BetaClaudeTagBundleDomainBlock();
        Assert.Equal(BetaClaudeTagBundleDomainActionType.Block, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaClaudeTagBundleDomainAction value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "allow"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaClaudeTagBundleDomainActionType> expectedType =
            BetaClaudeTagBundleDomainActionType.Allow;

        Assert.Equal(expectedType, value.Type);

        BetaClaudeTagBundleDomainAction emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaClaudeTagBundleDomainActionTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaClaudeTagBundleDomainActionType.Allow)]
    [InlineData(BetaClaudeTagBundleDomainActionType.Block)]
    public void Validation_Works(BetaClaudeTagBundleDomainActionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaClaudeTagBundleDomainActionType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaClaudeTagBundleDomainActionType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaClaudeTagBundleDomainActionType.Allow, 745158065, "allow")]
    [InlineData(BetaClaudeTagBundleDomainActionType.Block, 1944423634, "block")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaClaudeTagBundleDomainActionType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaClaudeTagBundleDomainActionType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaClaudeTagBundleDomainActionType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaClaudeTagBundleDomainActionType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaClaudeTagBundleDomainActionType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
