using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions.Events;

/// <summary>
/// An error event indicating a problem occurred during session execution.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsSessionErrorEvent,
        BetaManagedAgentsSessionErrorEventFromRaw
    >)
)]
public sealed record class BetaManagedAgentsSessionErrorEvent : JsonModel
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

    public BetaManagedAgentsSessionErrorEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("session.error");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsSessionErrorEvent(
        BetaManagedAgentsSessionErrorEvent betaManagedAgentsSessionErrorEvent
    )
        : base(betaManagedAgentsSessionErrorEvent) { }
#pragma warning restore CS8618

    public BetaManagedAgentsSessionErrorEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("session.error");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsSessionErrorEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsSessionErrorEventFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsSessionErrorEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsSessionErrorEventFromRaw : IFromRawJson<BetaManagedAgentsSessionErrorEvent>
{
    /// <inheritdoc/>
    public BetaManagedAgentsSessionErrorEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsSessionErrorEvent.FromRawUnchecked(rawData);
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
                BetaManagedAgentsBillingError x => x.Message,
                BetaManagedAgentsCredentialHostUnreachableError x => x.Message,
                BetaManagedAgentsToolUseLimitReachedError x => x.Message,
                BetaManagedAgentsCompactionLimitReachedError x => x.Message,
                BetaManagedAgentsRepositoryAuthenticationError x => x.Message,
                BetaManagedAgentsRepositoryForbiddenError x => x.Message,
                BetaManagedAgentsRepositoryNotFoundError x => x.Message,
                BetaManagedAgentsRepositoryCheckoutError x => x.Message,
                BetaManagedAgentsRepositoryCloneError x => x.Message,
                BetaManagedAgentsMediaDownloadFailedError x => x.Message,
                BetaManagedAgentsMediaProcessingFailedError x => x.Message,
                BetaManagedAgentsImageDimensionsTooLargeError x => x.Message,
                BetaManagedAgentsFileNotFoundError x => x.Message,
                BetaManagedAgentsMediaRejectedError x => x.Message,
                BetaManagedAgentsMcpSkillsSkippedError x => x.Message,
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
                BetaManagedAgentsBillingError _ => ErrorType.BillingError,
                BetaManagedAgentsCredentialHostUnreachableError _ =>
                    ErrorType.CredentialHostUnreachableError,
                BetaManagedAgentsToolUseLimitReachedError _ => ErrorType.ToolUseLimitReachedError,
                BetaManagedAgentsCompactionLimitReachedError _ =>
                    ErrorType.CompactionLimitReachedError,
                BetaManagedAgentsRepositoryAuthenticationError _ =>
                    ErrorType.RepositoryAuthenticationError,
                BetaManagedAgentsRepositoryForbiddenError _ => ErrorType.RepositoryForbiddenError,
                BetaManagedAgentsRepositoryNotFoundError _ => ErrorType.RepositoryNotFoundError,
                BetaManagedAgentsRepositoryCheckoutError _ => ErrorType.RepositoryCheckoutError,
                BetaManagedAgentsRepositoryCloneError _ => ErrorType.RepositoryCloneError,
                BetaManagedAgentsMediaDownloadFailedError _ => ErrorType.MediaDownloadFailedError,
                BetaManagedAgentsMediaProcessingFailedError _ =>
                    ErrorType.MediaProcessingFailedError,
                BetaManagedAgentsImageDimensionsTooLargeError _ =>
                    ErrorType.ImageDimensionsTooLargeError,
                BetaManagedAgentsFileNotFoundError _ => ErrorType.FileNotFoundError,
                BetaManagedAgentsMediaRejectedError _ => ErrorType.MediaRejectedError,
                BetaManagedAgentsMcpSkillsSkippedError _ => ErrorType.McpSkillsSkippedError,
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
                BetaManagedAgentsBillingError _ => null,
                BetaManagedAgentsCredentialHostUnreachableError _ => null,
                BetaManagedAgentsToolUseLimitReachedError _ => null,
                BetaManagedAgentsCompactionLimitReachedError _ => null,
                BetaManagedAgentsRepositoryAuthenticationError _ => null,
                BetaManagedAgentsRepositoryForbiddenError _ => null,
                BetaManagedAgentsRepositoryNotFoundError _ => null,
                BetaManagedAgentsRepositoryCheckoutError _ => null,
                BetaManagedAgentsRepositoryCloneError _ => null,
                BetaManagedAgentsMediaDownloadFailedError _ => null,
                BetaManagedAgentsMediaProcessingFailedError _ => null,
                BetaManagedAgentsImageDimensionsTooLargeError _ => null,
                BetaManagedAgentsFileNotFoundError _ => null,
                BetaManagedAgentsMediaRejectedError _ => null,
                BetaManagedAgentsMcpSkillsSkippedError x => x.McpServerName,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "mcp_server_name"
                ),
            };
        }
    }

    public string? RepositoryUrl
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
                BetaManagedAgentsBillingError _ => null,
                BetaManagedAgentsCredentialHostUnreachableError _ => null,
                BetaManagedAgentsToolUseLimitReachedError _ => null,
                BetaManagedAgentsCompactionLimitReachedError _ => null,
                BetaManagedAgentsRepositoryAuthenticationError x => x.RepositoryUrl,
                BetaManagedAgentsRepositoryForbiddenError x => x.RepositoryUrl,
                BetaManagedAgentsRepositoryNotFoundError x => x.RepositoryUrl,
                BetaManagedAgentsRepositoryCheckoutError x => x.RepositoryUrl,
                BetaManagedAgentsRepositoryCloneError x => x.RepositoryUrl,
                BetaManagedAgentsMediaDownloadFailedError _ => null,
                BetaManagedAgentsMediaProcessingFailedError _ => null,
                BetaManagedAgentsImageDimensionsTooLargeError _ => null,
                BetaManagedAgentsFileNotFoundError _ => null,
                BetaManagedAgentsMediaRejectedError _ => null,
                BetaManagedAgentsMcpSkillsSkippedError _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "repository_url"
                ),
            };
        }
    }

    public int? ContentIndex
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
                BetaManagedAgentsBillingError _ => null,
                BetaManagedAgentsCredentialHostUnreachableError _ => null,
                BetaManagedAgentsToolUseLimitReachedError _ => null,
                BetaManagedAgentsCompactionLimitReachedError _ => null,
                BetaManagedAgentsRepositoryAuthenticationError _ => null,
                BetaManagedAgentsRepositoryForbiddenError _ => null,
                BetaManagedAgentsRepositoryNotFoundError _ => null,
                BetaManagedAgentsRepositoryCheckoutError _ => null,
                BetaManagedAgentsRepositoryCloneError _ => null,
                BetaManagedAgentsMediaDownloadFailedError x => x.ContentIndex,
                BetaManagedAgentsMediaProcessingFailedError x => x.ContentIndex,
                BetaManagedAgentsImageDimensionsTooLargeError x => x.ContentIndex,
                BetaManagedAgentsFileNotFoundError x => x.ContentIndex,
                BetaManagedAgentsMediaRejectedError x => x.ContentIndex,
                BetaManagedAgentsMcpSkillsSkippedError _ => null,
                _ => WrappedJsonSerializer.GetNullableStructProperty<int>(
                    this.Json,
                    "content_index"
                ),
            };
        }
    }

    public string? EventID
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
                BetaManagedAgentsBillingError _ => null,
                BetaManagedAgentsCredentialHostUnreachableError _ => null,
                BetaManagedAgentsToolUseLimitReachedError _ => null,
                BetaManagedAgentsCompactionLimitReachedError _ => null,
                BetaManagedAgentsRepositoryAuthenticationError _ => null,
                BetaManagedAgentsRepositoryForbiddenError _ => null,
                BetaManagedAgentsRepositoryNotFoundError _ => null,
                BetaManagedAgentsRepositoryCheckoutError _ => null,
                BetaManagedAgentsRepositoryCloneError _ => null,
                BetaManagedAgentsMediaDownloadFailedError x => x.EventID,
                BetaManagedAgentsMediaProcessingFailedError x => x.EventID,
                BetaManagedAgentsImageDimensionsTooLargeError x => x.EventID,
                BetaManagedAgentsFileNotFoundError x => x.EventID,
                BetaManagedAgentsMediaRejectedError x => x.EventID,
                BetaManagedAgentsMcpSkillsSkippedError _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "event_id"),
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

    public Error(BetaManagedAgentsBillingError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsCredentialHostUnreachableError value, JsonElement? element = null)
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

    public Error(BetaManagedAgentsRepositoryAuthenticationError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsRepositoryForbiddenError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsRepositoryNotFoundError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsRepositoryCheckoutError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsRepositoryCloneError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsMediaDownloadFailedError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsMediaProcessingFailedError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsImageDimensionsTooLargeError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsFileNotFoundError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsMediaRejectedError value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Error(BetaManagedAgentsMcpSkillsSkippedError value, JsonElement? element = null)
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
    /// type <see cref="BetaManagedAgentsBillingError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsBilling(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBillingError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsBilling(
        [NotNullWhen(true)] out BetaManagedAgentsBillingError? value
    )
    {
        value = this.Value as BetaManagedAgentsBillingError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsCredentialHostUnreachableError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsCredentialHostUnreachable(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsCredentialHostUnreachableError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsCredentialHostUnreachable(
        [NotNullWhen(true)] out BetaManagedAgentsCredentialHostUnreachableError? value
    )
    {
        value = this.Value as BetaManagedAgentsCredentialHostUnreachableError;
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
    /// type <see cref="BetaManagedAgentsRepositoryAuthenticationError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsRepositoryAuthentication(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsRepositoryAuthenticationError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsRepositoryAuthentication(
        [NotNullWhen(true)] out BetaManagedAgentsRepositoryAuthenticationError? value
    )
    {
        value = this.Value as BetaManagedAgentsRepositoryAuthenticationError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsRepositoryForbiddenError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsRepositoryForbidden(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsRepositoryForbiddenError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsRepositoryForbidden(
        [NotNullWhen(true)] out BetaManagedAgentsRepositoryForbiddenError? value
    )
    {
        value = this.Value as BetaManagedAgentsRepositoryForbiddenError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsRepositoryNotFoundError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsRepositoryNotFound(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsRepositoryNotFoundError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsRepositoryNotFound(
        [NotNullWhen(true)] out BetaManagedAgentsRepositoryNotFoundError? value
    )
    {
        value = this.Value as BetaManagedAgentsRepositoryNotFoundError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsRepositoryCheckoutError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsRepositoryCheckout(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsRepositoryCheckoutError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsRepositoryCheckout(
        [NotNullWhen(true)] out BetaManagedAgentsRepositoryCheckoutError? value
    )
    {
        value = this.Value as BetaManagedAgentsRepositoryCheckoutError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsRepositoryCloneError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsRepositoryClone(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsRepositoryCloneError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsRepositoryClone(
        [NotNullWhen(true)] out BetaManagedAgentsRepositoryCloneError? value
    )
    {
        value = this.Value as BetaManagedAgentsRepositoryCloneError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMediaDownloadFailedError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsMediaDownloadFailed(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMediaDownloadFailedError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsMediaDownloadFailed(
        [NotNullWhen(true)] out BetaManagedAgentsMediaDownloadFailedError? value
    )
    {
        value = this.Value as BetaManagedAgentsMediaDownloadFailedError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMediaProcessingFailedError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsMediaProcessingFailed(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMediaProcessingFailedError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsMediaProcessingFailed(
        [NotNullWhen(true)] out BetaManagedAgentsMediaProcessingFailedError? value
    )
    {
        value = this.Value as BetaManagedAgentsMediaProcessingFailedError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsImageDimensionsTooLargeError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsImageDimensionsTooLarge(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsImageDimensionsTooLargeError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsImageDimensionsTooLarge(
        [NotNullWhen(true)] out BetaManagedAgentsImageDimensionsTooLargeError? value
    )
    {
        value = this.Value as BetaManagedAgentsImageDimensionsTooLargeError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsFileNotFoundError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsFileNotFound(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsFileNotFoundError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsFileNotFound(
        [NotNullWhen(true)] out BetaManagedAgentsFileNotFoundError? value
    )
    {
        value = this.Value as BetaManagedAgentsFileNotFoundError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMediaRejectedError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsMediaRejected(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMediaRejectedError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsMediaRejected(
        [NotNullWhen(true)] out BetaManagedAgentsMediaRejectedError? value
    )
    {
        value = this.Value as BetaManagedAgentsMediaRejectedError;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsMcpSkillsSkippedError"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsMcpSkillsSkipped(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsMcpSkillsSkippedError`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsMcpSkillsSkipped(
        [NotNullWhen(true)] out BetaManagedAgentsMcpSkillsSkippedError? value
    )
    {
        value = this.Value as BetaManagedAgentsMcpSkillsSkippedError;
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
    ///     (BetaManagedAgentsBillingError value) =&gt; {...},
    ///     (BetaManagedAgentsCredentialHostUnreachableError value) =&gt; {...},
    ///     (BetaManagedAgentsToolUseLimitReachedError value) =&gt; {...},
    ///     (BetaManagedAgentsCompactionLimitReachedError value) =&gt; {...},
    ///     (BetaManagedAgentsRepositoryAuthenticationError value) =&gt; {...},
    ///     (BetaManagedAgentsRepositoryForbiddenError value) =&gt; {...},
    ///     (BetaManagedAgentsRepositoryNotFoundError value) =&gt; {...},
    ///     (BetaManagedAgentsRepositoryCheckoutError value) =&gt; {...},
    ///     (BetaManagedAgentsRepositoryCloneError value) =&gt; {...},
    ///     (BetaManagedAgentsMediaDownloadFailedError value) =&gt; {...},
    ///     (BetaManagedAgentsMediaProcessingFailedError value) =&gt; {...},
    ///     (BetaManagedAgentsImageDimensionsTooLargeError value) =&gt; {...},
    ///     (BetaManagedAgentsFileNotFoundError value) =&gt; {...},
    ///     (BetaManagedAgentsMediaRejectedError value) =&gt; {...},
    ///     (BetaManagedAgentsMcpSkillsSkippedError value) =&gt; {...}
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
        Action<BetaManagedAgentsBillingError> betaManagedAgentsBilling,
        Action<BetaManagedAgentsCredentialHostUnreachableError> betaManagedAgentsCredentialHostUnreachable,
        Action<BetaManagedAgentsToolUseLimitReachedError> betaManagedAgentsToolUseLimitReached,
        Action<BetaManagedAgentsCompactionLimitReachedError> betaManagedAgentsCompactionLimitReached,
        Action<BetaManagedAgentsRepositoryAuthenticationError> betaManagedAgentsRepositoryAuthentication,
        Action<BetaManagedAgentsRepositoryForbiddenError> betaManagedAgentsRepositoryForbidden,
        Action<BetaManagedAgentsRepositoryNotFoundError> betaManagedAgentsRepositoryNotFound,
        Action<BetaManagedAgentsRepositoryCheckoutError> betaManagedAgentsRepositoryCheckout,
        Action<BetaManagedAgentsRepositoryCloneError> betaManagedAgentsRepositoryClone,
        Action<BetaManagedAgentsMediaDownloadFailedError> betaManagedAgentsMediaDownloadFailed,
        Action<BetaManagedAgentsMediaProcessingFailedError> betaManagedAgentsMediaProcessingFailed,
        Action<BetaManagedAgentsImageDimensionsTooLargeError> betaManagedAgentsImageDimensionsTooLarge,
        Action<BetaManagedAgentsFileNotFoundError> betaManagedAgentsFileNotFound,
        Action<BetaManagedAgentsMediaRejectedError> betaManagedAgentsMediaRejected,
        Action<BetaManagedAgentsMcpSkillsSkippedError> betaManagedAgentsMcpSkillsSkipped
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
            case BetaManagedAgentsBillingError value:
                betaManagedAgentsBilling(value);
                break;
            case BetaManagedAgentsCredentialHostUnreachableError value:
                betaManagedAgentsCredentialHostUnreachable(value);
                break;
            case BetaManagedAgentsToolUseLimitReachedError value:
                betaManagedAgentsToolUseLimitReached(value);
                break;
            case BetaManagedAgentsCompactionLimitReachedError value:
                betaManagedAgentsCompactionLimitReached(value);
                break;
            case BetaManagedAgentsRepositoryAuthenticationError value:
                betaManagedAgentsRepositoryAuthentication(value);
                break;
            case BetaManagedAgentsRepositoryForbiddenError value:
                betaManagedAgentsRepositoryForbidden(value);
                break;
            case BetaManagedAgentsRepositoryNotFoundError value:
                betaManagedAgentsRepositoryNotFound(value);
                break;
            case BetaManagedAgentsRepositoryCheckoutError value:
                betaManagedAgentsRepositoryCheckout(value);
                break;
            case BetaManagedAgentsRepositoryCloneError value:
                betaManagedAgentsRepositoryClone(value);
                break;
            case BetaManagedAgentsMediaDownloadFailedError value:
                betaManagedAgentsMediaDownloadFailed(value);
                break;
            case BetaManagedAgentsMediaProcessingFailedError value:
                betaManagedAgentsMediaProcessingFailed(value);
                break;
            case BetaManagedAgentsImageDimensionsTooLargeError value:
                betaManagedAgentsImageDimensionsTooLarge(value);
                break;
            case BetaManagedAgentsFileNotFoundError value:
                betaManagedAgentsFileNotFound(value);
                break;
            case BetaManagedAgentsMediaRejectedError value:
                betaManagedAgentsMediaRejected(value);
                break;
            case BetaManagedAgentsMcpSkillsSkippedError value:
                betaManagedAgentsMcpSkillsSkipped(value);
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
    ///     (BetaManagedAgentsBillingError value) =&gt; {...},
    ///     (BetaManagedAgentsCredentialHostUnreachableError value) =&gt; {...},
    ///     (BetaManagedAgentsToolUseLimitReachedError value) =&gt; {...},
    ///     (BetaManagedAgentsCompactionLimitReachedError value) =&gt; {...},
    ///     (BetaManagedAgentsRepositoryAuthenticationError value) =&gt; {...},
    ///     (BetaManagedAgentsRepositoryForbiddenError value) =&gt; {...},
    ///     (BetaManagedAgentsRepositoryNotFoundError value) =&gt; {...},
    ///     (BetaManagedAgentsRepositoryCheckoutError value) =&gt; {...},
    ///     (BetaManagedAgentsRepositoryCloneError value) =&gt; {...},
    ///     (BetaManagedAgentsMediaDownloadFailedError value) =&gt; {...},
    ///     (BetaManagedAgentsMediaProcessingFailedError value) =&gt; {...},
    ///     (BetaManagedAgentsImageDimensionsTooLargeError value) =&gt; {...},
    ///     (BetaManagedAgentsFileNotFoundError value) =&gt; {...},
    ///     (BetaManagedAgentsMediaRejectedError value) =&gt; {...},
    ///     (BetaManagedAgentsMcpSkillsSkippedError value) =&gt; {...}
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
        Func<BetaManagedAgentsBillingError, T> betaManagedAgentsBilling,
        Func<
            BetaManagedAgentsCredentialHostUnreachableError,
            T
        > betaManagedAgentsCredentialHostUnreachable,
        Func<BetaManagedAgentsToolUseLimitReachedError, T> betaManagedAgentsToolUseLimitReached,
        Func<
            BetaManagedAgentsCompactionLimitReachedError,
            T
        > betaManagedAgentsCompactionLimitReached,
        Func<
            BetaManagedAgentsRepositoryAuthenticationError,
            T
        > betaManagedAgentsRepositoryAuthentication,
        Func<BetaManagedAgentsRepositoryForbiddenError, T> betaManagedAgentsRepositoryForbidden,
        Func<BetaManagedAgentsRepositoryNotFoundError, T> betaManagedAgentsRepositoryNotFound,
        Func<BetaManagedAgentsRepositoryCheckoutError, T> betaManagedAgentsRepositoryCheckout,
        Func<BetaManagedAgentsRepositoryCloneError, T> betaManagedAgentsRepositoryClone,
        Func<BetaManagedAgentsMediaDownloadFailedError, T> betaManagedAgentsMediaDownloadFailed,
        Func<BetaManagedAgentsMediaProcessingFailedError, T> betaManagedAgentsMediaProcessingFailed,
        Func<
            BetaManagedAgentsImageDimensionsTooLargeError,
            T
        > betaManagedAgentsImageDimensionsTooLarge,
        Func<BetaManagedAgentsFileNotFoundError, T> betaManagedAgentsFileNotFound,
        Func<BetaManagedAgentsMediaRejectedError, T> betaManagedAgentsMediaRejected,
        Func<BetaManagedAgentsMcpSkillsSkippedError, T> betaManagedAgentsMcpSkillsSkipped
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
            BetaManagedAgentsBillingError value => betaManagedAgentsBilling(value),
            BetaManagedAgentsCredentialHostUnreachableError value =>
                betaManagedAgentsCredentialHostUnreachable(value),
            BetaManagedAgentsToolUseLimitReachedError value => betaManagedAgentsToolUseLimitReached(
                value
            ),
            BetaManagedAgentsCompactionLimitReachedError value =>
                betaManagedAgentsCompactionLimitReached(value),
            BetaManagedAgentsRepositoryAuthenticationError value =>
                betaManagedAgentsRepositoryAuthentication(value),
            BetaManagedAgentsRepositoryForbiddenError value => betaManagedAgentsRepositoryForbidden(
                value
            ),
            BetaManagedAgentsRepositoryNotFoundError value => betaManagedAgentsRepositoryNotFound(
                value
            ),
            BetaManagedAgentsRepositoryCheckoutError value => betaManagedAgentsRepositoryCheckout(
                value
            ),
            BetaManagedAgentsRepositoryCloneError value => betaManagedAgentsRepositoryClone(value),
            BetaManagedAgentsMediaDownloadFailedError value => betaManagedAgentsMediaDownloadFailed(
                value
            ),
            BetaManagedAgentsMediaProcessingFailedError value =>
                betaManagedAgentsMediaProcessingFailed(value),
            BetaManagedAgentsImageDimensionsTooLargeError value =>
                betaManagedAgentsImageDimensionsTooLarge(value),
            BetaManagedAgentsFileNotFoundError value => betaManagedAgentsFileNotFound(value),
            BetaManagedAgentsMediaRejectedError value => betaManagedAgentsMediaRejected(value),
            BetaManagedAgentsMcpSkillsSkippedError value => betaManagedAgentsMcpSkillsSkipped(
                value
            ),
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

    public static implicit operator Error(BetaManagedAgentsBillingError value) => new(value);

    public static implicit operator Error(BetaManagedAgentsCredentialHostUnreachableError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsToolUseLimitReachedError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsCompactionLimitReachedError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsRepositoryAuthenticationError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsRepositoryForbiddenError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsRepositoryNotFoundError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsRepositoryCheckoutError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsRepositoryCloneError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsMediaDownloadFailedError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsMediaProcessingFailedError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsImageDimensionsTooLargeError value) =>
        new(value);

    public static implicit operator Error(BetaManagedAgentsFileNotFoundError value) => new(value);

    public static implicit operator Error(BetaManagedAgentsMediaRejectedError value) => new(value);

    public static implicit operator Error(BetaManagedAgentsMcpSkillsSkippedError value) =>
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
            (betaManagedAgentsBilling) => betaManagedAgentsBilling.Validate(),
            (betaManagedAgentsCredentialHostUnreachable) =>
                betaManagedAgentsCredentialHostUnreachable.Validate(),
            (betaManagedAgentsToolUseLimitReached) =>
                betaManagedAgentsToolUseLimitReached.Validate(),
            (betaManagedAgentsCompactionLimitReached) =>
                betaManagedAgentsCompactionLimitReached.Validate(),
            (betaManagedAgentsRepositoryAuthentication) =>
                betaManagedAgentsRepositoryAuthentication.Validate(),
            (betaManagedAgentsRepositoryForbidden) =>
                betaManagedAgentsRepositoryForbidden.Validate(),
            (betaManagedAgentsRepositoryNotFound) => betaManagedAgentsRepositoryNotFound.Validate(),
            (betaManagedAgentsRepositoryCheckout) => betaManagedAgentsRepositoryCheckout.Validate(),
            (betaManagedAgentsRepositoryClone) => betaManagedAgentsRepositoryClone.Validate(),
            (betaManagedAgentsMediaDownloadFailed) =>
                betaManagedAgentsMediaDownloadFailed.Validate(),
            (betaManagedAgentsMediaProcessingFailed) =>
                betaManagedAgentsMediaProcessingFailed.Validate(),
            (betaManagedAgentsImageDimensionsTooLarge) =>
                betaManagedAgentsImageDimensionsTooLarge.Validate(),
            (betaManagedAgentsFileNotFound) => betaManagedAgentsFileNotFound.Validate(),
            (betaManagedAgentsMediaRejected) => betaManagedAgentsMediaRejected.Validate(),
            (betaManagedAgentsMcpSkillsSkipped) => betaManagedAgentsMcpSkillsSkipped.Validate()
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
            BetaManagedAgentsBillingError _ => 6,
            BetaManagedAgentsCredentialHostUnreachableError _ => 7,
            BetaManagedAgentsToolUseLimitReachedError _ => 8,
            BetaManagedAgentsCompactionLimitReachedError _ => 9,
            BetaManagedAgentsRepositoryAuthenticationError _ => 10,
            BetaManagedAgentsRepositoryForbiddenError _ => 11,
            BetaManagedAgentsRepositoryNotFoundError _ => 12,
            BetaManagedAgentsRepositoryCheckoutError _ => 13,
            BetaManagedAgentsRepositoryCloneError _ => 14,
            BetaManagedAgentsMediaDownloadFailedError _ => 15,
            BetaManagedAgentsMediaProcessingFailedError _ => 16,
            BetaManagedAgentsImageDimensionsTooLargeError _ => 17,
            BetaManagedAgentsFileNotFoundError _ => 18,
            BetaManagedAgentsMediaRejectedError _ => 19,
            BetaManagedAgentsMcpSkillsSkippedError _ => 20,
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
            case "billing_error":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBillingError>(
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
            case "credential_host_unreachable_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsCredentialHostUnreachableError>(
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
            case "repository_authentication_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsRepositoryAuthenticationError>(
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
            case "repository_forbidden_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsRepositoryForbiddenError>(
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
            case "repository_not_found_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsRepositoryNotFoundError>(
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
            case "repository_checkout_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsRepositoryCheckoutError>(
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
            case "repository_clone_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsRepositoryCloneError>(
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
            case "media_download_failed_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsMediaDownloadFailedError>(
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
            case "media_processing_failed_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsMediaProcessingFailedError>(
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
            case "image_dimensions_too_large_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsImageDimensionsTooLargeError>(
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
            case "file_not_found_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsFileNotFoundError>(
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
            case "media_rejected_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsMediaRejectedError>(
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
            case "mcp_skills_skipped_error":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaManagedAgentsMcpSkillsSkippedError>(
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
    UnknownError = 0,
    ModelOverloadedError = 1,
    ModelRateLimitedError = 2,
    ModelRequestFailedError = 3,
    McpConnectionFailedError = 4,
    McpAuthenticationFailedError = 5,
    BillingError = 6,
    CredentialHostUnreachableError = 7,
    ToolUseLimitReachedError = 8,
    CompactionLimitReachedError = 9,
    RepositoryAuthenticationError = 10,
    RepositoryForbiddenError = 11,
    RepositoryNotFoundError = 12,
    RepositoryCheckoutError = 13,
    RepositoryCloneError = 14,
    MediaDownloadFailedError = 889799414,
    MediaProcessingFailedError = 1448039711,
    ImageDimensionsTooLargeError = 698863716,
    FileNotFoundError = 65662917,
    MediaRejectedError = 1615579847,
    McpSkillsSkippedError = 48956828,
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
            "billing_error" => ErrorType.BillingError,
            "credential_host_unreachable_error" => ErrorType.CredentialHostUnreachableError,
            "tool_use_limit_reached_error" => ErrorType.ToolUseLimitReachedError,
            "compaction_limit_reached_error" => ErrorType.CompactionLimitReachedError,
            "repository_authentication_error" => ErrorType.RepositoryAuthenticationError,
            "repository_forbidden_error" => ErrorType.RepositoryForbiddenError,
            "repository_not_found_error" => ErrorType.RepositoryNotFoundError,
            "repository_checkout_error" => ErrorType.RepositoryCheckoutError,
            "repository_clone_error" => ErrorType.RepositoryCloneError,
            "media_download_failed_error" => ErrorType.MediaDownloadFailedError,
            "media_processing_failed_error" => ErrorType.MediaProcessingFailedError,
            "image_dimensions_too_large_error" => ErrorType.ImageDimensionsTooLargeError,
            "file_not_found_error" => ErrorType.FileNotFoundError,
            "media_rejected_error" => ErrorType.MediaRejectedError,
            "mcp_skills_skipped_error" => ErrorType.McpSkillsSkippedError,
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
                ErrorType.BillingError => "billing_error",
                ErrorType.CredentialHostUnreachableError => "credential_host_unreachable_error",
                ErrorType.ToolUseLimitReachedError => "tool_use_limit_reached_error",
                ErrorType.CompactionLimitReachedError => "compaction_limit_reached_error",
                ErrorType.RepositoryAuthenticationError => "repository_authentication_error",
                ErrorType.RepositoryForbiddenError => "repository_forbidden_error",
                ErrorType.RepositoryNotFoundError => "repository_not_found_error",
                ErrorType.RepositoryCheckoutError => "repository_checkout_error",
                ErrorType.RepositoryCloneError => "repository_clone_error",
                ErrorType.MediaDownloadFailedError => "media_download_failed_error",
                ErrorType.MediaProcessingFailedError => "media_processing_failed_error",
                ErrorType.ImageDimensionsTooLargeError => "image_dimensions_too_large_error",
                ErrorType.FileNotFoundError => "file_not_found_error",
                ErrorType.MediaRejectedError => "media_rejected_error",
                ErrorType.McpSkillsSkippedError => "mcp_skills_skipped_error",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
