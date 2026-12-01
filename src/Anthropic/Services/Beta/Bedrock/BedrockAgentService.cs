using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.Agents;
using Anthropic.Services.Beta.Bedrock.Agents;

namespace Anthropic.Services.Beta.Bedrock;

/// <inheritdoc/>
public sealed class BedrockAgentService : IBedrockAgentService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "managed-agents-2026-04-01");
    }

    readonly Lazy<IBedrockAgentServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IBedrockAgentServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IBedrockAgentService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BedrockAgentService(this._client.WithOptions(modifier));
    }

    public BedrockAgentService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new BedrockAgentServiceWithRawResponse(client.WithRawResponse)
        );
        _versions = new(() => new BedrockVersionService(client));
    }

    readonly Lazy<IBedrockVersionService> _versions;
    public IBedrockVersionService Versions
    {
        get { return _versions.Value; }
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsBedrockAgent> Create(
        BedrockAgentCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Create(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsBedrockAgent> Retrieve(
        BedrockAgentRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Retrieve(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsBedrockAgent> Retrieve(
        string agentID,
        BedrockAgentRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { AgentID = agentID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsBedrockAgent> Update(
        BedrockAgentUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Update(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsBedrockAgent> Update(
        string agentID,
        BedrockAgentUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { AgentID = agentID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BedrockAgentListPage> List(
        BedrockAgentListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsBedrockAgent> Archive(
        BedrockAgentArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Archive(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsBedrockAgent> Archive(
        string agentID,
        BedrockAgentArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(parameters with { AgentID = agentID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class BedrockAgentServiceWithRawResponse : IBedrockAgentServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IBedrockAgentServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new BedrockAgentServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public BedrockAgentServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _versions = new(() => new BedrockVersionServiceWithRawResponse(client));
    }

    readonly Lazy<IBedrockVersionServiceWithRawResponse> _versions;
    public IBedrockVersionServiceWithRawResponse Versions
    {
        get { return _versions.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsBedrockAgent>> Create(
        BedrockAgentCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        HttpRequest<BedrockAgentCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.agents.create",
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var betaManagedAgentsBedrockAgent = await response
                    .Deserialize<BetaManagedAgentsBedrockAgent>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsBedrockAgent.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "gen_ai.agent.id",
                    betaManagedAgentsBedrockAgent,
                    static created => created.ID
                );
                return betaManagedAgentsBedrockAgent;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsBedrockAgent>> Retrieve(
        BedrockAgentRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.AgentID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.AgentID' cannot be null");
        }

        HttpRequest<BedrockAgentRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.agents.retrieve",
            SpanResourceIds = [new("gen_ai.agent.id", parameters.AgentID)],
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var betaManagedAgentsBedrockAgent = await response
                    .Deserialize<BetaManagedAgentsBedrockAgent>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsBedrockAgent.Validate();
                }
                return betaManagedAgentsBedrockAgent;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsBedrockAgent>> Retrieve(
        string agentID,
        BedrockAgentRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { AgentID = agentID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsBedrockAgent>> Update(
        BedrockAgentUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.AgentID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.AgentID' cannot be null");
        }

        HttpRequest<BedrockAgentUpdateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.agents.update",
            SpanResourceIds = [new("gen_ai.agent.id", parameters.AgentID)],
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var betaManagedAgentsBedrockAgent = await response
                    .Deserialize<BetaManagedAgentsBedrockAgent>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsBedrockAgent.Validate();
                }
                return betaManagedAgentsBedrockAgent;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsBedrockAgent>> Update(
        string agentID,
        BedrockAgentUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { AgentID = agentID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BedrockAgentListPage>> List(
        BedrockAgentListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<BedrockAgentListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.agents.list",
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var page = await response
                    .Deserialize<BedrockAgentListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new BedrockAgentListPage(this, parameters, page);
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsBedrockAgent>> Archive(
        BedrockAgentArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.AgentID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.AgentID' cannot be null");
        }

        HttpRequest<BedrockAgentArchiveParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.agents.archive",
            SpanResourceIds = [new("gen_ai.agent.id", parameters.AgentID)],
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var betaManagedAgentsBedrockAgent = await response
                    .Deserialize<BetaManagedAgentsBedrockAgent>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsBedrockAgent.Validate();
                }
                return betaManagedAgentsBedrockAgent;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsBedrockAgent>> Archive(
        string agentID,
        BedrockAgentArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(parameters with { AgentID = agentID }, cancellationToken);
    }
}
