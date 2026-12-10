using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Anthropic.Core;

sealed class JsonModelConverter<TModel, TFromRaw> : JsonConverter<TModel>
    where TModel : JsonModel
    where TFromRaw : IFromRawJson<TModel>, new()
{
    public override TModel? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException();

        // Deserializing straight into a dictionary would scan the object one more time.
        var element = JsonElement.ParseValue(ref reader);
        var rawData = new Dictionary<string, JsonElement>(element.GetPropertyCount());
        foreach (var property in element.EnumerateObject())
        {
            rawData[property.Name] = property.Value;
        }

        return new TFromRaw().FromRawUnchecked(rawData);
    }

    public override void Write(Utf8JsonWriter writer, TModel value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value.RawData, options);
    }
}
