using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(
    typeof(JsonModelConverter<BetaIncompleteMcpToolUseBlock, BetaIncompleteMcpToolUseBlockFromRaw>)
)]
public sealed record class BetaIncompleteMcpToolUseBlock : JsonModel
{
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
    /// The input so far. It can be empty, and it can be invalid JSON.
    /// </summary>
    public required string PartialJson
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("partial_json");
        }
        init { this._rawData.Set("partial_json", value); }
    }

    public required string ServerName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("server_name");
        }
        init { this._rawData.Set("server_name", value); }
    }

    public required string ToolUseID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("tool_use_id");
        }
        init { this._rawData.Set("tool_use_id", value); }
    }

    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Name;
        _ = this.PartialJson;
        _ = this.ServerName;
        _ = this.ToolUseID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("incomplete_mcp_tool_use")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaIncompleteMcpToolUseBlock()
    {
        this.Type = JsonSerializer.SerializeToElement("incomplete_mcp_tool_use");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIncompleteMcpToolUseBlock(
        BetaIncompleteMcpToolUseBlock betaIncompleteMcpToolUseBlock
    )
        : base(betaIncompleteMcpToolUseBlock) { }
#pragma warning restore CS8618

    public BetaIncompleteMcpToolUseBlock(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("incomplete_mcp_tool_use");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIncompleteMcpToolUseBlock(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIncompleteMcpToolUseBlockFromRaw.FromRawUnchecked"/>
    public static BetaIncompleteMcpToolUseBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaIncompleteMcpToolUseBlockFromRaw : IFromRawJson<BetaIncompleteMcpToolUseBlock>
{
    /// <inheritdoc/>
    public BetaIncompleteMcpToolUseBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIncompleteMcpToolUseBlock.FromRawUnchecked(rawData);
}
