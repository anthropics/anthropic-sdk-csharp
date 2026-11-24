using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization;

/// <summary>
/// The API could not confirm that this request came from your organization, so it
/// refused a change to an API key. If you were updating an API key, the key did not
/// change. If you were archiving a service account, it is archived, but some of
/// its API keys are not. If you were removing a user, they are still a member, but
/// they may be signed out and some of their API keys may be turned off. It is safe
/// to send the same request again. If the error continues, contact Anthropic support
/// and give them the `request_id` from this response.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ApiKeyRequesterUnconfirmedErrorDetails,
        ApiKeyRequesterUnconfirmedErrorDetailsFromRaw
    >)
)]
public sealed record class ApiKeyRequesterUnconfirmedErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("api_key_requester_unconfirmed")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public ApiKeyRequesterUnconfirmedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("api_key_requester_unconfirmed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ApiKeyRequesterUnconfirmedErrorDetails(
        ApiKeyRequesterUnconfirmedErrorDetails apiKeyRequesterUnconfirmedErrorDetails
    )
        : base(apiKeyRequesterUnconfirmedErrorDetails) { }
#pragma warning restore CS8618

    public ApiKeyRequesterUnconfirmedErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("api_key_requester_unconfirmed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ApiKeyRequesterUnconfirmedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ApiKeyRequesterUnconfirmedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static ApiKeyRequesterUnconfirmedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ApiKeyRequesterUnconfirmedErrorDetailsFromRaw
    : IFromRawJson<ApiKeyRequesterUnconfirmedErrorDetails>
{
    /// <inheritdoc/>
    public ApiKeyRequesterUnconfirmedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ApiKeyRequesterUnconfirmedErrorDetails.FromRawUnchecked(rawData);
}
