using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Anthropic.Core;

/// <summary>
/// The JSON of a union: the element that the union was given, or one made from its value when it is first needed.
///
/// <para>Don't make a field of this type <c>readonly</c>. Each read would then work on a copy and serialize again.</para>
/// </summary>
struct LazyJsonElement
{
    /// <summary>
    /// Not boxed, because a box would add an object to every parsed union.
    /// </summary>
    readonly JsonElement _given;

    /// <summary>
    /// A flag rather than a nullable element, so that it packs with _written and
    /// the struct stays smaller.
    /// </summary>
    readonly bool _hasGiven;

    /// <summary>
    /// No lock: two threads that both see false both write the same JSON.
    /// </summary>
    bool _written;

    /// <summary>
    /// Boxed, because an element is wider than one machine word, so another thread
    /// could read it half written. A reader sees null or the whole box.
    /// </summary>
    StrongBox<JsonElement>? _serialized;

    LazyJsonElement(JsonElement? given)
    {
        _given = given.GetValueOrDefault();
        _hasGiven = given.HasValue;
        _written = false;
        _serialized = null;
    }

    public static implicit operator LazyJsonElement(JsonElement? given) => new(given);

    public JsonElement Get(object? value) =>
        _hasGiven
            ? _given
            : (
                _serialized ??= new(
                    JsonSerializer.SerializeToElement(value, ModelBase.SerializerOptions)
                )
            ).Value;

    public readonly bool OwnsJson(object? value) =>
        !_hasGiven && _serialized == null && ModelBase.VariantOwnsJson(value);

    public void WriteTo(object? value, Utf8JsonWriter writer, JsonSerializerOptions options)
    {
        // A caller's options, such as a dictionary key policy, can change the value's JSON but not the element's.
        if (_written || options != ModelBase.SerializerOptions || !OwnsJson(value))
        {
            JsonSerializer.Serialize(writer, Get(value), options);
            return;
        }

        // Most unions are written once, so the first write makes no element.
        // Later writes reuse one, which is quicker than serializing again.
        _written = true;
        JsonSerializer.Serialize(writer, value, options);
    }
}
