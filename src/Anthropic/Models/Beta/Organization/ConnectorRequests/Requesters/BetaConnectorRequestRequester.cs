using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Connectors;

namespace Anthropic.Models.Beta.Organization.ConnectorRequests.Requesters;

/// <summary>
/// One member's request for the connector, listed under its Connector Request. A
/// member who asked again after a decision appears once per request. It has no ID.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BetaConnectorRequestRequester, BetaConnectorRequestRequesterFromRaw>)
)]
public sealed record class BetaConnectorRequestRequester : JsonModel
{
    /// <summary>
    /// The member who asked, as a `user_actor`.
    /// </summary>
    public required Actor Actor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Actor>("actor");
        }
        init { this._rawData.Set("actor", value); }
    }

    /// <summary>
    /// RFC 3339 datetime string: when the member asked.
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// The Connector Request this entry belongs to: the directory connector's ID
    /// (prefixed `mcpd_`).
    /// </summary>
    public required string DirectoryConnectorID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("directory_connector_id");
        }
        init { this._rawData.Set("directory_connector_id", value); }
    }

    /// <summary>
    /// Identifies the decision that answered this request (prefixed `rsln_`), as
    /// on a Connector Request's `resolution_id`, and null in the same cases.
    /// </summary>
    public required string? ResolutionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("resolution_id");
        }
        init { this._rawData.Set("resolution_id", value); }
    }

    /// <summary>
    /// RFC 3339 datetime string: when this request was decided; null while `pending`.
    /// </summary>
    public required DateTimeOffset? ResolvedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("resolved_at");
        }
        init { this._rawData.Set("resolved_at", value); }
    }

    /// <summary>
    /// Who decided this request, as on a Connector Request's `resolved_by`, and null
    /// in the same cases.
    /// </summary>
    public required BetaConnectorRequestResolvedBy? ResolvedBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BetaConnectorRequestResolvedBy>("resolved_by");
        }
        init { this._rawData.Set("resolved_by", value); }
    }

    /// <summary>
    /// `pending` until this request is decided, then `approved` or `denied`.
    /// </summary>
    public required ApiEnum<string, BetaConnectorRequestStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, BetaConnectorRequestStatus>>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// Object type. Always `connector_request_requester`.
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
        this.Actor.Validate();
        _ = this.CreatedAt;
        _ = this.DirectoryConnectorID;
        _ = this.ResolutionID;
        _ = this.ResolvedAt;
        this.ResolvedBy?.Validate();
        this.Status.Validate();
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("connector_request_requester")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaConnectorRequestRequester()
    {
        this.Type = JsonSerializer.SerializeToElement("connector_request_requester");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaConnectorRequestRequester(
        BetaConnectorRequestRequester betaConnectorRequestRequester
    )
        : base(betaConnectorRequestRequester) { }
#pragma warning restore CS8618

    public BetaConnectorRequestRequester(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("connector_request_requester");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaConnectorRequestRequester(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaConnectorRequestRequesterFromRaw.FromRawUnchecked"/>
    public static BetaConnectorRequestRequester FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaConnectorRequestRequesterFromRaw : IFromRawJson<BetaConnectorRequestRequester>
{
    /// <inheritdoc/>
    public BetaConnectorRequestRequester FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaConnectorRequestRequester.FromRawUnchecked(rawData);
}

/// <summary>
/// The member who asked, as a `user_actor`.
/// </summary>
[JsonConverter(typeof(ActorConverter))]
public record class Actor : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, ActorType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaConnectorUserActor _ => ActorType.UserActor,
                BetaConnectorApiActor _ => ActorType.ApiActor,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<ApiEnum<string, ActorType>>(
                    this.Json,
                    "type"
                ),
            };
        }
    }

    public Actor(BetaConnectorUserActor value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Actor(BetaConnectorApiActor value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Actor(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaConnectorUserActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaConnectorUser(out var value)) {
    ///     // `value` is of type `BetaConnectorUserActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaConnectorUser([NotNullWhen(true)] out BetaConnectorUserActor? value)
    {
        value = this.Value as BetaConnectorUserActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaConnectorApiActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaConnectorApi(out var value)) {
    ///     // `value` is of type `BetaConnectorApiActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaConnectorApi([NotNullWhen(true)] out BetaConnectorApiActor? value)
    {
        value = this.Value as BetaConnectorApiActor;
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
    ///     (BetaConnectorUserActor value) =&gt; {...},
    ///     (BetaConnectorApiActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaConnectorUserActor> betaConnectorUser,
        Action<BetaConnectorApiActor> betaConnectorApi
    )
    {
        switch (this.Value)
        {
            case BetaConnectorUserActor value:
                betaConnectorUser(value);
                break;
            case BetaConnectorApiActor value:
                betaConnectorApi(value);
                break;
            default:
                throw new AnthropicInvalidDataException("Data did not match any variant of Actor");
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
    ///     (BetaConnectorUserActor value) =&gt; {...},
    ///     (BetaConnectorApiActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaConnectorUserActor, T> betaConnectorUser,
        Func<BetaConnectorApiActor, T> betaConnectorApi
    )
    {
        return this.Value switch
        {
            BetaConnectorUserActor value => betaConnectorUser(value),
            BetaConnectorApiActor value => betaConnectorApi(value),
            _ => throw new AnthropicInvalidDataException("Data did not match any variant of Actor"),
        };
    }

    public static implicit operator Actor(BetaConnectorUserActor value) => new(value);

    public static implicit operator Actor(BetaConnectorApiActor value) => new(value);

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
            throw new AnthropicInvalidDataException("Data did not match any variant of Actor");
        }
        this.Switch(
            (betaConnectorUser) => betaConnectorUser.Validate(),
            (betaConnectorApi) => betaConnectorApi.Validate()
        );
    }

    public virtual bool Equals(Actor? other) =>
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
            BetaConnectorUserActor _ => 0,
            BetaConnectorApiActor _ => 1,
            _ => -1,
        };
    }
}

sealed class ActorConverter : JsonConverter<Actor>
{
    public override Actor? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonElement.ParseValue(ref reader);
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
            case "user_actor":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaConnectorUserActor>(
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
            case "api_actor":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaConnectorApiActor>(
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
                return new Actor(element);
            }
        }
    }

    public override void Write(Utf8JsonWriter writer, Actor value, JsonSerializerOptions options)
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(ActorTypeConverter))]
public enum ActorType
{
    UserActor = 339255143,
    ApiActor = 42160694,
}

sealed class ActorTypeConverter : JsonConverter<ActorType>
{
    public override ActorType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user_actor" => ActorType.UserActor,
            "api_actor" => ActorType.ApiActor,
            _ => (ActorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ActorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ActorType.UserActor => "user_actor",
                ActorType.ApiActor => "api_actor",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
