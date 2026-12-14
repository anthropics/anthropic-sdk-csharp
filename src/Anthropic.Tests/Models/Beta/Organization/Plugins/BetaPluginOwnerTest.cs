using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Plugins;

namespace Anthropic.Tests.Models.Beta.Organization.Plugins;

public class BetaPluginOwnerTest : TestBase
{
    [Fact]
    public void OrganizationValidationWorks()
    {
        BetaPluginOwner value = new BetaPluginOwnerOrganization();
        value.Validate();
    }

    [Fact]
    public void UserValidationWorks()
    {
        BetaPluginOwner value = new BetaPluginOwnerUser("user_01WxYzAbCdEfGhJkMnPqRsTu");
        value.Validate();
    }

    [Fact]
    public void OrganizationSerializationRoundtripWorks()
    {
        BetaPluginOwner value = new BetaPluginOwnerOrganization();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaPluginOwner>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserSerializationRoundtripWorks()
    {
        BetaPluginOwner value = new BetaPluginOwnerUser("user_01WxYzAbCdEfGhJkMnPqRsTu");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaPluginOwner>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void OrganizationTypeWorks()
    {
        BetaPluginOwner value = new BetaPluginOwnerOrganization();
        Assert.Equal(BetaPluginOwnerTypeValue.Organization, value.Type.Value());
    }

    [Fact]
    public void UserTypeWorks()
    {
        BetaPluginOwner value = new BetaPluginOwnerUser("user_01WxYzAbCdEfGhJkMnPqRsTu");
        Assert.Equal(BetaPluginOwnerTypeValue.User, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaPluginOwner value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "organization"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaPluginOwnerTypeValue> expectedType =
            BetaPluginOwnerTypeValue.Organization;

        Assert.Equal(expectedType, value.Type);

        BetaPluginOwner emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaPluginOwnerTypeValueTest : TestBase
{
    [Theory]
    [InlineData(BetaPluginOwnerTypeValue.Organization)]
    [InlineData(BetaPluginOwnerTypeValue.User)]
    public void Validation_Works(BetaPluginOwnerTypeValue rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaPluginOwnerTypeValue> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginOwnerTypeValue>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaPluginOwnerTypeValue.Organization, 766532004, "organization")]
    [InlineData(BetaPluginOwnerTypeValue.User, 415787312, "user")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaPluginOwnerTypeValue rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaPluginOwnerTypeValue> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginOwnerTypeValue>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginOwnerTypeValue>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaPluginOwnerTypeValue>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
