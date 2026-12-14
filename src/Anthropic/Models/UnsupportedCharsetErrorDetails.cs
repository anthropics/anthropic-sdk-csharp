using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models;

/// <summary>
/// The request's `Content-Type` header names a charset other than UTF-8, ISO-8859-1
/// or US-ASCII. Send the request with no charset, or with one of these.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        UnsupportedCharsetErrorDetails,
        UnsupportedCharsetErrorDetailsFromRaw
    >)
)]
public sealed record class UnsupportedCharsetErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("unsupported_charset")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public UnsupportedCharsetErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("unsupported_charset");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UnsupportedCharsetErrorDetails(
        UnsupportedCharsetErrorDetails unsupportedCharsetErrorDetails
    )
        : base(unsupportedCharsetErrorDetails) { }
#pragma warning restore CS8618

    public UnsupportedCharsetErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("unsupported_charset");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UnsupportedCharsetErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UnsupportedCharsetErrorDetailsFromRaw.FromRawUnchecked"/>
    public static UnsupportedCharsetErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UnsupportedCharsetErrorDetailsFromRaw : IFromRawJson<UnsupportedCharsetErrorDetails>
{
    /// <inheritdoc/>
    public UnsupportedCharsetErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UnsupportedCharsetErrorDetails.FromRawUnchecked(rawData);
}
