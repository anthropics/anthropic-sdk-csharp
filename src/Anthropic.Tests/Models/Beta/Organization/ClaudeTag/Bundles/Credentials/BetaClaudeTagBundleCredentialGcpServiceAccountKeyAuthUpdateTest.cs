using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

namespace Anthropic.Tests.Models.Beta.Organization.ClaudeTag.Bundles.Credentials;

public class BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdateTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate
        {
            Key = "key",
            Scope = "scope",
            Subject = "subject",
        };

        JsonElement expectedType = JsonSerializer.SerializeToElement("gcp_service_account_key");
        string expectedKey = "key";
        string expectedScope = "scope";
        string expectedSubject = "subject";

        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedKey, model.Key);
        Assert.Equal(expectedScope, model.Scope);
        Assert.Equal(expectedSubject, model.Subject);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate
        {
            Key = "key",
            Scope = "scope",
            Subject = "subject",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate
        {
            Key = "key",
            Scope = "scope",
            Subject = "subject",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        JsonElement expectedType = JsonSerializer.SerializeToElement("gcp_service_account_key");
        string expectedKey = "key";
        string expectedScope = "scope";
        string expectedSubject = "subject";

        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedKey, deserialized.Key);
        Assert.Equal(expectedScope, deserialized.Scope);
        Assert.Equal(expectedSubject, deserialized.Subject);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate
        {
            Key = "key",
            Scope = "scope",
            Subject = "subject",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate
        {
            Subject = "subject",
        };

        Assert.Null(model.Key);
        Assert.False(model.RawData.ContainsKey("key"));
        Assert.Null(model.Scope);
        Assert.False(model.RawData.ContainsKey("scope"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate
        {
            Subject = "subject",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate
        {
            Subject = "subject",

            // Null should be interpreted as omitted for these properties
            Key = null,
            Scope = null,
        };

        Assert.Null(model.Key);
        Assert.False(model.RawData.ContainsKey("key"));
        Assert.Null(model.Scope);
        Assert.False(model.RawData.ContainsKey("scope"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullInWithAreUnset_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate
        {
            Key = "key",
            Scope = "scope",
            Subject = "subject",
        } with
        {
            // Null should be interpreted as omitted for these properties
            Key = null,
            Scope = null,
        };

        Assert.Null(model.Key);
        Assert.False(model.RawData.ContainsKey("key"));
        Assert.Null(model.Scope);
        Assert.False(model.RawData.ContainsKey("scope"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate
        {
            Subject = "subject",

            // Null should be interpreted as omitted for these properties
            Key = null,
            Scope = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate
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
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate
        {
            Key = "key",
            Scope = "scope",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate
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
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate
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
        var model = new BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate
        {
            Key = "key",
            Scope = "scope",
            Subject = "subject",
        };

        BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate copied = new(model);

        Assert.Equal(model, copied);
    }
}
