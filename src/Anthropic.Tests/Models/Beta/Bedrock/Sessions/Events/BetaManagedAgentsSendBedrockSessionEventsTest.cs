using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsSendBedrockSessionEventsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsSendBedrockSessionEvents
        {
            Data =
            [
                new BetaManagedAgentsBedrockUserMessageEvent()
                {
                    ID = "sevt_011CZkZGPp1iBcp4kaQSihUm",
                    Content = [new BetaManagedAgentsTextBlock("Summarize claim 2291.")],
                    SentBy = new BetaManagedAgentsRoleActor()
                    {
                        Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                        RoleID = "AROAEXAMPLEID",
                    },
                    ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
        };

        List<BetaManagedAgentsBedrockInputEvent> expectedData =
        [
            new BetaManagedAgentsBedrockUserMessageEvent()
            {
                ID = "sevt_011CZkZGPp1iBcp4kaQSihUm",
                Content = [new BetaManagedAgentsTextBlock("Summarize claim 2291.")],
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            },
        ];

        Assert.Equal(expectedData.Count, model.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], model.Data[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsSendBedrockSessionEvents
        {
            Data =
            [
                new BetaManagedAgentsBedrockUserMessageEvent()
                {
                    ID = "sevt_011CZkZGPp1iBcp4kaQSihUm",
                    Content = [new BetaManagedAgentsTextBlock("Summarize claim 2291.")],
                    SentBy = new BetaManagedAgentsRoleActor()
                    {
                        Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                        RoleID = "AROAEXAMPLEID",
                    },
                    ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSendBedrockSessionEvents>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsSendBedrockSessionEvents
        {
            Data =
            [
                new BetaManagedAgentsBedrockUserMessageEvent()
                {
                    ID = "sevt_011CZkZGPp1iBcp4kaQSihUm",
                    Content = [new BetaManagedAgentsTextBlock("Summarize claim 2291.")],
                    SentBy = new BetaManagedAgentsRoleActor()
                    {
                        Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                        RoleID = "AROAEXAMPLEID",
                    },
                    ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsSendBedrockSessionEvents>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaManagedAgentsBedrockInputEvent> expectedData =
        [
            new BetaManagedAgentsBedrockUserMessageEvent()
            {
                ID = "sevt_011CZkZGPp1iBcp4kaQSihUm",
                Content = [new BetaManagedAgentsTextBlock("Summarize claim 2291.")],
                SentBy = new BetaManagedAgentsRoleActor()
                {
                    Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                    RoleID = "AROAEXAMPLEID",
                },
                ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
            },
        ];

        Assert.Equal(expectedData.Count, deserialized.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], deserialized.Data[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsSendBedrockSessionEvents
        {
            Data =
            [
                new BetaManagedAgentsBedrockUserMessageEvent()
                {
                    ID = "sevt_011CZkZGPp1iBcp4kaQSihUm",
                    Content = [new BetaManagedAgentsTextBlock("Summarize claim 2291.")],
                    SentBy = new BetaManagedAgentsRoleActor()
                    {
                        Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                        RoleID = "AROAEXAMPLEID",
                    },
                    ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsSendBedrockSessionEvents
        {
            Data =
            [
                new BetaManagedAgentsBedrockUserMessageEvent()
                {
                    ID = "sevt_011CZkZGPp1iBcp4kaQSihUm",
                    Content = [new BetaManagedAgentsTextBlock("Summarize claim 2291.")],
                    SentBy = new BetaManagedAgentsRoleActor()
                    {
                        Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                        RoleID = "AROAEXAMPLEID",
                    },
                    ProcessedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                },
            ],
        };

        BetaManagedAgentsSendBedrockSessionEvents copied = new(model);

        Assert.Equal(model, copied);
    }
}
