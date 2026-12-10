using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.Sessions.Threads.Events;
using Anthropic.Models.Beta.Sessions.Events;
using Events = Anthropic.Models.Beta.Bedrock.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Threads.Events;

public class BedrockEventListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BedrockEventListPageResponse
        {
            Data =
            [
                new Events::BetaManagedAgentsBedrockUserMessageEvent()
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
            NextPage = "page_N",
        };

        List<Events::BetaManagedAgentsBedrockSessionEvent> expectedData =
        [
            new Events::BetaManagedAgentsBedrockUserMessageEvent()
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
        string expectedNextPage = "page_N";

        Assert.Equal(expectedData.Count, model.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], model.Data[i]);
        }
        Assert.Equal(expectedNextPage, model.NextPage);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BedrockEventListPageResponse
        {
            Data =
            [
                new Events::BetaManagedAgentsBedrockUserMessageEvent()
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
            NextPage = "page_N",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BedrockEventListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BedrockEventListPageResponse
        {
            Data =
            [
                new Events::BetaManagedAgentsBedrockUserMessageEvent()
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
            NextPage = "page_N",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BedrockEventListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Events::BetaManagedAgentsBedrockSessionEvent> expectedData =
        [
            new Events::BetaManagedAgentsBedrockUserMessageEvent()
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
        string expectedNextPage = "page_N";

        Assert.Equal(expectedData.Count, deserialized.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], deserialized.Data[i]);
        }
        Assert.Equal(expectedNextPage, deserialized.NextPage);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BedrockEventListPageResponse
        {
            Data =
            [
                new Events::BetaManagedAgentsBedrockUserMessageEvent()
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
            NextPage = "page_N",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BedrockEventListPageResponse
        {
            Data =
            [
                new Events::BetaManagedAgentsBedrockUserMessageEvent()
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

        Assert.Null(model.NextPage);
        Assert.False(model.RawData.ContainsKey("next_page"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BedrockEventListPageResponse
        {
            Data =
            [
                new Events::BetaManagedAgentsBedrockUserMessageEvent()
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
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BedrockEventListPageResponse
        {
            Data =
            [
                new Events::BetaManagedAgentsBedrockUserMessageEvent()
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

            // Null should be interpreted as omitted for these properties
            NextPage = null,
        };

        Assert.Null(model.NextPage);
        Assert.False(model.RawData.ContainsKey("next_page"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new BedrockEventListPageResponse
        {
            Data =
            [
                new Events::BetaManagedAgentsBedrockUserMessageEvent()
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
            NextPage = "page_N",
        } with
        {
            // Null should be interpreted as omitted for these properties
            NextPage = null,
        };

        Assert.Null(model.NextPage);
        Assert.False(model.RawData.ContainsKey("next_page"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BedrockEventListPageResponse
        {
            Data =
            [
                new Events::BetaManagedAgentsBedrockUserMessageEvent()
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

            // Null should be interpreted as omitted for these properties
            NextPage = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BedrockEventListPageResponse
        {
            Data =
            [
                new Events::BetaManagedAgentsBedrockUserMessageEvent()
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
            NextPage = "page_N",
        };

        BedrockEventListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
