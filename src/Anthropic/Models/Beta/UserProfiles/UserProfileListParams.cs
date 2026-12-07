using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.UserProfiles;

/// <summary>
/// List the user profiles in your organization, newest first by default.
///
/// <para>See the [User profiles guide](https://platform.claude.com/docs/en/manage-claude/user-profiles)
/// for how to set up and manage profiles.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class UserProfileListParams : ParamsBase
{
    /// <summary>
    /// Return only the user profiles whose `enforcement_status` is one of these values:
    /// `unrestricted`, `pending`, `restricted` or `banned`. Repeat the parameter
    /// to match any of several. With it set, a page may hold fewer than `limit` profiles,
    /// or none, and still carry a `next_page`: the service examines a bounded number
    /// of profiles per request, and only a null `next_page` means the listing is
    /// complete. Rejected with `invalid_request_error` under the `user-profiles-2026-09-04`
    /// and earlier beta headers. Fails with `overloaded_error` when a profile's enforcement
    /// actions cannot be read for the moment.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, BetaUserProfileEnforcementStatus>>? EnforcementStatus
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, BetaUserProfileEnforcementStatus>>
            >("enforcement_status");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("enforcement_status");
                return;
            }

            this._rawQueryData.Set<ImmutableArray<
                ApiEnum<string, BetaUserProfileEnforcementStatus>
            >?>(
                "enforcement_status",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The maximum number of user profiles to return, from 1 to 100. Defaults to 20.
    /// </summary>
    public int? Limit
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<int>("limit");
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
    /// The sort direction, applied to the field that `order_by` selects. Defaults
    /// to `desc`.
    /// </summary>
    public ApiEnum<string, Order>? Order
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, Order>>("order");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("order");
                return;
            }

            this._rawQueryData.Set("order", value);
        }
    }

    /// <summary>
    /// The field to sort user profiles by, in the direction that `order` sets. Defaults
    /// to `created_at`.
    /// </summary>
    public ApiEnum<string, OrderBy>? OrderBy
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, OrderBy>>("order_by");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("order_by");
                return;
            }

            this._rawQueryData.Set("order_by", value);
        }
    }

    /// <summary>
    /// The cursor for the page to return, taken from `next_page` in a previous response.
    ///
    /// <para>Leave it out to get the first page.</para>
    /// </summary>
    public string? Page
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("page");
        }
        init
        {
            if (value == null)
            {
                this._rawQueryData.Remove("page");
                return;
            }

            this._rawQueryData.Set("page", value);
        }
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

    /// <summary>
    /// Optional header to select the Workspace for this request. The value is a Workspace
    /// ID (for example, `wrkspc_011CZkZaBF1tNoB5wlCeusgy`).
    ///
    /// <para>Only needed for credentials that can act on more than one Workspace.
    /// A credential that belongs to a specific Workspace may omit it; if sent, it
    /// must match that Workspace.</para>
    /// </summary>
    public string? WorkspaceID
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>("anthropic-workspace-id");
        }
        init
        {
            if (value == null)
            {
                this._rawHeaderData.Remove("anthropic-workspace-id");
                return;
            }

            this._rawHeaderData.Set("anthropic-workspace-id", value);
        }
    }

    public UserProfileListParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UserProfileListParams(UserProfileListParams userProfileListParams)
        : base(userProfileListParams) { }
#pragma warning restore CS8618

    public UserProfileListParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UserProfileListParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static UserProfileListParams FromRawUnchecked(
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

    public virtual bool Equals(UserProfileListParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/v1/user_profiles")
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override string Route => "/v1/user_profiles";

    internal override IReadOnlyList<string> QueryParams =>
        ["enforcement_status", "limit", "order", "order_by", "page"];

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
/// The sort direction, applied to the field that `order_by` selects. Defaults to `desc`.
/// </summary>
[JsonConverter(typeof(OrderConverter))]
public enum Order
{
    /// <summary>
    /// Oldest first when `order_by` is `created_at`, or names in ascending order
    /// when `order_by` is `name`.
    /// </summary>
    Asc = 0,

    /// <summary>
    /// Newest first when `order_by` is `created_at`, or names in descending order
    /// when `order_by` is `name`. This is the default.
    /// </summary>
    Desc = 1,
}

sealed class OrderConverter : JsonConverter<Order>
{
    public override Order Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "asc" => Order.Asc,
            "desc" => Order.Desc,
            _ => (Order)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Order value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Order.Asc => "asc",
                Order.Desc => "desc",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The field to sort user profiles by, in the direction that `order` sets. Defaults
/// to `created_at`.
/// </summary>
[JsonConverter(typeof(OrderByConverter))]
public enum OrderBy
{
    /// <summary>
    /// Sort by when each user profile was created. This is the default.
    /// </summary>
    CreatedAt = 0,

    /// <summary>
    /// Sort by `name`, ignoring the case of ASCII letters. Profiles without a name
    /// come last in either direction.
    /// </summary>
    Name = 1,
}

sealed class OrderByConverter : JsonConverter<OrderBy>
{
    public override OrderBy Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "created_at" => OrderBy.CreatedAt,
            "name" => OrderBy.Name,
            _ => (OrderBy)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, OrderBy value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                OrderBy.CreatedAt => "created_at",
                OrderBy.Name => "name",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
