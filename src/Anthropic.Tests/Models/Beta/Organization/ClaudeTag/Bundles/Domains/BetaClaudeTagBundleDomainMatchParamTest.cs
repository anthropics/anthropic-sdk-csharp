using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

public class BetaClaudeTagBundleDomainMatchParamTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleDomainMatchParam
        {
            Hosts = ["string"],
            Methods = [BetaClaudeTagBundleDomainMethod.Get],
            PathPatterns = ["string"],
            Ports = [0],
        };

        List<string> expectedHosts = ["string"];
        List<ApiEnum<string, BetaClaudeTagBundleDomainMethod>> expectedMethods =
        [
            BetaClaudeTagBundleDomainMethod.Get,
        ];
        List<string> expectedPathPatterns = ["string"];
        List<int> expectedPorts = [0];

        Assert.Equal(expectedHosts.Count, model.Hosts.Count);
        for (int i = 0; i < expectedHosts.Count; i++)
        {
            Assert.Equal(expectedHosts[i], model.Hosts[i]);
        }
        Assert.NotNull(model.Methods);
        Assert.Equal(expectedMethods.Count, model.Methods.Count);
        for (int i = 0; i < expectedMethods.Count; i++)
        {
            Assert.Equal(expectedMethods[i], model.Methods[i]);
        }
        Assert.NotNull(model.PathPatterns);
        Assert.Equal(expectedPathPatterns.Count, model.PathPatterns.Count);
        for (int i = 0; i < expectedPathPatterns.Count; i++)
        {
            Assert.Equal(expectedPathPatterns[i], model.PathPatterns[i]);
        }
        Assert.NotNull(model.Ports);
        Assert.Equal(expectedPorts.Count, model.Ports.Count);
        for (int i = 0; i < expectedPorts.Count; i++)
        {
            Assert.Equal(expectedPorts[i], model.Ports[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleDomainMatchParam
        {
            Hosts = ["string"],
            Methods = [BetaClaudeTagBundleDomainMethod.Get],
            PathPatterns = ["string"],
            Ports = [0],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleDomainMatchParam>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagBundleDomainMatchParam
        {
            Hosts = ["string"],
            Methods = [BetaClaudeTagBundleDomainMethod.Get],
            PathPatterns = ["string"],
            Ports = [0],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaClaudeTagBundleDomainMatchParam>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<string> expectedHosts = ["string"];
        List<ApiEnum<string, BetaClaudeTagBundleDomainMethod>> expectedMethods =
        [
            BetaClaudeTagBundleDomainMethod.Get,
        ];
        List<string> expectedPathPatterns = ["string"];
        List<int> expectedPorts = [0];

        Assert.Equal(expectedHosts.Count, deserialized.Hosts.Count);
        for (int i = 0; i < expectedHosts.Count; i++)
        {
            Assert.Equal(expectedHosts[i], deserialized.Hosts[i]);
        }
        Assert.NotNull(deserialized.Methods);
        Assert.Equal(expectedMethods.Count, deserialized.Methods.Count);
        for (int i = 0; i < expectedMethods.Count; i++)
        {
            Assert.Equal(expectedMethods[i], deserialized.Methods[i]);
        }
        Assert.NotNull(deserialized.PathPatterns);
        Assert.Equal(expectedPathPatterns.Count, deserialized.PathPatterns.Count);
        for (int i = 0; i < expectedPathPatterns.Count; i++)
        {
            Assert.Equal(expectedPathPatterns[i], deserialized.PathPatterns[i]);
        }
        Assert.NotNull(deserialized.Ports);
        Assert.Equal(expectedPorts.Count, deserialized.Ports.Count);
        for (int i = 0; i < expectedPorts.Count; i++)
        {
            Assert.Equal(expectedPorts[i], deserialized.Ports[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagBundleDomainMatchParam
        {
            Hosts = ["string"],
            Methods = [BetaClaudeTagBundleDomainMethod.Get],
            PathPatterns = ["string"],
            Ports = [0],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaClaudeTagBundleDomainMatchParam { Hosts = ["string"] };

        Assert.Null(model.Methods);
        Assert.False(model.RawData.ContainsKey("methods"));
        Assert.Null(model.PathPatterns);
        Assert.False(model.RawData.ContainsKey("path_patterns"));
        Assert.Null(model.Ports);
        Assert.False(model.RawData.ContainsKey("ports"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaClaudeTagBundleDomainMatchParam { Hosts = ["string"] };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaClaudeTagBundleDomainMatchParam
        {
            Hosts = ["string"],

            Methods = null,
            PathPatterns = null,
            Ports = null,
        };

        Assert.Null(model.Methods);
        Assert.True(model.RawData.ContainsKey("methods"));
        Assert.Null(model.PathPatterns);
        Assert.True(model.RawData.ContainsKey("path_patterns"));
        Assert.Null(model.Ports);
        Assert.True(model.RawData.ContainsKey("ports"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaClaudeTagBundleDomainMatchParam
        {
            Hosts = ["string"],

            Methods = null,
            PathPatterns = null,
            Ports = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagBundleDomainMatchParam
        {
            Hosts = ["string"],
            Methods = [BetaClaudeTagBundleDomainMethod.Get],
            PathPatterns = ["string"],
            Ports = [0],
        };

        BetaClaudeTagBundleDomainMatchParam copied = new(model);

        Assert.Equal(model, copied);
    }
}
