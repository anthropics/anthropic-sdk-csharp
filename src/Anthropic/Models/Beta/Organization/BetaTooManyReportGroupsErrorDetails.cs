using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization;

/// <summary>
/// A day in the report has usage in more groups than the report can return. The
/// error message names the endpoint to use instead.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaTooManyReportGroupsErrorDetails,
        BetaTooManyReportGroupsErrorDetailsFromRaw
    >)
)]
public sealed record class BetaTooManyReportGroupsErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("too_many_report_groups")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaTooManyReportGroupsErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("too_many_report_groups");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaTooManyReportGroupsErrorDetails(
        BetaTooManyReportGroupsErrorDetails betaTooManyReportGroupsErrorDetails
    )
        : base(betaTooManyReportGroupsErrorDetails) { }
#pragma warning restore CS8618

    public BetaTooManyReportGroupsErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("too_many_report_groups");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaTooManyReportGroupsErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaTooManyReportGroupsErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaTooManyReportGroupsErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaTooManyReportGroupsErrorDetailsFromRaw : IFromRawJson<BetaTooManyReportGroupsErrorDetails>
{
    /// <inheritdoc/>
    public BetaTooManyReportGroupsErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaTooManyReportGroupsErrorDetails.FromRawUnchecked(rawData);
}
