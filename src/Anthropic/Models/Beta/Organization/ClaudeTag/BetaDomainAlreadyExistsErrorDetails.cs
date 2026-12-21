using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag;

/// <summary>
/// Another Bundle Domain of the Bundle has the same `match` and `action`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaDomainAlreadyExistsErrorDetails,
        BetaDomainAlreadyExistsErrorDetailsFromRaw
    >)
)]
public sealed record class BetaDomainAlreadyExistsErrorDetails : JsonModel
{
    /// <summary>
    /// That Bundle Domain's identifier, starting with `apr_`.
    /// </summary>
    public required string DomainID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("domain_id");
        }
        init { this._rawData.Set("domain_id", value); }
    }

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
        _ = this.DomainID;
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("domain_already_exists")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaDomainAlreadyExistsErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("domain_already_exists");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaDomainAlreadyExistsErrorDetails(
        BetaDomainAlreadyExistsErrorDetails betaDomainAlreadyExistsErrorDetails
    )
        : base(betaDomainAlreadyExistsErrorDetails) { }
#pragma warning restore CS8618

    public BetaDomainAlreadyExistsErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("domain_already_exists");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaDomainAlreadyExistsErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaDomainAlreadyExistsErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaDomainAlreadyExistsErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaDomainAlreadyExistsErrorDetails(string domainID)
        : this()
    {
        this.DomainID = domainID;
    }
}

class BetaDomainAlreadyExistsErrorDetailsFromRaw : IFromRawJson<BetaDomainAlreadyExistsErrorDetails>
{
    /// <inheritdoc/>
    public BetaDomainAlreadyExistsErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaDomainAlreadyExistsErrorDetails.FromRawUnchecked(rawData);
}
