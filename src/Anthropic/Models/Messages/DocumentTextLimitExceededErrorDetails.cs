using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Messages;

/// <summary>
/// The request's PDFs hold too much text, or its cited documents and web search
/// results could be split into too many sentences. Send less text.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        DocumentTextLimitExceededErrorDetails,
        DocumentTextLimitExceededErrorDetailsFromRaw
    >)
)]
public sealed record class DocumentTextLimitExceededErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("document_text_limit_exceeded")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public DocumentTextLimitExceededErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("document_text_limit_exceeded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DocumentTextLimitExceededErrorDetails(
        DocumentTextLimitExceededErrorDetails documentTextLimitExceededErrorDetails
    )
        : base(documentTextLimitExceededErrorDetails) { }
#pragma warning restore CS8618

    public DocumentTextLimitExceededErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("document_text_limit_exceeded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DocumentTextLimitExceededErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DocumentTextLimitExceededErrorDetailsFromRaw.FromRawUnchecked"/>
    public static DocumentTextLimitExceededErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DocumentTextLimitExceededErrorDetailsFromRaw
    : IFromRawJson<DocumentTextLimitExceededErrorDetails>
{
    /// <inheritdoc/>
    public DocumentTextLimitExceededErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => DocumentTextLimitExceededErrorDetails.FromRawUnchecked(rawData);
}
