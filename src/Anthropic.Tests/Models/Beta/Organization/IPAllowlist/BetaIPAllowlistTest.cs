using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.IPAllowlist;

namespace Anthropic.Tests.Models.Beta.Organization.IPAllowlist;

public class BetaIPAllowlistTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaIPAllowlist
        {
            Enforcement = new BetaIPAllowlistEnforcementEnabled(
                new BetaIPAllowlistAdminAccessAnyAddress()
            ),
            IPRanges = ["192.0.2.0/24", "2001:db8::/48"],
            IPRangesVersion = "308c1d686d21b8f5ba8ad995ce27a5c68ffb2278b0979e6446406b4fdb02a5ae",
        };

        BetaIPAllowlistEnforcement expectedEnforcement = new BetaIPAllowlistEnforcementEnabled(
            new BetaIPAllowlistAdminAccessAnyAddress()
        );
        List<string> expectedIPRanges = ["192.0.2.0/24", "2001:db8::/48"];
        string expectedIPRangesVersion =
            "308c1d686d21b8f5ba8ad995ce27a5c68ffb2278b0979e6446406b4fdb02a5ae";
        JsonElement expectedType = JsonSerializer.SerializeToElement("ip_allowlist");

        Assert.Equal(expectedEnforcement, model.Enforcement);
        Assert.Equal(expectedIPRanges.Count, model.IPRanges.Count);
        for (int i = 0; i < expectedIPRanges.Count; i++)
        {
            Assert.Equal(expectedIPRanges[i], model.IPRanges[i]);
        }
        Assert.Equal(expectedIPRangesVersion, model.IPRangesVersion);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaIPAllowlist
        {
            Enforcement = new BetaIPAllowlistEnforcementEnabled(
                new BetaIPAllowlistAdminAccessAnyAddress()
            ),
            IPRanges = ["192.0.2.0/24", "2001:db8::/48"],
            IPRangesVersion = "308c1d686d21b8f5ba8ad995ce27a5c68ffb2278b0979e6446406b4fdb02a5ae",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlist>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaIPAllowlist
        {
            Enforcement = new BetaIPAllowlistEnforcementEnabled(
                new BetaIPAllowlistAdminAccessAnyAddress()
            ),
            IPRanges = ["192.0.2.0/24", "2001:db8::/48"],
            IPRangesVersion = "308c1d686d21b8f5ba8ad995ce27a5c68ffb2278b0979e6446406b4fdb02a5ae",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaIPAllowlist>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        BetaIPAllowlistEnforcement expectedEnforcement = new BetaIPAllowlistEnforcementEnabled(
            new BetaIPAllowlistAdminAccessAnyAddress()
        );
        List<string> expectedIPRanges = ["192.0.2.0/24", "2001:db8::/48"];
        string expectedIPRangesVersion =
            "308c1d686d21b8f5ba8ad995ce27a5c68ffb2278b0979e6446406b4fdb02a5ae";
        JsonElement expectedType = JsonSerializer.SerializeToElement("ip_allowlist");

        Assert.Equal(expectedEnforcement, deserialized.Enforcement);
        Assert.Equal(expectedIPRanges.Count, deserialized.IPRanges.Count);
        for (int i = 0; i < expectedIPRanges.Count; i++)
        {
            Assert.Equal(expectedIPRanges[i], deserialized.IPRanges[i]);
        }
        Assert.Equal(expectedIPRangesVersion, deserialized.IPRangesVersion);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaIPAllowlist
        {
            Enforcement = new BetaIPAllowlistEnforcementEnabled(
                new BetaIPAllowlistAdminAccessAnyAddress()
            ),
            IPRanges = ["192.0.2.0/24", "2001:db8::/48"],
            IPRangesVersion = "308c1d686d21b8f5ba8ad995ce27a5c68ffb2278b0979e6446406b4fdb02a5ae",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaIPAllowlist
        {
            Enforcement = new BetaIPAllowlistEnforcementEnabled(
                new BetaIPAllowlistAdminAccessAnyAddress()
            ),
            IPRanges = ["192.0.2.0/24", "2001:db8::/48"],
            IPRangesVersion = "308c1d686d21b8f5ba8ad995ce27a5c68ffb2278b0979e6446406b4fdb02a5ae",
        };

        BetaIPAllowlist copied = new(model);

        Assert.Equal(model, copied);
    }
}
