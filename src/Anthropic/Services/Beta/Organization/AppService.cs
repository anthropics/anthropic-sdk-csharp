using System;
using Anthropic.Core;
using Anthropic.Services.Beta.Organization.Apps;

namespace Anthropic.Services.Beta.Organization;

/// <inheritdoc/>
public sealed class AppService : IAppService
{
    readonly Lazy<IAppServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IAppServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IAppService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new AppService(this._client.WithOptions(modifier));
    }

    public AppService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new AppServiceWithRawResponse(client.WithRawResponse));
        _projectTagKeys = new(() => new ProjectTagKeyService(client));
        _projects = new(() => new ProjectService(client));
    }

    readonly Lazy<IProjectTagKeyService> _projectTagKeys;
    public IProjectTagKeyService ProjectTagKeys
    {
        get { return _projectTagKeys.Value; }
    }

    readonly Lazy<IProjectService> _projects;
    public IProjectService Projects
    {
        get { return _projects.Value; }
    }
}

/// <inheritdoc/>
public sealed class AppServiceWithRawResponse : IAppServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IAppServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new AppServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public AppServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _projectTagKeys = new(() => new ProjectTagKeyServiceWithRawResponse(client));
        _projects = new(() => new ProjectServiceWithRawResponse(client));
    }

    readonly Lazy<IProjectTagKeyServiceWithRawResponse> _projectTagKeys;
    public IProjectTagKeyServiceWithRawResponse ProjectTagKeys
    {
        get { return _projectTagKeys.Value; }
    }

    readonly Lazy<IProjectServiceWithRawResponse> _projects;
    public IProjectServiceWithRawResponse Projects
    {
        get { return _projects.Value; }
    }
}
