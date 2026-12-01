using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.RateLimits;

[JsonConverter(
    typeof(JsonModelConverter<BetaOrganizationRateLimit, BetaOrganizationRateLimitFromRaw>)
)]
public sealed record class BetaOrganizationRateLimit : JsonModel
{
    /// <summary>
    /// Identifier of this rate-limit entry. It is stable within the organization
    /// and differs between organizations; the group's own identifier is `group.id`.
    /// Pass it as `rate_limit_id` to set a workspace's overrides for this group.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// The rate-limit group this entry's limits apply to.
    /// </summary>
    public required Group Group
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Group>("group");
        }
        init { this._rawData.Set("group", value); }
    }

    /// <summary>
    /// The limiter values that apply to this group.
    /// </summary>
    public required IReadOnlyList<BetaOrganizationRateLimitValue> Limits
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<BetaOrganizationRateLimitValue>>(
                "limits"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<BetaOrganizationRateLimitValue>>(
                "limits",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Model names this entry's limits apply to, including aliases. `null` when `group.type`
    /// is not `"model_group"`. The list covers the models your organization has access
    /// to, so it can differ between organizations.
    /// </summary>
    public required IReadOnlyList<string>? Models
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("models");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "models",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Object type. Always `rate_limit` for organization rate-limit entries.
    /// </summary>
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
        _ = this.ID;
        this.Group.Validate();
        foreach (var item in this.Limits)
        {
            item.Validate();
        }
        _ = this.Models;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("rate_limit")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaOrganizationRateLimit()
    {
        this.Type = JsonSerializer.SerializeToElement("rate_limit");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaOrganizationRateLimit(BetaOrganizationRateLimit betaOrganizationRateLimit)
        : base(betaOrganizationRateLimit) { }
#pragma warning restore CS8618

    public BetaOrganizationRateLimit(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("rate_limit");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaOrganizationRateLimit(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaOrganizationRateLimitFromRaw.FromRawUnchecked"/>
    public static BetaOrganizationRateLimit FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaOrganizationRateLimitFromRaw : IFromRawJson<BetaOrganizationRateLimit>
{
    /// <inheritdoc/>
    public BetaOrganizationRateLimit FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaOrganizationRateLimit.FromRawUnchecked(rawData);
}

/// <summary>
/// The rate-limit group this entry's limits apply to.
/// </summary>
[JsonConverter(typeof(GroupConverter))]
public record class Group : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public string ID
    {
        get
        {
            return this.Value switch
            {
                BetaOrganizationRateLimitModelGroup x => x.ID,
                BetaOrganizationRateLimitBatchGroup x => x.ID,
                BetaOrganizationRateLimitTokenCountGroup x => x.ID,
                BetaOrganizationRateLimitFilesGroup x => x.ID,
                BetaOrganizationRateLimitSkillsGroup x => x.ID,
                BetaOrganizationRateLimitWebSearchGroup x => x.ID,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<string>(this.Json, "id"),
            };
        }
    }

    public ApiEnum<string, GroupTypeValue> Type
    {
        get
        {
            return this.Value switch
            {
                BetaOrganizationRateLimitModelGroup _ => GroupTypeValue.ModelGroup,
                BetaOrganizationRateLimitBatchGroup _ => GroupTypeValue.Batch,
                BetaOrganizationRateLimitTokenCountGroup _ => GroupTypeValue.TokenCount,
                BetaOrganizationRateLimitFilesGroup _ => GroupTypeValue.Files,
                BetaOrganizationRateLimitSkillsGroup _ => GroupTypeValue.Skills,
                BetaOrganizationRateLimitWebSearchGroup _ => GroupTypeValue.WebSearch,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<ApiEnum<string, GroupTypeValue>>(
                    this.Json,
                    "type"
                ),
            };
        }
    }

    public Group(BetaOrganizationRateLimitModelGroup value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Group(BetaOrganizationRateLimitBatchGroup value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Group(BetaOrganizationRateLimitTokenCountGroup value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Group(BetaOrganizationRateLimitFilesGroup value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Group(BetaOrganizationRateLimitSkillsGroup value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Group(BetaOrganizationRateLimitWebSearchGroup value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Group(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaOrganizationRateLimitModelGroup"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaOrganizationRateLimitModel(out var value)) {
    ///     // `value` is of type `BetaOrganizationRateLimitModelGroup`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaOrganizationRateLimitModel(
        [NotNullWhen(true)] out BetaOrganizationRateLimitModelGroup? value
    )
    {
        value = this.Value as BetaOrganizationRateLimitModelGroup;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaOrganizationRateLimitBatchGroup"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaOrganizationRateLimitBatch(out var value)) {
    ///     // `value` is of type `BetaOrganizationRateLimitBatchGroup`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaOrganizationRateLimitBatch(
        [NotNullWhen(true)] out BetaOrganizationRateLimitBatchGroup? value
    )
    {
        value = this.Value as BetaOrganizationRateLimitBatchGroup;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaOrganizationRateLimitTokenCountGroup"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaOrganizationRateLimitTokenCount(out var value)) {
    ///     // `value` is of type `BetaOrganizationRateLimitTokenCountGroup`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaOrganizationRateLimitTokenCount(
        [NotNullWhen(true)] out BetaOrganizationRateLimitTokenCountGroup? value
    )
    {
        value = this.Value as BetaOrganizationRateLimitTokenCountGroup;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaOrganizationRateLimitFilesGroup"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaOrganizationRateLimitFiles(out var value)) {
    ///     // `value` is of type `BetaOrganizationRateLimitFilesGroup`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaOrganizationRateLimitFiles(
        [NotNullWhen(true)] out BetaOrganizationRateLimitFilesGroup? value
    )
    {
        value = this.Value as BetaOrganizationRateLimitFilesGroup;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaOrganizationRateLimitSkillsGroup"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaOrganizationRateLimitSkills(out var value)) {
    ///     // `value` is of type `BetaOrganizationRateLimitSkillsGroup`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaOrganizationRateLimitSkills(
        [NotNullWhen(true)] out BetaOrganizationRateLimitSkillsGroup? value
    )
    {
        value = this.Value as BetaOrganizationRateLimitSkillsGroup;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaOrganizationRateLimitWebSearchGroup"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaOrganizationRateLimitWebSearch(out var value)) {
    ///     // `value` is of type `BetaOrganizationRateLimitWebSearchGroup`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaOrganizationRateLimitWebSearch(
        [NotNullWhen(true)] out BetaOrganizationRateLimitWebSearchGroup? value
    )
    {
        value = this.Value as BetaOrganizationRateLimitWebSearchGroup;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (BetaOrganizationRateLimitModelGroup value) =&gt; {...},
    ///     (BetaOrganizationRateLimitBatchGroup value) =&gt; {...},
    ///     (BetaOrganizationRateLimitTokenCountGroup value) =&gt; {...},
    ///     (BetaOrganizationRateLimitFilesGroup value) =&gt; {...},
    ///     (BetaOrganizationRateLimitSkillsGroup value) =&gt; {...},
    ///     (BetaOrganizationRateLimitWebSearchGroup value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaOrganizationRateLimitModelGroup> betaOrganizationRateLimitModel,
        Action<BetaOrganizationRateLimitBatchGroup> betaOrganizationRateLimitBatch,
        Action<BetaOrganizationRateLimitTokenCountGroup> betaOrganizationRateLimitTokenCount,
        Action<BetaOrganizationRateLimitFilesGroup> betaOrganizationRateLimitFiles,
        Action<BetaOrganizationRateLimitSkillsGroup> betaOrganizationRateLimitSkills,
        Action<BetaOrganizationRateLimitWebSearchGroup> betaOrganizationRateLimitWebSearch
    )
    {
        switch (this.Value)
        {
            case BetaOrganizationRateLimitModelGroup value:
                betaOrganizationRateLimitModel(value);
                break;
            case BetaOrganizationRateLimitBatchGroup value:
                betaOrganizationRateLimitBatch(value);
                break;
            case BetaOrganizationRateLimitTokenCountGroup value:
                betaOrganizationRateLimitTokenCount(value);
                break;
            case BetaOrganizationRateLimitFilesGroup value:
                betaOrganizationRateLimitFiles(value);
                break;
            case BetaOrganizationRateLimitSkillsGroup value:
                betaOrganizationRateLimitSkills(value);
                break;
            case BetaOrganizationRateLimitWebSearchGroup value:
                betaOrganizationRateLimitWebSearch(value);
                break;
            default:
                throw new AnthropicInvalidDataException("Data did not match any variant of Group");
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (BetaOrganizationRateLimitModelGroup value) =&gt; {...},
    ///     (BetaOrganizationRateLimitBatchGroup value) =&gt; {...},
    ///     (BetaOrganizationRateLimitTokenCountGroup value) =&gt; {...},
    ///     (BetaOrganizationRateLimitFilesGroup value) =&gt; {...},
    ///     (BetaOrganizationRateLimitSkillsGroup value) =&gt; {...},
    ///     (BetaOrganizationRateLimitWebSearchGroup value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaOrganizationRateLimitModelGroup, T> betaOrganizationRateLimitModel,
        Func<BetaOrganizationRateLimitBatchGroup, T> betaOrganizationRateLimitBatch,
        Func<BetaOrganizationRateLimitTokenCountGroup, T> betaOrganizationRateLimitTokenCount,
        Func<BetaOrganizationRateLimitFilesGroup, T> betaOrganizationRateLimitFiles,
        Func<BetaOrganizationRateLimitSkillsGroup, T> betaOrganizationRateLimitSkills,
        Func<BetaOrganizationRateLimitWebSearchGroup, T> betaOrganizationRateLimitWebSearch
    )
    {
        return this.Value switch
        {
            BetaOrganizationRateLimitModelGroup value => betaOrganizationRateLimitModel(value),
            BetaOrganizationRateLimitBatchGroup value => betaOrganizationRateLimitBatch(value),
            BetaOrganizationRateLimitTokenCountGroup value => betaOrganizationRateLimitTokenCount(
                value
            ),
            BetaOrganizationRateLimitFilesGroup value => betaOrganizationRateLimitFiles(value),
            BetaOrganizationRateLimitSkillsGroup value => betaOrganizationRateLimitSkills(value),
            BetaOrganizationRateLimitWebSearchGroup value => betaOrganizationRateLimitWebSearch(
                value
            ),
            _ => throw new AnthropicInvalidDataException("Data did not match any variant of Group"),
        };
    }

    public static implicit operator Group(BetaOrganizationRateLimitModelGroup value) => new(value);

    public static implicit operator Group(BetaOrganizationRateLimitBatchGroup value) => new(value);

    public static implicit operator Group(BetaOrganizationRateLimitTokenCountGroup value) =>
        new(value);

    public static implicit operator Group(BetaOrganizationRateLimitFilesGroup value) => new(value);

    public static implicit operator Group(BetaOrganizationRateLimitSkillsGroup value) => new(value);

    public static implicit operator Group(BetaOrganizationRateLimitWebSearchGroup value) =>
        new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new AnthropicInvalidDataException("Data did not match any variant of Group");
        }
        this.Switch(
            (betaOrganizationRateLimitModel) => betaOrganizationRateLimitModel.Validate(),
            (betaOrganizationRateLimitBatch) => betaOrganizationRateLimitBatch.Validate(),
            (betaOrganizationRateLimitTokenCount) => betaOrganizationRateLimitTokenCount.Validate(),
            (betaOrganizationRateLimitFiles) => betaOrganizationRateLimitFiles.Validate(),
            (betaOrganizationRateLimitSkills) => betaOrganizationRateLimitSkills.Validate(),
            (betaOrganizationRateLimitWebSearch) => betaOrganizationRateLimitWebSearch.Validate()
        );
    }

    public virtual bool Equals(Group? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    internal override bool OwnsJson() => this._element.OwnsJson(this.Value);

    internal void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options) =>
        this._element.WriteTo(this.Value, writer, options);

    int VariantIndex()
    {
        return this.Value switch
        {
            BetaOrganizationRateLimitModelGroup _ => 0,
            BetaOrganizationRateLimitBatchGroup _ => 1,
            BetaOrganizationRateLimitTokenCountGroup _ => 2,
            BetaOrganizationRateLimitFilesGroup _ => 3,
            BetaOrganizationRateLimitSkillsGroup _ => 4,
            BetaOrganizationRateLimitWebSearchGroup _ => 5,
            _ => -1,
        };
    }
}

sealed class GroupConverter : JsonConverter<Group>
{
    public override Group? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? type;
        try
        {
            type = element.GetProperty("type").GetString();
        }
        catch
        {
            type = null;
        }

        switch (type)
        {
            case "model_group":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaOrganizationRateLimitModelGroup>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "batch":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaOrganizationRateLimitBatchGroup>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "token_count":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaOrganizationRateLimitTokenCountGroup>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "files":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaOrganizationRateLimitFilesGroup>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "skills":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaOrganizationRateLimitSkillsGroup>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "web_search":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaOrganizationRateLimitWebSearchGroup>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new Group(element);
            }
        }
    }

    public override void Write(Utf8JsonWriter writer, Group value, JsonSerializerOptions options)
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(GroupTypeValueConverter))]
public enum GroupTypeValue
{
    ModelGroup = 0,
    Batch = 1,
    TokenCount = 2,
    Files = 3,
    Skills = 4,
    WebSearch = 5,
}

sealed class GroupTypeValueConverter : JsonConverter<GroupTypeValue>
{
    public override GroupTypeValue Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "model_group" => GroupTypeValue.ModelGroup,
            "batch" => GroupTypeValue.Batch,
            "token_count" => GroupTypeValue.TokenCount,
            "files" => GroupTypeValue.Files,
            "skills" => GroupTypeValue.Skills,
            "web_search" => GroupTypeValue.WebSearch,
            _ => (GroupTypeValue)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        GroupTypeValue value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                GroupTypeValue.ModelGroup => "model_group",
                GroupTypeValue.Batch => "batch",
                GroupTypeValue.TokenCount => "token_count",
                GroupTypeValue.Files => "files",
                GroupTypeValue.Skills => "skills",
                GroupTypeValue.WebSearch => "web_search",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
