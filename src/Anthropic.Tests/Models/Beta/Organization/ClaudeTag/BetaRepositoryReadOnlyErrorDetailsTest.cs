using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag;

public class BetaRepositoryReadOnlyErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaRepositoryReadOnlyErrorDetails { Repositories = ["string"] };

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement("repository_read_only");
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
        var model = new BetaRepositoryReadOnlyErrorDetails { Repositories = ["string"] };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaRepositoryReadOnlyErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaRepositoryReadOnlyErrorDetails { Repositories = ["string"] };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaRepositoryReadOnlyErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement("repository_read_only");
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
        var model = new BetaRepositoryReadOnlyErrorDetails { Repositories = ["string"] };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaRepositoryReadOnlyErrorDetails { Repositories = ["string"] };

        BetaRepositoryReadOnlyErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
