using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

/// <summary>
/// The content scan of the version in `plugin_version_id` is still running. Retry
/// once the scan finishes.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ScanPendingErrorDetails, ScanPendingErrorDetailsFromRaw>))]
public sealed record class ScanPendingErrorDetails : JsonModel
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

    public required string PluginVersionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("plugin_version_id");
        }
        init { this._rawData.Set("plugin_version_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("scan_pending")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.PluginVersionID;
    }

    public ScanPendingErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("scan_pending");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ScanPendingErrorDetails(ScanPendingErrorDetails scanPendingErrorDetails)
        : base(scanPendingErrorDetails) { }
#pragma warning restore CS8618

    public ScanPendingErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("scan_pending");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ScanPendingErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ScanPendingErrorDetailsFromRaw.FromRawUnchecked"/>
    public static ScanPendingErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ScanPendingErrorDetails(string pluginVersionID)
        : this()
    {
        this.PluginVersionID = pluginVersionID;
    }
}

class ScanPendingErrorDetailsFromRaw : IFromRawJson<ScanPendingErrorDetails>
{
    /// <inheritdoc/>
    public ScanPendingErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ScanPendingErrorDetails.FromRawUnchecked(rawData);
}
