using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Anthropic.Models.Beta.Messages;
using Anthropic.Models.Messages;

namespace Anthropic.Helpers;

/// <summary>
/// Helper class for working with structured output models.
///
/// <para>This class provides utilities to:</para>
/// <list type="bullet">
/// <item>Convert C# classes to JSON schemas for the Anthropic API</item>
/// <item>Transform schemas for API compatibility (removing unsupported constraints)</item>
/// <item>Parse and validate API responses back into model instances</item>
/// </list>
/// </summary>
public static class StructuredOutput
{
    /// <summary>
    /// Creates a JsonOutputFormat with a schema generated from the specified model type.
    /// </summary>
    /// <typeparam name="T">The type to generate schema from.</typeparam>
    /// <returns>A JsonOutputFormat ready to be used in OutputConfig.</returns>
    public static JsonOutputFormat CreateJsonFormat<T>()
    {
        return new JsonOutputFormat { Schema = GetOrCreateSchema<T>() };
    }

    /// <summary>
    /// Creates a BetaJsonOutputFormat with a schema generated from the specified model type.
    /// </summary>
    /// <typeparam name="T">The type to generate schema from.</typeparam>
    /// <returns>A BetaJsonOutputFormat ready to be used in BetaOutputConfig.</returns>
    public static BetaJsonOutputFormat CreateBetaJsonFormat<T>()
    {
        return new BetaJsonOutputFormat { Schema = GetOrCreateSchema<T>() };
    }

    /// <summary>
    /// Generates a JSON schema for the given type as a JsonObject.
    /// Useful for inspecting the schema that will be sent to the API.
    /// </summary>
    public static JsonObject ToJsonSchema<T>()
    {
        return SchemaInference.GenerateSchema<T>();
    }

    /// <summary>
    /// Parses a JSON string into a model instance of type T.
    /// </summary>
    public static T Parse<T>(string json)
        where T : new()
    {
        return JsonSerializer.Deserialize<T>(json, DeserializeOptions)
            ?? throw new JsonException($"Failed to deserialize {typeof(T).Name}");
    }

    /// <summary>
    /// Parses a JsonElement into a model instance of type T.
    /// </summary>
    public static T Parse<T>(JsonElement element)
        where T : new()
    {
        return JsonSerializer.Deserialize<T>(element, DeserializeOptions)
            ?? throw new JsonException($"Failed to deserialize {typeof(T).FullName}");
    }

    static FrozenDictionary<string, JsonElement> GetOrCreateSchema<T>() =>
        Schemas.GetValue(
            SchemaInference.GetTypeInfo<T>(),
            static _ => ToJsonElementDict(SchemaInference.GenerateSchema<T>()).ToFrozenDictionary()
        );

    static Dictionary<string, JsonElement> ToJsonElementDict(JsonObject schema)
    {
        var result = new Dictionary<string, JsonElement>();
        foreach (var kvp in schema)
        {
            result[kvp.Key] = JsonSerializer.SerializeToElement(kvp.Value);
        }
        return result;
    }

    // Keyed on the JsonTypeInfo, not the Type: a hot reload clears the System.Text.Json cache,
    // so a changed type gets a new JsonTypeInfo.
#pragma warning disable IDE0028 // The collection expression it asks for does not compile on netstandard2.0.
    static readonly ConditionalWeakTable<
        JsonTypeInfo,
        FrozenDictionary<string, JsonElement>
    > Schemas = new();
#pragma warning restore IDE0028

    static readonly JsonSerializerOptions DeserializeOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) },
    };
}
