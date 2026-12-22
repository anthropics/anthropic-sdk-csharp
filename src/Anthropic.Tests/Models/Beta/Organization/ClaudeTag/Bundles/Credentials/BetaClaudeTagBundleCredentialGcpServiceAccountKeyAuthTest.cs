using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth
        {
            Scope = "scope",
            Subject = "subject",
        };

        string expectedScope = "scope";
        string expectedSubject = "subject";
        JsonElement expectedType = JsonSerializer.SerializeToElement("gcp_service_account_key");

        Assert.Equal(expectedScope, model.Scope);
        Assert.Equal(expectedSubject, model.Subject);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth
        {
            Scope = "scope",
            Subject = "subject",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth
        {
            Scope = "scope",
            Subject = "subject",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedScope = "scope";
        string expectedSubject = "subject";
        JsonElement expectedType = JsonSerializer.SerializeToElement("gcp_service_account_key");

        Assert.Equal(expectedScope, deserialized.Scope);
        Assert.Equal(expectedSubject, deserialized.Subject);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth
        {
            Scope = "scope",
            Subject = "subject",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth
        {
            Scope = "scope",
            Subject = "subject",
        };

        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth copied = new(model);

        Assert.Equal(model, copied);
    }
}
