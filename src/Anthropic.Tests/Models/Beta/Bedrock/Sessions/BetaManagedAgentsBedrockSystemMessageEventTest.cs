using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.Sessions;
using Anthropic.Models.Beta.Sessions;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions;

public class BetaManagedAgentsBedrockSystemMessageEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSystemMessageEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new("Where is my order #1234?")],
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        List<BetaManagedAgentsSystemContentBlock> expectedContent =
        [
            new("Where is my order #1234?"),
        ];
        BetaManagedAgentsCallerIdentity expectedSentBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("system.message");
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedContent.Count, model.Content.Count);
        for (int i = 0; i < expectedContent.Count; i++)
        {
            Assert.Equal(expectedContent[i], model.Content[i]);
        }
        Assert.Equal(expectedSentBy, model.SentBy);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedProcessedAt, model.ProcessedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockSystemMessageEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new("Where is my order #1234?")],
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSystemMessageEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockSystemMessageEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new("Where is my order #1234?")],
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBedrockSystemMessageEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        List<BetaManagedAgentsSystemContentBlock> expectedContent =
        [
            new("Where is my order #1234?"),
        ];
        BetaManagedAgentsCallerIdentity expectedSentBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("system.message");
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedContent.Count, deserialized.Content.Count);
        for (int i = 0; i < expectedContent.Count; i++)
        {
            Assert.Equal(expectedContent[i], deserialized.Content[i]);
        }
        Assert.Equal(expectedSentBy, deserialized.SentBy);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedProcessedAt, deserialized.ProcessedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockSystemMessageEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new("Where is my order #1234?")],
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockSystemMessageEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new("Where is my order #1234?")],
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
        };

        Assert.Null(model.ProcessedAt);
        Assert.False(model.RawData.ContainsKey("processed_at"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockSystemMessageEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new("Where is my order #1234?")],
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockSystemMessageEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new("Where is my order #1234?")],
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },

            // Null should be interpreted as omitted for these properties
            ProcessedAt = null,
        };

        Assert.Null(model.ProcessedAt);
        Assert.False(model.RawData.ContainsKey("processed_at"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new BetaManagedAgentsBedrockSystemMessageEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new("Where is my order #1234?")],
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        } with
        {
            // Null should be interpreted as omitted for these properties
            ProcessedAt = null,
        };

        Assert.Null(model.ProcessedAt);
        Assert.False(model.RawData.ContainsKey("processed_at"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockSystemMessageEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new("Where is my order #1234?")],
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },

            // Null should be interpreted as omitted for these properties
            ProcessedAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockSystemMessageEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Content = [new("Where is my order #1234?")],
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        BetaManagedAgentsBedrockSystemMessageEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}
