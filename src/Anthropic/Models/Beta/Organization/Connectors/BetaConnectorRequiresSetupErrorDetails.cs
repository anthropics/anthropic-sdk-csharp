using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Connectors;

/// <summary>
/// Enabling the connector needs input that only claude.ai's settings can take, so
/// it cannot be enabled through this API. An owner who enables it in claude.ai approves
/// the Connector Request.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaConnectorRequiresSetupErrorDetails,
        BetaConnectorRequiresSetupErrorDetailsFromRaw
    >)
)]
public sealed record class BetaConnectorRequiresSetupErrorDetails : JsonModel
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
    /// The input the connector needs: `url_choice`, a choice of URL; `organization_url`,
    /// an organization-specific URL; `oauth_client`, the organization's own OAuth
    /// client; `install_settings`, a choice of sign-in method or other install settings;
    /// `publisher_confirmation`, an owner's confirmation of its unverified publisher;
    /// `owner_account`, a signed-in owner's account. Values may be added, and any
    /// value means that an owner must enable the connector in claude.ai.
    /// </summary>
    public required ApiEnum<string, Setup> Setup
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Setup>>("setup");
        }
        init { this._rawData.Set("setup", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("connector_requires_setup")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        this.Setup.Validate();
    }

    public BetaConnectorRequiresSetupErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("connector_requires_setup");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaConnectorRequiresSetupErrorDetails(
        BetaConnectorRequiresSetupErrorDetails betaConnectorRequiresSetupErrorDetails
    )
        : base(betaConnectorRequiresSetupErrorDetails) { }
#pragma warning restore CS8618

    public BetaConnectorRequiresSetupErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("connector_requires_setup");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaConnectorRequiresSetupErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaConnectorRequiresSetupErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaConnectorRequiresSetupErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaConnectorRequiresSetupErrorDetails(ApiEnum<string, Setup> setup)
        : this()
    {
        this.Setup = setup;
    }
}

class BetaConnectorRequiresSetupErrorDetailsFromRaw
    : IFromRawJson<BetaConnectorRequiresSetupErrorDetails>
{
    /// <inheritdoc/>
    public BetaConnectorRequiresSetupErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaConnectorRequiresSetupErrorDetails.FromRawUnchecked(rawData);
}

/// <summary>
/// The input the connector needs: `url_choice`, a choice of URL; `organization_url`,
/// an organization-specific URL; `oauth_client`, the organization's own OAuth client;
/// `install_settings`, a choice of sign-in method or other install settings; `publisher_confirmation`,
/// an owner's confirmation of its unverified publisher; `owner_account`, a signed-in
/// owner's account. Values may be added, and any value means that an owner must enable
/// the connector in claude.ai.
/// </summary>
[JsonConverter(typeof(SetupConverter))]
public enum Setup
{
    InstallSettings = 29339351,
    OAuthClient = 910324451,
    OrganizationUrl = 201214177,
    OwnerAccount = 502957818,
    PublisherConfirmation = 9457265,
    UrlChoice = 1489693700,
}

sealed class SetupConverter : JsonConverter<Setup>
{
    public override Setup Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "install_settings" => Setup.InstallSettings,
            "oauth_client" => Setup.OAuthClient,
            "organization_url" => Setup.OrganizationUrl,
            "owner_account" => Setup.OwnerAccount,
            "publisher_confirmation" => Setup.PublisherConfirmation,
            "url_choice" => Setup.UrlChoice,
            _ => (Setup)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Setup value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Setup.InstallSettings => "install_settings",
                Setup.OAuthClient => "oauth_client",
                Setup.OrganizationUrl => "organization_url",
                Setup.OwnerAccount => "owner_account",
                Setup.PublisherConfirmation => "publisher_confirmation",
                Setup.UrlChoice => "url_choice",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
