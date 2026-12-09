using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Messages;

/// <summary>
/// The `from` model declined for policy reasons.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaFallbackRefusalTrigger, BetaFallbackRefusalTriggerFromRaw>)
)]
public sealed record class BetaFallbackRefusalTrigger : JsonModel
{
    /// <summary>
    /// The policy category that triggered the `from` model's refusal at this hop.
    /// `null` when the refusal doesn't map to a named category. Same vocabulary
    /// as `stop_details.category`.
    /// </summary>
    public required ApiEnum<string, BetaFallbackRefusalTriggerCategory>? Category
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, BetaFallbackRefusalTriggerCategory>
            >("category");
        }
        init { this._rawData.Set("category", value); }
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
        this.Category?.Validate();
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("refusal")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaFallbackRefusalTrigger()
    {
        this.Type = JsonSerializer.SerializeToElement("refusal");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaFallbackRefusalTrigger(BetaFallbackRefusalTrigger betaFallbackRefusalTrigger)
        : base(betaFallbackRefusalTrigger) { }
#pragma warning restore CS8618

    public BetaFallbackRefusalTrigger(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("refusal");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaFallbackRefusalTrigger(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaFallbackRefusalTriggerFromRaw.FromRawUnchecked"/>
    public static BetaFallbackRefusalTrigger FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaFallbackRefusalTrigger(ApiEnum<string, BetaFallbackRefusalTriggerCategory>? category)
        : this()
    {
        this.Category = category;
    }
}

class BetaFallbackRefusalTriggerFromRaw : IFromRawJson<BetaFallbackRefusalTrigger>
{
    /// <inheritdoc/>
    public BetaFallbackRefusalTrigger FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaFallbackRefusalTrigger.FromRawUnchecked(rawData);
}

/// <summary>
/// The policy category that triggered the `from` model's refusal at this hop. `null`
/// when the refusal doesn't map to a named category. Same vocabulary as `stop_details.category`.
/// </summary>
[JsonConverter(typeof(BetaFallbackRefusalTriggerCategoryConverter))]
public enum BetaFallbackRefusalTriggerCategory
{
    /// <summary>
    /// The request could enable cyber harm, such as malware or exploit development.
    /// Benign cybersecurity work can also trigger this category.
    /// </summary>
    Cyber = 0,

    /// <summary>
    /// The request could enable biological harm, such as dangerous lab methods. Beneficial
    /// life sciences work can also trigger this category.
    /// </summary>
    Bio = 1,

    /// <summary>
    /// The request could assist the development of competing AI models, which is
    /// restricted under [Anthropic's commercial terms](https://www.anthropic.com/legal/commercial-terms).
    /// Benign machine learning work can also trigger this category.
    /// </summary>
    FrontierLlm = 2,

    /// <summary>
    /// The request asks the model to reproduce its internal reasoning in the response
    /// text. To get reasoning in a structured form instead, use [adaptive thinking](https://platform.claude.com/docs/en/build-with-claude/adaptive-thinking).
    /// </summary>
    ReasoningExtraction = 3,

    /// <summary>
    /// The request could be related to an area that was determined as harmful. Benign
    /// work might sometimes trigger this category.
    /// </summary>
    GeneralHarms = 4,

    /// <summary>
    /// The request could help with research aimed at breaking widely used cryptography
    /// deployed in real-world systems, including legacy or deprecated schemes, or
    /// at solving the math problems that this cryptography relies on. Benign math
    /// and cybersecurity work can also trigger this category.
    /// </summary>
    Cryptanalysis = 1701055960,
}

sealed class BetaFallbackRefusalTriggerCategoryConverter
    : JsonConverter<BetaFallbackRefusalTriggerCategory>
{
    public override BetaFallbackRefusalTriggerCategory Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "cyber" => BetaFallbackRefusalTriggerCategory.Cyber,
            "bio" => BetaFallbackRefusalTriggerCategory.Bio,
            "frontier_llm" => BetaFallbackRefusalTriggerCategory.FrontierLlm,
            "reasoning_extraction" => BetaFallbackRefusalTriggerCategory.ReasoningExtraction,
            "general_harms" => BetaFallbackRefusalTriggerCategory.GeneralHarms,
            "cryptanalysis" => BetaFallbackRefusalTriggerCategory.Cryptanalysis,
            _ => (BetaFallbackRefusalTriggerCategory)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaFallbackRefusalTriggerCategory value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaFallbackRefusalTriggerCategory.Cyber => "cyber",
                BetaFallbackRefusalTriggerCategory.Bio => "bio",
                BetaFallbackRefusalTriggerCategory.FrontierLlm => "frontier_llm",
                BetaFallbackRefusalTriggerCategory.ReasoningExtraction => "reasoning_extraction",
                BetaFallbackRefusalTriggerCategory.GeneralHarms => "general_harms",
                BetaFallbackRefusalTriggerCategory.Cryptanalysis => "cryptanalysis",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
