using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag;

/// <summary>
/// The Bundle Domain is read-only.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaDomainReadOnlyErrorDetails,
        BetaDomainReadOnlyErrorDetailsFromRaw
    >)
)]
public sealed record class BetaDomainReadOnlyErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("domain_read_only")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaDomainReadOnlyErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("domain_read_only");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaDomainReadOnlyErrorDetails(
        BetaDomainReadOnlyErrorDetails betaDomainReadOnlyErrorDetails
    )
        : base(betaDomainReadOnlyErrorDetails) { }
#pragma warning restore CS8618

    public BetaDomainReadOnlyErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("domain_read_only");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaDomainReadOnlyErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaDomainReadOnlyErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaDomainReadOnlyErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaDomainReadOnlyErrorDetailsFromRaw : IFromRawJson<BetaDomainReadOnlyErrorDetails>
{
    /// <inheritdoc/>
    public BetaDomainReadOnlyErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaDomainReadOnlyErrorDetails.FromRawUnchecked(rawData);
}
