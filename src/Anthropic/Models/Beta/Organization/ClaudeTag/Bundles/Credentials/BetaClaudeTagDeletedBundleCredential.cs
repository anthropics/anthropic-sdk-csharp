using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// Confirms that a credential was deleted.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagDeletedBundleCredential,
        BetaClaudeTagDeletedBundleCredentialFromRaw
    >)
)]
public sealed record class BetaClaudeTagDeletedBundleCredential : JsonModel
{
    /// <summary>
    /// The identifier the credential had.
    /// </summary>
    public required string BundleCredentialID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("bundle_credential_id");
        }
        init { this._rawData.Set("bundle_credential_id", value); }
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
        _ = this.BundleCredentialID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("bundle_credential_deleted")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaClaudeTagDeletedBundleCredential()
    {
        this.Type = JsonSerializer.SerializeToElement("bundle_credential_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagDeletedBundleCredential(
        BetaClaudeTagDeletedBundleCredential betaClaudeTagDeletedBundleCredential
    )
        : base(betaClaudeTagDeletedBundleCredential) { }
#pragma warning restore CS8618

    public BetaClaudeTagDeletedBundleCredential(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("bundle_credential_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagDeletedBundleCredential(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagDeletedBundleCredentialFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagDeletedBundleCredential FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaClaudeTagDeletedBundleCredential(string bundleCredentialID)
        : this()
    {
        this.BundleCredentialID = bundleCredentialID;
    }
}

class BetaClaudeTagDeletedBundleCredentialFromRaw
    : IFromRawJson<BetaClaudeTagDeletedBundleCredential>
{
    /// <inheritdoc/>
    public BetaClaudeTagDeletedBundleCredential FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagDeletedBundleCredential.FromRawUnchecked(rawData);
}
