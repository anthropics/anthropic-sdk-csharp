using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// An access token that Claude Tag gets with a Google Cloud service-account key.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth,
        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth : JsonModel
{
    /// <summary>
    /// The scope of its access tokens.
    /// </summary>
    public required string Scope
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("scope");
        }
        init { this._rawData.Set("scope", value); }
    }

    /// <summary>
    /// The email address of the Google Workspace user it acts as. Null when it acts
    /// as the service account.
    /// </summary>
    public required string? Subject
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("subject");
        }
        init { this._rawData.Set("subject", value); }
    }

    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Scope;
        _ = this.Subject;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("gcp_service_account_key")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth()
    {
        this.Type = JsonSerializer.SerializeToElement("gcp_service_account_key");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth(
        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth betaClaudeTagBundleCredentialGcpServiceAccountKeyAuth
    )
        : base(betaClaudeTagBundleCredentialGcpServiceAccountKeyAuth) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("gcp_service_account_key");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth.FromRawUnchecked(rawData);
}
