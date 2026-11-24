using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization;

/// <summary>
/// The requested page of the report has more usage than one page can hold. Send a
/// lower `limit` and page through the rest.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaReportPageTooLargeErrorDetails,
        BetaReportPageTooLargeErrorDetailsFromRaw
    >)
)]
public sealed record class BetaReportPageTooLargeErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("report_page_too_large")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaReportPageTooLargeErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("report_page_too_large");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaReportPageTooLargeErrorDetails(
        BetaReportPageTooLargeErrorDetails betaReportPageTooLargeErrorDetails
    )
        : base(betaReportPageTooLargeErrorDetails) { }
#pragma warning restore CS8618

    public BetaReportPageTooLargeErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("report_page_too_large");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaReportPageTooLargeErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaReportPageTooLargeErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaReportPageTooLargeErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaReportPageTooLargeErrorDetailsFromRaw : IFromRawJson<BetaReportPageTooLargeErrorDetails>
{
    /// <inheritdoc/>
    public BetaReportPageTooLargeErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaReportPageTooLargeErrorDetails.FromRawUnchecked(rawData);
}
