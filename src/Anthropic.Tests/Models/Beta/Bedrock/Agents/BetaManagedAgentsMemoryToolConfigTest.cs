using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;
using Agents = Anthropic.Models.Beta.Agents;

namespace Anthropic.Tests.Models.Beta.Bedrock.Agents;

public class BetaManagedAgentsMemoryToolConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsMemoryToolConfig
        {
            Enabled = true,
            Name = BetaManagedAgentsMemoryToolName.MemoryList,
            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
            Type = BetaManagedAgentsMemoryToolName.MemoryList,
        };

        bool expectedEnabled = true;
        ApiEnum<string, BetaManagedAgentsMemoryToolName> expectedName =
            BetaManagedAgentsMemoryToolName.MemoryList;
        PermissionPolicy expectedPermissionPolicy =
            new Agents::BetaManagedAgentsAlwaysAllowPolicy();
        ApiEnum<string, BetaManagedAgentsMemoryToolName> expectedType =
            BetaManagedAgentsMemoryToolName.MemoryList;

        Assert.Equal(expectedEnabled, model.Enabled);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPermissionPolicy, model.PermissionPolicy);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsMemoryToolConfig
        {
            Enabled = true,
            Name = BetaManagedAgentsMemoryToolName.MemoryList,
            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
            Type = BetaManagedAgentsMemoryToolName.MemoryList,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMemoryToolConfig>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsMemoryToolConfig
        {
            Enabled = true,
            Name = BetaManagedAgentsMemoryToolName.MemoryList,
            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
            Type = BetaManagedAgentsMemoryToolName.MemoryList,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsMemoryToolConfig>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        bool expectedEnabled = true;
        ApiEnum<string, BetaManagedAgentsMemoryToolName> expectedName =
            BetaManagedAgentsMemoryToolName.MemoryList;
        PermissionPolicy expectedPermissionPolicy =
            new Agents::BetaManagedAgentsAlwaysAllowPolicy();
        ApiEnum<string, BetaManagedAgentsMemoryToolName> expectedType =
            BetaManagedAgentsMemoryToolName.MemoryList;

        Assert.Equal(expectedEnabled, deserialized.Enabled);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPermissionPolicy, deserialized.PermissionPolicy);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsMemoryToolConfig
        {
            Enabled = true,
            Name = BetaManagedAgentsMemoryToolName.MemoryList,
            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
            Type = BetaManagedAgentsMemoryToolName.MemoryList,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsMemoryToolConfig
        {
            Enabled = true,
            Name = BetaManagedAgentsMemoryToolName.MemoryList,
            PermissionPolicy = new Agents::BetaManagedAgentsAlwaysAllowPolicy(),
            Type = BetaManagedAgentsMemoryToolName.MemoryList,
        };

        BetaManagedAgentsMemoryToolConfig copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PermissionPolicyTest : TestBase
{
    [Fact]
    public void BetaManagedAgentsAlwaysAllowValidationWorks()
    {
        PermissionPolicy value = new Agents::BetaManagedAgentsAlwaysAllowPolicy();
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsAlwaysAskValidationWorks()
    {
        PermissionPolicy value = new Agents::BetaManagedAgentsAlwaysAskPolicy();
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsAutoValidationWorks()
    {
        PermissionPolicy value = new Agents::BetaManagedAgentsAutoPolicy();
        value.Validate();
    }

    [Fact]
    public void BetaManagedAgentsAlwaysAllowSerializationRoundtripWorks()
    {
        PermissionPolicy value = new Agents::BetaManagedAgentsAlwaysAllowPolicy();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PermissionPolicy>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsAlwaysAskSerializationRoundtripWorks()
    {
        PermissionPolicy value = new Agents::BetaManagedAgentsAlwaysAskPolicy();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PermissionPolicy>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsAutoSerializationRoundtripWorks()
    {
        PermissionPolicy value = new Agents::BetaManagedAgentsAutoPolicy();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PermissionPolicy>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaManagedAgentsAlwaysAllowTypeWorks()
    {
        PermissionPolicy value = new Agents::BetaManagedAgentsAlwaysAllowPolicy();
        Assert.Equal(PermissionPolicyType.AlwaysAllow, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsAlwaysAskTypeWorks()
    {
        PermissionPolicy value = new Agents::BetaManagedAgentsAlwaysAskPolicy();
        Assert.Equal(PermissionPolicyType.AlwaysAsk, value.Type.Value());
    }

    [Fact]
    public void BetaManagedAgentsAutoTypeWorks()
    {
        PermissionPolicy value = new Agents::BetaManagedAgentsAutoPolicy();
        Assert.Equal(PermissionPolicyType.Auto, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        PermissionPolicy value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "always_allow"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, PermissionPolicyType> expectedType = PermissionPolicyType.AlwaysAllow;

        Assert.Equal(expectedType, value.Type);

        PermissionPolicy emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class PermissionPolicyTypeTest : TestBase
{
    [Theory]
    [InlineData(PermissionPolicyType.AlwaysAllow)]
    [InlineData(PermissionPolicyType.AlwaysAsk)]
    [InlineData(PermissionPolicyType.Auto)]
    public void Validation_Works(PermissionPolicyType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PermissionPolicyType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PermissionPolicyType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PermissionPolicyType.AlwaysAllow, 1259002642, "always_allow")]
    [InlineData(PermissionPolicyType.AlwaysAsk, 1970130969, "always_ask")]
    [InlineData(PermissionPolicyType.Auto, 832772817, "auto")]
    public void EnumMemberSerializationRoundtrip_Works(
        PermissionPolicyType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PermissionPolicyType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PermissionPolicyType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, PermissionPolicyType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PermissionPolicyType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
