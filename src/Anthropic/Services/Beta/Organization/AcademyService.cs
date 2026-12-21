using System;
using Anthropic.Core;
using Anthropic.Services.Beta.Organization.Academy;

namespace Anthropic.Services.Beta.Organization;

/// <inheritdoc/>
public sealed class AcademyService : IAcademyService
{
    readonly Lazy<IAcademyServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IAcademyServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IAcademyService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new AcademyService(this._client.WithOptions(modifier));
    }

    public AcademyService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new AcademyServiceWithRawResponse(client.WithRawResponse));
        _enrollments = new(() => new EnrollmentService(client));
    }

    readonly Lazy<IEnrollmentService> _enrollments;
    public IEnrollmentService Enrollments
    {
        get { return _enrollments.Value; }
    }
}

/// <inheritdoc/>
public sealed class AcademyServiceWithRawResponse : IAcademyServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IAcademyServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new AcademyServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public AcademyServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _enrollments = new(() => new EnrollmentServiceWithRawResponse(client));
    }

    readonly Lazy<IEnrollmentServiceWithRawResponse> _enrollments;
    public IEnrollmentServiceWithRawResponse Enrollments
    {
        get { return _enrollments.Value; }
    }
}
