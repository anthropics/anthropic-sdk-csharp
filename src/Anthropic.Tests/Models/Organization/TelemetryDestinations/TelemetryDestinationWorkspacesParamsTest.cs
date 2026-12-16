using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationWorkspacesParamsTest : TestBase
{
    [Fact]
    public void AllValidationWorks()
    {
        TelemetryDestinationWorkspacesParams value = new TelemetryDestinationWorkspacesAllParams();
        value.Validate();
    }

    [Fact]
    public void IncludeValidationWorks()
    {
        TelemetryDestinationWorkspacesParams value =
            new TelemetryDestinationWorkspacesIncludeParams() { WorkspaceIds = ["string"] };
        value.Validate();
    }

    [Fact]
    public void ExcludeValidationWorks()
    {
        TelemetryDestinationWorkspacesParams value =
            new TelemetryDestinationWorkspacesExcludeParams() { WorkspaceIds = ["string"] };
        value.Validate();
    }

    [Fact]
    public void AllSerializationRoundtripWorks()
    {
        TelemetryDestinationWorkspacesParams value = new TelemetryDestinationWorkspacesAllParams();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationWorkspacesParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void IncludeSerializationRoundtripWorks()
    {
        TelemetryDestinationWorkspacesParams value =
            new TelemetryDestinationWorkspacesIncludeParams() { WorkspaceIds = ["string"] };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationWorkspacesParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ExcludeSerializationRoundtripWorks()
    {
        TelemetryDestinationWorkspacesParams value =
            new TelemetryDestinationWorkspacesExcludeParams() { WorkspaceIds = ["string"] };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationWorkspacesParams>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AllTypeWorks()
    {
        TelemetryDestinationWorkspacesParams value = new TelemetryDestinationWorkspacesAllParams();
        Assert.Equal(TelemetryDestinationWorkspacesParamsType.All, value.Type.Value());
    }

    [Fact]
    public void IncludeTypeWorks()
    {
        TelemetryDestinationWorkspacesParams value =
            new TelemetryDestinationWorkspacesIncludeParams() { WorkspaceIds = ["string"] };
        Assert.Equal(TelemetryDestinationWorkspacesParamsType.Include, value.Type.Value());
    }

    [Fact]
    public void ExcludeTypeWorks()
    {
        TelemetryDestinationWorkspacesParams value =
            new TelemetryDestinationWorkspacesExcludeParams() { WorkspaceIds = ["string"] };
        Assert.Equal(TelemetryDestinationWorkspacesParamsType.Exclude, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        TelemetryDestinationWorkspacesParams value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "all",
                  "workspace_ids": [
                    "string"
                  ]
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, TelemetryDestinationWorkspacesParamsType> expectedType =
            TelemetryDestinationWorkspacesParamsType.All;
        List<string> expectedWorkspaceIds = ["string"];

        Assert.Equal(expectedType, value.Type);
        Assert.NotNull(value.WorkspaceIds);
        Assert.Equal(expectedWorkspaceIds.Count, value.WorkspaceIds.Count);
        for (int i = 0; i < expectedWorkspaceIds.Count; i++)
        {
            Assert.Equal(expectedWorkspaceIds[i], value.WorkspaceIds[i]);
        }

        TelemetryDestinationWorkspacesParams emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.WorkspaceIds);
    }
}

public class TelemetryDestinationWorkspacesParamsTypeTest : TestBase
{
    [Theory]
    [InlineData(TelemetryDestinationWorkspacesParamsType.All)]
    [InlineData(TelemetryDestinationWorkspacesParamsType.Include)]
    [InlineData(TelemetryDestinationWorkspacesParamsType.Exclude)]
    public void Validation_Works(TelemetryDestinationWorkspacesParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TelemetryDestinationWorkspacesParamsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, TelemetryDestinationWorkspacesParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(TelemetryDestinationWorkspacesParamsType.All, 779855910, "all")]
    [InlineData(TelemetryDestinationWorkspacesParamsType.Include, 366304452, "include")]
    [InlineData(TelemetryDestinationWorkspacesParamsType.Exclude, 482698297, "exclude")]
    public void EnumMemberSerializationRoundtrip_Works(
        TelemetryDestinationWorkspacesParamsType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TelemetryDestinationWorkspacesParamsType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TelemetryDestinationWorkspacesParamsType>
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
            ApiEnum<string, TelemetryDestinationWorkspacesParamsType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TelemetryDestinationWorkspacesParamsType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
