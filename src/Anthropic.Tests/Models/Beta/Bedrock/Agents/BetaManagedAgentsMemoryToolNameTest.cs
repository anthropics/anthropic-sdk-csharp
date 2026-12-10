using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsMemoryToolNameTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsMemoryToolName.MemoryList)]
    [InlineData(BetaManagedAgentsMemoryToolName.MemoryRead)]
    [InlineData(BetaManagedAgentsMemoryToolName.MemorySearch)]
    [InlineData(BetaManagedAgentsMemoryToolName.MemoryWrite)]
    [InlineData(BetaManagedAgentsMemoryToolName.MemoryStrReplace)]
    [InlineData(BetaManagedAgentsMemoryToolName.MemoryAppend)]
    [InlineData(BetaManagedAgentsMemoryToolName.MemoryDelete)]
    public void Validation_Works(BetaManagedAgentsMemoryToolName rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsMemoryToolName> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaManagedAgentsMemoryToolName>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaManagedAgentsMemoryToolName.MemoryList, 1284921969, "memory_list")]
    [InlineData(BetaManagedAgentsMemoryToolName.MemoryRead, 1034190691, "memory_read")]
    [InlineData(BetaManagedAgentsMemoryToolName.MemorySearch, 1047696447, "memory_search")]
    [InlineData(BetaManagedAgentsMemoryToolName.MemoryWrite, 1883955186, "memory_write")]
    [InlineData(BetaManagedAgentsMemoryToolName.MemoryStrReplace, 878308373, "memory_str_replace")]
    [InlineData(BetaManagedAgentsMemoryToolName.MemoryAppend, 1494417517, "memory_append")]
    [InlineData(BetaManagedAgentsMemoryToolName.MemoryDelete, 422605400, "memory_delete")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsMemoryToolName rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsMemoryToolName> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMemoryToolName>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaManagedAgentsMemoryToolName>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsMemoryToolName>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
