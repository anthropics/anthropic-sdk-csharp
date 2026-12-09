using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.IPAllowlist;

/// <summary>
/// The request adds and removes more ranges than one request can. Make the change
/// over several requests.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaIPAllowlistTooManyChangesErrorDetails,
        BetaIPAllowlistTooManyChangesErrorDetailsFromRaw
    >)
)]
public sealed record class BetaIPAllowlistTooManyChangesErrorDetails : JsonModel
{
    /// <summary>
    /// The number of ranges the request adds.
    /// </summary>
    public required long Added
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("added");
        }
        init { this._rawData.Set("added", value); }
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

    /// <summary>
    /// The most changes one request can make.
    /// </summary>
    public required long MaxChanges
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("max_changes");
        }
        init { this._rawData.Set("max_changes", value); }
    }

    /// <summary>
    /// The number of ranges the request removes.
    /// </summary>
    public required long Removed
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("removed");
        }
        init { this._rawData.Set("removed", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Added;
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("ip_allowlist_too_many_changes")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.MaxChanges;
        _ = this.Removed;
    }

    public BetaIPAllowlistTooManyChangesErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_too_many_changes");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaIPAllowlistTooManyChangesErrorDetails(
        BetaIPAllowlistTooManyChangesErrorDetails betaIPAllowlistTooManyChangesErrorDetails
    )
        : base(betaIPAllowlistTooManyChangesErrorDetails) { }
#pragma warning restore CS8618

    public BetaIPAllowlistTooManyChangesErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("ip_allowlist_too_many_changes");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaIPAllowlistTooManyChangesErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaIPAllowlistTooManyChangesErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaIPAllowlistTooManyChangesErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaIPAllowlistTooManyChangesErrorDetailsFromRaw
    : IFromRawJson<BetaIPAllowlistTooManyChangesErrorDetails>
{
    /// <inheritdoc/>
    public BetaIPAllowlistTooManyChangesErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaIPAllowlistTooManyChangesErrorDetails.FromRawUnchecked(rawData);
}
