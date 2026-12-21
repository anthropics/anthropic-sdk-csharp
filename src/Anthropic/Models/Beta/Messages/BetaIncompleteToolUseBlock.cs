using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Messages;

[JsonConverter(
    typeof(JsonModelConverter<BetaIncompleteToolUseBlock, BetaIncompleteToolUseBlockFromRaw>)
)]
public sealed record class BetaIncompleteToolUseBlock : JsonModel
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

    public required string ToolUseID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("tool_use_id");
        }
        init { this._rawData.Set("tool_use_id", value); }
    }

    public required string? ToolsetName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("toolset_name");
        }
        init { this._rawData.Set("toolset_name", value); }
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

    /// <summary>
    /// Which party invoked the tool call: the model directly, or a server tool on
    /// its behalf.
    /// </summary>
    public BetaToolUseCaller? Caller
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaToolUseCaller>("caller");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("caller");
                return;
            }

            this._rawData.Set("caller", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Name;
        _ = this.PartialJson;
        _ = this.ToolUseID;
        _ = this.ToolsetName;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("incomplete_tool_use")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        this.Caller?.Validate();
    }

    public BetaIncompleteToolUseBlock()
    {
        this.Type = JsonSerializer.SerializeToElement("incomplete_tool_use");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIncompleteToolUseBlock(BetaIncompleteToolUseBlock betaIncompleteToolUseBlock)
        : base(betaIncompleteToolUseBlock) { }
#pragma warning restore CS8618

    public BetaIncompleteToolUseBlock(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("incomplete_tool_use");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIncompleteToolUseBlock(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIncompleteToolUseBlockFromRaw.FromRawUnchecked"/>
    public static BetaIncompleteToolUseBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaIncompleteToolUseBlockFromRaw : IFromRawJson<BetaIncompleteToolUseBlock>
{
    /// <inheritdoc/>
    public BetaIncompleteToolUseBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIncompleteToolUseBlock.FromRawUnchecked(rawData);
}
