using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.TelemetryDestinations;

namespace Anthropic.Tests.Models.Organization.TelemetryDestinations;

public class TelemetryDestinationWorkspacesTest : TestBase
{
    [Fact]
    public void AllValidationWorks()
    {
        TelemetryDestinationWorkspaces value = new TelemetryDestinationWorkspacesAll();
        value.Validate();
    }

    [Fact]
    public void IncludeValidationWorks()
    {
        TelemetryDestinationWorkspaces value = new TelemetryDestinationWorkspacesInclude();
        value.Validate();
    }

    [Fact]
    public void ExcludeValidationWorks()
    {
        TelemetryDestinationWorkspaces value = new TelemetryDestinationWorkspacesExclude();
        value.Validate();
    }

    [Fact]
    public void AllSerializationRoundtripWorks()
    {
        TelemetryDestinationWorkspaces value = new TelemetryDestinationWorkspacesAll();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationWorkspaces>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void IncludeSerializationRoundtripWorks()
    {
        TelemetryDestinationWorkspaces value = new TelemetryDestinationWorkspacesInclude();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationWorkspaces>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ExcludeSerializationRoundtripWorks()
    {
        TelemetryDestinationWorkspaces value = new TelemetryDestinationWorkspacesExclude();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TelemetryDestinationWorkspaces>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AllTypeWorks()
    {
        TelemetryDestinationWorkspaces value = new TelemetryDestinationWorkspacesAll();
        Assert.Equal(TelemetryDestinationWorkspacesType.All, value.Type.Value());
    }

    [Fact]
    public void IncludeTypeWorks()
    {
        TelemetryDestinationWorkspaces value = new TelemetryDestinationWorkspacesInclude();
        Assert.Equal(TelemetryDestinationWorkspacesType.Include, value.Type.Value());
    }

    [Fact]
    public void ExcludeTypeWorks()
    {
        TelemetryDestinationWorkspaces value = new TelemetryDestinationWorkspacesExclude();
        Assert.Equal(TelemetryDestinationWorkspacesType.Exclude, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        TelemetryDestinationWorkspaces value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "all"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, TelemetryDestinationWorkspacesType> expectedType =
            TelemetryDestinationWorkspacesType.All;

        Assert.Equal(expectedType, value.Type);

        TelemetryDestinationWorkspaces emptyValue = new(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class TelemetryDestinationWorkspacesTypeTest : TestBase
{
    [Theory]
    [InlineData(TelemetryDestinationWorkspacesType.All)]
    [InlineData(TelemetryDestinationWorkspacesType.Include)]
    [InlineData(TelemetryDestinationWorkspacesType.Exclude)]
    public void Validation_Works(TelemetryDestinationWorkspacesType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TelemetryDestinationWorkspacesType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TelemetryDestinationWorkspacesType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(TelemetryDestinationWorkspacesType.All, 779855910, "all")]
    [InlineData(TelemetryDestinationWorkspacesType.Include, 366304452, "include")]
    [InlineData(TelemetryDestinationWorkspacesType.Exclude, 482698297, "exclude")]
    public void EnumMemberSerializationRoundtrip_Works(
        TelemetryDestinationWorkspacesType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TelemetryDestinationWorkspacesType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TelemetryDestinationWorkspacesType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TelemetryDestinationWorkspacesType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TelemetryDestinationWorkspacesType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
