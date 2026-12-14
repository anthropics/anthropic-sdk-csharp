using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.ApiKeys;

namespace Anthropic.Tests.Models.Organization.ApiKeys;

public class ApiKeyTypeTest : TestBase
{
    [Theory]
    [InlineData(ApiKeyType.LegacyAdmin)]
    [InlineData(ApiKeyType.LegacyWorkspace)]
    [InlineData(ApiKeyType.ServiceAccount)]
    [InlineData(ApiKeyType.User)]
    public void Validation_Works(ApiKeyType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ApiKeyType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ApiKeyType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ApiKeyType.LegacyAdmin, 1816625375, "legacy_admin")]
    [InlineData(ApiKeyType.LegacyWorkspace, 1259647890, "legacy_workspace")]
    [InlineData(ApiKeyType.ServiceAccount, 1915688835, "service_account")]
    [InlineData(ApiKeyType.User, 415787312, "user")]
    public void EnumMemberSerializationRoundtrip_Works(
        ApiKeyType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ApiKeyType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ApiKeyType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, ApiKeyType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ApiKeyType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
