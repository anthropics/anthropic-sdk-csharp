using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Skills;
using Anthropic.Services.Skills;

namespace Anthropic.Services;

/// <inheritdoc/>
public sealed class SkillService : ISkillService
{
    readonly Lazy<SkillServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public ISkillServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IAnthropicClient _client;

    /// <inheritdoc/>
    public ISkillService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new SkillService(this._client.WithOptions(modifier));
    }

    public SkillService(IAnthropicClient client)
    {
        _client = client;

        _withRawResponse = new(() => new SkillServiceWithRawResponse(client.WithRawResponse));
        _versions = new(() => new VersionService(client));
    }

    readonly Lazy<IVersionService> _versions;
    public IVersionService Versions
    {
        get { return _versions.Value; }
    }

    /// <inheritdoc/>
    public async Task<Skill> Create(
        SkillCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.CreateCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<Skill> Retrieve(
        SkillRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.RetrieveCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<Skill> Retrieve(
        string skillID,
        SkillRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { SkillID = skillID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<SkillListPage> List(
        SkillListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.ListCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<DeletedSkill> Delete(
        SkillDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this
            ._withRawResponse.Value.DeleteCall(parameters)
            .Read(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<DeletedSkill> Delete(
        string skillID,
        SkillDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { SkillID = skillID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class SkillServiceWithRawResponse : ISkillServiceWithRawResponse
{
    readonly IAnthropicClientWithRawResponse _client;

    /// <inheritdoc/>
    public ISkillServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new SkillServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public SkillServiceWithRawResponse(IAnthropicClientWithRawResponse client)
    {
        _client = client;

        _versions = new(() => new VersionServiceWithRawResponse(client));
    }

    readonly Lazy<IVersionServiceWithRawResponse> _versions;
    public IVersionServiceWithRawResponse Versions
    {
        get { return _versions.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Skill>> Create(
        SkillCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.CreateCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<SkillCreateParams, Skill> CreateCall(SkillCreateParams parameters)
    {
        HttpRequest<SkillCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
            SpanName = "anthropic.skills.create",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var skill = await response.Deserialize<Skill>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    skill.Validate();
                }
                Tracing.SetCreatedId(
                    response.Span,
                    "anthropic.skill.id",
                    skill,
                    static created => created.ID
                );
                return skill;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Skill>> Retrieve(
        SkillRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.RetrieveCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<SkillRetrieveParams, Skill> RetrieveCall(SkillRetrieveParams parameters)
    {
        if (parameters.SkillID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.SkillID' cannot be null");
        }

        HttpRequest<SkillRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.skills.retrieve",
            SpanResourceIds = [new("anthropic.skill.id", parameters.SkillID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var skill = await response.Deserialize<Skill>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    skill.Validate();
                }
                return skill;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<Skill>> Retrieve(
        string skillID,
        SkillRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { SkillID = skillID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<SkillListPage>> List(
        SkillListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        return await this.ListCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<SkillListParams, SkillListPage> ListCall(SkillListParams? parameters)
    {
        parameters ??= new();

        HttpRequest<SkillListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
            SpanName = "anthropic.skills.list",
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var page = await response
                    .Deserialize<SkillListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new SkillListPage(
                    parameters,
                    page,
                    (next, token) => this.ListCall(next).Read(token)
                );
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<DeletedSkill>> Delete(
        SkillDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return await this.DeleteCall(parameters).Send(cancellationToken).ConfigureAwait(false);
    }

    internal HttpCall<SkillDeleteParams, DeletedSkill> DeleteCall(SkillDeleteParams parameters)
    {
        if (parameters.SkillID == null)
        {
            throw new AnthropicInvalidDataException("'parameters.SkillID' cannot be null");
        }

        HttpRequest<SkillDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
            SpanName = "anthropic.skills.delete",
            SpanResourceIds = [new("anthropic.skill.id", parameters.SkillID)],
        };
        return new(
            this._client,
            request,
            async (response, token) =>
            {
                var deletedSkill = await response
                    .Deserialize<DeletedSkill>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    deletedSkill.Validate();
                }
                return deletedSkill;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<DeletedSkill>> Delete(
        string skillID,
        SkillDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { SkillID = skillID }, cancellationToken);
    }
}
