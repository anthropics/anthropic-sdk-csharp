using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

[JsonConverter(
    typeof(JsonModelConverter<CredentialListPageResponse, CredentialListPageResponseFromRaw>)
)]
public sealed record class CredentialListPageResponse : JsonModel
{
    /// <summary>
    /// Credentials on this page, newest first.
    /// </summary>
    public required IReadOnlyList<BetaClaudeTagBundleCredential> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<BetaClaudeTagBundleCredential>>(
                "data"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaClaudeTagBundleCredential>>(
                "data",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Cursor for the next page. Null on the last page.
    /// </summary>
    public required string? NextPage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("next_page");
        }
        init { this._rawData.Set("next_page", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Data)
        {
            item.Validate();
        }
        _ = this.NextPage;
    }

    internal override string Redact(string json) =>
        FriendlyJsonPrinter.Redact(json, "auth.token_endpoint");

    public CredentialListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CredentialListPageResponse(CredentialListPageResponse credentialListPageResponse)
        : base(credentialListPageResponse) { }
#pragma warning restore CS8618

    public CredentialListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CredentialListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CredentialListPageResponseFromRaw.FromRawUnchecked"/>
    public static CredentialListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CredentialListPageResponseFromRaw : IFromRawJson<CredentialListPageResponse>
{
    /// <inheritdoc/>
    public CredentialListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CredentialListPageResponse.FromRawUnchecked(rawData);
}
