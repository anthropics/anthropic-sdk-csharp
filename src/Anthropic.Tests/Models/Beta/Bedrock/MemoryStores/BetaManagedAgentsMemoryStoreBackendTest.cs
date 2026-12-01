using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.MemoryStores;

namespace Anthropic.Tests.Models.Beta.Bedrock.MemoryStores;

public class BetaManagedAgentsMemoryStoreBackendTest : TestBase
{
    [Fact]
    public void ManagedValidationWorks()
    {
        BetaManagedAgentsMemoryStoreBackend value =
            new BetaManagedAgentsManagedMemoryStoreBackend();
        value.Validate();
    }

    [Fact]
    public void ManagedSerializationRoundtripWorks()
    {
        BetaManagedAgentsMemoryStoreBackend value =
            new BetaManagedAgentsManagedMemoryStoreBackend();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMemoryStoreBackend>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ManagedTypeWorks()
    {
        BetaManagedAgentsMemoryStoreBackend value =
            new BetaManagedAgentsManagedMemoryStoreBackend();
        Assert.Equal(BetaManagedAgentsMemoryStoreBackendType.Managed, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsMemoryStoreBackend value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "managed"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsMemoryStoreBackendType> expectedType =
            BetaManagedAgentsMemoryStoreBackendType.Managed;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsMemoryStoreBackend emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsMemoryStoreBackendTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsMemoryStoreBackendType.Managed)]
    public void Validation_Works(BetaManagedAgentsMemoryStoreBackendType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsMemoryStoreBackendType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMemoryStoreBackendType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsMemoryStoreBackendType.Managed, 1312388411, "managed")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsMemoryStoreBackendType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsMemoryStoreBackendType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMemoryStoreBackendType>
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
            ApiEnum<string, BetaManagedAgentsMemoryStoreBackendType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMemoryStoreBackendType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
