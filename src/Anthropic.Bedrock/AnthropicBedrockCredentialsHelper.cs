using Amazon.Runtime;
using Amazon.Runtime.Credentials;

namespace Anthropic.Bedrock;

/// <summary>
/// Asynchronously creates an <c>IAnthropicBedrockCredentials</c> instance by inspecting environment variables
/// and falling back to the AWS default credential resolution chain.
/// </summary>
/// <returns>
/// A <see cref="ValueTask{TResult}"/> that resolves to an <c>IAnthropicBedrockCredentials</c> when credentials
/// are successfully discovered; otherwise <c>null</c>.
/// </returns>
/// <remarks>
/// Behavior details:
/// - Environment variables:
///   - <c>AWS_BEARER_TOKEN_BEDROCK</c>: when present and non-empty, used to construct <c>AnthropicBedrockApiTokenCredentials</c>.
///   - <c>AWS_REGION</c>: used as the Bedrock region. If not set, this method consults <c>FallbackRegionFactory</c>.
/// - If no bearer token is found, the method queries <c>DefaultAWSCredentialsIdentityResolver</c> for credentials.
///   - Keys stored in environment variables or in a profile file are read once and used to create <c>AnthropicBedrockPrivateKeyCredentials</c>.
///   - Keys from an <c>AWSCredentials</c> class that is not part of <c>AWSSDK.Core</c>, such as one that the application defines, are read once too.
///     So are keys of a role that is assumed with such a class. Call this method again after they expire.
///   - For any other source, such as SSO or a container or instance role, each request is signed with the keys that the AWS SDK has then.
///     Getting new keys can delay a request, and that time counts toward the client's <c>Timeout</c>.
///     If the AWS SDK cannot get them, the request throws <c>AnthropicException</c>.
///   - Temporary credentials also have a session token, which is signed and sent with each request.
/// - The method returns <c>null</c> in scenarios where the region cannot be determined or no credentials are available.
/// - The method performs asynchronous credential resolution and should be awaited.
/// </remarks>
/// <example>
/// // Example usage:
/// // var creds = await AnthropicBedrockCredentialsHelper.FromEnv();
/// // if (creds == null) { /* handle missing credentials */ }
/// </example>
public static class AnthropicBedrockCredentialsHelper
{
    public static async ValueTask<IAnthropicBedrockCredentials?> FromEnv()
    {
        const string ENV_API_KEY = "AWS_BEARER_TOKEN_BEDROCK";
        const string ENV_REGION = "AWS_REGION";

        var region = Environment.GetEnvironmentVariable(ENV_REGION);
        if (region is null)
        {
            var defaultRegion = FallbackRegionFactory.GetRegionEndpoint(false);
            if (defaultRegion is null)
            {
                return null;
            }
            region = defaultRegion.SystemName;
        }

        var token = Environment.GetEnvironmentVariable(ENV_API_KEY);
        if (!string.IsNullOrWhiteSpace(token))
        {
            return new AnthropicBedrockApiTokenCredentials()
            {
                BearerToken = token,
                Region = region,
            };
        }

        var defaultIdentity = DefaultAWSCredentialsIdentityResolver.GetCredentials();
        if (defaultIdentity is null)
        {
            return null;
        }

        var defaultCreds = await defaultIdentity.GetCredentialsAsync().ConfigureAwait(false);
        if (defaultCreds is null)
        {
            return null;
        }

        // Keys from these providers are copied once. The environment variable provider reads the
        // variables again on each call, and a later change to them must not give an existing
        // client another identity.
        return
            defaultIdentity
                is EnvironmentVariablesAWSCredentials
                    or BasicAWSCredentials
                    or SessionAWSCredentials
            || !IsAwsSdkProvider(defaultIdentity)
            ? AnthropicBedrockPrivateKeyCredentials.FromKeys(defaultCreds, region)
            : new AnthropicBedrockProviderCredentials(defaultIdentity, region);
    }

    /// <summary>
    /// Whether the class of the provider, and of the source of an assumed role, is part of
    /// AWSSDK.Core. Another class may return keys of another identity on a later call.
    /// </summary>
    internal static bool IsAwsSdkProvider(AWSCredentials provider) =>
        provider.GetType().Assembly == typeof(AWSCredentials).Assembly
        && (
            provider is not AssumeRoleAWSCredentials role
            || IsAwsSdkProvider(role.SourceCredentials)
        );
}
