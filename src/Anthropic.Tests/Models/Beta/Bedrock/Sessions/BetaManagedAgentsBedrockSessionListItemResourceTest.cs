using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsBedrockSessionListItemResourceTest : TestBase
{
    [Fact]
    public void MemoryStoreValidationWorks()
    {
        BetaManagedAgentsBedrockSessionListItemResource value =
            new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
            {
                ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            };
        value.Validate();
    }

    [Fact]
    public void MemoryStoreSerializationRoundtripWorks()
    {
        BetaManagedAgentsBedrockSessionListItemResource value =
            new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
            {
                ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionListItemResource>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MemoryStoreTypeWorks()
    {
        BetaManagedAgentsBedrockSessionListItemResource value =
            new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
            {
                ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            };
        Assert.Equal(
            BetaManagedAgentsBedrockSessionListItemResourceType.MemoryStore,
            value.Type.Value()
        );
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaManagedAgentsBedrockSessionListItemResource value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "memory_store"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaManagedAgentsBedrockSessionListItemResourceType> expectedType =
            BetaManagedAgentsBedrockSessionListItemResourceType.MemoryStore;

        Assert.Equal(expectedType, value.Type);

        BetaManagedAgentsBedrockSessionListItemResource emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaManagedAgentsBedrockSessionListItemResourceTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockSessionListItemResourceType.MemoryStore)]
    public void Validation_Works(BetaManagedAgentsBedrockSessionListItemResourceType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockSessionListItemResourceType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionListItemResourceType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaManagedAgentsBedrockSessionListItemResourceType.MemoryStore,
        350288229,
        "memory_store"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockSessionListItemResourceType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockSessionListItemResourceType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionListItemResourceType>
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
            ApiEnum<string, BetaManagedAgentsBedrockSessionListItemResourceType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionListItemResourceType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
