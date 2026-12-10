using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models;

/// <summary>
/// The organization can only send requests that are billed to a customer through
/// Linked billing. This request doesn't bill a user profile, or it bills one that's
/// linked to the organization itself. Set `billing_policy.bill_to` to `"user_profile"`
/// and name the customer's user profile in the `anthropic-user-profile-id` header.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        LinkedBillingRequiredErrorDetails,
        LinkedBillingRequiredErrorDetailsFromRaw
    >)
)]
public sealed record class LinkedBillingRequiredErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("linked_billing_required")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public LinkedBillingRequiredErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("linked_billing_required");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LinkedBillingRequiredErrorDetails(
        LinkedBillingRequiredErrorDetails linkedBillingRequiredErrorDetails
    )
        : base(linkedBillingRequiredErrorDetails) { }
#pragma warning restore CS8618

    public LinkedBillingRequiredErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("linked_billing_required");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LinkedBillingRequiredErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LinkedBillingRequiredErrorDetailsFromRaw.FromRawUnchecked"/>
    public static LinkedBillingRequiredErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LinkedBillingRequiredErrorDetailsFromRaw : IFromRawJson<LinkedBillingRequiredErrorDetails>
{
    /// <inheritdoc/>
    public LinkedBillingRequiredErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => LinkedBillingRequiredErrorDetails.FromRawUnchecked(rawData);
}
