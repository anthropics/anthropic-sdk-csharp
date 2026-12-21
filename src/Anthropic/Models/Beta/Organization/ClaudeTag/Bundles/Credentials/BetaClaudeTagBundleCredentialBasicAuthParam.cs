using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

/// <summary>
/// Send a username and password by HTTP Basic authentication.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagBundleCredentialBasicAuthParam,
        BetaClaudeTagBundleCredentialBasicAuthParamFromRaw
    >)
)]
public sealed record class BetaClaudeTagBundleCredentialBasicAuthParam : JsonModel
{
    /// <summary>
    /// The password, up to 8,192 bytes. It can be empty. Never returned.
    /// </summary>
    public required string Password
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("password");
        }
        init { this._rawData.Set("password", value); }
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
    /// The username, 1 to 512 bytes. Never returned.
    /// </summary>
    public required string Username
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("username");
        }
        init { this._rawData.Set("username", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Password;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("basic")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Username;
    }

    internal override string Redact(string json) =>
        FriendlyJsonPrinter.Redact(json, "password", "username");

    public BetaClaudeTagBundleCredentialBasicAuthParam()
    {
        this.Type = JsonSerializer.SerializeToElement("basic");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagBundleCredentialBasicAuthParam(
        BetaClaudeTagBundleCredentialBasicAuthParam betaClaudeTagBundleCredentialBasicAuthParam
    )
        : base(betaClaudeTagBundleCredentialBasicAuthParam) { }
#pragma warning restore CS8618

    public BetaClaudeTagBundleCredentialBasicAuthParam(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("basic");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagBundleCredentialBasicAuthParam(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagBundleCredentialBasicAuthParamFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagBundleCredentialBasicAuthParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagBundleCredentialBasicAuthParamFromRaw
    : IFromRawJson<BetaClaudeTagBundleCredentialBasicAuthParam>
{
    /// <inheritdoc/>
    public BetaClaudeTagBundleCredentialBasicAuthParam FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagBundleCredentialBasicAuthParam.FromRawUnchecked(rawData);
}
