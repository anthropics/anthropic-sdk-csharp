using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.Plugins;

namespace Anthropic.Tests.Models.Organization.Plugins;

public class PluginOwnerTest : TestBase
{
    [Fact]
    public void OrganizationValidationWorks()
    {
        PluginOwner value = new PluginOwnerOrganization();
        value.Validate();
    }

    [Fact]
    public void UserValidationWorks()
    {
        PluginOwner value = new PluginOwnerUser("user_01WxYzAbCdEfGhJkMnPqRsTu");
        value.Validate();
    }

    [Fact]
    public void OrganizationSerializationRoundtripWorks()
    {
        PluginOwner value = new PluginOwnerOrganization();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginOwner>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserSerializationRoundtripWorks()
    {
        PluginOwner value = new PluginOwnerUser("user_01WxYzAbCdEfGhJkMnPqRsTu");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PluginOwner>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void OrganizationTypeWorks()
    {
        PluginOwner value = new PluginOwnerOrganization();
        Assert.Equal(PluginOwnerTypeValue.Organization, value.Type.Value());
    }

    [Fact]
    public void UserTypeWorks()
    {
        PluginOwner value = new PluginOwnerUser("user_01WxYzAbCdEfGhJkMnPqRsTu");
        Assert.Equal(PluginOwnerTypeValue.User, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        PluginOwner value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "organization"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, PluginOwnerTypeValue> expectedType = PluginOwnerTypeValue.Organization;

        Assert.Equal(expectedType, value.Type);

        PluginOwner emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class PluginOwnerTypeValueTest : TestBase
{
    [Theory]
    [InlineData(PluginOwnerTypeValue.Organization)]
    [InlineData(PluginOwnerTypeValue.User)]
    public void Validation_Works(PluginOwnerTypeValue rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginOwnerTypeValue> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginOwnerTypeValue>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PluginOwnerTypeValue.Organization, 766532004, "organization")]
    [InlineData(PluginOwnerTypeValue.User, 415787312, "user")]
    public void EnumMemberSerializationRoundtrip_Works(
        PluginOwnerTypeValue rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PluginOwnerTypeValue> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PluginOwnerTypeValue>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, PluginOwnerTypeValue>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PluginOwnerTypeValue>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
