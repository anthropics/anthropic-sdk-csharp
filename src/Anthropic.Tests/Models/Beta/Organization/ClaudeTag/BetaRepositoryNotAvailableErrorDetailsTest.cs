using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag;

public class BetaRepositoryNotAvailableErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaRepositoryNotAvailableErrorDetails { Repositories = ["string"] };

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "repository_not_available"
        );
        List<string> expectedRepositories = ["string"];

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
        Assert.Equal(expectedRepositories.Count, model.Repositories.Count);
        for (int i = 0; i < expectedRepositories.Count; i++)
        {
            Assert.Equal(expectedRepositories[i], model.Repositories[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaRepositoryNotAvailableErrorDetails { Repositories = ["string"] };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaRepositoryNotAvailableErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaRepositoryNotAvailableErrorDetails { Repositories = ["string"] };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaRepositoryNotAvailableErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement(
            "repository_not_available"
        );
        List<string> expectedRepositories = ["string"];

        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
        Assert.Equal(expectedRepositories.Count, deserialized.Repositories.Count);
        for (int i = 0; i < expectedRepositories.Count; i++)
        {
            Assert.Equal(expectedRepositories[i], deserialized.Repositories[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaRepositoryNotAvailableErrorDetails { Repositories = ["string"] };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaRepositoryNotAvailableErrorDetails { Repositories = ["string"] };

        BetaRepositoryNotAvailableErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
