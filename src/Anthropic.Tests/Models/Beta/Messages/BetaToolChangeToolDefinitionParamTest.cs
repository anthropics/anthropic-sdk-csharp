using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Tests.Models.Beta.Messages;

public class BetaToolChangeToolDefinitionParamTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaToolChangeToolDefinitionParam
        {
            Definition = new BetaTool()
            {
                InputSchema = new()
                {
                    Properties = new Dictionary<string, JsonElement>()
                    {
                        {
                            "location",
                            JsonSerializer.Deserialize<JsonElement>(
                                """
                                {
                                  "description": "The city and state, e.g. San Francisco, CA",
                                  "type": "string"
                                }
                                """
                            )
                        },
                        {
                            "unit",
                            JsonSerializer.Deserialize<JsonElement>(
                                """
                                {
                                  "description": "Unit for the output - one of (celsius, fahrenheit)",
                                  "type": "string"
                                }
                                """
                            )
                        },
                    },
                    Required = ["location"],
                },
                Name = "name",
                AllowedCallers = [BetaToolAllowedCaller.Direct],
                CacheControl = new() { Ttl = Ttl.Ttl5m },
                DeferLoading = true,
                Description = "Get the current weather in a given location",
                EagerInputStreaming = true,
                InputExamples =
                [
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                ],
                Strict = true,
                Type = BetaToolType.Custom,
            },
        };

        BetaToolUnion expectedDefinition = new BetaTool()
        {
            InputSchema = new()
            {
                Properties = new Dictionary<string, JsonElement>()
                {
                    {
                        "location",
                        JsonSerializer.Deserialize<JsonElement>(
                            """
                            {
                              "description": "The city and state, e.g. San Francisco, CA",
                              "type": "string"
                            }
                            """
                        )
                    },
                    {
                        "unit",
                        JsonSerializer.Deserialize<JsonElement>(
                            """
                            {
                              "description": "Unit for the output - one of (celsius, fahrenheit)",
                              "type": "string"
                            }
                            """
                        )
                    },
                },
                Required = ["location"],
            },
            Name = "name",
            AllowedCallers = [BetaToolAllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Description = "Get the current weather in a given location",
            EagerInputStreaming = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
            Type = BetaToolType.Custom,
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("tool_definition");

        Assert.Equal(expectedDefinition, model.Definition);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaToolChangeToolDefinitionParam
        {
            Definition = new BetaTool()
            {
                InputSchema = new()
                {
                    Properties = new Dictionary<string, JsonElement>()
                    {
                        {
                            "location",
                            JsonSerializer.Deserialize<JsonElement>(
                                """
                                {
                                  "description": "The city and state, e.g. San Francisco, CA",
                                  "type": "string"
                                }
                                """
                            )
                        },
                        {
                            "unit",
                            JsonSerializer.Deserialize<JsonElement>(
                                """
                                {
                                  "description": "Unit for the output - one of (celsius, fahrenheit)",
                                  "type": "string"
                                }
                                """
                            )
                        },
                    },
                    Required = ["location"],
                },
                Name = "name",
                AllowedCallers = [BetaToolAllowedCaller.Direct],
                CacheControl = new() { Ttl = Ttl.Ttl5m },
                DeferLoading = true,
                Description = "Get the current weather in a given location",
                EagerInputStreaming = true,
                InputExamples =
                [
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                ],
                Strict = true,
                Type = BetaToolType.Custom,
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaToolChangeToolDefinitionParam>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaToolChangeToolDefinitionParam
        {
            Definition = new BetaTool()
            {
                InputSchema = new()
                {
                    Properties = new Dictionary<string, JsonElement>()
                    {
                        {
                            "location",
                            JsonSerializer.Deserialize<JsonElement>(
                                """
                                {
                                  "description": "The city and state, e.g. San Francisco, CA",
                                  "type": "string"
                                }
                                """
                            )
                        },
                        {
                            "unit",
                            JsonSerializer.Deserialize<JsonElement>(
                                """
                                {
                                  "description": "Unit for the output - one of (celsius, fahrenheit)",
                                  "type": "string"
                                }
                                """
                            )
                        },
                    },
                    Required = ["location"],
                },
                Name = "name",
                AllowedCallers = [BetaToolAllowedCaller.Direct],
                CacheControl = new() { Ttl = Ttl.Ttl5m },
                DeferLoading = true,
                Description = "Get the current weather in a given location",
                EagerInputStreaming = true,
                InputExamples =
                [
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                ],
                Strict = true,
                Type = BetaToolType.Custom,
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaToolChangeToolDefinitionParam>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        BetaToolUnion expectedDefinition = new BetaTool()
        {
            InputSchema = new()
            {
                Properties = new Dictionary<string, JsonElement>()
                {
                    {
                        "location",
                        JsonSerializer.Deserialize<JsonElement>(
                            """
                            {
                              "description": "The city and state, e.g. San Francisco, CA",
                              "type": "string"
                            }
                            """
                        )
                    },
                    {
                        "unit",
                        JsonSerializer.Deserialize<JsonElement>(
                            """
                            {
                              "description": "Unit for the output - one of (celsius, fahrenheit)",
                              "type": "string"
                            }
                            """
                        )
                    },
                },
                Required = ["location"],
            },
            Name = "name",
            AllowedCallers = [BetaToolAllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Description = "Get the current weather in a given location",
            EagerInputStreaming = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
            Type = BetaToolType.Custom,
        };
        JsonElement expectedType = JsonSerializer.SerializeToElement("tool_definition");

        Assert.Equal(expectedDefinition, deserialized.Definition);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaToolChangeToolDefinitionParam
        {
            Definition = new BetaTool()
            {
                InputSchema = new()
                {
                    Properties = new Dictionary<string, JsonElement>()
                    {
                        {
                            "location",
                            JsonSerializer.Deserialize<JsonElement>(
                                """
                                {
                                  "description": "The city and state, e.g. San Francisco, CA",
                                  "type": "string"
                                }
                                """
                            )
                        },
                        {
                            "unit",
                            JsonSerializer.Deserialize<JsonElement>(
                                """
                                {
                                  "description": "Unit for the output - one of (celsius, fahrenheit)",
                                  "type": "string"
                                }
                                """
                            )
                        },
                    },
                    Required = ["location"],
                },
                Name = "name",
                AllowedCallers = [BetaToolAllowedCaller.Direct],
                CacheControl = new() { Ttl = Ttl.Ttl5m },
                DeferLoading = true,
                Description = "Get the current weather in a given location",
                EagerInputStreaming = true,
                InputExamples =
                [
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                ],
                Strict = true,
                Type = BetaToolType.Custom,
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaToolChangeToolDefinitionParam
        {
            Definition = new BetaTool()
            {
                InputSchema = new()
                {
                    Properties = new Dictionary<string, JsonElement>()
                    {
                        {
                            "location",
                            JsonSerializer.Deserialize<JsonElement>(
                                """
                                {
                                  "description": "The city and state, e.g. San Francisco, CA",
                                  "type": "string"
                                }
                                """
                            )
                        },
                        {
                            "unit",
                            JsonSerializer.Deserialize<JsonElement>(
                                """
                                {
                                  "description": "Unit for the output - one of (celsius, fahrenheit)",
                                  "type": "string"
                                }
                                """
                            )
                        },
                    },
                    Required = ["location"],
                },
                Name = "name",
                AllowedCallers = [BetaToolAllowedCaller.Direct],
                CacheControl = new() { Ttl = Ttl.Ttl5m },
                DeferLoading = true,
                Description = "Get the current weather in a given location",
                EagerInputStreaming = true,
                InputExamples =
                [
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                ],
                Strict = true,
                Type = BetaToolType.Custom,
            },
        };

        BetaToolChangeToolDefinitionParam copied = new(model);

        Assert.Equal(model, copied);
    }
}
