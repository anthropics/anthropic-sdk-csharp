using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// A credential of the type `aws_sigv4`, which is managed in claude.ai.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialAwsSigV4Auth,
        BetaClaudeTagBundleCredentialAwsSigV4AuthFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialAwsSigV4Auth : JsonModel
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

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("aws_sigv4")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaClaudeTagBundleCredentialAwsSigV4Auth()
    {
        this.Type = JsonSerializer.SerializeToElement("aws_sigv4");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialAwsSigV4Auth(
        BetaClaudeTagBundleCredentialAwsSigV4Auth betaClaudeTagBundleCredentialAwsSigV4Auth
    )
        : base(betaClaudeTagBundleCredentialAwsSigV4Auth) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialAwsSigV4Auth(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("aws_sigv4");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialAwsSigV4Auth(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialAwsSigV4AuthFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialAwsSigV4Auth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleCredentialAwsSigV4AuthFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialAwsSigV4Auth>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialAwsSigV4Auth FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialAwsSigV4Auth.FromRawUnchecked(rawData);
}
