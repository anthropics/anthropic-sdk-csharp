using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsBedrockSessionListItemTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItem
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
        };

        string expectedID = "sesn_011CZkZAtmR3yMPDzynEDxu7";
        BetaManagedAgentsBedrockSessionListItemAgent expectedAgent = new()
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            Version = 1,
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        bool expectedCreatedByMe = true;
        List<BetaManagedAgentsBedrockSessionListItemResource> expectedResources =
        [
            new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
            {
                ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            },
        ];
        ApiEnum<string, BetaManagedAgentsBedrockSessionListItemStatus> expectedStatus =
            BetaManagedAgentsBedrockSessionListItemStatus.Idle;
        string expectedTitle = "Claim 2291";
        JsonElement expectedType = JsonSerializer.SerializeToElement("session");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        BetaManagedAgentsBedrockSessionListItemUsage expectedUsage = new()
        {
            InputTokens = 0,
            OutputTokens = 0,
        };

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAgent, model.Agent);
        Assert.Null(model.ArchivedAt);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreatedByMe, model.CreatedByMe);
        Assert.Null(model.ResourceArn);
        Assert.Equal(expectedResources.Count, model.Resources.Count);
        for (int i = 0; i < expectedResources.Count; i++)
        {
            Assert.Equal(expectedResources[i], model.Resources[i]);
        }
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedTitle, model.Title);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedUsage, model.Usage);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItem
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionListItem>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItem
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSessionListItem>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "sesn_011CZkZAtmR3yMPDzynEDxu7";
        BetaManagedAgentsBedrockSessionListItemAgent expectedAgent = new()
        {
            ID = "agent_011CZkYpogX7uDKUyvBTophP",
            Version = 1,
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        bool expectedCreatedByMe = true;
        List<BetaManagedAgentsBedrockSessionListItemResource> expectedResources =
        [
            new BetaManagedAgentsBedrockSessionListItemMemoryStoreResource()
            {
                ID = "sesrsc_011CZkZB2nPq8yVxKdE4wQ1a",
                MemoryStoreID = "memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd",
            },
        ];
        ApiEnum<string, BetaManagedAgentsBedrockSessionListItemStatus> expectedStatus =
            BetaManagedAgentsBedrockSessionListItemStatus.Idle;
        string expectedTitle = "Claim 2291";
        JsonElement expectedType = JsonSerializer.SerializeToElement("session");
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2026-03-15T10:00:00Z");
        BetaManagedAgentsBedrockSessionListItemUsage expectedUsage = new()
        {
            InputTokens = 0,
            OutputTokens = 0,
        };

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAgent, deserialized.Agent);
        Assert.Null(deserialized.ArchivedAt);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreatedByMe, deserialized.CreatedByMe);
        Assert.Null(deserialized.ResourceArn);
        Assert.Equal(expectedResources.Count, deserialized.Resources.Count);
        for (int i = 0; i < expectedResources.Count; i++)
        {
            Assert.Equal(expectedResources[i], deserialized.Resources[i]);
        }
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedTitle, deserialized.Title);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedUsage, deserialized.Usage);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItem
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
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockSessionListItem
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
        };

        BetaManagedAgentsBedrockSessionListItem copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BetaManagedAgentsBedrockSessionListItemStatusTest : TestBase
{
    [Theory]
    [InlineData(BetaManagedAgentsBedrockSessionListItemStatus.Rescheduling)]
    [InlineData(BetaManagedAgentsBedrockSessionListItemStatus.Running)]
    [InlineData(BetaManagedAgentsBedrockSessionListItemStatus.Idle)]
    [InlineData(BetaManagedAgentsBedrockSessionListItemStatus.Terminated)]
    public void Validation_Works(BetaManagedAgentsBedrockSessionListItemStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockSessionListItemStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionListItemStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BetaManagedAgentsBedrockSessionListItemStatus.Rescheduling,
        1119503949,
        "rescheduling"
    )]
    [InlineData(BetaManagedAgentsBedrockSessionListItemStatus.Running, 1021872976, "running")]
    [InlineData(BetaManagedAgentsBedrockSessionListItemStatus.Idle, 1049175565, "idle")]
    [InlineData(BetaManagedAgentsBedrockSessionListItemStatus.Terminated, 204140668, "terminated")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaManagedAgentsBedrockSessionListItemStatus rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaManagedAgentsBedrockSessionListItemStatus> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionListItemStatus>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionListItemStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaManagedAgentsBedrockSessionListItemStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
