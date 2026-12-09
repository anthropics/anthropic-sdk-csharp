using Amazon.Runtime;
using Anthropic.Exceptions;

namespace Anthropic.Bedrock;

/// <summary>
/// Signs each request with the keys that an AWS credentials provider has at that time. The
/// provider keeps its keys between requests and gets new ones when they expire.
/// </summary>
internal sealed class AnthropicBedrockProviderCredentials(AWSCredentials provider, string region)
    : IAnthropicBedrockCredentials
{
    private const string CancellationTokenOption = "Anthropic.Bedrock.cancellationToken";

    private volatile Task<ImmutableCredentials>? _lastCall;

    /// <inheritdoc />
    public string Region => region;

    /// <inheritdoc />
    public async Task Apply(HttpRequestMessage requestMessage)
    {
        ImmutableCredentials? keys;
        try
        {
            keys = await GetKeys(CancellationTokenOf(requestMessage)).ConfigureAwait(false);
        }
        // The client retries an AnthropicIOException. Both messages leave out e.Message, which can
        // quote a proxy's password.
        catch (HttpRequestException e)
        {
            throw new AnthropicIOException(
                $"Failed to get new AWS credentials from {provider.GetType().Name}, so the request was not sent: it could not connect to its source. The inner exception has the cause.",
                e
            );
        }
        // A timeout passes through, so the client retries it unless the caller canceled.
        catch (Exception e) when (e is not OperationCanceledException)
        {
            throw new AnthropicException(
                $"Failed to get new AWS credentials from {provider.GetType().Name}, so the request was not sent: it threw {e.GetType().Name}. The inner exception has the cause.",
                e
            );
        }
        if (keys is null)
        {
            throw new AnthropicException(
                $"Failed to get new AWS credentials from {provider.GetType().Name}, so the request was not sent: it returned none."
            );
        }

        await AnthropicBedrockPrivateKeyCredentials
            .FromKeys(keys, region)
            .Apply(requestMessage)
            .ConfigureAwait(false);
    }

    // Apply takes no cancellation token, so the handler puts the token on the request. The token
    // then also arrives when an application wraps these credentials in a class of its own.
    public static void AttachCancellationToken(
        HttpRequestMessage requestMessage,
        CancellationToken cancellationToken
    )
    {
#if NET
        requestMessage.Options.Set(
            new HttpRequestOptionsKey<CancellationToken>(CancellationTokenOption),
            cancellationToken
        );
#else
        requestMessage.Properties[CancellationTokenOption] = cancellationToken;
#endif
    }

    private static CancellationToken CancellationTokenOf(HttpRequestMessage requestMessage)
    {
#if NET
        requestMessage.Options.TryGetValue(
            new HttpRequestOptionsKey<CancellationToken>(CancellationTokenOption),
            out var cancellationToken
        );
        return cancellationToken;
#else
        return
            requestMessage.Properties.TryGetValue(CancellationTokenOption, out var value)
            && value is CancellationToken cancellationToken
            ? cancellationToken
            : CancellationToken.None;
#endif
    }

    private async Task<ImmutableCredentials?> GetKeys(CancellationToken cancellationToken)
    {
        var call = JoinOrStartCall();

        // The provider takes no cancellation token, so this stops waiting and leaves the call running.
        TaskCompletionSource<bool> canceled = new(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        using var registration = cancellationToken.Register(() => canceled.SetResult(true));
        if (await Task.WhenAny(call, canceled.Task).ConfigureAwait(false) != call)
        {
            throw new OperationCanceledException(cancellationToken);
        }
        return await call.ConfigureAwait(false);
    }

    /// <summary>
    /// Requests that arrive during a call wait for that call. The provider runs calls one at a
    /// time, so while renewal fails, each request would otherwise wait for all calls before it.
    /// </summary>
    private Task<ImmutableCredentials> JoinOrStartCall()
    {
        // No lock: two requests that get here together start a call each, which only costs time.
        if (_lastCall is { IsCompleted: false } running)
        {
            return running;
        }

        // Some providers block the calling thread until they have the keys.
        var call = _lastCall = Task.Run(provider.GetCredentialsAsync);
        // If every request stops waiting, this keeps a failure of the call from surfacing as an
        // UnobservedTaskException.
        _ = call.ContinueWith(
            static task => _ = task.Exception,
            CancellationToken.None,
            TaskContinuationOptions.OnlyOnFaulted,
            TaskScheduler.Default
        );
        return call;
    }
}
