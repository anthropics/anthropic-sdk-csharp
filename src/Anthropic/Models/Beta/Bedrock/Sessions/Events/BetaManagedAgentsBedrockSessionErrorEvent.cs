using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Sessions.Events;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// An error event indicating a problem occurred during session execution.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockSessionErrorEvent,
        BetaManagedAgentsBedrockSessionErrorEventFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockSessionErrorEvent : JsonModel
{
    /// <summary>
    /// Unique identifier for this event.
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

    public required Error Error
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Error>("error");
        }
        init { this._rawData.Set("error", value); }
    }

    /// <summary>
    /// Timestamp when the error occurred.
    /// </summary>
    public required DateTimeOffset ProcessedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("processed_at");
        }
        init { this._rawData.Set("processed_at", value); }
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
        _ = this.ID;
        this.Error.Validate();
        _ = this.ProcessedAt;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("session.error")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public BetaManagedAgentsBedrockSessionErrorEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("session.error");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockSessionErrorEvent(
        BetaManagedAgentsBedrockSessionErrorEvent betaManagedAgentsBedrockSessionErrorEvent
    )
        : base(betaManagedAgentsBedrockSessionErrorEvent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockSessionErrorEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("session.error");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockSessionErrorEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockSessionErrorEventFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockSessionErrorEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockSessionErrorEventFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockSessionErrorEvent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockSessionErrorEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockSessionErrorEvent.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ErrorConverter))]
public record class Error : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public string Message
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUnknownError x => x.Message,
                BetaManagedAgentsModelOverloadedError x => x.Message,
                BetaManagedAgentsModelRateLimitedError x => x.Message,
                BetaManagedAgentsModelRequestFailedError x => x.Message,
                BetaManagedAgentsMcpConnectionFailedError x => x.Message,
                BetaManagedAgentsMcpAuthenticationFailedError x => x.Message,
                BetaManagedAgentsToolUseLimitReachedError x => x.Message,
                BetaManagedAgentsCompactionLimitReachedError x => x.Message,
                BetaManagedAgentsS3AccessDeniedErrorObject x => x.Message,
                BetaManagedAgentsS3NotFoundErrorObject x => x.Message,
                BetaManagedAgentsS3MountErrorObject x => x.Message,
                BetaManagedAgentsS3CopyErrorObject x => x.Message,
                BetaManagedAgentsMountPathConflictErrorObject x => x.Message,
                BetaManagedAgentsWorkingDirectoryErrorObject x => x.Message,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<string>(this.Json, "message"),
            };
        }
    }

    public ApiEnum<string, ErrorType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUnknownError _ => ErrorType.UnknownError,
                BetaManagedAgentsModelOverloadedError _ => ErrorType.ModelOverloadedError,
                BetaManagedAgentsModelRateLimitedError _ => ErrorType.ModelRateLimitedError,
                BetaManagedAgentsModelRequestFailedError _ => ErrorType.ModelRequestFailedError,
                BetaManagedAgentsMcpConnectionFailedError _ => ErrorType.McpConnectionFailedError,
                BetaManagedAgentsMcpAuthenticationFailedError _ =>
                    ErrorType.McpAuthenticationFailedError,
                BetaManagedAgentsToolUseLimitReachedError _ => ErrorType.ToolUseLimitReachedError,
                BetaManagedAgentsCompactionLimitReachedError _ =>
                    ErrorType.CompactionLimitReachedError,
                BetaManagedAgentsS3AccessDeniedErrorObject _ => ErrorType.S3AccessDeniedError,
                BetaManagedAgentsS3NotFoundErrorObject _ => ErrorType.S3NotFoundError,
                BetaManagedAgentsS3MountErrorObject _ => ErrorType.S3MountError,
                BetaManagedAgentsS3CopyErrorObject _ => ErrorType.S3CopyError,
                BetaManagedAgentsMountPathConflictErrorObject _ => ErrorType.MountPathConflictError,
                BetaManagedAgentsWorkingDirectoryErrorObject _ => ErrorType.WorkingDirectoryError,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<ApiEnum<string, ErrorType>>(
                    this.Json,
                    "type"
                ),
            };
        }
    }

    public string? McpServerName
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUnknownError _ => null,
                BetaManagedAgentsModelOverloadedError _ => null,
                BetaManagedAgentsModelRateLimitedError _ => null,
                BetaManagedAgentsModelRequestFailedError _ => null,
                BetaManagedAgentsMcpConnectionFailedError x => x.McpServerName,
                BetaManagedAgentsMcpAuthenticationFailedError x => x.McpServerName,
                BetaManagedAgentsToolUseLimitReachedError _ => null,
                BetaManagedAgentsCompactionLimitReachedError _ => null,
                BetaManagedAgentsS3AccessDeniedErrorObject _ => null,
                BetaManagedAgentsS3NotFoundErrorObject _ => null,
                BetaManagedAgentsS3MountErrorObject _ => null,
                BetaManagedAgentsS3CopyErrorObject _ => null,
                BetaManagedAgentsMountPathConflictErrorObject _ => null,
                BetaManagedAgentsWorkingDirectoryErrorObject _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "mcp_server_name"
                ),
            };
        }
    }

    public string? Path
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsUnknownError _ => null,
                BetaManagedAgentsModelOverloadedError _ => null,
                BetaManagedAgentsModelRateLimitedError _ => null,
                BetaManagedAgentsModelRequestFailedError _ => null,
                BetaManagedAgentsMcpConnectionFailedError _ => null,
                BetaManagedAgentsMcpAuthenticationFailedError _ => null,
                BetaManagedAgentsToolUseLimitReachedError _ => null,
                BetaManagedAgentsCompactionLimitReachedError _ => null,
                BetaManagedAgentsS3AccessDeniedErrorObject x => x.Path,
                BetaManagedAgentsS3NotFoundErrorObject x => x.Path,
                BetaManagedAgentsS3MountErrorObject x => x.Path,
                BetaManagedAgentsS3CopyErrorObject x => x.Path,
                BetaManagedAgentsMountPathConflictErrorObject x => x.Path,
                BetaManagedAgentsWorkingDirectoryErrorObject x => x.Path,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "path"),
            };
        }
    }

    public Error(BetaManagedAgentsUnknownError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsModelOverloadedError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsModelRateLimitedError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsModelRequestFailedError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsMcpConnectionFailedError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsMcpAuthenticationFailedError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsToolUseLimitReachedError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsCompactionLimitReachedError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsS3AccessDeniedErrorObject value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsS3NotFoundErrorObject value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsS3MountErrorObject value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsS3CopyErrorObject value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsMountPathConflictErrorObject value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsWorkingDirectoryErrorObject value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsUnknownError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsUnknown(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsUnknownError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsUnknown(
        [NotNullWhen(true)] out BetaManagedAgentsUnknownError? value
    )
    {
        value = this.Value as BetaManagedAgentsUnknownError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsModelOverloadedError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsModelOverloaded(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsModelOverloadedError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsModelOverloaded(
        [NotNullWhen(true)] out BetaManagedAgentsModelOverloadedError? value
    )
    {
        value = this.Value as BetaManagedAgentsModelOverloadedError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsModelRateLimitedError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsModelRateLimited(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsModelRateLimitedError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsModelRateLimited(
        [NotNullWhen(true)] out BetaManagedAgentsModelRateLimitedError? value
    )
    {
        value = this.Value as BetaManagedAgentsModelRateLimitedError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsModelRequestFailedError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsModelRequestFailed(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsModelRequestFailedError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsModelRequestFailed(
        [NotNullWhen(true)] out BetaManagedAgentsModelRequestFailedError? value
    )
    {
        value = this.Value as BetaManagedAgentsModelRequestFailedError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMcpConnectionFailedError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsMcpConnectionFailed(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMcpConnectionFailedError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsMcpConnectionFailed(
        [NotNullWhen(true)] out BetaManagedAgentsMcpConnectionFailedError? value
    )
    {
        value = this.Value as BetaManagedAgentsMcpConnectionFailedError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMcpAuthenticationFailedError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsMcpAuthenticationFailed(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMcpAuthenticationFailedError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsMcpAuthenticationFailed(
        [NotNullWhen(true)] out BetaManagedAgentsMcpAuthenticationFailedError? value
    )
    {
        value = this.Value as BetaManagedAgentsMcpAuthenticationFailedError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsToolUseLimitReachedError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsToolUseLimitReached(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsToolUseLimitReachedError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsToolUseLimitReached(
        [NotNullWhen(true)] out BetaManagedAgentsToolUseLimitReachedError? value
    )
    {
        value = this.Value as BetaManagedAgentsToolUseLimitReachedError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsCompactionLimitReachedError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsCompactionLimitReached(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsCompactionLimitReachedError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsCompactionLimitReached(
        [NotNullWhen(true)] out BetaManagedAgentsCompactionLimitReachedError? value
    )
    {
        value = this.Value as BetaManagedAgentsCompactionLimitReachedError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsS3AccessDeniedErrorObject"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsS3AccessDeniedErrorObject(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsS3AccessDeniedErrorObject`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsS3AccessDeniedErrorObject(
        [NotNullWhen(true)] out BetaManagedAgentsS3AccessDeniedErrorObject? value
    )
    {
        value = this.Value as BetaManagedAgentsS3AccessDeniedErrorObject;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsS3NotFoundErrorObject"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsS3NotFoundErrorObject(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsS3NotFoundErrorObject`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsS3NotFoundErrorObject(
        [NotNullWhen(true)] out BetaManagedAgentsS3NotFoundErrorObject? value
    )
    {
        value = this.Value as BetaManagedAgentsS3NotFoundErrorObject;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsS3MountErrorObject"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsS3MountErrorObject(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsS3MountErrorObject`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsS3MountErrorObject(
        [NotNullWhen(true)] out BetaManagedAgentsS3MountErrorObject? value
    )
    {
        value = this.Value as BetaManagedAgentsS3MountErrorObject;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsS3CopyErrorObject"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsS3CopyErrorObject(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsS3CopyErrorObject`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsS3CopyErrorObject(
        [NotNullWhen(true)] out BetaManagedAgentsS3CopyErrorObject? value
    )
    {
        value = this.Value as BetaManagedAgentsS3CopyErrorObject;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMountPathConflictErrorObject"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsMountPathConflictErrorObject(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMountPathConflictErrorObject`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsMountPathConflictErrorObject(
        [NotNullWhen(true)] out BetaManagedAgentsMountPathConflictErrorObject? value
    )
    {
        value = this.Value as BetaManagedAgentsMountPathConflictErrorObject;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsWorkingDirectoryErrorObject"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsWorkingDirectoryErrorObject(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsWorkingDirectoryErrorObject`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsWorkingDirectoryErrorObject(
        [NotNullWhen(true)] out BetaManagedAgentsWorkingDirectoryErrorObject? value
    )
    {
        value = this.Value as BetaManagedAgentsWorkingDirectoryErrorObject;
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
    ///     (BetaManagedAgentsUnknownError value) =&gt; {...},
    ///     (BetaManagedAgentsModelOverloadedError value) =&gt; {...},
    ///     (BetaManagedAgentsModelRateLimitedError value) =&gt; {...},
    ///     (BetaManagedAgentsModelRequestFailedError value) =&gt; {...},
    ///     (BetaManagedAgentsMcpConnectionFailedError value) =&gt; {...},
    ///     (BetaManagedAgentsMcpAuthenticationFailedError value) =&gt; {...},
    ///     (BetaManagedAgentsToolUseLimitReachedError value) =&gt; {...},
    ///     (BetaManagedAgentsCompactionLimitReachedError value) =&gt; {...},
    ///     (BetaManagedAgentsS3AccessDeniedErrorObject value) =&gt; {...},
    ///     (BetaManagedAgentsS3NotFoundErrorObject value) =&gt; {...},
    ///     (BetaManagedAgentsS3MountErrorObject value) =&gt; {...},
    ///     (BetaManagedAgentsS3CopyErrorObject value) =&gt; {...},
    ///     (BetaManagedAgentsMountPathConflictErrorObject value) =&gt; {...},
    ///     (BetaManagedAgentsWorkingDirectoryErrorObject value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsUnknownError> betaManagedAgentsUnknown,
        Action<BetaManagedAgentsModelOverloadedError> betaManagedAgentsModelOverloaded,
        Action<BetaManagedAgentsModelRateLimitedError> betaManagedAgentsModelRateLimited,
        Action<BetaManagedAgentsModelRequestFailedError> betaManagedAgentsModelRequestFailed,
        Action<BetaManagedAgentsMcpConnectionFailedError> betaManagedAgentsMcpConnectionFailed,
        Action<BetaManagedAgentsMcpAuthenticationFailedError> betaManagedAgentsMcpAuthenticationFailed,
        Action<BetaManagedAgentsToolUseLimitReachedError> betaManagedAgentsToolUseLimitReached,
        Action<BetaManagedAgentsCompactionLimitReachedError> betaManagedAgentsCompactionLimitReached,
        Action<BetaManagedAgentsS3AccessDeniedErrorObject> betaManagedAgentsS3AccessDeniedErrorObject,
        Action<BetaManagedAgentsS3NotFoundErrorObject> betaManagedAgentsS3NotFoundErrorObject,
        Action<BetaManagedAgentsS3MountErrorObject> betaManagedAgentsS3MountErrorObject,
        Action<BetaManagedAgentsS3CopyErrorObject> betaManagedAgentsS3CopyErrorObject,
        Action<BetaManagedAgentsMountPathConflictErrorObject> betaManagedAgentsMountPathConflictErrorObject,
        Action<BetaManagedAgentsWorkingDirectoryErrorObject> betaManagedAgentsWorkingDirectoryErrorObject
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsUnknownError value:
                betaManagedAgentsUnknown(value);
                break;
            case BetaManagedAgentsModelOverloadedError value:
                betaManagedAgentsModelOverloaded(value);
                break;
            case BetaManagedAgentsModelRateLimitedError value:
                betaManagedAgentsModelRateLimited(value);
                break;
            case BetaManagedAgentsModelRequestFailedError value:
                betaManagedAgentsModelRequestFailed(value);
                break;
            case BetaManagedAgentsMcpConnectionFailedError value:
                betaManagedAgentsMcpConnectionFailed(value);
                break;
            case BetaManagedAgentsMcpAuthenticationFailedError value:
                betaManagedAgentsMcpAuthenticationFailed(value);
                break;
            case BetaManagedAgentsToolUseLimitReachedError value:
                betaManagedAgentsToolUseLimitReached(value);
                break;
            case BetaManagedAgentsCompactionLimitReachedError value:
                betaManagedAgentsCompactionLimitReached(value);
                break;
            case BetaManagedAgentsS3AccessDeniedErrorObject value:
                betaManagedAgentsS3AccessDeniedErrorObject(value);
                break;
            case BetaManagedAgentsS3NotFoundErrorObject value:
                betaManagedAgentsS3NotFoundErrorObject(value);
                break;
            case BetaManagedAgentsS3MountErrorObject value:
                betaManagedAgentsS3MountErrorObject(value);
                break;
            case BetaManagedAgentsS3CopyErrorObject value:
                betaManagedAgentsS3CopyErrorObject(value);
                break;
            case BetaManagedAgentsMountPathConflictErrorObject value:
                betaManagedAgentsMountPathConflictErrorObject(value);
                break;
            case BetaManagedAgentsWorkingDirectoryErrorObject value:
                betaManagedAgentsWorkingDirectoryErrorObject(value);
                break;
            default:
                throw new AnthropicInvalidDataException("Data did not match any variant of Error");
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
    ///     (BetaManagedAgentsUnknownError value) =&gt; {...},
    ///     (BetaManagedAgentsModelOverloadedError value) =&gt; {...},
    ///     (BetaManagedAgentsModelRateLimitedError value) =&gt; {...},
    ///     (BetaManagedAgentsModelRequestFailedError value) =&gt; {...},
    ///     (BetaManagedAgentsMcpConnectionFailedError value) =&gt; {...},
    ///     (BetaManagedAgentsMcpAuthenticationFailedError value) =&gt; {...},
    ///     (BetaManagedAgentsToolUseLimitReachedError value) =&gt; {...},
    ///     (BetaManagedAgentsCompactionLimitReachedError value) =&gt; {...},
    ///     (BetaManagedAgentsS3AccessDeniedErrorObject value) =&gt; {...},
    ///     (BetaManagedAgentsS3NotFoundErrorObject value) =&gt; {...},
    ///     (BetaManagedAgentsS3MountErrorObject value) =&gt; {...},
    ///     (BetaManagedAgentsS3CopyErrorObject value) =&gt; {...},
    ///     (BetaManagedAgentsMountPathConflictErrorObject value) =&gt; {...},
    ///     (BetaManagedAgentsWorkingDirectoryErrorObject value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsUnknownError, T> betaManagedAgentsUnknown,
        Func<BetaManagedAgentsModelOverloadedError, T> betaManagedAgentsModelOverloaded,
        Func<BetaManagedAgentsModelRateLimitedError, T> betaManagedAgentsModelRateLimited,
        Func<BetaManagedAgentsModelRequestFailedError, T> betaManagedAgentsModelRequestFailed,
        Func<BetaManagedAgentsMcpConnectionFailedError, T> betaManagedAgentsMcpConnectionFailed,
        Func<
            BetaManagedAgentsMcpAuthenticationFailedError,
            T
        > betaManagedAgentsMcpAuthenticationFailed,
        Func<BetaManagedAgentsToolUseLimitReachedError, T> betaManagedAgentsToolUseLimitReached,
        Func<
            BetaManagedAgentsCompactionLimitReachedError,
            T
        > betaManagedAgentsCompactionLimitReached,
        Func<
            BetaManagedAgentsS3AccessDeniedErrorObject,
            T
        > betaManagedAgentsS3AccessDeniedErrorObject,
        Func<BetaManagedAgentsS3NotFoundErrorObject, T> betaManagedAgentsS3NotFoundErrorObject,
        Func<BetaManagedAgentsS3MountErrorObject, T> betaManagedAgentsS3MountErrorObject,
        Func<BetaManagedAgentsS3CopyErrorObject, T> betaManagedAgentsS3CopyErrorObject,
        Func<
            BetaManagedAgentsMountPathConflictErrorObject,
            T
        > betaManagedAgentsMountPathConflictErrorObject,
        Func<
            BetaManagedAgentsWorkingDirectoryErrorObject,
            T
        > betaManagedAgentsWorkingDirectoryErrorObject
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsUnknownError value => betaManagedAgentsUnknown(value),
            BetaManagedAgentsModelOverloadedError value => betaManagedAgentsModelOverloaded(value),
            BetaManagedAgentsModelRateLimitedError value => betaManagedAgentsModelRateLimited(
                value
            ),
            BetaManagedAgentsModelRequestFailedError value => betaManagedAgentsModelRequestFailed(
                value
            ),
            BetaManagedAgentsMcpConnectionFailedError value => betaManagedAgentsMcpConnectionFailed(
                value
            ),
            BetaManagedAgentsMcpAuthenticationFailedError value =>
                betaManagedAgentsMcpAuthenticationFailed(value),
            BetaManagedAgentsToolUseLimitReachedError value => betaManagedAgentsToolUseLimitReached(
                value
            ),
            BetaManagedAgentsCompactionLimitReachedError value =>
                betaManagedAgentsCompactionLimitReached(value),
            BetaManagedAgentsS3AccessDeniedErrorObject value =>
                betaManagedAgentsS3AccessDeniedErrorObject(value),
            BetaManagedAgentsS3NotFoundErrorObject value => betaManagedAgentsS3NotFoundErrorObject(
                value
            ),
            BetaManagedAgentsS3MountErrorObject value => betaManagedAgentsS3MountErrorObject(value),
            BetaManagedAgentsS3CopyErrorObject value => betaManagedAgentsS3CopyErrorObject(value),
            BetaManagedAgentsMountPathConflictErrorObject value =>
                betaManagedAgentsMountPathConflictErrorObject(value),
            BetaManagedAgentsWorkingDirectoryErrorObject value =>
                betaManagedAgentsWorkingDirectoryErrorObject(value),
            _ => throw new AnthropicInvalidDataException("Data did not match any variant of Error"),
        };
    }

    public static implicit operator Error(BetaManagedAgentsUnknownError value) => new(value);

    public static implicit operator Error(BetaManagedAgentsModelOverloadedError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsModelRateLimitedError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsModelRequestFailedError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsMcpConnectionFailedError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsMcpAuthenticationFailedError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsToolUseLimitReachedError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsCompactionLimitReachedError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsS3AccessDeniedErrorObject value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsS3NotFoundErrorObject value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsS3MountErrorObject value) => new(value);

    public static implicit operator Error(BetaManagedAgentsS3CopyErrorObject value) => new(value);

    public static implicit operator Error(BetaManagedAgentsMountPathConflictErrorObject value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsWorkingDirectoryErrorObject value) =>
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
            throw new AnthropicInvalidDataException("Data did not match any variant of Error");
        }
        this.Switch(
            (betaManagedAgentsUnknown) => betaManagedAgentsUnknown.Validate(),
            (betaManagedAgentsModelOverloaded) => betaManagedAgentsModelOverloaded.Validate(),
            (betaManagedAgentsModelRateLimited) => betaManagedAgentsModelRateLimited.Validate(),
            (betaManagedAgentsModelRequestFailed) => betaManagedAgentsModelRequestFailed.Validate(),
            (betaManagedAgentsMcpConnectionFailed) =>
                betaManagedAgentsMcpConnectionFailed.Validate(),
            (betaManagedAgentsMcpAuthenticationFailed) =>
                betaManagedAgentsMcpAuthenticationFailed.Validate(),
            (betaManagedAgentsToolUseLimitReached) =>
                betaManagedAgentsToolUseLimitReached.Validate(),
            (betaManagedAgentsCompactionLimitReached) =>
                betaManagedAgentsCompactionLimitReached.Validate(),
            (betaManagedAgentsS3AccessDeniedErrorObject) =>
                betaManagedAgentsS3AccessDeniedErrorObject.Validate(),
            (betaManagedAgentsS3NotFoundErrorObject) =>
                betaManagedAgentsS3NotFoundErrorObject.Validate(),
            (betaManagedAgentsS3MountErrorObject) => betaManagedAgentsS3MountErrorObject.Validate(),
            (betaManagedAgentsS3CopyErrorObject) => betaManagedAgentsS3CopyErrorObject.Validate(),
            (betaManagedAgentsMountPathConflictErrorObject) =>
                betaManagedAgentsMountPathConflictErrorObject.Validate(),
            (betaManagedAgentsWorkingDirectoryErrorObject) =>
                betaManagedAgentsWorkingDirectoryErrorObject.Validate()
        );
    }

    public virtual bool Equals(Error? other) =>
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
            BetaManagedAgentsUnknownError _ => 0,
            BetaManagedAgentsModelOverloadedError _ => 1,
            BetaManagedAgentsModelRateLimitedError _ => 2,
            BetaManagedAgentsModelRequestFailedError _ => 3,
            BetaManagedAgentsMcpConnectionFailedError _ => 4,
            BetaManagedAgentsMcpAuthenticationFailedError _ => 5,
            BetaManagedAgentsToolUseLimitReachedError _ => 6,
            BetaManagedAgentsCompactionLimitReachedError _ => 7,
            BetaManagedAgentsS3AccessDeniedErrorObject _ => 8,
            BetaManagedAgentsS3NotFoundErrorObject _ => 9,
            BetaManagedAgentsS3MountErrorObject _ => 10,
            BetaManagedAgentsS3CopyErrorObject _ => 11,
            BetaManagedAgentsMountPathConflictErrorObject _ => 12,
            BetaManagedAgentsWorkingDirectoryErrorObject _ => 13,
            _ => -1,
        };
    }
}

sealed class ErrorConverter : JsonConverter<Error>
{
    public override Error? Read(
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
            case "unknown_error":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsUnknownError>(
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
            case "model_overloaded_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsModelOverloadedError>(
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
            case "model_rate_limited_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsModelRateLimitedError>(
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
            case "model_request_failed_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsModelRequestFailedError>(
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
            case "mcp_connection_failed_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsMcpConnectionFailedError>(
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
            case "mcp_authentication_failed_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsMcpAuthenticationFailedError>(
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
            case "tool_use_limit_reached_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsToolUseLimitReachedError>(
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
            case "compaction_limit_reached_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsCompactionLimitReachedError>(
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
            case "s3_access_denied_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsS3AccessDeniedErrorObject>(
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
            case "s3_not_found_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsS3NotFoundErrorObject>(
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
            case "s3_mount_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsS3MountErrorObject>(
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
            case "s3_copy_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsS3CopyErrorObject>(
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
            case "mount_path_conflict_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsMountPathConflictErrorObject>(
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
            case "working_directory_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsWorkingDirectoryErrorObject>(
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
                return new Error(element);
            }
        }
    }

    public override void Write(Utf8JsonWriter writer, Error value, JsonSerializerOptions options)
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(ErrorTypeConverter))]
public enum ErrorType
{
    UnknownError = 220001853,
    ModelOverloadedError = 1642884437,
    ModelRateLimitedError = 1962427431,
    ModelRequestFailedError = 1771096463,
    McpConnectionFailedError = 677835431,
    McpAuthenticationFailedError = 1271090377,
    ToolUseLimitReachedError = 996335092,
    CompactionLimitReachedError = 2123117002,
    S3AccessDeniedError = 1872264744,
    S3NotFoundError = 178312615,
    S3MountError = 653265374,
    S3CopyError = 59752058,
    MountPathConflictError = 1762586285,
    WorkingDirectoryError = 1588718226,
}

sealed class ErrorTypeConverter : JsonConverter<ErrorType>
{
    public override ErrorType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "unknown_error" => ErrorType.UnknownError,
            "model_overloaded_error" => ErrorType.ModelOverloadedError,
            "model_rate_limited_error" => ErrorType.ModelRateLimitedError,
            "model_request_failed_error" => ErrorType.ModelRequestFailedError,
            "mcp_connection_failed_error" => ErrorType.McpConnectionFailedError,
            "mcp_authentication_failed_error" => ErrorType.McpAuthenticationFailedError,
            "tool_use_limit_reached_error" => ErrorType.ToolUseLimitReachedError,
            "compaction_limit_reached_error" => ErrorType.CompactionLimitReachedError,
            "s3_access_denied_error" => ErrorType.S3AccessDeniedError,
            "s3_not_found_error" => ErrorType.S3NotFoundError,
            "s3_mount_error" => ErrorType.S3MountError,
            "s3_copy_error" => ErrorType.S3CopyError,
            "mount_path_conflict_error" => ErrorType.MountPathConflictError,
            "working_directory_error" => ErrorType.WorkingDirectoryError,
            _ => (ErrorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ErrorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ErrorType.UnknownError => "unknown_error",
                ErrorType.ModelOverloadedError => "model_overloaded_error",
                ErrorType.ModelRateLimitedError => "model_rate_limited_error",
                ErrorType.ModelRequestFailedError => "model_request_failed_error",
                ErrorType.McpConnectionFailedError => "mcp_connection_failed_error",
                ErrorType.McpAuthenticationFailedError => "mcp_authentication_failed_error",
                ErrorType.ToolUseLimitReachedError => "tool_use_limit_reached_error",
                ErrorType.CompactionLimitReachedError => "compaction_limit_reached_error",
                ErrorType.S3AccessDeniedError => "s3_access_denied_error",
                ErrorType.S3NotFoundError => "s3_not_found_error",
                ErrorType.S3MountError => "s3_mount_error",
                ErrorType.S3CopyError => "s3_copy_error",
                ErrorType.MountPathConflictError => "mount_path_conflict_error",
                ErrorType.WorkingDirectoryError => "working_directory_error",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
