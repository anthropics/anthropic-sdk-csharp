using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

[JsonConverter(typeof(JsonModelConverter<PluginComponent, PluginComponentFromRaw>))]
public sealed record class PluginComponent : JsonModel
{
    /// <summary>
    /// What the component declares about itself; always null for MCP servers, hooks,
    /// and CLIs.
    /// </summary>
    public required string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// The component's name: a skill's, command's or agent's name, an MCP server's
    /// key in the manifest, the event a hook runs on, or a CLI's executable.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// The kind of component.
    /// </summary>
    public required ApiEnum<string, PluginComponentType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, PluginComponentType>>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Description;
        _ = this.Name;
        this.Type.Validate();
    }

    public PluginComponent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PluginComponent(PluginComponent pluginComponent)
        : base(pluginComponent) { }
#pragma warning restore CS8618

    public PluginComponent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PluginComponent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PluginComponentFromRaw.FromRawUnchecked"/>
    public static PluginComponent FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PluginComponentFromRaw : IFromRawJson<PluginComponent>
{
    /// <inheritdoc/>
    public PluginComponent FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        PluginComponent.FromRawUnchecked(rawData);
}

/// <summary>
/// The kind of component.
/// </summary>
[JsonConverter(typeof(PluginComponentTypeConverter))]
public enum PluginComponentType
{
    Agent = 992270882,
    Cli = 1351160739,
    Command = 11078522,
    Hook = 967024272,
    McpServer = 2080662923,
    Skill = 24007882,
}

sealed class PluginComponentTypeConverter : JsonConverter<PluginComponentType>
{
    public override PluginComponentType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "agent" => PluginComponentType.Agent,
            "cli" => PluginComponentType.Cli,
            "command" => PluginComponentType.Command,
            "hook" => PluginComponentType.Hook,
            "mcp_server" => PluginComponentType.McpServer,
            "skill" => PluginComponentType.Skill,
            _ => (PluginComponentType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PluginComponentType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PluginComponentType.Agent => "agent",
                PluginComponentType.Cli => "cli",
                PluginComponentType.Command => "command",
                PluginComponentType.Hook => "hook",
                PluginComponentType.McpServer => "mcp_server",
                PluginComponentType.Skill => "skill",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
