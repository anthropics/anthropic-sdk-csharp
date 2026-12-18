using System;
using Anthropic.Core;
using Anthropic.Services.Beta.Organization.Academy;

namespace Anthropic.Services.Beta.Organization;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IAcademyService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IAcademyServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IAcademyService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IEnrollmentService Enrollments { get; }
}

/// <summary>
/// A view of <see cref="IAcademyService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IAcademyServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IAcademyServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IEnrollmentServiceWithRawResponse Enrollments { get; }
}
