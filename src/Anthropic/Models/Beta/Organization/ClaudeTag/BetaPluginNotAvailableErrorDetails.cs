using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag;

/// <summary>
/// The update adds a Plugin that is not available to the organization.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaPluginNotAvailableErrorDetails,
        BetaPluginNotAvailableErrorDetailsFromRaw
    >)
)]
public sealed record class BetaPluginNotAvailableErrorDetails : JsonModel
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

    /// <summary>
    /// Each identifier of the request that names no Plugin available to the organization,
    /// in the order sent.
    /// </summary>
    public required IReadOnlyList<string> PluginIds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("plugin_ids");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "plugin_ids",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("plugin_not_available")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.PluginIds;
    }

    public BetaPluginNotAvailableErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("plugin_not_available");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaPluginNotAvailableErrorDetails(
        BetaPluginNotAvailableErrorDetails betaPluginNotAvailableErrorDetails
    )
        : base(betaPluginNotAvailableErrorDetails) { }
#pragma warning restore CS8618

    public BetaPluginNotAvailableErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("plugin_not_available");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaPluginNotAvailableErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaPluginNotAvailableErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaPluginNotAvailableErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaPluginNotAvailableErrorDetails(IReadOnlyList<string> pluginIds)
        : this()
    {
        this.PluginIds = pluginIds;
    }
}

class BetaPluginNotAvailableErrorDetailsFromRaw : IFromRawJson<BetaPluginNotAvailableErrorDetails>
{
    /// <inheritdoc/>
    public BetaPluginNotAvailableErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaPluginNotAvailableErrorDetails.FromRawUnchecked(rawData);
}
