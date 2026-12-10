using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models;

/// <summary>
/// Anthropic has turned off URL image and document sources, the `web_fetch` tool
/// and `mcp_servers` for the organization, so the request cannot use them.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        OrganizationUrlFetchDisabledErrorDetails,
        OrganizationUrlFetchDisabledErrorDetailsFromRaw
    >)
)]
public sealed record class OrganizationUrlFetchDisabledErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("organization_url_fetch_disabled")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public OrganizationUrlFetchDisabledErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("organization_url_fetch_disabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public OrganizationUrlFetchDisabledErrorDetails(
        OrganizationUrlFetchDisabledErrorDetails organizationUrlFetchDisabledErrorDetails
    )
        : base(organizationUrlFetchDisabledErrorDetails) { }
#pragma warning restore CS8618

    public OrganizationUrlFetchDisabledErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("organization_url_fetch_disabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    OrganizationUrlFetchDisabledErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="OrganizationUrlFetchDisabledErrorDetailsFromRaw.FromRawUnchecked"/>
    public static OrganizationUrlFetchDisabledErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class OrganizationUrlFetchDisabledErrorDetailsFromRaw
    : IFromRawJson<OrganizationUrlFetchDisabledErrorDetails>
{
    /// <inheritdoc/>
    public OrganizationUrlFetchDisabledErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => OrganizationUrlFetchDisabledErrorDetails.FromRawUnchecked(rawData);
}
