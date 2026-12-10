using System;
using Anthropic.Core;
using Anthropic.Services.Beta.Organization.Apps.Projects;

namespace Anthropic.Services.Beta.Organization.Apps;

/// <inheritdoc/>
public sealed class ProjectService : IProjectService
{
    readonly Lazy<IProjectServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IProjectServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IProjectService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ProjectService(this._client.WithOptions(modifier));
    }

    public ProjectService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new ProjectServiceWithRawResponse(client.WithRawResponse));
        _tags = new(() => new TagService(client));
    }

    readonly Lazy<ITagService> _tags;
    public ITagService Tags
    {
        get { return _tags.Value; }
    }
}

/// <inheritdoc/>
public sealed class ProjectServiceWithRawResponse : IProjectServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IProjectServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ProjectServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public ProjectServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _tags = new(() => new TagServiceWithRawResponse(client));
    }

    readonly Lazy<ITagServiceWithRawResponse> _tags;
    public ITagServiceWithRawResponse Tags
    {
        get { return _tags.Value; }
    }
}
