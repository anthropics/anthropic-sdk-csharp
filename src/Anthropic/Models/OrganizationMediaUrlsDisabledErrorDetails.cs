using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models;

/// <summary>
/// An admin of the organization has turned off URL sources in the Console, so the
/// request cannot give an image or document by URL.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        OrganizationMediaUrlsDisabledErrorDetails,
        OrganizationMediaUrlsDisabledErrorDetailsFromRaw
    >)
)]
public sealed record class OrganizationMediaUrlsDisabledErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("organization_media_urls_disabled")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public OrganizationMediaUrlsDisabledErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("organization_media_urls_disabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public OrganizationMediaUrlsDisabledErrorDetails(
        OrganizationMediaUrlsDisabledErrorDetails organizationMediaUrlsDisabledErrorDetails
    )
        : base(organizationMediaUrlsDisabledErrorDetails) { }
#pragma warning restore CS8618

    public OrganizationMediaUrlsDisabledErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("organization_media_urls_disabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    OrganizationMediaUrlsDisabledErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="OrganizationMediaUrlsDisabledErrorDetailsFromRaw.FromRawUnchecked"/>
    public static OrganizationMediaUrlsDisabledErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class OrganizationMediaUrlsDisabledErrorDetailsFromRaw
    : IFromRawJson<OrganizationMediaUrlsDisabledErrorDetails>
{
    /// <inheritdoc/>
    public OrganizationMediaUrlsDisabledErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => OrganizationMediaUrlsDisabledErrorDetails.FromRawUnchecked(rawData);
}
