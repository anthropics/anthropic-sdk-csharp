using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag;

public class BetaRepositoryRenamedErrorDetailsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaRepositoryRenamedErrorDetails
        {
            CurrentNames = new Dictionary<string, string>() { { "foo", "string" } },
        };

        Dictionary<string, string> expectedCurrentNames = new() { { "foo", "string" } };
        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement("repository_renamed");

        Assert.Equal(expectedCurrentNames.Count, model.CurrentNames.Count);
        foreach (var item in expectedCurrentNames)
        {
            Assert.True(model.CurrentNames.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.CurrentNames[item.Key]);
        }
        Assert.True(JsonElement.DeepEquals(expectedErrorCode, model.ErrorCode));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaRepositoryRenamedErrorDetails
        {
            CurrentNames = new Dictionary<string, string>() { { "foo", "string" } },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaRepositoryRenamedErrorDetails>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaRepositoryRenamedErrorDetails
        {
            CurrentNames = new Dictionary<string, string>() { { "foo", "string" } },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaRepositoryRenamedErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Dictionary<string, string> expectedCurrentNames = new() { { "foo", "string" } };
        JsonElement expectedErrorCode = JsonSerializer.SerializeToElement("repository_renamed");

        Assert.Equal(expectedCurrentNames.Count, deserialized.CurrentNames.Count);
        foreach (var item in expectedCurrentNames)
        {
            Assert.True(deserialized.CurrentNames.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.CurrentNames[item.Key]);
        }
        Assert.True(JsonElement.DeepEquals(expectedErrorCode, deserialized.ErrorCode));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaRepositoryRenamedErrorDetails
        {
            CurrentNames = new Dictionary<string, string>() { { "foo", "string" } },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaRepositoryRenamedErrorDetails
        {
            CurrentNames = new Dictionary<string, string>() { { "foo", "string" } },
        };

        BetaRepositoryRenamedErrorDetails copied = new(model);

        Assert.Equal(model, copied);
    }
}
