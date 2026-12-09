using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.IPAllowlist;

namespace Anthropic.Tests.Models.Beta.Organization.IPAllowlist;

public class IPAllowlistUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new IPAllowlistUpdateParams
        {
            IPRanges = ["192.0.2.0/24", "2001:db8::/48"],
            IPRangesVersion = "308c1d686d21b8f5ba8ad995ce27a5c68ffb2278b0979e6446406b4fdb02a5ae",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        List<string> expectedIPRanges = ["192.0.2.0/24", "2001:db8::/48"];
        string expectedIPRangesVersion =
            "308c1d686d21b8f5ba8ad995ce27a5c68ffb2278b0979e6446406b4fdb02a5ae";
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedIPRanges.Count, parameters.IPRanges.Count);
        for (int i = 0; i < expectedIPRanges.Count; i++)
        {
            Assert.Equal(expectedIPRanges[i], parameters.IPRanges[i]);
        }
        Assert.Equal(expectedIPRangesVersion, parameters.IPRangesVersion);
        Assert.NotNull(parameters.Betas);
        Assert.Equal(expectedBetas.Count, parameters.Betas.Count);
        for (int i = 0; i < expectedBetas.Count; i++)
        {
            Assert.Equal(expectedBetas[i], parameters.Betas[i]);
        }
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new IPAllowlistUpdateParams
        {
            IPRanges = ["192.0.2.0/24", "2001:db8::/48"],
            IPRangesVersion = "308c1d686d21b8f5ba8ad995ce27a5c68ffb2278b0979e6446406b4fdb02a5ae",
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new IPAllowlistUpdateParams
        {
            IPRanges = ["192.0.2.0/24", "2001:db8::/48"],
            IPRangesVersion = "308c1d686d21b8f5ba8ad995ce27a5c68ffb2278b0979e6446406b4fdb02a5ae",

            // Null should be interpreted as omitted for these properties
            Betas = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new IPAllowlistUpdateParams
        {
            IPRanges = ["192.0.2.0/24", "2001:db8::/48"],
            IPRangesVersion = "308c1d686d21b8f5ba8ad995ce27a5c68ffb2278b0979e6446406b4fdb02a5ae",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            Betas = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void Url_Works()
    {
        IPAllowlistUpdateParams parameters = new()
        {
            IPRanges = ["192.0.2.0/24", "2001:db8::/48"],
            IPRangesVersion = "308c1d686d21b8f5ba8ad995ce27a5c68ffb2278b0979e6446406b4fdb02a5ae",
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.anthropic.com/v1/organizations/ip_allowlist"),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        IPAllowlistUpdateParams parameters = new()
        {
            IPRanges = ["192.0.2.0/24", "2001:db8::/48"],
            IPRangesVersion = "308c1d686d21b8f5ba8ad995ce27a5c68ffb2278b0979e6446406b4fdb02a5ae",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "my-anthropic-api-key" });

        Assert.Equal(
            ["computer-use-2024-10-22,admin-ip-allowlist-2026-10-22"],
            requestMessage.Headers.GetValues("anthropic-beta")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new IPAllowlistUpdateParams
        {
            IPRanges = ["192.0.2.0/24", "2001:db8::/48"],
            IPRangesVersion = "308c1d686d21b8f5ba8ad995ce27a5c68ffb2278b0979e6446406b4fdb02a5ae",
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        IPAllowlistUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
