using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Connectors;

/// <summary>
/// The most that members may allow for one tool, set by an owner. The `*` entry
/// applies to tools without their own entry.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BetaConnectorToolPolicy, BetaConnectorToolPolicyFromRaw>))]
public sealed record class BetaConnectorToolPolicy : JsonModel
{
    /// <summary>
    /// The most a member may choose for the tool: `allow` (Claude calls it without
    /// asking), `ask` (the member approves each call) or `blocked` (the tool cannot
    /// be used).
    /// </summary>
    public required ApiEnum<string, MaxPermission> MaxPermission
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, MaxPermission>>("max_permission");
        }
        init { this._rawData.Set("max_permission", value); }
    }

    /// <summary>
    /// The tool's name, or `*` for the connector-wide default.
    /// </summary>
    public required string ToolName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("tool_name");
        }
        init { this._rawData.Set("tool_name", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.MaxPermission.Validate();
        _ = this.ToolName;
    }

    public BetaConnectorToolPolicy() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaConnectorToolPolicy(BetaConnectorToolPolicy betaConnectorToolPolicy)
        : base(betaConnectorToolPolicy) { }
#pragma warning restore CS8618

    public BetaConnectorToolPolicy(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaConnectorToolPolicy(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaConnectorToolPolicyFromRaw.FromRawUnchecked"/>
    public static BetaConnectorToolPolicy FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaConnectorToolPolicyFromRaw : IFromRawJson<BetaConnectorToolPolicy>
{
    /// <inheritdoc/>
    public BetaConnectorToolPolicy FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaConnectorToolPolicy.FromRawUnchecked(rawData);
}

/// <summary>
/// The most a member may choose for the tool: `allow` (Claude calls it without asking),
/// `ask` (the member approves each call) or `blocked` (the tool cannot be used).
/// </summary>
[JsonConverter(typeof(MaxPermissionConverter))]
public enum MaxPermission
{
    Allow = 745158065,
    Ask = 1914513993,
    Blocked = 1036611390,
}

sealed class MaxPermissionConverter : JsonConverter<MaxPermission>
{
    public override MaxPermission Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "allow" => MaxPermission.Allow,
            "ask" => MaxPermission.Ask,
            "blocked" => MaxPermission.Blocked,
            _ => (MaxPermission)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        MaxPermission value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                MaxPermission.Allow => "allow",
                MaxPermission.Ask => "ask",
                MaxPermission.Blocked => "blocked",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
