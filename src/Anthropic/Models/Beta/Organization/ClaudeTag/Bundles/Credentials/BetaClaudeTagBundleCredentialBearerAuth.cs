using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// The credential sends fixed headers.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialBearerAuth,
        BetaClaudeTagBundleCredentialBearerAuthFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialBearerAuth : JsonModel
{
    /// <summary>
    /// The headers it sends. Their values are never returned.
    /// </summary>
    public required IReadOnlyList<BetaClaudeTagBundleCredentialHeader> Headers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaClaudeTagBundleCredentialHeader>
            >("headers");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaClaudeTagBundleCredentialHeader>>(
                "headers",
                ImmutableArray.ToImmutableArray(value)
            );
        }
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
        foreach (var item in this.Headers)
        {
            item.Validate();
        }
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("bearer")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaClaudeTagBundleCredentialBearerAuth()
    {
        this.Type = JsonSerializer.SerializeToElement("bearer");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialBearerAuth(
        BetaClaudeTagBundleCredentialBearerAuth betaClaudeTagBundleCredentialBearerAuth
    )
        : base(betaClaudeTagBundleCredentialBearerAuth) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialBearerAuth(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("bearer");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialBearerAuth(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialBearerAuthFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialBearerAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialBearerAuth(
        IReadOnlyList<BetaClaudeTagBundleCredentialHeader> headers
    )
        : this()
    {
        this.Headers = headers;
    }
}

class BetaClaudeTagBundleCredentialBearerAuthFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialBearerAuth>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialBearerAuth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialBearerAuth.FromRawUnchecked(rawData);
}
