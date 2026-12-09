using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Connectors;

namespace Anthropic.Tests.Models.Beta.Organization.Connectors;

public class BetaConnectorRequiresSetupErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaConnectorRequiresSetupErrorDetails { Setup = Setup.OAuthClient };

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "connector_requires_setup"
        );
        ApiEnum<string, Setup> expectedSetup = Setup.OAuthClient;

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
        Assert.Equal(expectedSetup, model.Setup);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaConnectorRequiresSetupErrorDetails { Setup = Setup.OAuthClient };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorRequiresSetupErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaConnectorRequiresSetupErrorDetails { Setup = Setup.OAuthClient };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaConnectorRequiresSetupErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "connector_requires_setup"
        );
        ApiEnum<string, Setup> expectedSetup = Setup.OAuthClient;

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
        Assert.Equal(expectedSetup, deserialized.Setup);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaConnectorRequiresSetupErrorDetails { Setup = Setup.OAuthClient };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaConnectorRequiresSetupErrorDetails { Setup = Setup.OAuthClient };

        BetaConnectorRequiresSetupErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SetupTest : TestBase
{
    [Theory]
    [InlineData(Setup.InstallSettings)]
    [InlineData(Setup.OAuthClient)]
    [InlineData(Setup.OrganizationUrl)]
    [InlineData(Setup.OwnerAccount)]
    [InlineData(Setup.PublisherConfirmation)]
    [InlineData(Setup.UrlChoice)]
    public void Validation_Works(Setup rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Setup> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Setup>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Setup.InstallSettings, 29339351, "install_settings")]
    [InlineData(Setup.OAuthClient, 910324451, "oauth_client")]
    [InlineData(Setup.OrganizationUrl, 201214177, "organization_url")]
    [InlineData(Setup.OwnerAccount, 502957818, "owner_account")]
    [InlineData(Setup.PublisherConfirmation, 9457265, "publisher_confirmation")]
    [InlineData(Setup.UrlChoice, 1489693700, "url_choice")]
    public void EnumMemberSerializationRoundtrip_Works(Setup rawValue, int number, string apiValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Setup> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Setup>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, Setup>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Setup>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
