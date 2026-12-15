using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// The model does not accept the name of an MCP server that the request names, in
/// `mcp_servers` or in an `mcp_tool_use` block. Rename the server everywhere the
/// request names it, then retry.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaMcpServerNameInvalidErrorDetails,
        BetaMcpServerNameInvalidErrorDetailsFromRaw
    >)
)]
public sealed record class BetaMcpServerNameInvalidErrorDetails : JsonModel
{
    public JsonElement ErrorCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("error_code");
        }
        init { this._rawData.Set("error_code", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("mcp_server_name_invalid")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaMcpServerNameInvalidErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("mcp_server_name_invalid");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaMcpServerNameInvalidErrorDetails(
        BetaMcpServerNameInvalidErrorDetails betaMcpServerNameInvalidErrorDetails
    )
        : base(betaMcpServerNameInvalidErrorDetails) { }
#pragma warning restore CS8618

    public BetaMcpServerNameInvalidErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("mcp_server_name_invalid");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaMcpServerNameInvalidErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaMcpServerNameInvalidErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaMcpServerNameInvalidErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaMcpServerNameInvalidErrorDetailsFromRaw
    : IFromRawJson<BetaMcpServerNameInvalidErrorDetails>
{
    /// <inheritdoc/>
    public BetaMcpServerNameInvalidErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaMcpServerNameInvalidErrorDetails.FromRawUnchecked(rawData);
}
