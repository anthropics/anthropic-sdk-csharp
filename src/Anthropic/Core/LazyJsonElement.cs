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
    readonly JsonElement? _given;

    /// <summary>
    /// Boxed, because an element is wider than one machine word, so another thread
    /// could read it half written. A reader sees null or the whole box.
    /// </summary>
    StrongBox<JsonElement>? _serialized;

    LazyJsonElement(JsonElement? given)
    {
        _given = given;
        _serialized = null;
    }

    public static implicit operator LazyJsonElement(JsonElement? given) => new(given);

    public JsonElement Get(object? value) =>
        _given
        ?? (
            _serialized ??= new(
                JsonSerializer.SerializeToElement(value, ModelBase.SerializerOptions)
            )
        ).Value;
}
