using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Workspaces;

/// <summary>
/// The organization has a Business Associate Agreement (BAA), which does not cover
/// Enterprise Frontier Safeguards, so the request changed nothing. Make the change
/// in the Claude Console and confirm that no protected health information (PHI) will
/// be sent to the Workspace.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BaaConfirmationRequiredErrorDetails,
        BaaConfirmationRequiredErrorDetailsFromRaw
    >)
)]
public sealed record class BaaConfirmationRequiredErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("baa_confirmation_required")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BaaConfirmationRequiredErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("baa_confirmation_required");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BaaConfirmationRequiredErrorDetails(
        BaaConfirmationRequiredErrorDetails baaConfirmationRequiredErrorDetails
    )
        : base(baaConfirmationRequiredErrorDetails) { }
#pragma warning restore CS8618

    public BaaConfirmationRequiredErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("baa_confirmation_required");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BaaConfirmationRequiredErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BaaConfirmationRequiredErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BaaConfirmationRequiredErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BaaConfirmationRequiredErrorDetailsFromRaw : IFromRawJson<BaaConfirmationRequiredErrorDetails>
{
    /// <inheritdoc/>
    public BaaConfirmationRequiredErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BaaConfirmationRequiredErrorDetails.FromRawUnchecked(rawData);
}
