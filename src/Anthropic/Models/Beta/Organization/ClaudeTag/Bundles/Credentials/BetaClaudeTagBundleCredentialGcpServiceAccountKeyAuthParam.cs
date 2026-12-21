using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// Send an access token that Claude Tag gets with a Google Cloud service-account key.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam,
        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParamFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam : JsonModel
{
    /// <summary>
    /// The JSON key file of a Google Cloud service account. Never returned.
    /// </summary>
    public required string Key
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("key");
        }
        init { this._rawData.Set("key", value); }
    }

    /// <summary>
    /// One or more OAuth scopes, separated by spaces.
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
        _ = this.Key;
        _ = this.Scope;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("gcp_service_account_key")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Subject;
    }

    internal override string Redact(string json) => FriendlyJsonPrinter.Redact(json, "key");

    public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam()
    {
        this.Type = JsonSerializer.SerializeToElement("gcp_service_account_key");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam(
        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam betaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam
    )
        : base(betaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("gcp_service_account_key");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParamFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParamFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam.FromRawUnchecked(rawData);
}
