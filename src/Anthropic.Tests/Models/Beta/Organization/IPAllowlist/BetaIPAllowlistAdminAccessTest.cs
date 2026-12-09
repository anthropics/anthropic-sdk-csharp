using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.IPAllowlist;

namespace Anthropic.Tests.Models.Beta.Organization.IPAllowlist;

public class BetaIPAllowlistAdminAccessTest : TestBase
{
    [Fact]
    public void AnyAddressValidationWorks()
    {
        BetaIPAllowlistAdminAccess value = new BetaIPAllowlistAdminAccessAnyAddress();
        value.Validate();
    }

    [Fact]
    public void ListedAddressesOnlyValidationWorks()
    {
        BetaIPAllowlistAdminAccess value = new BetaIPAllowlistAdminAccessListedAddressesOnly();
        value.Validate();
    }

    [Fact]
    public void AnyAddressSerializationRoundtripWorks()
    {
        BetaIPAllowlistAdminAccess value = new BetaIPAllowlistAdminAccessAnyAddress();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistAdminAccess>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ListedAddressesOnlySerializationRoundtripWorks()
    {
        BetaIPAllowlistAdminAccess value = new BetaIPAllowlistAdminAccessListedAddressesOnly();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistAdminAccess>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AnyAddressTypeWorks()
    {
        BetaIPAllowlistAdminAccess value = new BetaIPAllowlistAdminAccessAnyAddress();
        Assert.Equal(BetaIPAllowlistAdminAccessType.AnyAddress, value.Type.Value());
    }

    [Fact]
    public void ListedAddressesOnlyTypeWorks()
    {
        BetaIPAllowlistAdminAccess value = new BetaIPAllowlistAdminAccessListedAddressesOnly();
        Assert.Equal(BetaIPAllowlistAdminAccessType.ListedAddressesOnly, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaIPAllowlistAdminAccess value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "any_address"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaIPAllowlistAdminAccessType> expectedType =
            BetaIPAllowlistAdminAccessType.AnyAddress;

        Assert.Equal(expectedType, value.Type);

        BetaIPAllowlistAdminAccess emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaIPAllowlistAdminAccessTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaIPAllowlistAdminAccessType.AnyAddress)]
    [InlineData(BetaIPAllowlistAdminAccessType.ListedAddressesOnly)]
    public void Validation_Works(BetaIPAllowlistAdminAccessType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaIPAllowlistAdminAccessType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaIPAllowlistAdminAccessType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaIPAllowlistAdminAccessType.AnyAddress, 1887861538, "any_address")]
    [InlineData(
        BetaIPAllowlistAdminAccessType.ListedAddressesOnly,
        1545793281,
        "listed_addresses_only"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaIPAllowlistAdminAccessType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaIPAllowlistAdminAccessType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaIPAllowlistAdminAccessType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaIPAllowlistAdminAccessType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaIPAllowlistAdminAccessType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
