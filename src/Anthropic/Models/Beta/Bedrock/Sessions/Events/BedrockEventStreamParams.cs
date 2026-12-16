using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Services.Beta.Bedrock.Sessions;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// Streams the session's events. The result of a built-in tool call can be a `user.tool_result`
/// event or an `agent.tool_result` event, so handle both.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class BedrockEventStreamParams : ParamsBase
{
    public string? SessionID { get; init; }

    /// <summary>
    /// When set, this connection also receives streaming deltas (`event_start`, `event_delta`)
    /// while an event is being produced, before the event itself arrives. Deltas
    /// are best-effort; when the final event is produced it carries the complete
    /// content. A model request that ends early (an error or interrupt) produces
    /// no final event — its terminal `span.model_request_end` closes the preview.
    /// Accepts one or more event types to preview and may be repeated: `agent.message`
    /// streams `content_delta` fragments; `agent.thinking` is start-only — a signal
    /// that the agent has begun extended thinking, concluded by the `agent.thinking`
    /// event itself. Only previews of the requested event types are sent.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, BetaManagedAgentsBedrockDeltaType>>? EventDeltas
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, BetaManagedAgentsBedrockDeltaType>>
            >("event_deltas");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("event_deltas");
                return;
            }

            this._rawQueryData.Set<ImmutableArray<
                ApiEnum<string, BetaManagedAgentsBedrockDeltaType>
            >?>("event_deltas", value == null ? null : ImmutableArray.ToImmutableArray(value));
        }
    }

    /// <summary>
    /// This endpoint is in beta: requests must send `managed-agents-2026-04-01` in
    /// this header.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, AnthropicBeta>>? Betas
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, AnthropicBeta>>
            >("anthropic-beta");
        }
        init
        {
            if (value == null)
            {
                this._rawHeaderData.Remove("anthropic-beta");
                return;
            }

            this._rawHeaderData.Set<ImmutableArray<ApiEnum<string, AnthropicBeta>>?>(
                "anthropic-beta",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public BedrockEventStreamParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BedrockEventStreamParams(BedrockEventStreamParams bedrockEventStreamParams)
        : base(bedrockEventStreamParams)
    {
        this.SessionID = bedrockEventStreamParams.SessionID;
    }
#pragma warning restore CS8618

    public BedrockEventStreamParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BedrockEventStreamParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string sessionID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.SessionID = sessionID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static BedrockEventStreamParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string sessionID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            sessionID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["SessionID"] = JsonSerializer.SerializeToElement(this.SessionID),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(BedrockEventStreamParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.SessionID?.Equals(other.SessionID) ?? other.SessionID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/v1/sessions/{0}/events/stream",
                    ParamsBase.EncodePathSegment(this.SessionID, nameof(this.SessionID))
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/sessions/{session_id}/events/stream";

    internal override IReadOnlyList<string> QueryParams => ["event_deltas"];

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        BedrockEventService.AddDefaultHeaders(request);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}
