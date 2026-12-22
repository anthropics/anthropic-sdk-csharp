using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta;

namespace Anthropic.Tests.Models.Beta;

public class BetaCredentialAlreadyExistsErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaCredentialAlreadyExistsErrorDetails { CredentialID = "credential_id" };

        string expectedCredentialID = "credential_id";
        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "credential_already_exists"
        );

        Assert.Equal(expectedCredentialID, model.CredentialID);
        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaCredentialAlreadyExistsErrorDetails { CredentialID = "credential_id" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaCredentialAlreadyExistsErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaCredentialAlreadyExistsErrorDetails { CredentialID = "credential_id" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaCredentialAlreadyExistsErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCredentialID = "credential_id";
        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "credential_already_exists"
        );

        Assert.Equal(expectedCredentialID, deserialized.CredentialID);
        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaCredentialAlreadyExistsErrorDetails { CredentialID = "credential_id" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaCredentialAlreadyExistsErrorDetails { CredentialID = "credential_id" };

        BetaCredentialAlreadyExistsErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
