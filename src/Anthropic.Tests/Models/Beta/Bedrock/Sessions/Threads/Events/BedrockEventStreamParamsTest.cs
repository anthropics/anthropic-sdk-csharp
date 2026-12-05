using System;
using System.Collections.Generic;
using System.Net.Http;
using Anthropic.Core;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Bedrock.Sessions;
using Anthropic.Models.Beta.Bedrock.Sessions.Threads.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Threads.Events;

public class BedrockEventStreamParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BedrockEventStreamParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            ThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
            EventDeltas = [BetaManagedAgentsBedrockDeltaType.AgentMessage],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        string expectedSessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7";
        string expectedThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt";
        List<ApiEnum<string, BetaManagedAgentsBedrockDeltaType>> expectedEventDeltas =
        [
            BetaManagedAgentsBedrockDeltaType.AgentMessage,
        ];
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedSessionID, parameters.SessionID);
        Assert.Equal(expectedThreadID, parameters.ThreadID);
        Assert.NotNull(parameters.EventDeltas);
        Assert.Equal(expectedEventDeltas.Count, parameters.EventDeltas.Count);
        for (int i = 0; i < expectedEventDeltas.Count; i++)
        {
            Assert.Equal(expectedEventDeltas[i], parameters.EventDeltas[i]);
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
        var parameters = new BedrockEventStreamParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            ThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
        };

        Assert.Null(parameters.EventDeltas);
        Assert.False(parameters.RawQueryData.ContainsKey("event_deltas"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new BedrockEventStreamParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            ThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",

            // Null should be interpreted as omitted for these properties
            EventDeltas = null,
            Betas = null,
        };

        Assert.Null(parameters.EventDeltas);
        Assert.False(parameters.RawQueryData.ContainsKey("event_deltas"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new BedrockEventStreamParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            ThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
            EventDeltas = [BetaManagedAgentsBedrockDeltaType.AgentMessage],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            EventDeltas = null,
            Betas = null,
        };

        Assert.Null(parameters.EventDeltas);
        Assert.False(parameters.RawQueryData.ContainsKey("event_deltas"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void Url_Works()
    {
        BedrockEventStreamParams parameters = new()
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            ThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
            EventDeltas = [BetaManagedAgentsBedrockDeltaType.AgentMessage],
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/sessions/sesn_011CZkZAtmR3yMPDzynEDxu7/threads/sthr_011CZkZVWa6oJjw1rgXZpnBt/stream?event_deltas%5B%5D=agent.message"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        BedrockEventStreamParams parameters = new()
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            ThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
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
        var parameters = new BedrockEventStreamParams
        {
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            ThreadID = "sthr_011CZkZVWa6oJjw1rgXZpnBt",
            EventDeltas = [BetaManagedAgentsBedrockDeltaType.AgentMessage],
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        BedrockEventStreamParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
