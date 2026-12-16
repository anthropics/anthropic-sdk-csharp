using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Sessions;
using Anthropic.Services.Beta.Bedrock;

namespace Anthropic.Models.Beta.Bedrock.Sessions;

/// <summary>
/// Update Session
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class BedrockSessionUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? SessionID { get; init; }

    /// <summary>
    /// Agent configuration update. Only `tools` and `mcp_servers` are updatable mid-session.
    /// The session must not be running. Null is treated as absent.
    /// </summary>
    public BetaManagedAgentsBedrockSessionAgentUpdate? Agent
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaManagedAgentsBedrockSessionAgentUpdate>(
                "agent"
            );
        }
        init { this._rawBodyData.Set("agent", value); }
    }

    /// <summary>
    /// Enforced spend ceiling for the session. Set an object to replace the budget
    /// of a session that was created with one, or `null` to remove it; omit this
    /// field to keep the budget. A budget cannot be added to a session created without
    /// one, and a removed budget cannot be re-added. You can change the budget until
    /// the session is terminated. An object fails with a 400 error if its `max_list_cost`
    /// is at or below the session's consumed list cost, or if the session has used
    /// a model that has no list price. `null` skips those two checks, and changes
    /// nothing on a session that has no budget. A change restarts the work that
    /// the budget stopped, with no new event from the client. In a session that
    /// has an `s3_mount` or `s3_object` resource, restarting the work also starts
    /// the sandbox if none is running. If the sandbox does not start, the update
    /// still succeeds. In such a session, `session.error` events report a failed
    /// mount or copy, or a `working_directory` that cannot be created, and can report
    /// other causes. If the service does not support this field, the request fails
    /// with a 400 error that names `budget`, even with `null`, and nothing is saved.
    /// A retry does not help. To make the other changes, send the request again
    /// without this field. The session's budget then stays as it was.
    /// </summary>
    public BetaManagedAgentsBudgetLimit? Budget
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaManagedAgentsBudgetLimit>("budget");
        }
        init { this._rawBodyData.Set("budget", value); }
    }

    /// <summary>
    /// Changes to the metadata. Set a key to a string to add or replace it, or to
    /// null to delete it. Omit this field to keep the metadata as it is. Do not set
    /// the whole field to null. It does not clear the metadata: the service either
    /// ignores the null or fails the request with a 400 error and saves nothing.
    /// To clear the metadata, set each key to null.
    /// </summary>
    public IReadOnlyDictionary<string, string?>? Metadata
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<FrozenDictionary<string, string?>>(
                "metadata"
            );
        }
        init
        {
            this._rawBodyData.Set<FrozenDictionary<string, string?>?>(
                "metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Human-readable session title. Null leaves the title unchanged.
    /// </summary>
    public string? Title
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("title");
        }
        init { this._rawBodyData.Set("title", value); }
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

    public BedrockSessionUpdateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BedrockSessionUpdateParams(BedrockSessionUpdateParams bedrockSessionUpdateParams)
        : base(bedrockSessionUpdateParams)
    {
        this.SessionID = bedrockSessionUpdateParams.SessionID;

        this._rawBodyData = new(bedrockSessionUpdateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public BedrockSessionUpdateParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BedrockSessionUpdateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string sessionID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.SessionID = sessionID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static BedrockSessionUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string sessionID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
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
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(BedrockSessionUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.SessionID?.Equals(other.SessionID) ?? other.SessionID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/v1/sessions/{0}",
                    ParamsBase.EncodePathSegment(this.SessionID, nameof(this.SessionID))
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/sessions/{session_id}";

    internal override HttpContent? BodyContent()
    {
        return ParamsBase.JsonBodyContent(this.RawBodyData);
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        BedrockSessionService.AddDefaultHeaders(request);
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
