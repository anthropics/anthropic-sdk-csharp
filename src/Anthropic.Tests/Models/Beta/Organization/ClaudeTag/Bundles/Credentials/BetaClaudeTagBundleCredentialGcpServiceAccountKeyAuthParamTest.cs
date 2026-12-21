using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParamTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam
        {
            Key = "key",
            Scope = "scope",
            Subject = "subject",
        };

        string expectedKey = "key";
        string expectedScope = "scope";
        JsonElement expectedType = JsonSerializer.SerializeToElement("gcp_service_account_key");
        string expectedSubject = "subject";

        Assert.Equal(expectedKey, model.Key);
        Assert.Equal(expectedScope, model.Scope);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedSubject, model.Subject);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam
        {
            Key = "key",
            Scope = "scope",
            Subject = "subject",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam
        {
            Key = "key",
            Scope = "scope",
            Subject = "subject",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedKey = "key";
        string expectedScope = "scope";
        JsonElement expectedType = JsonSerializer.SerializeToElement("gcp_service_account_key");
        string expectedSubject = "subject";

        Assert.Equal(expectedKey, deserialized.Key);
        Assert.Equal(expectedScope, deserialized.Scope);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedSubject, deserialized.Subject);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam
        {
            Key = "key",
            Scope = "scope",
            Subject = "subject",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam
        {
            Key = "key",
            Scope = "scope",
        };

        Assert.Null(model.Subject);
        Assert.False(model.RawData.ContainsKey("subject"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam
        {
            Key = "key",
            Scope = "scope",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam
        {
            Key = "key",
            Scope = "scope",

            Subject = null,
        };

        Assert.Null(model.Subject);
        Assert.True(model.RawData.ContainsKey("subject"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam
        {
            Key = "key",
            Scope = "scope",

            Subject = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam
        {
            Key = "key",
            Scope = "scope",
            Subject = "subject",
        };

        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam copied = new(model);

        Assert.Equal(model, copied);
    }
}
