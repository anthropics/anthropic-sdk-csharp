using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Compliance.Review.Items;

namespace Anthropic.Services.Beta.Compliance.Review;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IItemService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IItemServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IItemService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Get a message that Anthropic flagged for your organization to review, including
    /// its request and response. If the message was recorded with a user profile, send
    /// the profile's ID in the `anthropic-user-profile-id` header.
    ///
    /// <para>In a Claude Console organization, use an OAuth token with the
    /// `flagged_messages:read` scope. Its user or service account must have the Admin
    /// role.</para>
    ///
    /// <para>For a Compliance Access Key, use the `read:compliance_review_items` scope.
    /// If the key belongs to a parent organization or to an organization under one, you
    /// can use `read:compliance_user_data` or `read:org_audit` instead.</para>
    ///
    /// <para>You'll get the same 404 whether the message doesn't exist, isn't flagged
    /// or can't be read with your credential. You may also get a 404 if a flagged
    /// message is outside your credential's organization or belongs to your end
    /// customer's user profile or Workspace.</para>
    ///
    /// <para>If your encryption key or storage bucket refuses the read, you'll get a
    /// 400 with `error.details.error_code` set to `cmek_key_disabled`,
    /// `storage_bucket_unreadable` or `customer_storage_refusal_unattributed`.</para>
    /// </summary>
    Task<BetaComplianceReviewItem> Retrieve(
        ItemRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(ItemRetrieveParams, CancellationToken)"/>
    Task<BetaComplianceReviewItem> Retrieve(
        string itemID,
        ItemRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IItemService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IItemServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IItemServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/compliance/review/items/{item_id}</c>, but is otherwise the
    /// same as <see cref="IItemService.Retrieve(ItemRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BetaComplianceReviewItem>> Retrieve(
        ItemRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(ItemRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BetaComplianceReviewItem>> Retrieve(
        string itemID,
        ItemRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
