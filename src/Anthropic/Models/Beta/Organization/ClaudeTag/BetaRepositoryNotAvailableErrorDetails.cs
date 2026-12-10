using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag;

/// <summary>
/// An added entry names nothing available to the organization.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaRepositoryNotAvailableErrorDetails,
        BetaRepositoryNotAvailableErrorDetailsFromRaw
    >)
)]
public sealed record class BetaRepositoryNotAvailableErrorDetails : JsonModel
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

    /// <summary>
    /// Each such entry as sent, in the order sent.
    /// </summary>
    public required IReadOnlyList<string> Repositories
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("repositories");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "repositories",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("repository_not_available")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Repositories;
    }

    public BetaRepositoryNotAvailableErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("repository_not_available");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaRepositoryNotAvailableErrorDetails(
        BetaRepositoryNotAvailableErrorDetails betaRepositoryNotAvailableErrorDetails
    )
        : base(betaRepositoryNotAvailableErrorDetails) { }
#pragma warning restore CS8618

    public BetaRepositoryNotAvailableErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("repository_not_available");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaRepositoryNotAvailableErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaRepositoryNotAvailableErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaRepositoryNotAvailableErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaRepositoryNotAvailableErrorDetails(IReadOnlyList<string> repositories)
        : this()
    {
        this.Repositories = repositories;
    }
}

class BetaRepositoryNotAvailableErrorDetailsFromRaw
    : IFromRawJson<BetaRepositoryNotAvailableErrorDetails>
{
    /// <inheritdoc/>
    public BetaRepositoryNotAvailableErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaRepositoryNotAvailableErrorDetails.FromRawUnchecked(rawData);
}
