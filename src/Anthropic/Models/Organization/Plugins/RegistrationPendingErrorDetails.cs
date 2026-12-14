using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Plugins;

/// <summary>
/// The Plugin version was stored but is not yet usable in claude.ai. `plugin_id`
/// and `plugin_version_id` identify what was stored.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        RegistrationPendingErrorDetails,
        RegistrationPendingErrorDetailsFromRaw
    >)
)]
public sealed record class RegistrationPendingErrorDetails : JsonModel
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

    public required string PluginID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("plugin_id");
        }
        init { this._rawData.Set("plugin_id", value); }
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
                JsonSerializer.SerializeToElement("registration_pending")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.PluginID;
        _ = this.PluginVersionID;
    }

    public RegistrationPendingErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("registration_pending");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public RegistrationPendingErrorDetails(
        RegistrationPendingErrorDetails registrationPendingErrorDetails
    )
        : base(registrationPendingErrorDetails) { }
#pragma warning restore CS8618

    public RegistrationPendingErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("registration_pending");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    RegistrationPendingErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="RegistrationPendingErrorDetailsFromRaw.FromRawUnchecked"/>
    public static RegistrationPendingErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class RegistrationPendingErrorDetailsFromRaw : IFromRawJson<RegistrationPendingErrorDetails>
{
    /// <inheritdoc/>
    public RegistrationPendingErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => RegistrationPendingErrorDetails.FromRawUnchecked(rawData);
}
