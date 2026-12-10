using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BedrockEventSendParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BedrockEventSendParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Events =
            [
                new BetaManagedAgentsBedrockUserMessageEventParams(
                    [new BetaManagedAgentsTextBlock("Summarize claim 2291.")]
                ),
            ],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedSessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7";
        List<BetaManagedAgentsBedrockEventParams> expectedEvents =
        [
            new BetaManagedAgentsBedrockUserMessageEventParams(
                [new BetaManagedAgentsTextBlock("Summarize claim 2291.")]
            ),
        ];
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedSessionID, parameters.SessionID);
        Assert.Equal(expectedEvents.Count, parameters.Events.Count);
        for (int i = 0; i < expectedEvents.Count; i++)
        {
            Assert.Equal(expectedEvents[i], parameters.Events[i]);
        }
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
        var parameters = new BedrockEventSendParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Events =
            [
                new BetaManagedAgentsBedrockUserMessageEventParams(
                    [new BetaManagedAgentsTextBlock("Summarize claim 2291.")]
                ),
            ],
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new BedrockEventSendParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Events =
            [
                new BetaManagedAgentsBedrockUserMessageEventParams(
                    [new BetaManagedAgentsTextBlock("Summarize claim 2291.")]
                ),
            ],

            // Null should be interpreted as omitted for these properties
            Betas = null,
        };

        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new BedrockEventSendParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Events =
            [
                new BetaManagedAgentsBedrockUserMessageEventParams(
                    [new BetaManagedAgentsTextBlock("Summarize claim 2291.")]
                ),
            ],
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
        BedrockEventSendParams parameters = new()
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Events =
            [
                new BetaManagedAgentsBedrockUserMessageEventParams(
                    [new BetaManagedAgentsTextBlock("Summarize claim 2291.")]
                ),
            ],
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/sessions/sesn_011CZkZAtmR3yMPDzynEDxu7/events"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        BedrockEventSendParams parameters = new()
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Events =
            [
                new BetaManagedAgentsBedrockUserMessageEventParams(
                    [new BetaManagedAgentsTextBlock("Summarize claim 2291.")]
                ),
            ],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "my-anthropic-api-key" });

        Assert.Equal(
            ["computer-use-2024-10-22,managed-agents-2026-04-01"],
            requestMessage.Headers.GetValues("anthropic-beta")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new BedrockEventSendParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            Events =
            [
                new BetaManagedAgentsBedrockUserMessageEventParams(
                    [new BetaManagedAgentsTextBlock("Summarize claim 2291.")]
                ),
            ],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        BedrockEventSendParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
