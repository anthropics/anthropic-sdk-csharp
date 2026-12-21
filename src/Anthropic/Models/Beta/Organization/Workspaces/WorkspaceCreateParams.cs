using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;

namespace Anthropic.Models.Beta.Organization.Workspaces;

/// <summary>
/// Create Workspace
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class WorkspaceCreateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    /// <summary>
    /// Name of the Workspace.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("name");
        }
        init { this._rawBodyData.Set("name", value); }
    }

    /// <summary>
    /// Data residency configuration for the workspace. If omitted, defaults to `workspace_geo:
    /// "us"`, `allowed_inference_geos: "unrestricted"`, and `default_inference_geo: "global"`.
    /// </summary>
    public BetaDataResidencyCreateConfig? DataResidency
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaDataResidencyCreateConfig>(
                "data_residency"
            );
        }
        init { this._rawBodyData.Set("data_residency", value); }
    }

    /// <summary>
    /// Hex color code representing the Workspace in the Anthropic Console.
    /// </summary>
    public string? DisplayColor
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("display_color");
        }
        init { this._rawBodyData.Set("display_color", value); }
    }

    /// <summary>
    /// ID of the customer-managed encryption key (CMEK) configuration to use for
    /// this Workspace. Setting this field requires CMEK to be enabled for your organization.
    /// When set, data stored for this Workspace is encrypted with the referenced
    /// key. Create key configurations with the External Keys API. On Claude Platform
    /// on AWS the value for an AWS KMS key is the key's ARN, and your organization's
    /// own key must be a single-Region key in the same Region as the Workspace.
    /// If that key is outside the Workspace's AWS account, it can be attached only
    /// by updating an active Workspace. On that platform the key is validated against
    /// this Workspace when it is attached, so a key-policy problem is reported as
    /// an error on this request. This field is write-once: once a key is attached
    /// to a Workspace it cannot be detached or replaced. To rotate key material,
    /// rotate the underlying key on your cloud KMS; the `external_key_id` stays
    /// the same.
    /// </summary>
    public string? ExternalKeyID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("external_key_id");
        }
        init { this._rawBodyData.Set("external_key_id", value); }
    }

    /// <summary>
    /// Where the Workspace's retained inference data and transcript copies go, and
    /// whether Anthropic's human review applies. Requires `efs-2026-10-01` in the
    /// `anthropic-beta` header. The field can't be null. If you omit it, `human_review`
    /// defaults to `enabled`, and both `safeguards_storage` and `transcripts_storage`
    /// default to `internal`. With zero data retention, `safeguards_storage` defaults
    /// to `none` instead. To set this field, use an OAuth token or an API key that
    /// belongs to a user or a service account. An Admin API key can only set `safeguards_storage`
    /// to `none`, and only if the organization is on zero data retention and the
    /// change doesn't detach storage.
    /// </summary>
    public BetaInferenceDataPrivacyCreateParam? InferenceDataPrivacy
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BetaInferenceDataPrivacyCreateParam>(
                "inference_data_privacy"
            );
        }
        init { this._rawBodyData.Set("inference_data_privacy", value); }
    }

    /// <summary>
    /// User-defined tags as string key-value pairs. Keys may not begin with `anthropic`.
    /// </summary>
    public IReadOnlyDictionary<string, string>? Tags
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<FrozenDictionary<string, string>>("tags");
        }
        init
        {
            this._rawBodyData.Set<FrozenDictionary<string, string>?>(
                "tags",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// ID of a user profile to attach to the Workspace. Every inference request through
    /// the Workspace must then name this user profile; the API rejects a request
    /// that names none or a different one. The user profile can't be replaced or
    /// removed later, and it can't be deleted until every Workspace that has it
    /// is archived.
    /// </summary>
    public string? UserProfileID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("user_profile_id");
        }
        init { this._rawBodyData.Set("user_profile_id", value); }
    }

    /// <summary>
    /// Optional header to specify the beta version(s) you want to use.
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

    public WorkspaceCreateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public WorkspaceCreateParams(WorkspaceCreateParams workspaceCreateParams)
        : base(workspaceCreateParams)
    {
        this._rawBodyData = new(workspaceCreateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public WorkspaceCreateParams(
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
    WorkspaceCreateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static WorkspaceCreateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData)
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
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

    public virtual bool Equals(WorkspaceCreateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/') + "/v1/organizations/workspaces"
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/organizations/workspaces";

    internal override HttpContent? BodyContent()
    {
        return ParamsBase.JsonBodyContent(this.RawBodyData);
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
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
