using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents.Versions;

namespace Anthropic.Services.Beta.Bedrock.Agents;

/// <inheritdoc/>
public sealed class BedrockVersionService : IBedrockVersionService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "managed-agents-2026-04-01");
    }

    readonly Lazy<IBedrockVersionServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IBedrockVersionServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IBedrockVersionService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BedrockVersionService(this._client.WithOptions(modifier));
    }

    public BedrockVersionService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new BedrockVersionServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<BedrockVersionListPage> List(
        BedrockVersionListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BedrockVersionListPage> List(
        string agentID,
        BedrockVersionListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { AgentID = agentID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class BedrockVersionServiceWithRawResponse : IBedrockVersionServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IBedrockVersionServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new BedrockVersionServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public BedrockVersionServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BedrockVersionListPage>> List(
        BedrockVersionListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.AgentID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.AgentID' cannot be null");
        }

        HttpRequest<BedrockVersionListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.agents.versions.list",
            SpanResourceIds = [new("gen_ai.agent.id", parameters.AgentID)],
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var page = await response
                    .Deserialize<BedrockVersionListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new BedrockVersionListPage(this, parameters, page);
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BedrockVersionListPage>> List(
        string agentID,
        BedrockVersionListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { AgentID = agentID }, cancellationToken);
    }
}
