using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Amazon;
using Amazon.Runtime;
using Amazon.Runtime.Credentials;
using Anthropic.Bedrock;
using static Anthropic.Tests.Bedrock.AnthropicBedrockProviderCredentialsTests;

namespace Anthropic.Tests.Bedrock;

[Collection("EnvVarMutating")]
public sealed class AnthropicBedrockCredentialsHelperTests : IDisposable
{
    private const string SecretKey = "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY";
    private const string SessionToken = "FwoGZXIvYXdzEA_SESSION_TOKEN";

    private readonly Dictionary<string, string?> _original = [];
    private readonly string? _originalSdkRegion = AWSConfigs.AWSRegion;
    private readonly List<DefaultAWSCredentialsIdentityResolver.CredentialsGenerator>? _originalSdkGenerators =
        AWSConfigs.AWSCredentialsGenerators;

    public AnthropicBedrockCredentialsHelperTests()
    {
        SetEnvironmentVariable("AWS_REGION", "us-east-1");
        SetEnvironmentVariable("AWS_ACCESS_KEY_ID", "AKIAIOSFODNN7EXAMPLE");
        SetEnvironmentVariable("AWS_SECRET_ACCESS_KEY", SecretKey);
        SetEnvironmentVariable("AWS_SESSION_TOKEN", null);
        SetEnvironmentVariable("AWS_BEARER_TOKEN_BEDROCK", null);
    }

    public void Dispose()
    {
        foreach (var variable in _original)
        {
            Environment.SetEnvironmentVariable(variable.Key, variable.Value);
        }
        AWSConfigs.AWSRegion = _originalSdkRegion;
        AWSConfigs.AWSCredentialsGenerators = _originalSdkGenerators;
        FallbackRegionFactory.Reset();
    }

    private void SetEnvironmentVariable(string name, string? value)
    {
        if (!_original.ContainsKey(name))
        {
            _original[name] = Environment.GetEnvironmentVariable(name);
        }
        Environment.SetEnvironmentVariable(name, value);
    }

    /// <summary>
    /// A request signed with the credentials of <c>FromEnv</c>, whose signature a stand-in
    /// for the AWS gateway has verified.
    /// </summary>
    private static async Task<HttpRequestMessage> SignWithCredentialsFromEnv()
    {
        var credentials = await AnthropicBedrockCredentialsHelper.FromEnv();
        Assert.NotNull(credentials);
        var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://bedrock-runtime.us-east-1.amazonaws.com/model/anthropic.claude-3/invoke"
        )
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json"),
        };

        await credentials.Apply(request);

        using var gateway = new HttpMessageInvoker(new SigV4VerifyingHandler(SecretKey, "{}"));
        using var response = await gateway.SendAsync(
            request,
            TestContext.Current.CancellationToken
        );
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return request;
    }

    [Fact]
    public async Task FromEnv_TemporaryCredentials_SignsAndSendsTheSessionToken()
    {
        SetEnvironmentVariable("AWS_SESSION_TOKEN", SessionToken);

        using var request = await SignWithCredentialsFromEnv();

        Assert.Equal([SessionToken], request.Headers.GetValues("x-amz-security-token"));
        Assert.Contains(
            ";x-amz-security-token,",
            request.Headers.GetValues("Authorization").Single()
        );
    }

    [Fact]
    public async Task FromEnv_LongTermCredentials_SendsNoSessionToken()
    {
        using var request = await SignWithCredentialsFromEnv();

        Assert.False(request.Headers.Contains("x-amz-security-token"));
    }

    [Fact]
    public async Task FromEnv_WithoutAwsRegion_UsesTheNameOfTheAwsSdkRegion()
    {
        SetEnvironmentVariable("AWS_REGION", null);
        SetEnvironmentVariable("AWS_BEARER_TOKEN_BEDROCK", "token");
        AWSConfigs.AWSRegion = "us-west-2";
        FallbackRegionFactory.Reset();

        var credentials = await AnthropicBedrockCredentialsHelper.FromEnv();

        Assert.Equal("us-west-2", credentials?.Region);
    }

    [Fact]
    public async Task FromEnv_RenewedCredentials_SignsWithTheNewKeys()
    {
        var keysFile = Path.GetTempFileName();
        try
        {
            var print = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "type" : "cat";
            using var provider = new ProcessAWSCredentials($"{print} \"{keysFile}\"");
            File.WriteAllText(keysFile, ProcessOutput("first"));
            var credentials = await CredentialsFrom(provider);

            File.WriteAllText(keysFile, ProcessOutput("second"));
            provider.ClearCredentials();
            using var request = await Sign(credentials, "second-secret");

            Assert.Contains(
                "Credential=second-key/",
                request.Headers.GetValues("Authorization").Single()
            );
            Assert.Equal(["second-token"], request.Headers.GetValues("x-amz-security-token"));
        }
        finally
        {
            File.Delete(keysFile);
        }

        static string ProcessOutput(string name) =>
            $$"""
                {"Version":1,"AccessKeyId":"{{name}}-key","SecretAccessKey":"{{name}}-secret","SessionToken":"{{name}}-token"}
                """;
    }

    [Fact]
    public async Task FromEnv_ProviderThatTheApplicationDefines_IsReadOnce()
    {
        var provider = new StubProvider();
        var credentials = await CredentialsFrom(provider);

        provider.Next = () => Keys("second");
        using var request = await Sign(
            Assert.IsType<AnthropicBedrockPrivateKeyCredentials>(credentials),
            "first-secret"
        );

        Assert.Equal(["first-token"], request.Headers.GetValues("x-amz-security-token"));
    }

    [Fact]
    public async Task FromEnv_SubclassOfAnAwsSdkProvider_IsReadOnce()
    {
        using var provider = new RefreshingStubProvider();

        Assert.IsType<AnthropicBedrockPrivateKeyCredentials>(await CredentialsFrom(provider));
    }

    [Fact]
    public void IsAwsSdkProvider_AssumedRole_DependsOnTheSourceOfTheRole()
    {
        static bool RoleFrom(AWSCredentials source)
        {
            const string Arn = "arn:aws:iam::123456789012:role/test";
            using var inner = new AssumeRoleAWSCredentials(source, Arn, "test");
            using var outer = new AssumeRoleAWSCredentials(inner, Arn, "test");
            return AnthropicBedrockCredentialsHelper.IsAwsSdkProvider(outer);
        }

        Assert.True(RoleFrom(new BasicAWSCredentials("key", "secret")));
        Assert.False(RoleFrom(new StubProvider()));
    }

    private sealed class RefreshingStubProvider : RefreshingAWSCredentials
    {
        protected override CredentialsRefreshState GenerateNewCredentials() =>
            new(new("key", "secret", "token"), DateTime.UtcNow.AddHours(1));
    }

    [Fact]
    public async Task FromEnv_KeysInEnvironmentVariables_AreReadOnce()
    {
        SetEnvironmentVariable("AWS_SESSION_TOKEN", SessionToken);
        var credentials = await AnthropicBedrockCredentialsHelper.FromEnv();

        SetEnvironmentVariable("AWS_SECRET_ACCESS_KEY", "second-secret");
        SetEnvironmentVariable("AWS_SESSION_TOKEN", "second-token");
        using var request = await Sign(
            Assert.IsType<AnthropicBedrockPrivateKeyCredentials>(credentials),
            SecretKey
        );

        Assert.Equal([SessionToken], request.Headers.GetValues("x-amz-security-token"));
    }

    [Fact]
    public async Task FromEnv_KeysInAProfile_ReturnsPrivateKeyCredentials()
    {
        Assert.IsType<AnthropicBedrockPrivateKeyCredentials>(
            await CredentialsFrom(new BasicAWSCredentials("key", "secret"))
        );
        Assert.IsType<AnthropicBedrockPrivateKeyCredentials>(
            await CredentialsFrom(new SessionAWSCredentials("key", "secret", "token"))
        );
    }

    private async Task<IAnthropicBedrockCredentials> CredentialsFrom(AWSCredentials provider)
    {
        AWSConfigs.AWSCredentialsGenerators = [() => provider];
        // The AWS SDK keeps the provider it resolved until this variable or a key variable changes.
        SetEnvironmentVariable("AWS_PROFILE", Guid.NewGuid().ToString("N"));
        var credentials = await AnthropicBedrockCredentialsHelper.FromEnv();
        Assert.NotNull(credentials);
        return credentials;
    }
}
