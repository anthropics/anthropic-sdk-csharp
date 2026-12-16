using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta;

/// <summary>
/// An admin of the organization has turned off MCP servers in the Console, so the
/// request cannot use `mcp_servers`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaOrganizationMcpServersDisabledErrorDetails,
        BetaOrganizationMcpServersDisabledErrorDetailsFromRaw
    >)
)]
public sealed record class BetaOrganizationMcpServersDisabledErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("organization_mcp_servers_disabled")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaOrganizationMcpServersDisabledErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("organization_mcp_servers_disabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaOrganizationMcpServersDisabledErrorDetails(
        BetaOrganizationMcpServersDisabledErrorDetails betaOrganizationMcpServersDisabledErrorDetails
    )
        : base(betaOrganizationMcpServersDisabledErrorDetails) { }
#pragma warning restore CS8618

    public BetaOrganizationMcpServersDisabledErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("organization_mcp_servers_disabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaOrganizationMcpServersDisabledErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaOrganizationMcpServersDisabledErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaOrganizationMcpServersDisabledErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaOrganizationMcpServersDisabledErrorDetailsFromRaw
    : IFromRawJson<BetaOrganizationMcpServersDisabledErrorDetails>
{
    /// <inheritdoc/>
    public BetaOrganizationMcpServersDisabledErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaOrganizationMcpServersDisabledErrorDetails.FromRawUnchecked(rawData);
}
