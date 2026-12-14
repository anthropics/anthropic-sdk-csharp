using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

/// <summary>
/// The version in `plugin_version_id` did not pass its content scan, so it cannot
/// be served.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ScanFailedErrorDetails, ScanFailedErrorDetailsFromRaw>))]
public sealed record class ScanFailedErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("scan_failed")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.PluginVersionID;
    }

    public ScanFailedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("scan_failed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ScanFailedErrorDetails(ScanFailedErrorDetails scanFailedErrorDetails)
        : base(scanFailedErrorDetails) { }
#pragma warning restore CS8618

    public ScanFailedErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("scan_failed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ScanFailedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ScanFailedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static ScanFailedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ScanFailedErrorDetails(string pluginVersionID)
        : this()
    {
        this.PluginVersionID = pluginVersionID;
    }
}

class ScanFailedErrorDetailsFromRaw : IFromRawJson<ScanFailedErrorDetails>
{
    /// <inheritdoc/>
    public ScanFailedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ScanFailedErrorDetails.FromRawUnchecked(rawData);
}
