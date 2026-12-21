using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// Send an access token that Claude Tag gets with a Google Cloud service-account
/// key. A field left out is unchanged.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate,
        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdateFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate : JsonModel
{
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The JSON key file of a Google Cloud service account. Required when the update
    /// changes another field of `auth` or lets the credential match requests that
    /// it did not match before. Never returned.
    /// </summary>
    public string? Key
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("key");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("key");
                return;
            }

            this._rawData.Set("key", value);
        }
    }

    /// <summary>
    /// One or more OAuth scopes, separated by spaces.
    /// </summary>
    public string? Scope
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("scope");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("scope");
                return;
            }

            this._rawData.Set("scope", value);
        }
    }

    /// <summary>
    /// The email address of the Google Workspace user to act as. Null acts as the
    /// service account.
    /// </summary>
    public string? Subject
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("subject");
        }
        init { this._rawData.Set("subject", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("gcp_service_account_key")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Key;
        _ = this.Scope;
        _ = this.Subject;
    }

    internal override string Redact(string json) => FriendlyJsonPrinter.Redact(json, "key");

    public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate()
    {
        this.Type = JsonSerializer.SerializeToElement("gcp_service_account_key");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate(
        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate betaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate
    )
        : base(betaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("gcp_service_account_key");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdateFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdateFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate.FromRawUnchecked(rawData);
}
