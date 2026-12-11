using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Repositories;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Repositories;

public class BetaClaudeTagBundleRepositoriesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleRepositories
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            ReadOnlyRepositories = ["acme/docs"],
            Repositories = ["acme/api", "acme-labs/*"],
        };

        string expectedBundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq";
        List<string> expectedReadOnlyRepositories = ["acme/docs"];
        List<string> expectedRepositories = ["acme/api", "acme-labs/*"];
        JsonElement expectedType = JsonSerializer.SerializeToElement("bundle_repositories");

        Assert.Equal(expectedBundleID, model.BundleID);
        Assert.Equal(expectedReadOnlyRepositories.Count, model.ReadOnlyRepositories.Count);
        for (int i = 0; i < expectedReadOnlyRepositories.Count; i++)
        {
            Assert.Equal(expectedReadOnlyRepositories[i], model.ReadOnlyRepositories[i]);
        }
        Assert.Equal(expectedRepositories.Count, model.Repositories.Count);
        for (int i = 0; i < expectedRepositories.Count; i++)
        {
            Assert.Equal(expectedRepositories[i], model.Repositories[i]);
        }
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleRepositories
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            ReadOnlyRepositories = ["acme/docs"],
            Repositories = ["acme/api", "acme-labs/*"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleRepositories>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagBundleRepositories
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            ReadOnlyRepositories = ["acme/docs"],
            Repositories = ["acme/api", "acme-labs/*"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleRepositories>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq";
        List<string> expectedReadOnlyRepositories = ["acme/docs"];
        List<string> expectedRepositories = ["acme/api", "acme-labs/*"];
        JsonElement expectedType = JsonSerializer.SerializeToElement("bundle_repositories");

        Assert.Equal(expectedBundleID, deserialized.BundleID);
        Assert.Equal(expectedReadOnlyRepositories.Count, deserialized.ReadOnlyRepositories.Count);
        for (int i = 0; i < expectedReadOnlyRepositories.Count; i++)
        {
            Assert.Equal(expectedReadOnlyRepositories[i], deserialized.ReadOnlyRepositories[i]);
        }
        Assert.Equal(expectedRepositories.Count, deserialized.Repositories.Count);
        for (int i = 0; i < expectedRepositories.Count; i++)
        {
            Assert.Equal(expectedRepositories[i], deserialized.Repositories[i]);
        }
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagBundleRepositories
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            ReadOnlyRepositories = ["acme/docs"],
            Repositories = ["acme/api", "acme-labs/*"],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagBundleRepositories
        {
            BundleID = "capp_011CZkZjLP1cWxj5EtMmdgbq",
            ReadOnlyRepositories = ["acme/docs"],
            Repositories = ["acme/api", "acme-labs/*"],
        };

        BetaClaudeTagBundleRepositories copied = new(model);

        Assert.Equal(model, copied);
    }
}
