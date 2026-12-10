using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag;

/// <summary>
/// An added entry is a former name of a repository that is available to the organization.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaRepositoryRenamedErrorDetails,
        BetaRepositoryRenamedErrorDetailsFromRaw
    >)
)]
public sealed record class BetaRepositoryRenamedErrorDetails : JsonModel
{
    /// <summary>
    /// Each such entry as sent, mapped to the repository's current entry.
    /// </summary>
    public required IReadOnlyDictionary<string, string> CurrentNames
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, string>>("current_names");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string>>(
                "current_names",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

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
        _ = this.CurrentNames;
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("repository_renamed")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaRepositoryRenamedErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("repository_renamed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaRepositoryRenamedErrorDetails(
        BetaRepositoryRenamedErrorDetails betaRepositoryRenamedErrorDetails
    )
        : base(betaRepositoryRenamedErrorDetails) { }
#pragma warning restore CS8618

    public BetaRepositoryRenamedErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("repository_renamed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaRepositoryRenamedErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaRepositoryRenamedErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaRepositoryRenamedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaRepositoryRenamedErrorDetails(IReadOnlyDictionary<string, string> currentNames)
        : this()
    {
        this.CurrentNames = currentNames;
    }
}

class BetaRepositoryRenamedErrorDetailsFromRaw : IFromRawJson<BetaRepositoryRenamedErrorDetails>
{
    /// <inheritdoc/>
    public BetaRepositoryRenamedErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaRepositoryRenamedErrorDetails.FromRawUnchecked(rawData);
}
