using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Models.Beta.Bedrock.Sessions.Events;

namespace Anthropic.Tests.Models.Beta.Bedrock.Sessions.Events;

public class BetaManagedAgentsBedrockUserToolConfirmationEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockUserToolConfirmationEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Result = Result.Allow,
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ToolUseID = "sevt_c",
            DenyMessage = "deny_message",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        string expectedID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        ApiEnum<string, Result> expectedResult = Result.Allow;
        BetaManagedAgentsCallerIdentity expectedSentBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        string expectedToolUseID = "sevt_c";
        JsonElement expectedType = JsonSerializer.SerializeToElement("user.tool_confirmation");
        string expectedDenyMessage = "deny_message";
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedSessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedResult, model.Result);
        Assert.Equal(expectedSentBy, model.SentBy);
        Assert.Equal(expectedToolUseID, model.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedDenyMessage, model.DenyMessage);
        Assert.Equal(expectedProcessedAt, model.ProcessedAt);
        Assert.Equal(expectedSessionThreadID, model.SessionThreadID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaManagedAgentsBedrockUserToolConfirmationEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Result = Result.Allow,
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ToolUseID = "sevt_c",
            DenyMessage = "deny_message",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserToolConfirmationEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaManagedAgentsBedrockUserToolConfirmationEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Result = Result.Allow,
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ToolUseID = "sevt_c",
            DenyMessage = "deny_message",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaManagedAgentsBedrockUserToolConfirmationEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "sevt_012LX7dNApLCnCkFdLAa4pCh";
        ApiEnum<string, Result> expectedResult = Result.Allow;
        BetaManagedAgentsCallerIdentity expectedSentBy = new BetaManagedAgentsRoleActor()
        {
            Arn = "arn:aws:iam::111122223333:role/ExampleRole",
            RoleID = "AROAEXAMPLEID",
        };
        string expectedToolUseID = "sevt_c";
        JsonElement expectedType = JsonSerializer.SerializeToElement("user.tool_confirmation");
        string expectedDenyMessage = "deny_message";
        DateTimeOffset expectedProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedSessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedResult, deserialized.Result);
        Assert.Equal(expectedSentBy, deserialized.SentBy);
        Assert.Equal(expectedToolUseID, deserialized.ToolUseID);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedDenyMessage, deserialized.DenyMessage);
        Assert.Equal(expectedProcessedAt, deserialized.ProcessedAt);
        Assert.Equal(expectedSessionThreadID, deserialized.SessionThreadID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaManagedAgentsBedrockUserToolConfirmationEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Result = Result.Allow,
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ToolUseID = "sevt_c",
            DenyMessage = "deny_message",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockUserToolConfirmationEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Result = Result.Allow,
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ToolUseID = "sevt_c",
        };

        Assert.Null(model.DenyMessage);
        Assert.False(model.RawData.ContainsKey("deny_message"));
        Assert.Null(model.ProcessedAt);
        Assert.False(model.RawData.ContainsKey("processed_at"));
        Assert.Null(model.SessionThreadID);
        Assert.False(model.RawData.ContainsKey("session_thread_id"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockUserToolConfirmationEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Result = Result.Allow,
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ToolUseID = "sevt_c",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BetaManagedAgentsBedrockUserToolConfirmationEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Result = Result.Allow,
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ToolUseID = "sevt_c",

            // Null should be interpreted as omitted for these properties
            DenyMessage = null,
            ProcessedAt = null,
            SessionThreadID = null,
        };

        Assert.Null(model.DenyMessage);
        Assert.False(model.RawData.ContainsKey("deny_message"));
        Assert.Null(model.ProcessedAt);
        Assert.False(model.RawData.ContainsKey("processed_at"));
        Assert.Null(model.SessionThreadID);
        Assert.False(model.RawData.ContainsKey("session_thread_id"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new BetaManagedAgentsBedrockUserToolConfirmationEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Result = Result.Allow,
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ToolUseID = "sevt_c",
            DenyMessage = "deny_message",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        } with
        {
            // Null should be interpreted as omitted for these properties
            DenyMessage = null,
            ProcessedAt = null,
            SessionThreadID = null,
        };

        Assert.Null(model.DenyMessage);
        Assert.False(model.RawData.ContainsKey("deny_message"));
        Assert.Null(model.ProcessedAt);
        Assert.False(model.RawData.ContainsKey("processed_at"));
        Assert.Null(model.SessionThreadID);
        Assert.False(model.RawData.ContainsKey("session_thread_id"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaManagedAgentsBedrockUserToolConfirmationEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Result = Result.Allow,
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ToolUseID = "sevt_c",

            // Null should be interpreted as omitted for these properties
            DenyMessage = null,
            ProcessedAt = null,
            SessionThreadID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaManagedAgentsBedrockUserToolConfirmationEvent
        {
            ID = "sevt_012LX7dNApLCnCkFdLAa4pCh",
            Result = Result.Allow,
            SentBy = new BetaManagedAgentsRoleActor()
            {
                Arn = "arn:aws:iam::111122223333:role/ExampleRole",
                RoleID = "AROAEXAMPLEID",
            },
            ToolUseID = "sevt_c",
            DenyMessage = "deny_message",
            ProcessedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SessionThreadID = "sthr_012LX7dNApLCnCkFdLAa4pCh",
        };

        BetaManagedAgentsBedrockUserToolConfirmationEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ResultTest : TestBase
{
    [Theory]
    [InlineData(Result.Allow)]
    [InlineData(Result.Deny)]
    public void Validation_Works(Result rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Result> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Result>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Result.Allow, 745158065, "allow")]
    [InlineData(Result.Deny, 1766852004, "deny")]
    public void EnumMemberSerializationRoundtrip_Works(Result rawValue, int number, string apiValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Result> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Result>>(
            apiJson,
            ModelBase.SerializerOptions
        );

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Result>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Result>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
