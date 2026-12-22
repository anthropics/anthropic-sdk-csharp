using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag;

/// <summary>
/// Bundle Credentials are not enabled for the organization. An organization owner
/// can delete the credential in claude.ai.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaClaudeTagCredentialsNotEnabledErrorDetails,
        BetaClaudeTagCredentialsNotEnabledErrorDetailsFromRaw
    >)
)]
public sealed record class BetaClaudeTagCredentialsNotEnabledErrorDetails : JsonModel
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

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("claude_tag_credentials_not_enabled")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaClaudeTagCredentialsNotEnabledErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("claude_tag_credentials_not_enabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaClaudeTagCredentialsNotEnabledErrorDetails(
        BetaClaudeTagCredentialsNotEnabledErrorDetails betaClaudeTagCredentialsNotEnabledErrorDetails
    )
        : base(betaClaudeTagCredentialsNotEnabledErrorDetails) { }
#pragma warning restore CS8618

    public BetaClaudeTagCredentialsNotEnabledErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("claude_tag_credentials_not_enabled");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaClaudeTagCredentialsNotEnabledErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaClaudeTagCredentialsNotEnabledErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaClaudeTagCredentialsNotEnabledErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaClaudeTagCredentialsNotEnabledErrorDetailsFromRaw
    : IFromRawJson<BetaClaudeTagCredentialsNotEnabledErrorDetails>
{
    /// <inheritdoc/>
    public BetaClaudeTagCredentialsNotEnabledErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaClaudeTagCredentialsNotEnabledErrorDetails.FromRawUnchecked(rawData);
}
