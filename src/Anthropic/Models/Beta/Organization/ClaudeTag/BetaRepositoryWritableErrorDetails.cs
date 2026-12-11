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
/// An added entry of `read_only_repositories` names a repository that the Bundle
/// grants write access to, and the request leaves `repositories` out.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaRepositoryWritableErrorDetails,
        BetaRepositoryWritableErrorDetailsFromRaw
    >)
)]
public sealed record class BetaRepositoryWritableErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("repository_writable")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Repositories;
    }

    public BetaRepositoryWritableErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("repository_writable");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaRepositoryWritableErrorDetails(
        BetaRepositoryWritableErrorDetails betaRepositoryWritableErrorDetails
    )
        : base(betaRepositoryWritableErrorDetails) { }
#pragma warning restore CS8618

    public BetaRepositoryWritableErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("repository_writable");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaRepositoryWritableErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaRepositoryWritableErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaRepositoryWritableErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaRepositoryWritableErrorDetails(IReadOnlyList<string> repositories)
        : this()
    {
        this.Repositories = repositories;
    }
}

class BetaRepositoryWritableErrorDetailsFromRaw : IFromRawJson<BetaRepositoryWritableErrorDetails>
{
    /// <inheritdoc/>
    public BetaRepositoryWritableErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaRepositoryWritableErrorDetails.FromRawUnchecked(rawData);
}
