using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BedrockSessionListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BedrockSessionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Agent = new() { ID = "agent_011CZkYpogX7uDKUyvBTophP", Version = 1 },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedByMe = true,
                    ResourceArn = null,
                    Resources =
                    [
                        new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
                        {
                            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                        },
                    ],
                    Status = BetaManagedAgentsBedrockSessionListItemStatus.Idle,
                    Title = "Claim 2291",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new() { InputTokens = 0, OutputTokens = 0 },
                },
            ],
            NextPage = "page_N",
            PrevPage = "page_N",
        };

        List<BetaManagedAgentsBedrockSessionListItem> expectedData =
        [
            new()
            {
                ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                Agent = new() { ID = "agent_011CZkYpogX7uDKUyvBTophP", Version = 1 },
                ArchivedAt = null,
                CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                CreatedByMe = true,
                ResourceArn = null,
                Resources =
                [
                    new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
                    {
                        ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                        MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                    },
                ],
                Status = BetaManagedAgentsBedrockSessionListItemStatus.Idle,
                Title = "Claim 2291",
                UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                Usage = new() { InputTokens = 0, OutputTokens = 0 },
            },
        ];
        string expectedNextPage = "page_N";
        string expectedPrevPage = "page_N";

        Assert.Equal(expectedData.Count, model.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], model.Data[i]);
        }
        Assert.Equal(expectedNextPage, model.NextPage);
        Assert.Equal(expectedPrevPage, model.PrevPage);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BedrockSessionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Agent = new() { ID = "agent_011CZkYpogX7uDKUyvBTophP", Version = 1 },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedByMe = true,
                    ResourceArn = null,
                    Resources =
                    [
                        new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
                        {
                            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                        },
                    ],
                    Status = BetaManagedAgentsBedrockSessionListItemStatus.Idle,
                    Title = "Claim 2291",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new() { InputTokens = 0, OutputTokens = 0 },
                },
            ],
            NextPage = "page_N",
            PrevPage = "page_N",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BedrockSessionListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BedrockSessionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Agent = new() { ID = "agent_011CZkYpogX7uDKUyvBTophP", Version = 1 },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedByMe = true,
                    ResourceArn = null,
                    Resources =
                    [
                        new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
                        {
                            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                        },
                    ],
                    Status = BetaManagedAgentsBedrockSessionListItemStatus.Idle,
                    Title = "Claim 2291",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new() { InputTokens = 0, OutputTokens = 0 },
                },
            ],
            NextPage = "page_N",
            PrevPage = "page_N",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BedrockSessionListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaManagedAgentsBedrockSessionListItem> expectedData =
        [
            new()
            {
                ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                Agent = new() { ID = "agent_011CZkYpogX7uDKUyvBTophP", Version = 1 },
                ArchivedAt = null,
                CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                CreatedByMe = true,
                ResourceArn = null,
                Resources =
                [
                    new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
                    {
                        ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                        MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                    },
                ],
                Status = BetaManagedAgentsBedrockSessionListItemStatus.Idle,
                Title = "Claim 2291",
                UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                Usage = new() { InputTokens = 0, OutputTokens = 0 },
            },
        ];
        string expectedNextPage = "page_N";
        string expectedPrevPage = "page_N";

        Assert.Equal(expectedData.Count, deserialized.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], deserialized.Data[i]);
        }
        Assert.Equal(expectedNextPage, deserialized.NextPage);
        Assert.Equal(expectedPrevPage, deserialized.PrevPage);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BedrockSessionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Agent = new() { ID = "agent_011CZkYpogX7uDKUyvBTophP", Version = 1 },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedByMe = true,
                    ResourceArn = null,
                    Resources =
                    [
                        new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
                        {
                            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                        },
                    ],
                    Status = BetaManagedAgentsBedrockSessionListItemStatus.Idle,
                    Title = "Claim 2291",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new() { InputTokens = 0, OutputTokens = 0 },
                },
            ],
            NextPage = "page_N",
            PrevPage = "page_N",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BedrockSessionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Agent = new() { ID = "agent_011CZkYpogX7uDKUyvBTophP", Version = 1 },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedByMe = true,
                    ResourceArn = null,
                    Resources =
                    [
                        new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
                        {
                            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                        },
                    ],
                    Status = BetaManagedAgentsBedrockSessionListItemStatus.Idle,
                    Title = "Claim 2291",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new() { InputTokens = 0, OutputTokens = 0 },
                },
            ],
        };

        Assert.Null(model.NextPage);
        Assert.False(model.RawData.ContainsKey("next_page"));
        Assert.Null(model.PrevPage);
        Assert.False(model.RawData.ContainsKey("prev_page"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BedrockSessionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Agent = new() { ID = "agent_011CZkYpogX7uDKUyvBTophP", Version = 1 },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedByMe = true,
                    ResourceArn = null,
                    Resources =
                    [
                        new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
                        {
                            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                        },
                    ],
                    Status = BetaManagedAgentsBedrockSessionListItemStatus.Idle,
                    Title = "Claim 2291",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new() { InputTokens = 0, OutputTokens = 0 },
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BedrockSessionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Agent = new() { ID = "agent_011CZkYpogX7uDKUyvBTophP", Version = 1 },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedByMe = true,
                    ResourceArn = null,
                    Resources =
                    [
                        new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
                        {
                            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                        },
                    ],
                    Status = BetaManagedAgentsBedrockSessionListItemStatus.Idle,
                    Title = "Claim 2291",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new() { InputTokens = 0, OutputTokens = 0 },
                },
            ],

            NextPage = null,
            PrevPage = null,
        };

        Assert.Null(model.NextPage);
        Assert.True(model.RawData.ContainsKey("next_page"));
        Assert.Null(model.PrevPage);
        Assert.True(model.RawData.ContainsKey("prev_page"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BedrockSessionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Agent = new() { ID = "agent_011CZkYpogX7uDKUyvBTophP", Version = 1 },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedByMe = true,
                    ResourceArn = null,
                    Resources =
                    [
                        new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
                        {
                            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                        },
                    ],
                    Status = BetaManagedAgentsBedrockSessionListItemStatus.Idle,
                    Title = "Claim 2291",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new() { InputTokens = 0, OutputTokens = 0 },
                },
            ],

            NextPage = null,
            PrevPage = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BedrockSessionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
                    Agent = new() { ID = "agent_011CZkYpogX7uDKUyvBTophP", Version = 1 },
                    ArchivedAt = null,
                    CreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    CreatedByMe = true,
                    ResourceArn = null,
                    Resources =
                    [
                        new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
                        {
                            ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                            MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
                        },
                    ],
                    Status = BetaManagedAgentsBedrockSessionListItemStatus.Idle,
                    Title = "Claim 2291",
                    UpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z"),
                    Usage = new() { InputTokens = 0, OutputTokens = 0 },
                },
            ],
            NextPage = "page_N",
            PrevPage = "page_N",
        };

        BedrockSessionListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
