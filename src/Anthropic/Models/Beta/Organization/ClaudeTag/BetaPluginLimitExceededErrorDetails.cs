using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag;

/// <summary>
/// The update adds an entry, and the list would hold more distinct entries than
/// the limit.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaPluginLimitExceededErrorDetails,
        BetaPluginLimitExceededErrorDetailsFromRaw
    >)
)]
public sealed record class BetaPluginLimitExceededErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("plugin_limit_exceeded")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaPluginLimitExceededErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("plugin_limit_exceeded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaPluginLimitExceededErrorDetails(
        BetaPluginLimitExceededErrorDetails betaPluginLimitExceededErrorDetails
    )
        : base(betaPluginLimitExceededErrorDetails) { }
#pragma warning restore CS8618

    public BetaPluginLimitExceededErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("plugin_limit_exceeded");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaPluginLimitExceededErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaPluginLimitExceededErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaPluginLimitExceededErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaPluginLimitExceededErrorDetailsFromRaw : IFromRawJson<BetaPluginLimitExceededErrorDetails>
{
    /// <inheritdoc/>
    public BetaPluginLimitExceededErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaPluginLimitExceededErrorDetails.FromRawUnchecked(rawData);
}
