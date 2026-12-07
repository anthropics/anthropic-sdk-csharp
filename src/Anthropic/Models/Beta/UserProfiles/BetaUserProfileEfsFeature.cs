using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles;

/// <summary>
/// One feature of Enterprise Frontier Safeguards.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaUserProfileEfsFeature, BetaUserProfileEfsFeatureFromRaw>)
)]
public sealed record class BetaUserProfileEfsFeature : JsonModel
{
    /// <summary>
    /// `active` when Anthropic has approved the entity the profile represents to
    /// use the feature, otherwise `inactive`. `active` does not mean that the feature
    /// is set up or switched on, which is a separate step.
    /// </summary>
    public required ApiEnum<string, BetaUserProfileEfsFeatureStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, BetaUserProfileEfsFeatureStatus>>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Status.Validate();
    }

    public BetaUserProfileEfsFeature() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaUserProfileEfsFeature(BetaUserProfileEfsFeature betaUserProfileEfsFeature)
        : base(betaUserProfileEfsFeature) { }
#pragma warning restore CS8618

    public BetaUserProfileEfsFeature(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaUserProfileEfsFeature(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaUserProfileEfsFeatureFromRaw.FromRawUnchecked"/>
    public static BetaUserProfileEfsFeature FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaUserProfileEfsFeature(ApiEnum<string, BetaUserProfileEfsFeatureStatus> status)
        : this()
    {
        this.Status = status;
    }
}

class BetaUserProfileEfsFeatureFromRaw : IFromRawJson<BetaUserProfileEfsFeature>
{
    /// <inheritdoc/>
    public BetaUserProfileEfsFeature FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaUserProfileEfsFeature.FromRawUnchecked(rawData);
}

/// <summary>
/// `active` when Anthropic has approved the entity the profile represents to use
/// the feature, otherwise `inactive`. `active` does not mean that the feature is
/// set up or switched on, which is a separate step.
/// </summary>
[JsonConverter(typeof(BetaUserProfileEfsFeatureStatusConverter))]
public enum BetaUserProfileEfsFeatureStatus
{
    Active = 1837619551,
    Inactive = 1387831472,
}

sealed class BetaUserProfileEfsFeatureStatusConverter
    : JsonConverter<BetaUserProfileEfsFeatureStatus>
{
    public override BetaUserProfileEfsFeatureStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => BetaUserProfileEfsFeatureStatus.Active,
            "inactive" => BetaUserProfileEfsFeatureStatus.Inactive,
            _ => (BetaUserProfileEfsFeatureStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaUserProfileEfsFeatureStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaUserProfileEfsFeatureStatus.Active => "active",
                BetaUserProfileEfsFeatureStatus.Inactive => "inactive",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
