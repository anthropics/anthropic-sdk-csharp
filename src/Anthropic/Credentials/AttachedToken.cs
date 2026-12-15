using System.Net.Http;
#if NET
using System.Collections.Generic;
#endif

namespace Anthropic.Credentials;

/// <summary>
/// The access token the client put on a request, kept apart from the header, which a subclass or
/// a handler can change.
/// </summary>
internal static class AttachedToken
{
    const string Option = "Anthropic.attachedToken";

    internal static void Set(HttpRequestMessage request, string token)
    {
#if NET
        request.Options.Set(new HttpRequestOptionsKey<string>(Option), token);
#else
        request.Properties[Option] = token;
#endif
    }

    /// <summary>
    /// Removes the token as it reads it, so that handlers never see it in the request's options.
    /// </summary>
    internal static string? Take(HttpRequestMessage request)
    {
#if NET
        ((IDictionary<string, object?>)request.Options).Remove(Option, out var token);
#else
        request.Properties.TryGetValue(Option, out var token);
        request.Properties.Remove(Option);
#endif
        return token as string;
    }
}
