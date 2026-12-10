using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;

/// <summary>
/// A page of tag keys.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<ProjectTagKeyListPageResponse, ProjectTagKeyListPageResponseFromRaw>)
)]
public sealed record class ProjectTagKeyListPageResponse : JsonModel
{
    /// <summary>
    /// Tag keys on this page, newest first.
    /// </summary>
    public required IReadOnlyList<BetaProjectTagKey> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<BetaProjectTagKey>>("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaProjectTagKey>>(
                "data",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Opaque cursor for the next page, or `null` if there are no more results.
    /// Pass it as `page`.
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

    public ProjectTagKeyListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProjectTagKeyListPageResponse(
        ProjectTagKeyListPageResponse projectTagKeyListPageResponse
    )
        : base(projectTagKeyListPageResponse) { }
#pragma warning restore CS8618

    public ProjectTagKeyListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProjectTagKeyListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ProjectTagKeyListPageResponseFromRaw.FromRawUnchecked"/>
    public static ProjectTagKeyListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ProjectTagKeyListPageResponseFromRaw : IFromRawJson<ProjectTagKeyListPageResponse>
{
    /// <inheritdoc/>
    public ProjectTagKeyListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ProjectTagKeyListPageResponse.FromRawUnchecked(rawData);
}
