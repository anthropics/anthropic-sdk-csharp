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
/// An added entry of `repositories` would raise read-only access that the Bundle
/// grants, and the request leaves `read_only_repositories` out.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaRepositoryReadOnlyErrorDetails,
        BetaRepositoryReadOnlyErrorDetailsFromRaw
    >)
)]
public sealed record class BetaRepositoryReadOnlyErrorDetails : JsonModel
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
                JsonSerializer.SerializeToElement("repository_read_only")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Repositories;
    }

    public BetaRepositoryReadOnlyErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement("repository_read_only");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaRepositoryReadOnlyErrorDetails(
        BetaRepositoryReadOnlyErrorDetails betaRepositoryReadOnlyErrorDetails
    )
        : base(betaRepositoryReadOnlyErrorDetails) { }
#pragma warning restore CS8618

    public BetaRepositoryReadOnlyErrorDetails(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement("repository_read_only");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaRepositoryReadOnlyErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaRepositoryReadOnlyErrorDetailsFromRaw.FromRawUnchecked"/>
    public static BetaRepositoryReadOnlyErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaRepositoryReadOnlyErrorDetails(IReadOnlyList<string> repositories)
        : this()
    {
        this.Repositories = repositories;
    }
}

class BetaRepositoryReadOnlyErrorDetailsFromRaw : IFromRawJson<BetaRepositoryReadOnlyErrorDetails>
{
    /// <inheritdoc/>
    public BetaRepositoryReadOnlyErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaRepositoryReadOnlyErrorDetails.FromRawUnchecked(rawData);
}
