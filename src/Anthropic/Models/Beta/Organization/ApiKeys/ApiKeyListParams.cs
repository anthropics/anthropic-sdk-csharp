using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using System = System;

namespace Anthropic.Models.Beta.Organization.ApiKeys;

/// <summary>
/// List API Keys
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class ApiKeyListParams : ParamsBase
{
    /// <summary>
    /// ID of the object to use as a cursor for pagination. When provided, returns
    /// the page of results immediately after this object.
    /// </summary>
    public string? AfterID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("after_id");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("after_id");
                return;
            }

            this._rawQueryData.Set("after_id", value);
        }
    }

    /// <summary>
    /// ID of the object to use as a cursor for pagination. When provided, returns
    /// the page of results immediately before this object.
    /// </summary>
    public string? BeforeID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("before_id");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("before_id");
                return;
            }

            this._rawQueryData.Set("before_id", value);
        }
    }

    /// <summary>
    /// Filter by the ID of the User who created the object.
    /// </summary>
    public string? CreatedByUserID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("created_by_user_id");
        }
        init { this._rawQueryData.Set("created_by_user_id", value); }
    }

    /// <summary>
    /// Filter by type of API key. Admin API keys are listed only if you ask for them.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, BetaApiKeyType>>? KeyTypes
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, BetaApiKeyType>>
            >("key_types");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("key_types");
                return;
            }

            this._rawQueryData.Set<ImmutableArray<ApiEnum<string, BetaApiKeyType>>?>(
                "key_types",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Number of items to return per page.
    ///
    /// <para>Defaults to `20`. Ranges from `1` to `1000`.</para>
    /// </summary>
    public long? Limit
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<long>("limit");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("limit");
                return;
            }

            this._rawQueryData.Set("limit", value);
        }
    }

    /// <summary>
    /// Filter by the ID of the user or service account that the API key acts as.
    /// An empty value matches the API keys that act as neither.
    /// </summary>
    public IReadOnlyList<string>? PrincipalIds
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<ImmutableArray<string>>("principal_ids");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("principal_ids");
                return;
            }

            this._rawQueryData.Set<ImmutableArray<string>?>(
                "principal_ids",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Filter by API key status.
    /// </summary>
    public ApiEnum<string, ApiKeyListParamsStatus>? Status
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, ApiKeyListParamsStatus>>(
                "status"
            );
        }
        init { this._rawQueryData.Set("status", value); }
    }

    /// <summary>
    /// Filter by Workspace ID.
    /// </summary>
    public string? WorkspaceID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("workspace_id");
        }
        init { this._rawQueryData.Set("workspace_id", value); }
    }

    public ApiKeyListParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ApiKeyListParams(ApiKeyListParams apiKeyListParams)
        : base(apiKeyListParams) { }
#pragma warning restore CS8618

    public ApiKeyListParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ApiKeyListParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static ApiKeyListParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData)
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
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(ApiKeyListParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/') + "/v1/organizations/api_keys"
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/organizations/api_keys";

    internal override IReadOnlyList<string> QueryParams =>
        [
            "after_id",
            "before_id",
            "created_by_user_id",
            "key_types",
            "limit",
            "principal_ids",
            "status",
            "workspace_id",
        ];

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

/// <summary>
/// Filter by API key status.
/// </summary>
[JsonConverter(typeof(ApiKeyListParamsStatusConverter))]
public enum ApiKeyListParamsStatus
{
    Active = 0,
    Archived = 1,
    Expired = 2,
    Inactive = 3,
}

sealed class ApiKeyListParamsStatusConverter : JsonConverter<ApiKeyListParamsStatus>
{
    public override ApiKeyListParamsStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => ApiKeyListParamsStatus.Active,
            "archived" => ApiKeyListParamsStatus.Archived,
            "expired" => ApiKeyListParamsStatus.Expired,
            "inactive" => ApiKeyListParamsStatus.Inactive,
            _ => (ApiKeyListParamsStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ApiKeyListParamsStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ApiKeyListParamsStatus.Active => "active",
                ApiKeyListParamsStatus.Archived => "archived",
                ApiKeyListParamsStatus.Expired => "expired",
                ApiKeyListParamsStatus.Inactive => "inactive",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
