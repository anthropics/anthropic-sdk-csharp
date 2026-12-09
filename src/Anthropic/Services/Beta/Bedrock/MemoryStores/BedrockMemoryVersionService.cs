using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Bedrock.MemoryStores.MemoryVersions;

namespace Anthropic.Services.Beta.Bedrock.MemoryStores;

/// <inheritdoc/>
public sealed class BedrockMemoryVersionService : IBedrockMemoryVersionService
{
    internal static void AddDefaultHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("anthropic-beta", "managed-agents-2026-04-01");
    }

    readonly Lazy<BedrockMemoryVersionServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IBedrockMemoryVersionServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public IBedrockMemoryVersionService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BedrockMemoryVersionService(this._client.WithOptions(modifier));
    }

    public BedrockMemoryVersionService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new BedrockMemoryVersionServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsBedrockMemoryVersion> Retrieve(
        BedrockMemoryVersionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsBedrockMemoryVersion> Retrieve(
        string memoryVersionID,
        BedrockMemoryVersionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(
            parameters with
            {
                MemoryVersionID = memoryVersionID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<BedrockMemoryVersionListPage> List(
        BedrockMemoryVersionListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BedrockMemoryVersionListPage> List(
        string memoryStoreID,
        BedrockMemoryVersionListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { MemoryStoreID = memoryStoreID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BetaManagedAgentsBedrockMemoryVersion> Redact(
        BedrockMemoryVersionRedactParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RedactCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BetaManagedAgentsBedrockMemoryVersion> Redact(
        string memoryVersionID,
        BedrockMemoryVersionRedactParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Redact(
            parameters with
            {
                MemoryVersionID = memoryVersionID,
            },
            cancellationToken
        );
    }
}

/// <inheritdoc/>
public sealed class BedrockMemoryVersionServiceWithRawResponse
    : IBedrockMemoryVersionServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public IBedrockMemoryVersionServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new BedrockMemoryVersionServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public BedrockMemoryVersionServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsBedrockMemoryVersion>> Retrieve(
        BedrockMemoryVersionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<
        BedrockMemoryVersionRetrieveParams,
        BetaManagedAgentsBedrockMemoryVersion
    > RetrieveCall(BedrockMemoryVersionRetrieveParams parameters)
    {
        if (parameters.MemoryVersionID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MemoryVersionID' cannot be null");
        }

        HttpRequest<BedrockMemoryVersionRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.memory_stores.memory_versions.retrieve",
            SpanResourceIds =
            [
                new("gen_ai.memory.store.id", parameters.MemoryStoreID),
                new("anthropic.memory_store.memory_version.id", parameters.MemoryVersionID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsBedrockMemoryVersion = await response
                    .Deserialize<BetaManagedAgentsBedrockMemoryVersion>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsBedrockMemoryVersion.Validate();
                }
                return betaManagedAgentsBedrockMemoryVersion;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsBedrockMemoryVersion>> Retrieve(
        string memoryVersionID,
        BedrockMemoryVersionRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(
            parameters with
            {
                MemoryVersionID = memoryVersionID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BedrockMemoryVersionListPage>> List(
        BedrockMemoryVersionListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<BedrockMemoryVersionListParams, BedrockMemoryVersionListPage> ListCall(
        BedrockMemoryVersionListParams parameters
    )
    {
        if (parameters.MemoryStoreID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MemoryStoreID' cannot be null");
        }

        HttpRequest<BedrockMemoryVersionListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.memory_stores.memory_versions.list",
            SpanResourceIds = [new("gen_ai.memory.store.id", parameters.MemoryStoreID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<BedrockMemoryVersionListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new BedrockMemoryVersionListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BedrockMemoryVersionListPage>> List(
        string memoryStoreID,
        BedrockMemoryVersionListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { MemoryStoreID = memoryStoreID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BetaManagedAgentsBedrockMemoryVersion>> Redact(
        BedrockMemoryVersionRedactParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RedactCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<
        BedrockMemoryVersionRedactParams,
        BetaManagedAgentsBedrockMemoryVersion
    > RedactCall(BedrockMemoryVersionRedactParams parameters)
    {
        if (parameters.MemoryVersionID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.MemoryVersionID' cannot be null");
        }

        HttpRequest<BedrockMemoryVersionRedactParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            Qualifiers = new Dictionary<string, string>()
            {
                ["beta"] = "true",
                ["bedrock"] = "true",
            },
            SpanName = "anthropic.memory_stores.memory_versions.redact",
            SpanResourceIds =
            [
                new("gen_ai.memory.store.id", parameters.MemoryStoreID),
                new("anthropic.memory_store.memory_version.id", parameters.MemoryVersionID),
            ],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var betaManagedAgentsBedrockMemoryVersion = await response
                    .Deserialize<BetaManagedAgentsBedrockMemoryVersion>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    betaManagedAgentsBedrockMemoryVersion.Validate();
                }
                return betaManagedAgentsBedrockMemoryVersion;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BetaManagedAgentsBedrockMemoryVersion>> Redact(
        string memoryVersionID,
        BedrockMemoryVersionRedactParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Redact(
            parameters with
            {
                MemoryVersionID = memoryVersionID,
            },
            cancellationToken
        );
    }
}
