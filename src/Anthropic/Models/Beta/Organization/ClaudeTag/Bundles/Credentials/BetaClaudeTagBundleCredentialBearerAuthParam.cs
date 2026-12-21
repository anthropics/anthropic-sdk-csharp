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
/// Send fixed headers. Each replaces a header of the same name that the session sent.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialBearerAuthParam,
        BetaClaudeTagBundleCredentialBearerAuthParamFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialBearerAuthParam : JsonModel
{
    /// <summary>
    /// The headers to send, 1 to 16.
    /// </summary>
    public required IReadOnlyList<BetaClaudeTagBundleCredentialHeaderParam> Headers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BetaClaudeTagBundleCredentialHeaderParam>
            >("headers");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaClaudeTagBundleCredentialHeaderParam>>(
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

    internal override string Redact(string json) =>
        FriendlyJsonPrinter.Redact(json, "headers.value");

    public BetaClaudeTagBundleCredentialBearerAuthParam()
    {
        this.Type = JsonSerializer.SerializeToElement("bearer");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialBearerAuthParam(
        BetaClaudeTagBundleCredentialBearerAuthParam betaClaudeTagBundleCredentialBearerAuthParam
    )
        : base(betaClaudeTagBundleCredentialBearerAuthParam) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialBearerAuthParam(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("bearer");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialBearerAuthParam(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialBearerAuthParamFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialBearerAuthParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialBearerAuthParam(
        IReadOnlyList<BetaClaudeTagBundleCredentialHeaderParam> headers
    )
        : this()
    {
        this.Headers = headers;
    }
}

class BetaClaudeTagBundleCredentialBearerAuthParamFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialBearerAuthParam>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialBearerAuthParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialBearerAuthParam.FromRawUnchecked(rawData);
}
