using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Webhooks;

namespace Anthropic.Tests.Models.Beta.Webhooks;

public class BetaWebhookEventDataTest : TestBase
{
    [Fact]
    public void SessionCreatedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionCreatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void SessionPendingValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionPendingEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void SessionRunningValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionRunningEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void SessionIdledValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionIdledEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void SessionRequiresActionValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionRequiresActionEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void SessionArchivedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionArchivedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void SessionDeletedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionDeletedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void SessionStatusRescheduledValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionStatusRescheduledEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void SessionStatusRunStartedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionStatusRunStartedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void SessionStatusIdledValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionStatusIdledEventData()
        {
            ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            OrganizationID = "org_011CZkZZAe0sMna4vkBdtrfx",
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };
        value.Validate();
    }

    [Fact]
    public void SessionStatusTerminatedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionStatusTerminatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void SessionThreadCreatedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionThreadCreatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            SessionThreadID = "session_thread_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void SessionThreadIdledValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionThreadIdledEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            SessionThreadID = "session_thread_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void SessionThreadTerminatedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionThreadTerminatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            SessionThreadID = "session_thread_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void SessionOutcomeEvaluationEndedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionOutcomeEvaluationEndedEventData()
        {
            ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            OrganizationID = "org_011CZkZZAe0sMna4vkBdtrfx",
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };
        value.Validate();
    }

    [Fact]
    public void VaultCreatedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultCreatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void VaultArchivedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultArchivedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void VaultDeletedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultDeletedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void VaultCredentialCreatedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultCredentialCreatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultCredentialID = "vault_credential_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void VaultCredentialArchivedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultCredentialArchivedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultCredentialID = "vault_credential_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void VaultCredentialDeletedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultCredentialDeletedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultCredentialID = "vault_credential_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void VaultCredentialRefreshFailedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultCredentialRefreshFailedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultCredentialID = "vault_credential_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void SessionUpdatedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionUpdatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void AgentCreatedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookAgentCreatedEventData()
        {
            ID = "id",
            AgentID = "agent_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void AgentArchivedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookAgentArchivedEventData()
        {
            ID = "id",
            AgentID = "agent_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void AgentDeletedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookAgentDeletedEventData()
        {
            ID = "id",
            AgentID = "agent_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void DeploymentPausedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentPausedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void DeploymentRunFailedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentRunFailedEventData()
        {
            ID = "id",
            DeploymentRunID = "deployment_run_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void DeploymentCreatedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentCreatedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void DeploymentUpdatedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentUpdatedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void DeploymentUnpausedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentUnpausedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void AgentUpdatedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookAgentUpdatedEventData()
        {
            ID = "id",
            AgentID = "agent_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void DeploymentArchivedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentArchivedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void DeploymentRunStartedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentRunStartedEventData()
        {
            ID = "id",
            DeploymentRunID = "deployment_run_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void DeploymentDeletedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentDeletedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void DeploymentRunSucceededValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentRunSucceededEventData()
        {
            ID = "id",
            DeploymentRunID = "deployment_run_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void EnvironmentCreatedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookEnvironmentCreatedEventData()
        {
            ID = "id",
            EnvironmentID = "environment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void EnvironmentUpdatedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookEnvironmentUpdatedEventData()
        {
            ID = "id",
            EnvironmentID = "environment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void EnvironmentArchivedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookEnvironmentArchivedEventData()
        {
            ID = "id",
            EnvironmentID = "environment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void EnvironmentDeletedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookEnvironmentDeletedEventData()
        {
            ID = "id",
            EnvironmentID = "environment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void MemoryStoreCreatedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookMemoryStoreCreatedEventData()
        {
            ID = "id",
            MemoryStoreID = "memory_store_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void MemoryStoreArchivedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookMemoryStoreArchivedEventData()
        {
            ID = "id",
            MemoryStoreID = "memory_store_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void MemoryStoreDeletedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookMemoryStoreDeletedEventData()
        {
            ID = "id",
            MemoryStoreID = "memory_store_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void SessionBudgetReachedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionBudgetReachedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        value.Validate();
    }

    [Fact]
    public void UserProfileEnforcementActionOpenedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookUserProfileEnforcementActionOpenedEventData()
        {
            ID = "id",
            EnforcementActionID = "enforcement_action_id",
            OrganizationID = "organization_id",
            UserProfileID = "user_profile_id",
        };
        value.Validate();
    }

    [Fact]
    public void UserProfileEnforcementActionResolvedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookUserProfileEnforcementActionResolvedEventData()
        {
            ID = "id",
            EnforcementActionID = "enforcement_action_id",
            OrganizationID = "organization_id",
            UserProfileID = "user_profile_id",
        };
        value.Validate();
    }

    [Fact]
    public void UserProfileProgramStatusUpdatedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookUserProfileProgramStatusUpdatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            UserProfileID = "user_profile_id",
        };
        value.Validate();
    }

    [Fact]
    public void ExternalKeyFailedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookExternalKeyFailedEventData()
        {
            ID = "id",
            ExternalKeyID = "external_key_id",
            OrganizationID = "organization_id",
        };
        value.Validate();
    }

    [Fact]
    public void ExternalKeyRecoveredValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookExternalKeyRecoveredEventData()
        {
            ID = "id",
            ExternalKeyID = "external_key_id",
            OrganizationID = "organization_id",
        };
        value.Validate();
    }

    [Fact]
    public void ExternalStorageFailedValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookExternalStorageFailedEventData()
        {
            ID = "id",
            ExternalStorageID = "external_storage_id",
            OrganizationID = "organization_id",
        };
        value.Validate();
    }

    [Fact]
    public void ExternalStorageRecoveredValidationWorks()
    {
        BetaWebhookEventData value = new BetaWebhookExternalStorageRecoveredEventData()
        {
            ID = "id",
            ExternalStorageID = "external_storage_id",
            OrganizationID = "organization_id",
        };
        value.Validate();
    }

    [Fact]
    public void SessionCreatedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionCreatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionPendingSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionPendingEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionRunningSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionRunningEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionIdledSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionIdledEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionRequiresActionSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionRequiresActionEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionArchivedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionArchivedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionDeletedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionDeletedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusRescheduledSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionStatusRescheduledEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusRunStartedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionStatusRunStartedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusIdledSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionStatusIdledEventData()
        {
            ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            OrganizationID = "org_011CZkZZAe0sMna4vkBdtrfx",
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionStatusTerminatedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionStatusTerminatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadCreatedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionThreadCreatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            SessionThreadID = "session_thread_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadIdledSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionThreadIdledEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            SessionThreadID = "session_thread_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionThreadTerminatedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionThreadTerminatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            SessionThreadID = "session_thread_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionOutcomeEvaluationEndedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionOutcomeEvaluationEndedEventData()
        {
            ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            OrganizationID = "org_011CZkZZAe0sMna4vkBdtrfx",
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void VaultCreatedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultCreatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void VaultArchivedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultArchivedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void VaultDeletedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultDeletedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void VaultCredentialCreatedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultCredentialCreatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultCredentialID = "vault_credential_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void VaultCredentialArchivedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultCredentialArchivedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultCredentialID = "vault_credential_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void VaultCredentialDeletedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultCredentialDeletedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultCredentialID = "vault_credential_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void VaultCredentialRefreshFailedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultCredentialRefreshFailedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultCredentialID = "vault_credential_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionUpdatedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionUpdatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentCreatedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookAgentCreatedEventData()
        {
            ID = "id",
            AgentID = "agent_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentArchivedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookAgentArchivedEventData()
        {
            ID = "id",
            AgentID = "agent_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentDeletedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookAgentDeletedEventData()
        {
            ID = "id",
            AgentID = "agent_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DeploymentPausedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentPausedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DeploymentRunFailedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentRunFailedEventData()
        {
            ID = "id",
            DeploymentRunID = "deployment_run_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DeploymentCreatedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentCreatedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DeploymentUpdatedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentUpdatedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DeploymentUnpausedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentUnpausedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AgentUpdatedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookAgentUpdatedEventData()
        {
            ID = "id",
            AgentID = "agent_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DeploymentArchivedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentArchivedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DeploymentRunStartedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentRunStartedEventData()
        {
            ID = "id",
            DeploymentRunID = "deployment_run_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DeploymentDeletedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentDeletedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DeploymentRunSucceededSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentRunSucceededEventData()
        {
            ID = "id",
            DeploymentRunID = "deployment_run_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EnvironmentCreatedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookEnvironmentCreatedEventData()
        {
            ID = "id",
            EnvironmentID = "environment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EnvironmentUpdatedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookEnvironmentUpdatedEventData()
        {
            ID = "id",
            EnvironmentID = "environment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EnvironmentArchivedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookEnvironmentArchivedEventData()
        {
            ID = "id",
            EnvironmentID = "environment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EnvironmentDeletedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookEnvironmentDeletedEventData()
        {
            ID = "id",
            EnvironmentID = "environment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MemoryStoreCreatedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookMemoryStoreCreatedEventData()
        {
            ID = "id",
            MemoryStoreID = "memory_store_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MemoryStoreArchivedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookMemoryStoreArchivedEventData()
        {
            ID = "id",
            MemoryStoreID = "memory_store_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MemoryStoreDeletedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookMemoryStoreDeletedEventData()
        {
            ID = "id",
            MemoryStoreID = "memory_store_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionBudgetReachedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionBudgetReachedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserProfileEnforcementActionOpenedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookUserProfileEnforcementActionOpenedEventData()
        {
            ID = "id",
            EnforcementActionID = "enforcement_action_id",
            OrganizationID = "organization_id",
            UserProfileID = "user_profile_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserProfileEnforcementActionResolvedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookUserProfileEnforcementActionResolvedEventData()
        {
            ID = "id",
            EnforcementActionID = "enforcement_action_id",
            OrganizationID = "organization_id",
            UserProfileID = "user_profile_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserProfileProgramStatusUpdatedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookUserProfileProgramStatusUpdatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            UserProfileID = "user_profile_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ExternalKeyFailedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookExternalKeyFailedEventData()
        {
            ID = "id",
            ExternalKeyID = "external_key_id",
            OrganizationID = "organization_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ExternalKeyRecoveredSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookExternalKeyRecoveredEventData()
        {
            ID = "id",
            ExternalKeyID = "external_key_id",
            OrganizationID = "organization_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ExternalStorageFailedSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookExternalStorageFailedEventData()
        {
            ID = "id",
            ExternalStorageID = "external_storage_id",
            OrganizationID = "organization_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ExternalStorageRecoveredSerializationRoundtripWorks()
    {
        BetaWebhookEventData value = new BetaWebhookExternalStorageRecoveredEventData()
        {
            ID = "id",
            ExternalStorageID = "external_storage_id",
            OrganizationID = "organization_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SessionCreatedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionCreatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionCreated, value.Type.Value());
    }

    [Fact]
    public void SessionPendingTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionPendingEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionPending, value.Type.Value());
    }

    [Fact]
    public void SessionRunningTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionRunningEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionRunning, value.Type.Value());
    }

    [Fact]
    public void SessionIdledTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionIdledEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionIdled, value.Type.Value());
    }

    [Fact]
    public void SessionRequiresActionTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionRequiresActionEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionRequiresAction, value.Type.Value());
    }

    [Fact]
    public void SessionArchivedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionArchivedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionArchived, value.Type.Value());
    }

    [Fact]
    public void SessionDeletedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionDeletedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionDeleted, value.Type.Value());
    }

    [Fact]
    public void SessionStatusRescheduledTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionStatusRescheduledEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionStatusRescheduled, value.Type.Value());
    }

    [Fact]
    public void SessionStatusRunStartedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionStatusRunStartedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionStatusRunStarted, value.Type.Value());
    }

    [Fact]
    public void SessionStatusIdledTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionStatusIdledEventData()
        {
            ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            OrganizationID = "org_011CZkZZAe0sMna4vkBdtrfx",
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionStatusIdled, value.Type.Value());
    }

    [Fact]
    public void SessionStatusTerminatedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionStatusTerminatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionStatusTerminated, value.Type.Value());
    }

    [Fact]
    public void SessionThreadCreatedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionThreadCreatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            SessionThreadID = "session_thread_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionThreadCreated, value.Type.Value());
    }

    [Fact]
    public void SessionThreadIdledTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionThreadIdledEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            SessionThreadID = "session_thread_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionThreadIdled, value.Type.Value());
    }

    [Fact]
    public void SessionThreadTerminatedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionThreadTerminatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            SessionThreadID = "session_thread_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionThreadTerminated, value.Type.Value());
    }

    [Fact]
    public void SessionOutcomeEvaluationEndedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionOutcomeEvaluationEndedEventData()
        {
            ID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            OrganizationID = "org_011CZkZZAe0sMna4vkBdtrfx",
            SessionID = "sesn_011CZkZAtmR3yMPDzynEDxu7",
            WorkspaceID = "wrkspc_011CZkZaBF1tNoB5wlCeusgy",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionOutcomeEvaluationEnded, value.Type.Value());
    }

    [Fact]
    public void VaultCreatedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultCreatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.VaultCreated, value.Type.Value());
    }

    [Fact]
    public void VaultArchivedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultArchivedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.VaultArchived, value.Type.Value());
    }

    [Fact]
    public void VaultDeletedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultDeletedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.VaultDeleted, value.Type.Value());
    }

    [Fact]
    public void VaultCredentialCreatedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultCredentialCreatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultCredentialID = "vault_credential_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.VaultCredentialCreated, value.Type.Value());
    }

    [Fact]
    public void VaultCredentialArchivedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultCredentialArchivedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultCredentialID = "vault_credential_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.VaultCredentialArchived, value.Type.Value());
    }

    [Fact]
    public void VaultCredentialDeletedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultCredentialDeletedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultCredentialID = "vault_credential_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.VaultCredentialDeleted, value.Type.Value());
    }

    [Fact]
    public void VaultCredentialRefreshFailedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookVaultCredentialRefreshFailedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            VaultCredentialID = "vault_credential_id",
            VaultID = "vault_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.VaultCredentialRefreshFailed, value.Type.Value());
    }

    [Fact]
    public void SessionUpdatedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionUpdatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionUpdated, value.Type.Value());
    }

    [Fact]
    public void AgentCreatedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookAgentCreatedEventData()
        {
            ID = "id",
            AgentID = "agent_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.AgentCreated, value.Type.Value());
    }

    [Fact]
    public void AgentArchivedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookAgentArchivedEventData()
        {
            ID = "id",
            AgentID = "agent_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.AgentArchived, value.Type.Value());
    }

    [Fact]
    public void AgentDeletedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookAgentDeletedEventData()
        {
            ID = "id",
            AgentID = "agent_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.AgentDeleted, value.Type.Value());
    }

    [Fact]
    public void DeploymentPausedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentPausedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.DeploymentPaused, value.Type.Value());
    }

    [Fact]
    public void DeploymentRunFailedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentRunFailedEventData()
        {
            ID = "id",
            DeploymentRunID = "deployment_run_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.DeploymentRunFailed, value.Type.Value());
    }

    [Fact]
    public void DeploymentCreatedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentCreatedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.DeploymentCreated, value.Type.Value());
    }

    [Fact]
    public void DeploymentUpdatedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentUpdatedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.DeploymentUpdated, value.Type.Value());
    }

    [Fact]
    public void DeploymentUnpausedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentUnpausedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.DeploymentUnpaused, value.Type.Value());
    }

    [Fact]
    public void AgentUpdatedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookAgentUpdatedEventData()
        {
            ID = "id",
            AgentID = "agent_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.AgentUpdated, value.Type.Value());
    }

    [Fact]
    public void DeploymentArchivedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentArchivedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.DeploymentArchived, value.Type.Value());
    }

    [Fact]
    public void DeploymentRunStartedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentRunStartedEventData()
        {
            ID = "id",
            DeploymentRunID = "deployment_run_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.DeploymentRunStarted, value.Type.Value());
    }

    [Fact]
    public void DeploymentDeletedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentDeletedEventData()
        {
            ID = "id",
            DeploymentID = "deployment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.DeploymentDeleted, value.Type.Value());
    }

    [Fact]
    public void DeploymentRunSucceededTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookDeploymentRunSucceededEventData()
        {
            ID = "id",
            DeploymentRunID = "deployment_run_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.DeploymentRunSucceeded, value.Type.Value());
    }

    [Fact]
    public void EnvironmentCreatedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookEnvironmentCreatedEventData()
        {
            ID = "id",
            EnvironmentID = "environment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.EnvironmentCreated, value.Type.Value());
    }

    [Fact]
    public void EnvironmentUpdatedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookEnvironmentUpdatedEventData()
        {
            ID = "id",
            EnvironmentID = "environment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.EnvironmentUpdated, value.Type.Value());
    }

    [Fact]
    public void EnvironmentArchivedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookEnvironmentArchivedEventData()
        {
            ID = "id",
            EnvironmentID = "environment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.EnvironmentArchived, value.Type.Value());
    }

    [Fact]
    public void EnvironmentDeletedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookEnvironmentDeletedEventData()
        {
            ID = "id",
            EnvironmentID = "environment_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.EnvironmentDeleted, value.Type.Value());
    }

    [Fact]
    public void MemoryStoreCreatedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookMemoryStoreCreatedEventData()
        {
            ID = "id",
            MemoryStoreID = "memory_store_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.MemoryStoreCreated, value.Type.Value());
    }

    [Fact]
    public void MemoryStoreArchivedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookMemoryStoreArchivedEventData()
        {
            ID = "id",
            MemoryStoreID = "memory_store_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.MemoryStoreArchived, value.Type.Value());
    }

    [Fact]
    public void MemoryStoreDeletedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookMemoryStoreDeletedEventData()
        {
            ID = "id",
            MemoryStoreID = "memory_store_id",
            OrganizationID = "organization_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.MemoryStoreDeleted, value.Type.Value());
    }

    [Fact]
    public void SessionBudgetReachedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookSessionBudgetReachedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            SessionID = "session_id",
            WorkspaceID = "workspace_id",
        };
        Assert.Equal(BetaWebhookEventDataType.SessionBudgetReached, value.Type.Value());
    }

    [Fact]
    public void UserProfileEnforcementActionOpenedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookUserProfileEnforcementActionOpenedEventData()
        {
            ID = "id",
            EnforcementActionID = "enforcement_action_id",
            OrganizationID = "organization_id",
            UserProfileID = "user_profile_id",
        };
        Assert.Equal(
            BetaWebhookEventDataType.UserProfileEnforcementActionOpened,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserProfileEnforcementActionResolvedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookUserProfileEnforcementActionResolvedEventData()
        {
            ID = "id",
            EnforcementActionID = "enforcement_action_id",
            OrganizationID = "organization_id",
            UserProfileID = "user_profile_id",
        };
        Assert.Equal(
            BetaWebhookEventDataType.UserProfileEnforcementActionResolved,
            value.Type.Value()
        );
    }

    [Fact]
    public void UserProfileProgramStatusUpdatedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookUserProfileProgramStatusUpdatedEventData()
        {
            ID = "id",
            OrganizationID = "organization_id",
            UserProfileID = "user_profile_id",
        };
        Assert.Equal(BetaWebhookEventDataType.UserProfileProgramStatusUpdated, value.Type.Value());
    }

    [Fact]
    public void ExternalKeyFailedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookExternalKeyFailedEventData()
        {
            ID = "id",
            ExternalKeyID = "external_key_id",
            OrganizationID = "organization_id",
        };
        Assert.Equal(BetaWebhookEventDataType.ExternalKeyFailed, value.Type.Value());
    }

    [Fact]
    public void ExternalKeyRecoveredTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookExternalKeyRecoveredEventData()
        {
            ID = "id",
            ExternalKeyID = "external_key_id",
            OrganizationID = "organization_id",
        };
        Assert.Equal(BetaWebhookEventDataType.ExternalKeyRecovered, value.Type.Value());
    }

    [Fact]
    public void ExternalStorageFailedTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookExternalStorageFailedEventData()
        {
            ID = "id",
            ExternalStorageID = "external_storage_id",
            OrganizationID = "organization_id",
        };
        Assert.Equal(BetaWebhookEventDataType.ExternalStorageFailed, value.Type.Value());
    }

    [Fact]
    public void ExternalStorageRecoveredTypeWorks()
    {
        BetaWebhookEventData value = new BetaWebhookExternalStorageRecoveredEventData()
        {
            ID = "id",
            ExternalStorageID = "external_storage_id",
            OrganizationID = "organization_id",
        };
        Assert.Equal(BetaWebhookEventDataType.ExternalStorageRecovered, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaWebhookEventData value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "id": "id",
                  "organization_id": "organization_id",
                  "session_id": "session_id",
                  "type": "session.created",
                  "workspace_id": "workspace_id",
                  "session_thread_id": "session_thread_id",
                  "vault_id": "vault_id",
                  "vault_credential_id": "vault_credential_id",
                  "agent_id": "agent_id",
                  "deployment_id": "deployment_id",
                  "deployment_run_id": "deployment_run_id",
                  "environment_id": "environment_id",
                  "memory_store_id": "memory_store_id",
                  "enforcement_action_id": "enforcement_action_id",
                  "user_profile_id": "user_profile_id",
                  "external_key_id": "external_key_id",
                  "external_storage_id": "external_storage_id"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        string expectedID = "id";
        string expectedOrganizationID = "organization_id";
        string expectedSessionID = "session_id";
        ApiEnum<string, BetaWebhookEventDataType> expectedType =
            BetaWebhookEventDataType.SessionCreated;
        string expectedWorkspaceID = "workspace_id";
        string expectedSessionThreadID = "session_thread_id";
        string expectedVaultID = "vault_id";
        string expectedVaultCredentialID = "vault_credential_id";
        string expectedAgentID = "agent_id";
        string expectedDeploymentID = "deployment_id";
        string expectedDeploymentRunID = "deployment_run_id";
        string expectedEnvironmentID = "environment_id";
        string expectedMemoryStoreID = "memory_store_id";
        string expectedEnforcementActionID = "enforcement_action_id";
        string expectedUserProfileID = "user_profile_id";
        string expectedExternalKeyID = "external_key_id";
        string expectedExternalStorageID = "external_storage_id";

        Assert.Equal(expectedID, value.ID);
        Assert.Equal(expectedOrganizationID, value.OrganizationID);
        Assert.Equal(expectedSessionID, value.SessionID);
        Assert.Equal(expectedType, value.Type);
        Assert.Equal(expectedWorkspaceID, value.WorkspaceID);
        Assert.Equal(expectedSessionThreadID, value.SessionThreadID);
        Assert.Equal(expectedVaultID, value.VaultID);
        Assert.Equal(expectedVaultCredentialID, value.VaultCredentialID);
        Assert.Equal(expectedAgentID, value.AgentID);
        Assert.Equal(expectedDeploymentID, value.DeploymentID);
        Assert.Equal(expectedDeploymentRunID, value.DeploymentRunID);
        Assert.Equal(expectedEnvironmentID, value.EnvironmentID);
        Assert.Equal(expectedMemoryStoreID, value.MemoryStoreID);
        Assert.Equal(expectedEnforcementActionID, value.EnforcementActionID);
        Assert.Equal(expectedUserProfileID, value.UserProfileID);
        Assert.Equal(expectedExternalKeyID, value.ExternalKeyID);
        Assert.Equal(expectedExternalStorageID, value.ExternalStorageID);

        BetaWebhookEventData emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.ID);
        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.OrganizationID);
        Assert.Null(emptyValue.SessionID);
        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
        Assert.Null(emptyValue.WorkspaceID);
        Assert.Null(emptyValue.SessionThreadID);
        Assert.Null(emptyValue.VaultID);
        Assert.Null(emptyValue.VaultCredentialID);
        Assert.Null(emptyValue.AgentID);
        Assert.Null(emptyValue.DeploymentID);
        Assert.Null(emptyValue.DeploymentRunID);
        Assert.Null(emptyValue.EnvironmentID);
        Assert.Null(emptyValue.MemoryStoreID);
        Assert.Null(emptyValue.EnforcementActionID);
        Assert.Null(emptyValue.UserProfileID);
        Assert.Null(emptyValue.ExternalKeyID);
        Assert.Null(emptyValue.ExternalStorageID);

        BetaWebhookEventData mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "id": [
                    "invalid"
                  ],
                  "organization_id": [
                    "invalid"
                  ],
                  "session_id": [
                    "invalid"
                  ],
                  "workspace_id": [
                    "invalid"
                  ],
                  "session_thread_id": [
                    "invalid"
                  ],
                  "vault_id": [
                    "invalid"
                  ],
                  "vault_credential_id": [
                    "invalid"
                  ],
                  "agent_id": [
                    "invalid"
                  ],
                  "deployment_id": [
                    "invalid"
                  ],
                  "deployment_run_id": [
                    "invalid"
                  ],
                  "environment_id": [
                    "invalid"
                  ],
                  "memory_store_id": [
                    "invalid"
                  ],
                  "enforcement_action_id": [
                    "invalid"
                  ],
                  "user_profile_id": [
                    "invalid"
                  ],
                  "external_key_id": [
                    "invalid"
                  ],
                  "external_storage_id": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Throws<AnthropicInvalidDataException>(() => mismatchedValue.ID);
        Assert.Throws<AnthropicInvalidDataException>(() => mismatchedValue.OrganizationID);
        Assert.Null(mismatchedValue.SessionID);
        Assert.Null(mismatchedValue.WorkspaceID);
        Assert.Null(mismatchedValue.SessionThreadID);
        Assert.Null(mismatchedValue.VaultID);
        Assert.Null(mismatchedValue.VaultCredentialID);
        Assert.Null(mismatchedValue.AgentID);
        Assert.Null(mismatchedValue.DeploymentID);
        Assert.Null(mismatchedValue.DeploymentRunID);
        Assert.Null(mismatchedValue.EnvironmentID);
        Assert.Null(mismatchedValue.MemoryStoreID);
        Assert.Null(mismatchedValue.EnforcementActionID);
        Assert.Null(mismatchedValue.UserProfileID);
        Assert.Null(mismatchedValue.ExternalKeyID);
        Assert.Null(mismatchedValue.ExternalStorageID);
    }
}

public class BetaWebhookEventDataTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaWebhookEventDataType.SessionCreated)]
    [InlineData(BetaWebhookEventDataType.SessionPending)]
    [InlineData(BetaWebhookEventDataType.SessionRunning)]
    [InlineData(BetaWebhookEventDataType.SessionIdled)]
    [InlineData(BetaWebhookEventDataType.SessionRequiresAction)]
    [InlineData(BetaWebhookEventDataType.SessionArchived)]
    [InlineData(BetaWebhookEventDataType.SessionDeleted)]
    [InlineData(BetaWebhookEventDataType.SessionStatusRescheduled)]
    [InlineData(BetaWebhookEventDataType.SessionStatusRunStarted)]
    [InlineData(BetaWebhookEventDataType.SessionStatusIdled)]
    [InlineData(BetaWebhookEventDataType.SessionStatusTerminated)]
    [InlineData(BetaWebhookEventDataType.SessionThreadCreated)]
    [InlineData(BetaWebhookEventDataType.SessionThreadIdled)]
    [InlineData(BetaWebhookEventDataType.SessionThreadTerminated)]
    [InlineData(BetaWebhookEventDataType.SessionOutcomeEvaluationEnded)]
    [InlineData(BetaWebhookEventDataType.VaultCreated)]
    [InlineData(BetaWebhookEventDataType.VaultArchived)]
    [InlineData(BetaWebhookEventDataType.VaultDeleted)]
    [InlineData(BetaWebhookEventDataType.VaultCredentialCreated)]
    [InlineData(BetaWebhookEventDataType.VaultCredentialArchived)]
    [InlineData(BetaWebhookEventDataType.VaultCredentialDeleted)]
    [InlineData(BetaWebhookEventDataType.VaultCredentialRefreshFailed)]
    [InlineData(BetaWebhookEventDataType.SessionUpdated)]
    [InlineData(BetaWebhookEventDataType.AgentCreated)]
    [InlineData(BetaWebhookEventDataType.AgentArchived)]
    [InlineData(BetaWebhookEventDataType.AgentDeleted)]
    [InlineData(BetaWebhookEventDataType.DeploymentPaused)]
    [InlineData(BetaWebhookEventDataType.DeploymentRunFailed)]
    [InlineData(BetaWebhookEventDataType.DeploymentCreated)]
    [InlineData(BetaWebhookEventDataType.DeploymentUpdated)]
    [InlineData(BetaWebhookEventDataType.DeploymentUnpaused)]
    [InlineData(BetaWebhookEventDataType.AgentUpdated)]
    [InlineData(BetaWebhookEventDataType.DeploymentArchived)]
    [InlineData(BetaWebhookEventDataType.DeploymentRunStarted)]
    [InlineData(BetaWebhookEventDataType.DeploymentDeleted)]
    [InlineData(BetaWebhookEventDataType.DeploymentRunSucceeded)]
    [InlineData(BetaWebhookEventDataType.EnvironmentCreated)]
    [InlineData(BetaWebhookEventDataType.EnvironmentUpdated)]
    [InlineData(BetaWebhookEventDataType.EnvironmentArchived)]
    [InlineData(BetaWebhookEventDataType.EnvironmentDeleted)]
    [InlineData(BetaWebhookEventDataType.MemoryStoreCreated)]
    [InlineData(BetaWebhookEventDataType.MemoryStoreArchived)]
    [InlineData(BetaWebhookEventDataType.MemoryStoreDeleted)]
    [InlineData(BetaWebhookEventDataType.SessionBudgetReached)]
    [InlineData(BetaWebhookEventDataType.UserProfileEnforcementActionOpened)]
    [InlineData(BetaWebhookEventDataType.UserProfileEnforcementActionResolved)]
    [InlineData(BetaWebhookEventDataType.UserProfileProgramStatusUpdated)]
    [InlineData(BetaWebhookEventDataType.ExternalKeyFailed)]
    [InlineData(BetaWebhookEventDataType.ExternalKeyRecovered)]
    [InlineData(BetaWebhookEventDataType.ExternalStorageFailed)]
    [InlineData(BetaWebhookEventDataType.ExternalStorageRecovered)]
    public void Validation_Works(BetaWebhookEventDataType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaWebhookEventDataType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaWebhookEventDataType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaWebhookEventDataType.SessionCreated, 0, "session.created")]
    [InlineData(BetaWebhookEventDataType.SessionPending, 1, "session.pending")]
    [InlineData(BetaWebhookEventDataType.SessionRunning, 2, "session.running")]
    [InlineData(BetaWebhookEventDataType.SessionIdled, 3, "session.idled")]
    [InlineData(BetaWebhookEventDataType.SessionRequiresAction, 4, "session.requires_action")]
    [InlineData(BetaWebhookEventDataType.SessionArchived, 5, "session.archived")]
    [InlineData(BetaWebhookEventDataType.SessionDeleted, 6, "session.deleted")]
    [InlineData(BetaWebhookEventDataType.SessionStatusRescheduled, 7, "session.status_rescheduled")]
    [InlineData(BetaWebhookEventDataType.SessionStatusRunStarted, 8, "session.status_run_started")]
    [InlineData(BetaWebhookEventDataType.SessionStatusIdled, 9, "session.status_idled")]
    [InlineData(BetaWebhookEventDataType.SessionStatusTerminated, 10, "session.status_terminated")]
    [InlineData(BetaWebhookEventDataType.SessionThreadCreated, 11, "session.thread_created")]
    [InlineData(BetaWebhookEventDataType.SessionThreadIdled, 12, "session.thread_idled")]
    [InlineData(BetaWebhookEventDataType.SessionThreadTerminated, 13, "session.thread_terminated")]
    [InlineData(
        BetaWebhookEventDataType.SessionOutcomeEvaluationEnded,
        14,
        "session.outcome_evaluation_ended"
    )]
    [InlineData(BetaWebhookEventDataType.VaultCreated, 15, "vault.created")]
    [InlineData(BetaWebhookEventDataType.VaultArchived, 16, "vault.archived")]
    [InlineData(BetaWebhookEventDataType.VaultDeleted, 17, "vault.deleted")]
    [InlineData(BetaWebhookEventDataType.VaultCredentialCreated, 18, "vault_credential.created")]
    [InlineData(BetaWebhookEventDataType.VaultCredentialArchived, 19, "vault_credential.archived")]
    [InlineData(BetaWebhookEventDataType.VaultCredentialDeleted, 20, "vault_credential.deleted")]
    [InlineData(
        BetaWebhookEventDataType.VaultCredentialRefreshFailed,
        21,
        "vault_credential.refresh_failed"
    )]
    [InlineData(BetaWebhookEventDataType.SessionUpdated, 22, "session.updated")]
    [InlineData(BetaWebhookEventDataType.AgentCreated, 23, "agent.created")]
    [InlineData(BetaWebhookEventDataType.AgentArchived, 24, "agent.archived")]
    [InlineData(BetaWebhookEventDataType.AgentDeleted, 25, "agent.deleted")]
    [InlineData(BetaWebhookEventDataType.DeploymentPaused, 26, "deployment.paused")]
    [InlineData(BetaWebhookEventDataType.DeploymentRunFailed, 27, "deployment_run.failed")]
    [InlineData(BetaWebhookEventDataType.DeploymentCreated, 28, "deployment.created")]
    [InlineData(BetaWebhookEventDataType.DeploymentUpdated, 29, "deployment.updated")]
    [InlineData(BetaWebhookEventDataType.DeploymentUnpaused, 30, "deployment.unpaused")]
    [InlineData(BetaWebhookEventDataType.AgentUpdated, 31, "agent.updated")]
    [InlineData(BetaWebhookEventDataType.DeploymentArchived, 32, "deployment.archived")]
    [InlineData(BetaWebhookEventDataType.DeploymentRunStarted, 33, "deployment_run.started")]
    [InlineData(BetaWebhookEventDataType.DeploymentDeleted, 34, "deployment.deleted")]
    [InlineData(BetaWebhookEventDataType.DeploymentRunSucceeded, 35, "deployment_run.succeeded")]
    [InlineData(BetaWebhookEventDataType.EnvironmentCreated, 36, "environment.created")]
    [InlineData(BetaWebhookEventDataType.EnvironmentUpdated, 37, "environment.updated")]
    [InlineData(BetaWebhookEventDataType.EnvironmentArchived, 38, "environment.archived")]
    [InlineData(BetaWebhookEventDataType.EnvironmentDeleted, 39, "environment.deleted")]
    [InlineData(BetaWebhookEventDataType.MemoryStoreCreated, 40, "memory_store.created")]
    [InlineData(BetaWebhookEventDataType.MemoryStoreArchived, 41, "memory_store.archived")]
    [InlineData(BetaWebhookEventDataType.MemoryStoreDeleted, 42, "memory_store.deleted")]
    [InlineData(BetaWebhookEventDataType.SessionBudgetReached, 43, "session.budget_reached")]
    [InlineData(
        BetaWebhookEventDataType.UserProfileEnforcementActionOpened,
        44,
        "user_profile.enforcement_action_opened"
    )]
    [InlineData(
        BetaWebhookEventDataType.UserProfileEnforcementActionResolved,
        45,
        "user_profile.enforcement_action_resolved"
    )]
    [InlineData(
        BetaWebhookEventDataType.UserProfileProgramStatusUpdated,
        46,
        "user_profile.program_status_updated"
    )]
    [InlineData(BetaWebhookEventDataType.ExternalKeyFailed, 47, "external_key.failed")]
    [InlineData(BetaWebhookEventDataType.ExternalKeyRecovered, 48, "external_key.recovered")]
    [InlineData(
        BetaWebhookEventDataType.ExternalStorageFailed,
        1543611121,
        "external_storage.failed"
    )]
    [InlineData(
        BetaWebhookEventDataType.ExternalStorageRecovered,
        353474999,
        "external_storage.recovered"
    )]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaWebhookEventDataType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaWebhookEventDataType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaWebhookEventDataType>>(
            apiJson,
            ModelBase.SerializerOptions
        );

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaWebhookEventDataType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BetaWebhookEventDataType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
