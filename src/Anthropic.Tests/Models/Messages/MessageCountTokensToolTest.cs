using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Messages;

namespace Anthropic.Tests.Models.Messages;

public class MessageCountTokensToolTest : TestBase
{
    [Fact]
    public void ToolValidationWorks()
    {
        MessageCountTokensTool value = new Tool()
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
            AllowedCallers = [ToolAllowedCaller.Direct],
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
            Type = Type.Custom,
        };
        value.Validate();
    }

    [Fact]
    public void ToolBash20250124ValidationWorks()
    {
        MessageCountTokensTool value = new ToolBash20250124()
        {
            AllowedCallers = [ToolBash20250124AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void CodeExecutionTool20250522ValidationWorks()
    {
        MessageCountTokensTool value = new CodeExecutionTool20250522()
        {
            AllowedCallers = [AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void CodeExecutionTool20250825ValidationWorks()
    {
        MessageCountTokensTool value = new CodeExecutionTool20250825()
        {
            AllowedCallers = [CodeExecutionTool20250825AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void CodeExecutionTool20260120ValidationWorks()
    {
        MessageCountTokensTool value = new CodeExecutionTool20260120()
        {
            AllowedCallers = [CodeExecutionTool20260120AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void CodeExecutionTool20260521ValidationWorks()
    {
        MessageCountTokensTool value = new CodeExecutionTool20260521()
        {
            AllowedCallers = [CodeExecutionTool20260521AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void BrowserToolset20260801ValidationWorks()
    {
        MessageCountTokensTool value = new BrowserToolset20260801()
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Configs = new()
            {
                CloseTab = new() { DeferLoading = true, Enabled = true },
                DoubleClick = new() { DeferLoading = true, Enabled = true },
                FileUpload = new() { DeferLoading = true, Enabled = true },
                Find = new() { DeferLoading = true, Enabled = true },
                FormInput = new() { DeferLoading = true, Enabled = true },
                GetPageText = new() { DeferLoading = true, Enabled = true },
                HoldKey = new() { DeferLoading = true, Enabled = true },
                Hover = new() { DeferLoading = true, Enabled = true },
                JavascriptExec = new() { DeferLoading = true, Enabled = true },
                Key = new() { DeferLoading = true, Enabled = true },
                LeftClick = new() { DeferLoading = true, Enabled = true },
                LeftClickDrag = new() { DeferLoading = true, Enabled = true },
                LeftMouseDown = new() { DeferLoading = true, Enabled = true },
                LeftMouseUp = new() { DeferLoading = true, Enabled = true },
                ListTabs = new() { DeferLoading = true, Enabled = true },
                MiddleClick = new() { DeferLoading = true, Enabled = true },
                MouseMove = new() { DeferLoading = true, Enabled = true },
                Navigate = new() { DeferLoading = true, Enabled = true },
                NewTab = new() { DeferLoading = true, Enabled = true },
                ReadConsole = new() { DeferLoading = true, Enabled = true },
                ReadNetwork = new() { DeferLoading = true, Enabled = true },
                ReadPage = new() { DeferLoading = true, Enabled = true },
                RightClick = new() { DeferLoading = true, Enabled = true },
                Screenshot = new() { DeferLoading = true, Enabled = true },
                Scroll = new() { DeferLoading = true, Enabled = true },
                ScrollTo = new() { DeferLoading = true, Enabled = true },
                SwitchTab = new() { DeferLoading = true, Enabled = true },
                TripleClick = new() { DeferLoading = true, Enabled = true },
                Type = new() { DeferLoading = true, Enabled = true },
                Wait = new() { DeferLoading = true, Enabled = true },
                Zoom = new() { DeferLoading = true, Enabled = true },
            },
        };
        value.Validate();
    }

    [Fact]
    public void MemoryTool20250818ValidationWorks()
    {
        MessageCountTokensTool value = new MemoryTool20250818()
        {
            AllowedCallers = [MemoryTool20250818AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void ComputerToolset20260801ValidationWorks()
    {
        MessageCountTokensTool value = new ComputerToolset20260801()
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Configs = new()
            {
                CursorPosition = new() { DeferLoading = true, Enabled = true },
                DoubleClick = new() { DeferLoading = true, Enabled = true },
                HoldKey = new() { DeferLoading = true, Enabled = true },
                Key = new() { DeferLoading = true, Enabled = true },
                LeftClick = new() { DeferLoading = true, Enabled = true },
                LeftClickDrag = new() { DeferLoading = true, Enabled = true },
                LeftMouseDown = new() { DeferLoading = true, Enabled = true },
                LeftMouseUp = new() { DeferLoading = true, Enabled = true },
                MiddleClick = new() { DeferLoading = true, Enabled = true },
                MouseMove = new() { DeferLoading = true, Enabled = true },
                RightClick = new() { DeferLoading = true, Enabled = true },
                Screenshot = new() { DeferLoading = true, Enabled = true },
                Scroll = new() { DeferLoading = true, Enabled = true },
                TripleClick = new() { DeferLoading = true, Enabled = true },
                Type = new() { DeferLoading = true, Enabled = true },
                Wait = new() { DeferLoading = true, Enabled = true },
                Zoom = new() { DeferLoading = true, Enabled = true },
            },
        };
        value.Validate();
    }

    [Fact]
    public void ToolTextEditor20250124ValidationWorks()
    {
        MessageCountTokensTool value = new ToolTextEditor20250124()
        {
            AllowedCallers = [ToolTextEditor20250124AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void ToolTextEditor20250429ValidationWorks()
    {
        MessageCountTokensTool value = new ToolTextEditor20250429()
        {
            AllowedCallers = [ToolTextEditor20250429AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void ToolTextEditor20250728ValidationWorks()
    {
        MessageCountTokensTool value = new ToolTextEditor20250728()
        {
            AllowedCallers = [ToolTextEditor20250728AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            MaxCharacters = 1,
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void WebSearchTool20250305ValidationWorks()
    {
        MessageCountTokensTool value = new WebSearchTool20250305()
        {
            AllowedCallers = [WebSearchTool20250305AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            MaxUses = 1,
            Strict = true,
            UserLocation = new()
            {
                City = "New York",
                Country = "US",
                Region = "California",
                Timezone = "America/New_York",
            },
        };
        value.Validate();
    }

    [Fact]
    public void WebFetchTool20250910ValidationWorks()
    {
        MessageCountTokensTool value = new WebFetchTool20250910()
        {
            AllowedCallers = [WebFetchTool20250910AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            DeferLoading = true,
            MaxContentTokens = 1,
            MaxUses = 1,
            Strict = true,
            UrlSources = new()
            {
                ClientToolResults = new WebFetchUrlSourceAll(),
                ServerToolResults = new WebFetchUrlSourceAll(),
                UserInput = new WebFetchUrlSourceAll(),
            },
        };
        value.Validate();
    }

    [Fact]
    public void WebSearchTool20260209ValidationWorks()
    {
        MessageCountTokensTool value = new WebSearchTool20260209()
        {
            AllowedCallers = [WebSearchTool20260209AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            MaxUses = 1,
            Strict = true,
            UserLocation = new()
            {
                City = "New York",
                Country = "US",
                Region = "California",
                Timezone = "America/New_York",
            },
        };
        value.Validate();
    }

    [Fact]
    public void WebFetchTool20260209ValidationWorks()
    {
        MessageCountTokensTool value = new WebFetchTool20260209()
        {
            AllowedCallers = [WebFetchTool20260209AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            DeferLoading = true,
            MaxContentTokens = 1,
            MaxUses = 1,
            Strict = true,
            UrlSources = new()
            {
                ClientToolResults = new WebFetchUrlSourceAll(),
                ServerToolResults = new WebFetchUrlSourceAll(),
                UserInput = new WebFetchUrlSourceAll(),
            },
        };
        value.Validate();
    }

    [Fact]
    public void WebFetchTool20260309ValidationWorks()
    {
        MessageCountTokensTool value = new WebFetchTool20260309()
        {
            AllowedCallers = [WebFetchTool20260309AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            DeferLoading = true,
            MaxContentTokens = 1,
            MaxUses = 1,
            Strict = true,
            UrlSources = new()
            {
                ClientToolResults = new WebFetchUrlSourceAll(),
                ServerToolResults = new WebFetchUrlSourceAll(),
                UserInput = new WebFetchUrlSourceAll(),
            },
            UseCache = true,
        };
        value.Validate();
    }

    [Fact]
    public void WebSearchTool20260318ValidationWorks()
    {
        MessageCountTokensTool value = new WebSearchTool20260318()
        {
            AllowedCallers = [WebSearchTool20260318AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            MaxUses = 1,
            ResponseInclusion = WebSearchTool20260318ResponseInclusion.Full,
            Strict = true,
            UserLocation = new()
            {
                City = "New York",
                Country = "US",
                Region = "California",
                Timezone = "America/New_York",
            },
        };
        value.Validate();
    }

    [Fact]
    public void WebFetchTool20260318ValidationWorks()
    {
        MessageCountTokensTool value = new WebFetchTool20260318()
        {
            AllowedCallers = [WebFetchTool20260318AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            DeferLoading = true,
            MaxContentTokens = 1,
            MaxUses = 1,
            ResponseInclusion = ResponseInclusion.Full,
            Strict = true,
            UrlSources = new()
            {
                ClientToolResults = new WebFetchUrlSourceAll(),
                ServerToolResults = new WebFetchUrlSourceAll(),
                UserInput = new WebFetchUrlSourceAll(),
            },
            UseCache = true,
        };
        value.Validate();
    }

    [Fact]
    public void ToolSearchToolBm25_20251119ValidationWorks()
    {
        MessageCountTokensTool value = new ToolSearchToolBm25_20251119()
        {
            Type = ToolSearchToolBm25_20251119Type.ToolSearchToolBm25_20251119,
            AllowedCallers = [ToolSearchToolBm25_20251119AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void ToolSearchToolRegex20251119ValidationWorks()
    {
        MessageCountTokensTool value = new ToolSearchToolRegex20251119()
        {
            Type = ToolSearchToolRegex20251119Type.ToolSearchToolRegex20251119,
            AllowedCallers = [ToolSearchToolRegex20251119AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        value.Validate();
    }

    [Fact]
    public void WaitTool20261101ValidationWorks()
    {
        MessageCountTokensTool value = new WaitTool20261101()
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            MaxWaitSeconds = 1,
        };
        value.Validate();
    }

    [Fact]
    public void ToolSerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new Tool()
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
            AllowedCallers = [ToolAllowedCaller.Direct],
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
            Type = Type.Custom,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ToolBash20250124SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new ToolBash20250124()
        {
            AllowedCallers = [ToolBash20250124AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CodeExecutionTool20250522SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new CodeExecutionTool20250522()
        {
            AllowedCallers = [AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CodeExecutionTool20250825SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new CodeExecutionTool20250825()
        {
            AllowedCallers = [CodeExecutionTool20250825AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CodeExecutionTool20260120SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new CodeExecutionTool20260120()
        {
            AllowedCallers = [CodeExecutionTool20260120AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CodeExecutionTool20260521SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new CodeExecutionTool20260521()
        {
            AllowedCallers = [CodeExecutionTool20260521AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BrowserToolset20260801SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new BrowserToolset20260801()
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Configs = new()
            {
                CloseTab = new() { DeferLoading = true, Enabled = true },
                DoubleClick = new() { DeferLoading = true, Enabled = true },
                FileUpload = new() { DeferLoading = true, Enabled = true },
                Find = new() { DeferLoading = true, Enabled = true },
                FormInput = new() { DeferLoading = true, Enabled = true },
                GetPageText = new() { DeferLoading = true, Enabled = true },
                HoldKey = new() { DeferLoading = true, Enabled = true },
                Hover = new() { DeferLoading = true, Enabled = true },
                JavascriptExec = new() { DeferLoading = true, Enabled = true },
                Key = new() { DeferLoading = true, Enabled = true },
                LeftClick = new() { DeferLoading = true, Enabled = true },
                LeftClickDrag = new() { DeferLoading = true, Enabled = true },
                LeftMouseDown = new() { DeferLoading = true, Enabled = true },
                LeftMouseUp = new() { DeferLoading = true, Enabled = true },
                ListTabs = new() { DeferLoading = true, Enabled = true },
                MiddleClick = new() { DeferLoading = true, Enabled = true },
                MouseMove = new() { DeferLoading = true, Enabled = true },
                Navigate = new() { DeferLoading = true, Enabled = true },
                NewTab = new() { DeferLoading = true, Enabled = true },
                ReadConsole = new() { DeferLoading = true, Enabled = true },
                ReadNetwork = new() { DeferLoading = true, Enabled = true },
                ReadPage = new() { DeferLoading = true, Enabled = true },
                RightClick = new() { DeferLoading = true, Enabled = true },
                Screenshot = new() { DeferLoading = true, Enabled = true },
                Scroll = new() { DeferLoading = true, Enabled = true },
                ScrollTo = new() { DeferLoading = true, Enabled = true },
                SwitchTab = new() { DeferLoading = true, Enabled = true },
                TripleClick = new() { DeferLoading = true, Enabled = true },
                Type = new() { DeferLoading = true, Enabled = true },
                Wait = new() { DeferLoading = true, Enabled = true },
                Zoom = new() { DeferLoading = true, Enabled = true },
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MemoryTool20250818SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new MemoryTool20250818()
        {
            AllowedCallers = [MemoryTool20250818AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ComputerToolset20260801SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new ComputerToolset20260801()
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Configs = new()
            {
                CursorPosition = new() { DeferLoading = true, Enabled = true },
                DoubleClick = new() { DeferLoading = true, Enabled = true },
                HoldKey = new() { DeferLoading = true, Enabled = true },
                Key = new() { DeferLoading = true, Enabled = true },
                LeftClick = new() { DeferLoading = true, Enabled = true },
                LeftClickDrag = new() { DeferLoading = true, Enabled = true },
                LeftMouseDown = new() { DeferLoading = true, Enabled = true },
                LeftMouseUp = new() { DeferLoading = true, Enabled = true },
                MiddleClick = new() { DeferLoading = true, Enabled = true },
                MouseMove = new() { DeferLoading = true, Enabled = true },
                RightClick = new() { DeferLoading = true, Enabled = true },
                Screenshot = new() { DeferLoading = true, Enabled = true },
                Scroll = new() { DeferLoading = true, Enabled = true },
                TripleClick = new() { DeferLoading = true, Enabled = true },
                Type = new() { DeferLoading = true, Enabled = true },
                Wait = new() { DeferLoading = true, Enabled = true },
                Zoom = new() { DeferLoading = true, Enabled = true },
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ToolTextEditor20250124SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new ToolTextEditor20250124()
        {
            AllowedCallers = [ToolTextEditor20250124AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ToolTextEditor20250429SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new ToolTextEditor20250429()
        {
            AllowedCallers = [ToolTextEditor20250429AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ToolTextEditor20250728SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new ToolTextEditor20250728()
        {
            AllowedCallers = [ToolTextEditor20250728AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            InputExamples =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
            MaxCharacters = 1,
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WebSearchTool20250305SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new WebSearchTool20250305()
        {
            AllowedCallers = [WebSearchTool20250305AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            MaxUses = 1,
            Strict = true,
            UserLocation = new()
            {
                City = "New York",
                Country = "US",
                Region = "California",
                Timezone = "America/New_York",
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WebFetchTool20250910SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new WebFetchTool20250910()
        {
            AllowedCallers = [WebFetchTool20250910AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            DeferLoading = true,
            MaxContentTokens = 1,
            MaxUses = 1,
            Strict = true,
            UrlSources = new()
            {
                ClientToolResults = new WebFetchUrlSourceAll(),
                ServerToolResults = new WebFetchUrlSourceAll(),
                UserInput = new WebFetchUrlSourceAll(),
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WebSearchTool20260209SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new WebSearchTool20260209()
        {
            AllowedCallers = [WebSearchTool20260209AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            MaxUses = 1,
            Strict = true,
            UserLocation = new()
            {
                City = "New York",
                Country = "US",
                Region = "California",
                Timezone = "America/New_York",
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WebFetchTool20260209SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new WebFetchTool20260209()
        {
            AllowedCallers = [WebFetchTool20260209AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            DeferLoading = true,
            MaxContentTokens = 1,
            MaxUses = 1,
            Strict = true,
            UrlSources = new()
            {
                ClientToolResults = new WebFetchUrlSourceAll(),
                ServerToolResults = new WebFetchUrlSourceAll(),
                UserInput = new WebFetchUrlSourceAll(),
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WebFetchTool20260309SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new WebFetchTool20260309()
        {
            AllowedCallers = [WebFetchTool20260309AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            DeferLoading = true,
            MaxContentTokens = 1,
            MaxUses = 1,
            Strict = true,
            UrlSources = new()
            {
                ClientToolResults = new WebFetchUrlSourceAll(),
                ServerToolResults = new WebFetchUrlSourceAll(),
                UserInput = new WebFetchUrlSourceAll(),
            },
            UseCache = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WebSearchTool20260318SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new WebSearchTool20260318()
        {
            AllowedCallers = [WebSearchTool20260318AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            MaxUses = 1,
            ResponseInclusion = WebSearchTool20260318ResponseInclusion.Full,
            Strict = true,
            UserLocation = new()
            {
                City = "New York",
                Country = "US",
                Region = "California",
                Timezone = "America/New_York",
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WebFetchTool20260318SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new WebFetchTool20260318()
        {
            AllowedCallers = [WebFetchTool20260318AllowedCaller.Direct],
            AllowedDomains = ["string"],
            BlockedDomains = ["string"],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            Citations = new() { Enabled = true },
            DeferLoading = true,
            MaxContentTokens = 1,
            MaxUses = 1,
            ResponseInclusion = ResponseInclusion.Full,
            Strict = true,
            UrlSources = new()
            {
                ClientToolResults = new WebFetchUrlSourceAll(),
                ServerToolResults = new WebFetchUrlSourceAll(),
                UserInput = new WebFetchUrlSourceAll(),
            },
            UseCache = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ToolSearchToolBm25_20251119SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new ToolSearchToolBm25_20251119()
        {
            Type = ToolSearchToolBm25_20251119Type.ToolSearchToolBm25_20251119,
            AllowedCallers = [ToolSearchToolBm25_20251119AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ToolSearchToolRegex20251119SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new ToolSearchToolRegex20251119()
        {
            Type = ToolSearchToolRegex20251119Type.ToolSearchToolRegex20251119,
            AllowedCallers = [ToolSearchToolRegex20251119AllowedCaller.Direct],
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            DeferLoading = true,
            Strict = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WaitTool20261101SerializationRoundtripWorks()
    {
        MessageCountTokensTool value = new WaitTool20261101()
        {
            CacheControl = new() { Ttl = Ttl.Ttl5m },
            MaxWaitSeconds = 1,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageCountTokensTool>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        MessageCountTokensTool value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "cache_control": {
                    "type": "ephemeral",
                    "ttl": "5m"
                  },
                  "defer_loading": true,
                  "strict": true,
                  "allowed_domains": [
                    "string"
                  ],
                  "blocked_domains": [
                    "string"
                  ],
                  "max_uses": 1,
                  "user_location": {
                    "type": "approximate",
                    "city": "New York",
                    "country": "US",
                    "region": "California",
                    "timezone": "America/New_York"
                  },
                  "citations": {
                    "enabled": true
                  },
                  "max_content_tokens": 1,
                  "url_sources": {
                    "client_tool_results": {
                      "type": "all"
                    },
                    "server_tool_results": {
                      "type": "all"
                    },
                    "user_input": {
                      "type": "all"
                    }
                  },
                  "use_cache": true
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        CacheControlEphemeral expectedCacheControl = new() { Ttl = Ttl.Ttl5m };
        bool expectedDeferLoading = true;
        bool expectedStrict = true;
        List<string> expectedAllowedDomains = ["string"];
        List<string> expectedBlockedDomains = ["string"];
        long expectedMaxUses = 1;
        UserLocation expectedUserLocation = new()
        {
            City = "New York",
            Country = "US",
            Region = "California",
            Timezone = "America/New_York",
        };
        CitationsConfigParam expectedCitations = new() { Enabled = true };
        long expectedMaxContentTokens = 1;
        WebFetchUrlSources expectedUrlSources = new()
        {
            ClientToolResults = new WebFetchUrlSourceAll(),
            ServerToolResults = new WebFetchUrlSourceAll(),
            UserInput = new WebFetchUrlSourceAll(),
        };
        bool expectedUseCache = true;

        Assert.Equal(expectedCacheControl, value.CacheControl);
        Assert.Equal(expectedDeferLoading, value.DeferLoading);
        Assert.Equal(expectedStrict, value.Strict);
        Assert.NotNull(value.AllowedDomains);
        Assert.Equal(expectedAllowedDomains.Count, value.AllowedDomains.Count);
        for (int i = 0; i < expectedAllowedDomains.Count; i++)
        {
            Assert.Equal(expectedAllowedDomains[i], value.AllowedDomains[i]);
        }
        Assert.NotNull(value.BlockedDomains);
        Assert.Equal(expectedBlockedDomains.Count, value.BlockedDomains.Count);
        for (int i = 0; i < expectedBlockedDomains.Count; i++)
        {
            Assert.Equal(expectedBlockedDomains[i], value.BlockedDomains[i]);
        }
        Assert.Equal(expectedMaxUses, value.MaxUses);
        Assert.Equal(expectedUserLocation, value.UserLocation);
        Assert.Equal(expectedCitations, value.Citations);
        Assert.Equal(expectedMaxContentTokens, value.MaxContentTokens);
        Assert.Equal(expectedUrlSources, value.UrlSources);
        Assert.Equal(expectedUseCache, value.UseCache);

        MessageCountTokensTool emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Null(emptyValue.CacheControl);
        Assert.Null(emptyValue.DeferLoading);
        Assert.Null(emptyValue.Strict);
        Assert.Null(emptyValue.AllowedDomains);
        Assert.Null(emptyValue.BlockedDomains);
        Assert.Null(emptyValue.MaxUses);
        Assert.Null(emptyValue.UserLocation);
        Assert.Null(emptyValue.Citations);
        Assert.Null(emptyValue.MaxContentTokens);
        Assert.Null(emptyValue.UrlSources);
        Assert.Null(emptyValue.UseCache);

        MessageCountTokensTool mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "cache_control": [
                    "invalid"
                  ],
                  "defer_loading": [
                    "invalid"
                  ],
                  "strict": [
                    "invalid"
                  ],
                  "max_uses": [
                    "invalid"
                  ],
                  "user_location": [
                    "invalid"
                  ],
                  "citations": [
                    "invalid"
                  ],
                  "max_content_tokens": [
                    "invalid"
                  ],
                  "url_sources": [
                    "invalid"
                  ],
                  "use_cache": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.CacheControl);
        Assert.Null(mismatchedValue.DeferLoading);
        Assert.Null(mismatchedValue.Strict);
        Assert.Null(mismatchedValue.MaxUses);
        Assert.Null(mismatchedValue.UserLocation);
        Assert.Null(mismatchedValue.Citations);
        Assert.Null(mismatchedValue.MaxContentTokens);
        Assert.Null(mismatchedValue.UrlSources);
        Assert.Null(mismatchedValue.UseCache);
    }
}
