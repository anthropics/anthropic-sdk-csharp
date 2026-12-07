using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.ComplianceSettings;

/// <summary>
/// The Compliance API can't be disabled because the organization has a feature that
/// requires it. The error message says which feature. For help, contact Anthropic support.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ComplianceApiInUseErrorDetails,
        ComplianceApiInUseErrorDetailsFromRaw
    >)
)]
public sealed record class ComplianceApiInUseErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("compliance_api_in_use")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public ComplianceApiInUseErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("compliance_api_in_use");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ComplianceApiInUseErrorDetails(
        ComplianceApiInUseErrorDetails complianceApiInUseErrorDetails
    )
        : base(complianceApiInUseErrorDetails) { }
#pragma warning restore CS8618

    public ComplianceApiInUseErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("compliance_api_in_use");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ComplianceApiInUseErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ComplianceApiInUseErrorDetailsFromRaw.FromRawUnchecked"/>
    public static ComplianceApiInUseErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ComplianceApiInUseErrorDetailsFromRaw : IFromRawJson<ComplianceApiInUseErrorDetails>
{
    /// <inheritdoc/>
    public ComplianceApiInUseErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ComplianceApiInUseErrorDetails.FromRawUnchecked(rawData);
}
