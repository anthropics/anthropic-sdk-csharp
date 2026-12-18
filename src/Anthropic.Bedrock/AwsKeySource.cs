using System.Threading.Tasks;
using Amazon.Runtime;
using Amazon.Runtime.CredentialManagement;
using Amazon.Runtime.Credentials;
using Anthropic.Exceptions;

namespace Anthropic.Bedrock;

internal struct AwsKeys
{
    public required string AccessKey;
    public required string SecretKey;
    public required string? SessionToken;
}

/// <summary>
/// Finds the AWS keys that sign a request: the given ones, those of the given profile, or those of
/// the AWS SDK's default credential chain.
/// </summary>
internal sealed class AwsKeySource(
    string? accessKey,
    string? secretKey,
    string? sessionToken,
    string? profile
)
{
    public async Task<AwsKeys> GetKeysAsync()
    {
        if (accessKey != null)
        {
            return new()
            {
                AccessKey = accessKey,
                SecretKey = secretKey!,
                SessionToken = sessionToken,
            };
        }

        ImmutableCredentials? creds;

        if (profile != null)
        {
            var chain = new CredentialProfileStoreChain();
            if (!chain.TryGetAWSCredentials(profile, out var profileCreds))
            {
                throw new AnthropicInvalidDataException(
                    $"AWS profile '{profile}' was not found. "
                        + "Verify your AWS credentials and config files."
                );
            }
            creds = await profileCreds.GetCredentialsAsync().ConfigureAwait(false);
        }
        else
        {
            var identity =
                DefaultAWSCredentialsIdentityResolver.GetCredentials()
                ?? throw new AnthropicInvalidDataException(
                    "No AWS credentials could be found. Provide awsAccessKey and awsSecretAccessKey, "
                        + "set awsProfile, configure AWS_PROFILE, or set up the default credential chain."
                );
            creds = await identity.GetCredentialsAsync().ConfigureAwait(false);
        }

        if (creds == null)
        {
            throw new AnthropicInvalidDataException("Failed to resolve AWS credentials.");
        }

        return new()
        {
            AccessKey = creds.AccessKey,
            SecretKey = creds.SecretKey,
            SessionToken = creds.UseToken ? creds.Token : null,
        };
    }
}
