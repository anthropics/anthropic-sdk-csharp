using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.ApiKeys;

namespace Anthropic.Tests.Models.Beta.Organization.ApiKeys;

public class BetaApiKeyTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaApiKeyType.LegacyAdmin)]
    [InlineData(BetaApiKeyType.LegacyWorkspace)]
    [InlineData(BetaApiKeyType.ServiceAccount)]
    [InlineData(BetaApiKeyType.User)]
    public void Validation_Works(BetaApiKeyType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaApiKeyType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaApiKeyType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaApiKeyType.LegacyAdmin, 1816625375, "legacy_admin")]
    [InlineData(BetaApiKeyType.LegacyWorkspace, 1259647890, "legacy_workspace")]
    [InlineData(BetaApiKeyType.ServiceAccount, 1915688835, "service_account")]
    [InlineData(BetaApiKeyType.User, 415787312, "user")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaApiKeyType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaApiKeyType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaApiKeyType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaApiKeyType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaApiKeyType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
