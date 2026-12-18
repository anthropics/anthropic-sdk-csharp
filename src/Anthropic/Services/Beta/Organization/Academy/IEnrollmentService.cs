using System;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.Academy.Enrollments;

namespace Anthropic.Services.Beta.Organization.Academy;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IEnrollmentService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IEnrollmentServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IEnrollmentService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// List the Academy Enrollments of the organization's members. Each one shows a
    /// member's progress in one Claude Academy course.
    ///
    /// <para>The list includes only current members' enrollments that count toward the
    /// organization. An enrollment usually counts toward the organization that the
    /// member was signed in to when they enrolled. An enrollment can leave the list
    /// without notice, such as when a member leaves the organization or deletes their
    /// Claude Academy data.</para>
    ///
    /// <para>**Accepted credentials:** an Admin API key with the `read:academy` scope.</para>
    ///
    /// <para>This endpoint is available to Claude Enterprise organizations only. It is
    /// not available to Claude Platform (Claude Console) organizations, or to
    /// organizations with HIPAA readiness enabled.</para>
    /// </summary>
    Task<EnrollmentListPage> List(
        EnrollmentListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IEnrollmentService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IEnrollmentServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IEnrollmentServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v1/organizations/academy/enrollments</c>, but is otherwise the
    /// same as <see cref="IEnrollmentService.List(EnrollmentListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<EnrollmentListPage>> List(
        EnrollmentListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
