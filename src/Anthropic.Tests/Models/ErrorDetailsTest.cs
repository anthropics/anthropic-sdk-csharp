using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Environments;
using Anthropic.Models.Beta.Environments.Work;
using Anthropic.Models.Beta.Messages;
using Anthropic.Models.Beta.Organization;
using Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;
using Anthropic.Models.Beta.Organization.ClaudeCode.ManagedSettings;
using Anthropic.Models.Beta.Organization.ClaudeTag;
using Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;
using Anthropic.Models.Beta.Organization.ConnectorRequests;
using Anthropic.Models.Beta.Organization.Connectors;
using Anthropic.Models.Beta.Organization.IPAllowlist;
using Anthropic.Models.Beta.Organization.RbacGroups;
using Anthropic.Models.Beta.Organization.SpendLimits;
using Anthropic.Models.Beta.Organization.Users;
using Anthropic.Models.Beta.Organization.Workspaces;
using Anthropic.Models.Beta.UserProfiles.EligibilityLists;
using Anthropic.Models.Files;
using Anthropic.Models.Messages;
using Anthropic.Models.Organization;
using Anthropic.Models.Organization.ApiKeys;
using Anthropic.Models.Organization.ComplianceSettings;
using Anthropic.Models.Organization.ExternalKeys;
using Anthropic.Models.Organization.Invites;
using Anthropic.Models.Organization.Plugins;
using Anthropic.Models.Organization.RbacGroups;
using Anthropic.Models.Organization.Users;
using Anthropic.Models.Organization.Workspaces;
using Anthropic.Models.Skills;
using Anthropic.Models.UserProfiles;
using ExternalStorage = Anthropic.Models.Beta.Organization.ExternalStorage;

namespace Anthropic.Tests.Models;

public class ErrorDetailsTest : TestBase
{
    [Fact]
    public void AvailableToolsLimitExceededValidationWorks()
    {
        ErrorDetails value = new AvailableToolsLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ClaudeCodeKeyCreatorNotMemberValidationWorks()
    {
        ErrorDetails value = new ClaudeCodeKeyCreatorNotMemberErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ClaudeCodeVersionTooOldValidationWorks()
    {
        ErrorDetails value = new ClaudeCodeVersionTooOldErrorDetails();
        value.Validate();
    }

    [Fact]
    public void CmekKeyDisabledValidationWorks()
    {
        ErrorDetails value = new CmekKeyDisabledErrorDetails();
        value.Validate();
    }

    [Fact]
    public void CmekKeyNetworkBlockedValidationWorks()
    {
        ErrorDetails value = new CmekKeyNetworkBlockedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void CmekNotApprovedValidationWorks()
    {
        ErrorDetails value = new CmekNotApprovedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void CompactionBlockAmbiguousValidationWorks()
    {
        ErrorDetails value = new CompactionBlockAmbiguousErrorDetails();
        value.Validate();
    }

    [Fact]
    public void CompactionBlockMisplacedValidationWorks()
    {
        ErrorDetails value = new CompactionBlockMisplacedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void CompactionContentMismatchValidationWorks()
    {
        ErrorDetails value = new CompactionContentMismatchErrorDetails();
        value.Validate();
    }

    [Fact]
    public void CompactionIncompleteTurnValidationWorks()
    {
        ErrorDetails value = new CompactionIncompleteTurnErrorDetails();
        value.Validate();
    }

    [Fact]
    public void CompactionNothingToSummarizeValidationWorks()
    {
        ErrorDetails value = new CompactionNothingToSummarizeErrorDetails();
        value.Validate();
    }

    [Fact]
    public void CompactionSignatureInvalidValidationWorks()
    {
        ErrorDetails value = new CompactionSignatureInvalidErrorDetails();
        value.Validate();
    }

    [Fact]
    public void CompactionTooManyToolReferencesValidationWorks()
    {
        ErrorDetails value = new CompactionTooManyToolReferencesErrorDetails();
        value.Validate();
    }

    [Fact]
    public void CompactionToolChangesMismatchValidationWorks()
    {
        ErrorDetails value = new CompactionToolChangesMismatchErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ImageDimensionsTooLargeValidationWorks()
    {
        ErrorDetails value = new ImageDimensionsTooLargeErrorDetails()
        {
            MaxSideLengthPixels = 0,
            Paths = ["string"],
        };
        value.Validate();
    }

    [Fact]
    public void InferenceGeoRequiredValidationWorks()
    {
        ErrorDetails value = new InferenceGeoRequiredErrorDetails();
        value.Validate();
    }

    [Fact]
    public void MediaDownloadFailedValidationWorks()
    {
        ErrorDetails value = new MediaDownloadFailedErrorDetails(["string"]);
        value.Validate();
    }

    [Fact]
    public void MediaProcessingFailedValidationWorks()
    {
        ErrorDetails value = new MediaProcessingFailedErrorDetails(["string"]);
        value.Validate();
    }

    [Fact]
    public void OrganizationOnHoldValidationWorks()
    {
        ErrorDetails value = new OrganizationOnHoldErrorDetails() { AppealUrl = "appeal_url" };
        value.Validate();
    }

    [Fact]
    public void OrganizationUrlFetchDisabledValidationWorks()
    {
        ErrorDetails value = new OrganizationUrlFetchDisabledErrorDetails();
        value.Validate();
    }

    [Fact]
    public void RequestBodyEncodingInvalidValidationWorks()
    {
        ErrorDetails value = new RequestBodyEncodingInvalidErrorDetails();
        value.Validate();
    }

    [Fact]
    public void RequestBodyEncodingUnsupportedValidationWorks()
    {
        ErrorDetails value = new RequestBodyEncodingUnsupportedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void RequestJsonValuesLimitExceededValidationWorks()
    {
        ErrorDetails value = new RequestJsonValuesLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ThreadAlreadyContinuedValidationWorks()
    {
        ErrorDetails value = new ThreadAlreadyContinuedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ThreadContinueInFlightValidationWorks()
    {
        ErrorDetails value = new ThreadContinueInFlightErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ThreadFingerprintMismatchValidationWorks()
    {
        ErrorDetails value = new ThreadFingerprintMismatchErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ThreadUnsupportedRequestValidationWorks()
    {
        ErrorDetails value = new ThreadUnsupportedRequestErrorDetails()
        {
            Unsupported = [ThreadUnsupportedFeatureName.CacheControl],
        };
        value.Validate();
    }

    [Fact]
    public void ToolNameConflictValidationWorks()
    {
        ErrorDetails value = new ToolNameConflictErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ToolReferenceUnresolvedValidationWorks()
    {
        ErrorDetails value = new ToolReferenceUnresolvedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void UserProfileRequiredValidationWorks()
    {
        ErrorDetails value = new UserProfileRequiredErrorDetails();
        value.Validate();
    }

    [Fact]
    public void LinkedOrganizationBillingUnavailableValidationWorks()
    {
        ErrorDetails value = new LinkedOrganizationBillingUnavailableErrorDetails();
        value.Validate();
    }

    [Fact]
    public void LinkedOrganizationSpendLimitReachedValidationWorks()
    {
        ErrorDetails value = new LinkedOrganizationSpendLimitReachedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void LinkedBillingRequiredValidationWorks()
    {
        ErrorDetails value = new LinkedBillingRequiredErrorDetails();
        value.Validate();
    }

    [Fact]
    public void OrganizationMediaUrlsDisabledValidationWorks()
    {
        ErrorDetails value = new OrganizationMediaUrlsDisabledErrorDetails();
        value.Validate();
    }

    [Fact]
    public void UserProfileBillingNotAuthorizedValidationWorks()
    {
        ErrorDetails value = new UserProfileBillingNotAuthorizedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void UserProfileNotBillableValidationWorks()
    {
        ErrorDetails value = new UserProfileNotBillableErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ThreadNotFoundValidationWorks()
    {
        ErrorDetails value = new ThreadNotFoundErrorDetails();
        value.Validate();
    }

    [Fact]
    public void SkillReadBlockedUndecryptableValidationWorks()
    {
        ErrorDetails value = new SkillReadBlockedUndecryptableErrorDetails();
        value.Validate();
    }

    [Fact]
    public void RequestBodyTooLargeAfterDecodingValidationWorks()
    {
        ErrorDetails value = new RequestBodyTooLargeAfterDecodingErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ContractSpendLimitReachedValidationWorks()
    {
        ErrorDetails value = new ContractSpendLimitReachedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void EnforcedSpendLimitReachedValidationWorks()
    {
        ErrorDetails value = new EnforcedSpendLimitReachedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void RampLimitExceededValidationWorks()
    {
        ErrorDetails value = new RampLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void SchemaCompilationRateLimitExceededValidationWorks()
    {
        ErrorDetails value = new SchemaCompilationRateLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void CmekKeyUnreachableValidationWorks()
    {
        ErrorDetails value = new CmekKeyUnreachableErrorDetails();
        value.Validate();
    }

    [Fact]
    public void StorageNotReadyValidationWorks()
    {
        ErrorDetails value = new StorageNotReadyErrorDetails();
        value.Validate();
    }

    [Fact]
    public void CompactionUnavailableValidationWorks()
    {
        ErrorDetails value = new CompactionUnavailableErrorDetails();
        value.Validate();
    }

    [Fact]
    public void DocumentTextLimitExceededValidationWorks()
    {
        ErrorDetails value = new DocumentTextLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void WorkspaceHumanReviewDisabledValidationWorks()
    {
        ErrorDetails value = new WorkspaceHumanReviewDisabledErrorDetails();
        value.Validate();
    }

    [Fact]
    public void StorageQuotaExceededValidationWorks()
    {
        ErrorDetails value = new StorageQuotaExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void FileNotDownloadableValidationWorks()
    {
        ErrorDetails value = new FileNotDownloadableErrorDetails();
        value.Validate();
    }

    [Fact]
    public void FileExpiredValidationWorks()
    {
        ErrorDetails value = new FileExpiredErrorDetails();
        value.Validate();
    }

    [Fact]
    public void CmekContextUnavailableValidationWorks()
    {
        ErrorDetails value = new CmekContextUnavailableErrorDetails();
        value.Validate();
    }

    [Fact]
    public void OrgApiKeyLimitExceededValidationWorks()
    {
        ErrorDetails value = new OrgApiKeyLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void WorkspaceApiKeyLimitExceededValidationWorks()
    {
        ErrorDetails value = new WorkspaceApiKeyLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ApiKeyRequesterUnconfirmedValidationWorks()
    {
        ErrorDetails value = new ApiKeyRequesterUnconfirmedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void SandboxEgressRestrictedValidationWorks()
    {
        ErrorDetails value = new SandboxEgressRestrictedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void UserProfileNotFoundValidationWorks()
    {
        ErrorDetails value = new UserProfileNotFoundErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ExternalKeyInWorkspacePolicyValidationWorks()
    {
        ErrorDetails value = new ExternalKeyInWorkspacePolicyErrorDetails();
        value.Validate();
    }

    [Fact]
    public void AlreadyMemberValidationWorks()
    {
        ErrorDetails value = new AlreadyMemberErrorDetails();
        value.Validate();
    }

    [Fact]
    public void CannotInviteEmailsWithUnverifiedDomainsValidationWorks()
    {
        ErrorDetails value = new CannotInviteEmailsWithUnverifiedDomainsErrorDetails();
        value.Validate();
    }

    [Fact]
    public void EmailDomainNotAllowedValidationWorks()
    {
        ErrorDetails value = new EmailDomainNotAllowedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void InviteAlreadyExistsValidationWorks()
    {
        ErrorDetails value = new InviteAlreadyExistsErrorDetails();
        value.Validate();
    }

    [Fact]
    public void OrgMemberLimitExceededValidationWorks()
    {
        ErrorDetails value = new OrgMemberLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void RbacGroupGrantsOwnerAccessValidationWorks()
    {
        ErrorDetails value = new RbacGroupGrantsOwnerAccessErrorDetails();
        value.Validate();
    }

    [Fact]
    public void RbacGroupOwnerAccessUnconfirmedValidationWorks()
    {
        ErrorDetails value = new RbacGroupOwnerAccessUnconfirmedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void CannotRemoveLastMemberValidationWorks()
    {
        ErrorDetails value = new CannotRemoveLastMemberErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ConcurrentMembershipChangeValidationWorks()
    {
        ErrorDetails value = new ConcurrentMembershipChangeErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ExternalKeyValidationFailedValidationWorks()
    {
        ErrorDetails value = new ExternalKeyValidationFailedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ExternalKeyValidationTimedOutValidationWorks()
    {
        ErrorDetails value = new ExternalKeyValidationTimedOutErrorDetails();
        value.Validate();
    }

    [Fact]
    public void KeyProfileMismatchValidationWorks()
    {
        ErrorDetails value = new KeyProfileMismatchErrorDetails();
        value.Validate();
    }

    [Fact]
    public void WorkspacePolicyViolationValidationWorks()
    {
        ErrorDetails value = new WorkspacePolicyViolationErrorDetails(
            WorkspacePolicyField.ExternalKeyID
        );
        value.Validate();
    }

    [Fact]
    public void ExternalKeyChangedValidationWorks()
    {
        ErrorDetails value = new ExternalKeyChangedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void WorkspaceCreatedIncompleteValidationWorks()
    {
        ErrorDetails value = new WorkspaceCreatedIncompleteErrorDetails(
            "wrkspc_01AbCdEfGhJkLmNpQrStUvWx"
        );
        value.Validate();
    }

    [Fact]
    public void BaaConfirmationRequiredValidationWorks()
    {
        ErrorDetails value = new BaaConfirmationRequiredErrorDetails();
        value.Validate();
    }

    [Fact]
    public void StorageProfileMismatchValidationWorks()
    {
        ErrorDetails value = new StorageProfileMismatchErrorDetails("field");
        value.Validate();
    }

    [Fact]
    public void UserProfileClearedValidationWorks()
    {
        ErrorDetails value = new UserProfileClearedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ChangeOutcomeUnknownValidationWorks()
    {
        ErrorDetails value = new ChangeOutcomeUnknownErrorDetails();
        value.Validate();
    }

    [Fact]
    public void StorageAttachedDuringArchiveValidationWorks()
    {
        ErrorDetails value = new StorageAttachedDuringArchiveErrorDetails();
        value.Validate();
    }

    [Fact]
    public void WorkspaceMemberLimitExceededValidationWorks()
    {
        ErrorDetails value = new WorkspaceMemberLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ComplianceApiInUseValidationWorks()
    {
        ErrorDetails value = new ComplianceApiInUseErrorDetails();
        value.Validate();
    }

    [Fact]
    public void OrganizationTypeNotSupportedValidationWorks()
    {
        ErrorDetails value = new OrganizationTypeNotSupportedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void ParentOrganizationRequiredValidationWorks()
    {
        ErrorDetails value = new ParentOrganizationRequiredErrorDetails();
        value.Validate();
    }

    [Fact]
    public void RbacRoleNotFoundValidationWorks()
    {
        ErrorDetails value = new RbacRoleNotFoundErrorDetails();
        value.Validate();
    }

    [Fact]
    public void UnsupportedCharsetValidationWorks()
    {
        ErrorDetails value = new UnsupportedCharsetErrorDetails();
        value.Validate();
    }

    [Fact]
    public void PluginNameTakenValidationWorks()
    {
        ErrorDetails value = new PluginNameTakenErrorDetails() { PluginID = "plugin_id" };
        value.Validate();
    }

    [Fact]
    public void SkillNameTakenValidationWorks()
    {
        ErrorDetails value = new SkillNameTakenErrorDetails("skill_name");
        value.Validate();
    }

    [Fact]
    public void RegistrationPendingValidationWorks()
    {
        ErrorDetails value = new RegistrationPendingErrorDetails()
        {
            PluginID = "plugin_id",
            PluginVersionID = "plugin_version_id",
        };
        value.Validate();
    }

    [Fact]
    public void ScanFailedValidationWorks()
    {
        ErrorDetails value = new ScanFailedErrorDetails("plugin_version_id");
        value.Validate();
    }

    [Fact]
    public void ScanPendingValidationWorks()
    {
        ErrorDetails value = new ScanPendingErrorDetails("plugin_version_id");
        value.Validate();
    }

    [Fact]
    public void BetaMcpServerNameInvalidValidationWorks()
    {
        ErrorDetails value = new BetaMcpServerNameInvalidErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaResumptionRequestChangedValidationWorks()
    {
        ErrorDetails value = new BetaResumptionRequestChangedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaResumptionTokenInvalidValidationWorks()
    {
        ErrorDetails value = new BetaResumptionTokenInvalidErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaResumptionTokenRequiredValidationWorks()
    {
        ErrorDetails value = new BetaResumptionTokenRequiredErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaResumptionTokenUnusableValidationWorks()
    {
        ErrorDetails value = new BetaResumptionTokenUnusableErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaOrganizationMcpServersDisabledValidationWorks()
    {
        ErrorDetails value = new BetaOrganizationMcpServersDisabledErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaResumptionTokenCheckUnavailableValidationWorks()
    {
        ErrorDetails value = new BetaResumptionTokenCheckUnavailableErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaEnvironmentCreateDisabledValidationWorks()
    {
        ErrorDetails value = new BetaEnvironmentCreateDisabledErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaEnvironmentArchivedValidationWorks()
    {
        ErrorDetails value = new BetaEnvironmentArchivedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaInvalidConfigTypeChangeValidationWorks()
    {
        ErrorDetails value = new BetaInvalidConfigTypeChangeErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaEnvironmentUpdateDisabledValidationWorks()
    {
        ErrorDetails value = new BetaEnvironmentUpdateDisabledErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaHeartbeatPreconditionFailedValidationWorks()
    {
        ErrorDetails value = new BetaHeartbeatPreconditionFailedErrorDetails(
            new BetaWorkLeaseState()
            {
                LastHeartbeat = "last_heartbeat",
                LeaseExtended = true,
                State = BetaWorkLeaseStateState.Queued,
                TtlSeconds = 0,
            }
        );
        value.Validate();
    }

    [Fact]
    public void BetaInvalidMetadataValidationWorks()
    {
        ErrorDetails value = new BetaInvalidMetadataErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaAuthorizationCheckUnavailableValidationWorks()
    {
        ErrorDetails value = new BetaAuthorizationCheckUnavailableErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaEligibilityListNotFoundValidationWorks()
    {
        ErrorDetails value = new BetaEligibilityListNotFoundErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaEligibilityListFileRetiredValidationWorks()
    {
        ErrorDetails value = new BetaEligibilityListFileRetiredErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaGrantRequiredValidationWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaGrantRequiredErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaOrganizationNotEligibleValidationWorks()
    {
        ErrorDetails value = new BetaOrganizationNotEligibleErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaProviderNotAllowedValidationWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaProviderNotAllowedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaUnsupportedRegionValidationWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaUnsupportedRegionErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaStorageAlreadyRegisteredValidationWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageAlreadyRegisteredErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaInvalidStorageArnValidationWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaInvalidStorageArnErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaExternalStorageInUseValidationWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaExternalStorageInUseErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaExternalStorageInWorkspacePolicyValidationWorks()
    {
        ErrorDetails value =
            new ExternalStorage::BetaExternalStorageInWorkspacePolicyErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaStorageVerificationFailedValidationWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageVerificationFailedErrorDetails()
        {
            FailedChecks =
            [
                new()
                {
                    Check = ExternalStorage::Check.AlreadyRegistered,
                    Message = "message",
                    Role = ExternalStorage::Role.Ingest,
                },
            ],
            Field = "inference_data_privacy.safeguards_storage",
        };
        value.Validate();
    }

    [Fact]
    public void BetaExternalKeyNotFoundValidationWorks()
    {
        ErrorDetails value = new BetaExternalKeyNotFoundErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaExternalKeyProviderMismatchValidationWorks()
    {
        ErrorDetails value = new BetaExternalKeyProviderMismatchErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaGcpProjectNotVerifiedValidationWorks()
    {
        ErrorDetails value = new BetaGcpProjectNotVerifiedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaRegionNotSupportedValidationWorks()
    {
        ErrorDetails value = new BetaRegionNotSupportedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaStorageNotApprovedValidationWorks()
    {
        ErrorDetails value = new BetaStorageNotApprovedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaGcpProjectControlledByAnotherOrganizationValidationWorks()
    {
        ErrorDetails value = new BetaGcpProjectControlledByAnotherOrganizationErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaStorageInUseValidationWorks()
    {
        ErrorDetails value = new BetaStorageInUseErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaCannotSignOutPrimaryOwnerValidationWorks()
    {
        ErrorDetails value = new BetaCannotSignOutPrimaryOwnerErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaCannotSignOutSelfValidationWorks()
    {
        ErrorDetails value = new BetaCannotSignOutSelfErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaOrganizationNotEnrolledInBetaValidationWorks()
    {
        ErrorDetails value = new BetaOrganizationNotEnrolledInBetaErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaCannotSignOutManagedMemberValidationWorks()
    {
        ErrorDetails value = new BetaCannotSignOutManagedMemberErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaCannotSignOutMembershipAdminValidationWorks()
    {
        ErrorDetails value = new BetaCannotSignOutMembershipAdminErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaCannotSignOutOwnerValidationWorks()
    {
        ErrorDetails value = new BetaCannotSignOutOwnerErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaCannotSignOutPrivilegedMemberValidationWorks()
    {
        ErrorDetails value = new BetaCannotSignOutPrivilegedMemberErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaApprovalRequiredValidationWorks()
    {
        ErrorDetails value = new BetaApprovalRequiredErrorDetails(
            "inference_data_privacy.human_review"
        );
        value.Validate();
    }

    [Fact]
    public void BetaExternalStorageNotAvailableValidationWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaExternalStorageNotAvailableErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaHumanReviewNotAvailableValidationWorks()
    {
        ErrorDetails value = new BetaHumanReviewNotAvailableErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaHumanReviewOnWithExternalStorageValidationWorks()
    {
        ErrorDetails value = new BetaHumanReviewOnWithExternalStorageErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaStorageCapacityReachedValidationWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageCapacityReachedErrorDetails(
            "inference_data_privacy.safeguards_storage"
        );
        value.Validate();
    }

    [Fact]
    public void BetaStorageNotAttachableValidationWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageNotAttachableErrorDetails(
            "inference_data_privacy.safeguards_storage"
        );
        value.Validate();
    }

    [Fact]
    public void BetaTranscriptsStorageRequiredValidationWorks()
    {
        ErrorDetails value = new BetaTranscriptsStorageRequiredErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaStorageAttachLimitReachedValidationWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageAttachLimitReachedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaStorageProfileStillRequiredValidationWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageProfileStillRequiredErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaStorageChangedConcurrentlyValidationWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageChangedConcurrentlyErrorDetails(
            "inference_data_privacy.safeguards_storage"
        );
        value.Validate();
    }

    [Fact]
    public void BetaWorkspaceChangedConcurrentlyValidationWorks()
    {
        ErrorDetails value = new BetaWorkspaceChangedConcurrentlyErrorDetails(
            BetaWorkspaceChangedConcurrentlyField.InferenceDataPrivacyHumanReview
        );
        value.Validate();
    }

    [Fact]
    public void BetaIPNotInAllowedRangeValidationWorks()
    {
        ErrorDetails value = new BetaIPNotInAllowedRangeErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaIPAllowlistCannotRemoveLastRangeValidationWorks()
    {
        ErrorDetails value = new BetaIPAllowlistCannotRemoveLastRangeErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaIPAllowlistDuplicateRangeValidationWorks()
    {
        ErrorDetails value = new BetaIPAllowlistDuplicateRangeErrorDetails("ip_range");
        value.Validate();
    }

    [Fact]
    public void BetaIPAllowlistRangeTooBroadValidationWorks()
    {
        ErrorDetails value = new BetaIPAllowlistRangeTooBroadErrorDetails()
        {
            IPRange = "ip_range",
            MinPrefixLength = 0,
        };
        value.Validate();
    }

    [Fact]
    public void BetaIPAllowlistTooManyChangesValidationWorks()
    {
        ErrorDetails value = new BetaIPAllowlistTooManyChangesErrorDetails()
        {
            Added = 0,
            MaxChanges = 0,
            Removed = 0,
        };
        value.Validate();
    }

    [Fact]
    public void BetaIPAllowlistTooManyRangesValidationWorks()
    {
        ErrorDetails value = new BetaIPAllowlistTooManyRangesErrorDetails(0);
        value.Validate();
    }

    [Fact]
    public void BetaIPAllowlistWouldLockOutValidationWorks()
    {
        ErrorDetails value = new BetaIPAllowlistWouldLockOutErrorDetails("current_ip");
        value.Validate();
    }

    [Fact]
    public void BetaIPAllowlistChangesDisabledValidationWorks()
    {
        ErrorDetails value = new BetaIPAllowlistChangesDisabledErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaIPAllowlistBusyValidationWorks()
    {
        ErrorDetails value = new BetaIPAllowlistBusyErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaIPAllowlistVersionMismatchValidationWorks()
    {
        ErrorDetails value = new BetaIPAllowlistVersionMismatchErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaReportPageTooLargeValidationWorks()
    {
        ErrorDetails value = new BetaReportPageTooLargeErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaTooManyReportGroupsValidationWorks()
    {
        ErrorDetails value = new BetaTooManyReportGroupsErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaSpendLimitsAdminApiWritesNotEnabledValidationWorks()
    {
        ErrorDetails value = new BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaTooManyConnectorsValidationWorks()
    {
        ErrorDetails value = new BetaTooManyConnectorsErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaTooManyConnectorRequestsValidationWorks()
    {
        ErrorDetails value = new BetaTooManyConnectorRequestsErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaConnectorPreviouslyRemovedValidationWorks()
    {
        ErrorDetails value = new BetaConnectorPreviouslyRemovedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaConnectorRequestDeniedValidationWorks()
    {
        ErrorDetails value = new BetaConnectorRequestDeniedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaConnectorRequiresSetupValidationWorks()
    {
        ErrorDetails value = new BetaConnectorRequiresSetupErrorDetails(Setup.OAuthClient);
        value.Validate();
    }

    [Fact]
    public void BetaConnectorUnavailableValidationWorks()
    {
        ErrorDetails value = new BetaConnectorUnavailableErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaLegalAttestationRequiredValidationWorks()
    {
        ErrorDetails value = new BetaLegalAttestationRequiredErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaBlockNotRemovedValidationWorks()
    {
        ErrorDetails value = new BetaBlockNotRemovedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaConnectorRequestApprovedValidationWorks()
    {
        ErrorDetails value = new BetaConnectorRequestApprovedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaBlockNotRecordedValidationWorks()
    {
        ErrorDetails value = new BetaBlockNotRecordedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaTagKeyNotListValidationWorks()
    {
        ErrorDetails value = new BetaTagKeyNotListErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaInvalidTagValueValidationWorks()
    {
        ErrorDetails value = new BetaInvalidTagValueErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaTagKeyArchivedValidationWorks()
    {
        ErrorDetails value = new BetaTagKeyArchivedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaTooManyListedTagValuesValidationWorks()
    {
        ErrorDetails value = new BetaTooManyListedTagValuesErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaTagValueArchivedValidationWorks()
    {
        ErrorDetails value = new BetaTagValueArchivedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaTagValueNotOnListValidationWorks()
    {
        ErrorDetails value = new BetaTagValueNotOnListErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaTooManyUnlistedTagValuesValidationWorks()
    {
        ErrorDetails value = new BetaTooManyUnlistedTagValuesErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaUnknownTagKeyValidationWorks()
    {
        ErrorDetails value = new BetaUnknownTagKeyErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaRequestBodyTimeoutValidationWorks()
    {
        ErrorDetails value = new BetaRequestBodyTimeoutErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaSettingsDocumentLimitExceededValidationWorks()
    {
        ErrorDetails value = new BetaSettingsDocumentLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaSettingsHistoryLimitExceededValidationWorks()
    {
        ErrorDetails value = new BetaSettingsHistoryLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaCmekFeatureUnsupportedValidationWorks()
    {
        ErrorDetails value = new BetaCmekFeatureUnsupportedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaRbacGroupManagedSettingsNotFoundValidationWorks()
    {
        ErrorDetails value = new BetaRbacGroupManagedSettingsNotFoundErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaRbacGroupOrderLimitExceededValidationWorks()
    {
        ErrorDetails value = new BetaRbacGroupOrderLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaRbacGroupNotFoundValidationWorks()
    {
        ErrorDetails value = new BetaRbacGroupNotFoundErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaSlackChannelSetUpSettingsRefusedValidationWorks()
    {
        ErrorDetails value = new BetaSlackChannelSetUpSettingsRefusedErrorDetails(
            "slack_channel_id"
        );
        value.Validate();
    }

    [Fact]
    public void BetaApiKeyScopeMissingValidationWorks()
    {
        ErrorDetails value = new BetaApiKeyScopeMissingErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaClaudeTagWritesNotEnabledValidationWorks()
    {
        ErrorDetails value = new BetaClaudeTagWritesNotEnabledErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaComplianceConfigurationRestrictedValidationWorks()
    {
        ErrorDetails value = new BetaComplianceConfigurationRestrictedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaOrganizationLevelScopedApiKeyRequiredValidationWorks()
    {
        ErrorDetails value = new BetaOrganizationLevelScopedApiKeyRequiredErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaEnvironmentNotFoundValidationWorks()
    {
        ErrorDetails value = new BetaEnvironmentNotFoundErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaSlackChannelSetUpEnvironmentNotFoundValidationWorks()
    {
        ErrorDetails value = new BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails(
            "slack_channel_id"
        );
        value.Validate();
    }

    [Fact]
    public void BetaSlackChannelSetUpSettingsConflictValidationWorks()
    {
        ErrorDetails value = new BetaSlackChannelSetUpSettingsConflictErrorDetails(
            "slack_channel_id"
        );
        value.Validate();
    }

    [Fact]
    public void BetaBundleLimitExceededValidationWorks()
    {
        ErrorDetails value = new BetaBundleLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaCmekNotRuledOutValidationWorks()
    {
        ErrorDetails value = new BetaCmekNotRuledOutErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaCmekOperationUnsupportedValidationWorks()
    {
        ErrorDetails value = new BetaCmekOperationUnsupportedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaRemoteSessionsNotEnabledValidationWorks()
    {
        ErrorDetails value = new BetaRemoteSessionsNotEnabledErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaBundleAttachmentNotSupportedValidationWorks()
    {
        ErrorDetails value = new BetaBundleAttachmentNotSupportedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaBundleOnCallValidationWorks()
    {
        ErrorDetails value = new BetaBundleOnCallErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaPluginLimitExceededValidationWorks()
    {
        ErrorDetails value = new BetaPluginLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaPluginNotAvailableValidationWorks()
    {
        ErrorDetails value = new BetaPluginNotAvailableErrorDetails(["string"]);
        value.Validate();
    }

    [Fact]
    public void BetaRepositoryLimitExceededValidationWorks()
    {
        ErrorDetails value = new BetaRepositoryLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaRepositoryNotAvailableValidationWorks()
    {
        ErrorDetails value = new BetaRepositoryNotAvailableErrorDetails(["string"]);
        value.Validate();
    }

    [Fact]
    public void BetaRepositoryReadOnlyValidationWorks()
    {
        ErrorDetails value = new BetaRepositoryReadOnlyErrorDetails(["string"]);
        value.Validate();
    }

    [Fact]
    public void BetaRepositoryRenamedValidationWorks()
    {
        ErrorDetails value = new BetaRepositoryRenamedErrorDetails(
            new Dictionary<string, string>() { { "foo", "string" } }
        );
        value.Validate();
    }

    [Fact]
    public void BetaRepositoryWritableValidationWorks()
    {
        ErrorDetails value = new BetaRepositoryWritableErrorDetails(["string"]);
        value.Validate();
    }

    [Fact]
    public void BetaCredentialAuthRequiredValidationWorks()
    {
        ErrorDetails value = new BetaCredentialAuthRequiredErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaCredentialHostNotAllowedValidationWorks()
    {
        ErrorDetails value = new BetaCredentialHostNotAllowedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaCredentialHostRestrictedValidationWorks()
    {
        ErrorDetails value = new BetaCredentialHostRestrictedErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaCredentialLimitExceededValidationWorks()
    {
        ErrorDetails value = new BetaCredentialLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaCredentialAlreadyExistsValidationWorks()
    {
        ErrorDetails value = new BetaCredentialAlreadyExistsErrorDetails("credential_id");
        value.Validate();
    }

    [Fact]
    public void BetaCredentialHostInUseValidationWorks()
    {
        ErrorDetails value = new BetaCredentialHostInUseErrorDetails("credential_id");
        value.Validate();
    }

    [Fact]
    public void BetaCredentialReadOnlyValidationWorks()
    {
        ErrorDetails value = new BetaCredentialReadOnlyErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaClaudeTagCredentialsNotEnabledValidationWorks()
    {
        ErrorDetails value = new BetaClaudeTagCredentialsNotEnabledErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaDomainLimitExceededValidationWorks()
    {
        ErrorDetails value = new BetaDomainLimitExceededErrorDetails();
        value.Validate();
    }

    [Fact]
    public void BetaDomainAlreadyExistsValidationWorks()
    {
        ErrorDetails value = new BetaDomainAlreadyExistsErrorDetails("domain_id");
        value.Validate();
    }

    [Fact]
    public void BetaDomainReadOnlyValidationWorks()
    {
        ErrorDetails value = new BetaDomainReadOnlyErrorDetails();
        value.Validate();
    }

    [Fact]
    public void AvailableToolsLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new AvailableToolsLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ClaudeCodeKeyCreatorNotMemberSerializationRoundtripWorks()
    {
        ErrorDetails value = new ClaudeCodeKeyCreatorNotMemberErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ClaudeCodeVersionTooOldSerializationRoundtripWorks()
    {
        ErrorDetails value = new ClaudeCodeVersionTooOldErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CmekKeyDisabledSerializationRoundtripWorks()
    {
        ErrorDetails value = new CmekKeyDisabledErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CmekKeyNetworkBlockedSerializationRoundtripWorks()
    {
        ErrorDetails value = new CmekKeyNetworkBlockedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CmekNotApprovedSerializationRoundtripWorks()
    {
        ErrorDetails value = new CmekNotApprovedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CompactionBlockAmbiguousSerializationRoundtripWorks()
    {
        ErrorDetails value = new CompactionBlockAmbiguousErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CompactionBlockMisplacedSerializationRoundtripWorks()
    {
        ErrorDetails value = new CompactionBlockMisplacedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CompactionContentMismatchSerializationRoundtripWorks()
    {
        ErrorDetails value = new CompactionContentMismatchErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CompactionIncompleteTurnSerializationRoundtripWorks()
    {
        ErrorDetails value = new CompactionIncompleteTurnErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CompactionNothingToSummarizeSerializationRoundtripWorks()
    {
        ErrorDetails value = new CompactionNothingToSummarizeErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CompactionSignatureInvalidSerializationRoundtripWorks()
    {
        ErrorDetails value = new CompactionSignatureInvalidErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CompactionTooManyToolReferencesSerializationRoundtripWorks()
    {
        ErrorDetails value = new CompactionTooManyToolReferencesErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CompactionToolChangesMismatchSerializationRoundtripWorks()
    {
        ErrorDetails value = new CompactionToolChangesMismatchErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ImageDimensionsTooLargeSerializationRoundtripWorks()
    {
        ErrorDetails value = new ImageDimensionsTooLargeErrorDetails()
        {
            MaxSideLengthPixels = 0,
            Paths = ["string"],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InferenceGeoRequiredSerializationRoundtripWorks()
    {
        ErrorDetails value = new InferenceGeoRequiredErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MediaDownloadFailedSerializationRoundtripWorks()
    {
        ErrorDetails value = new MediaDownloadFailedErrorDetails(["string"]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MediaProcessingFailedSerializationRoundtripWorks()
    {
        ErrorDetails value = new MediaProcessingFailedErrorDetails(["string"]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void OrganizationOnHoldSerializationRoundtripWorks()
    {
        ErrorDetails value = new OrganizationOnHoldErrorDetails() { AppealUrl = "appeal_url" };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void OrganizationUrlFetchDisabledSerializationRoundtripWorks()
    {
        ErrorDetails value = new OrganizationUrlFetchDisabledErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RequestBodyEncodingInvalidSerializationRoundtripWorks()
    {
        ErrorDetails value = new RequestBodyEncodingInvalidErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RequestBodyEncodingUnsupportedSerializationRoundtripWorks()
    {
        ErrorDetails value = new RequestBodyEncodingUnsupportedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RequestJsonValuesLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new RequestJsonValuesLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ThreadAlreadyContinuedSerializationRoundtripWorks()
    {
        ErrorDetails value = new ThreadAlreadyContinuedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ThreadContinueInFlightSerializationRoundtripWorks()
    {
        ErrorDetails value = new ThreadContinueInFlightErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ThreadFingerprintMismatchSerializationRoundtripWorks()
    {
        ErrorDetails value = new ThreadFingerprintMismatchErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ThreadUnsupportedRequestSerializationRoundtripWorks()
    {
        ErrorDetails value = new ThreadUnsupportedRequestErrorDetails()
        {
            Unsupported = [ThreadUnsupportedFeatureName.CacheControl],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ToolNameConflictSerializationRoundtripWorks()
    {
        ErrorDetails value = new ToolNameConflictErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ToolReferenceUnresolvedSerializationRoundtripWorks()
    {
        ErrorDetails value = new ToolReferenceUnresolvedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserProfileRequiredSerializationRoundtripWorks()
    {
        ErrorDetails value = new UserProfileRequiredErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void LinkedOrganizationBillingUnavailableSerializationRoundtripWorks()
    {
        ErrorDetails value = new LinkedOrganizationBillingUnavailableErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void LinkedOrganizationSpendLimitReachedSerializationRoundtripWorks()
    {
        ErrorDetails value = new LinkedOrganizationSpendLimitReachedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void LinkedBillingRequiredSerializationRoundtripWorks()
    {
        ErrorDetails value = new LinkedBillingRequiredErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void OrganizationMediaUrlsDisabledSerializationRoundtripWorks()
    {
        ErrorDetails value = new OrganizationMediaUrlsDisabledErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserProfileBillingNotAuthorizedSerializationRoundtripWorks()
    {
        ErrorDetails value = new UserProfileBillingNotAuthorizedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserProfileNotBillableSerializationRoundtripWorks()
    {
        ErrorDetails value = new UserProfileNotBillableErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ThreadNotFoundSerializationRoundtripWorks()
    {
        ErrorDetails value = new ThreadNotFoundErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SkillReadBlockedUndecryptableSerializationRoundtripWorks()
    {
        ErrorDetails value = new SkillReadBlockedUndecryptableErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RequestBodyTooLargeAfterDecodingSerializationRoundtripWorks()
    {
        ErrorDetails value = new RequestBodyTooLargeAfterDecodingErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ContractSpendLimitReachedSerializationRoundtripWorks()
    {
        ErrorDetails value = new ContractSpendLimitReachedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EnforcedSpendLimitReachedSerializationRoundtripWorks()
    {
        ErrorDetails value = new EnforcedSpendLimitReachedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RampLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new RampLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SchemaCompilationRateLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new SchemaCompilationRateLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CmekKeyUnreachableSerializationRoundtripWorks()
    {
        ErrorDetails value = new CmekKeyUnreachableErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StorageNotReadySerializationRoundtripWorks()
    {
        ErrorDetails value = new StorageNotReadyErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CompactionUnavailableSerializationRoundtripWorks()
    {
        ErrorDetails value = new CompactionUnavailableErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DocumentTextLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new DocumentTextLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WorkspaceHumanReviewDisabledSerializationRoundtripWorks()
    {
        ErrorDetails value = new WorkspaceHumanReviewDisabledErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StorageQuotaExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new StorageQuotaExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void FileNotDownloadableSerializationRoundtripWorks()
    {
        ErrorDetails value = new FileNotDownloadableErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void FileExpiredSerializationRoundtripWorks()
    {
        ErrorDetails value = new FileExpiredErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CmekContextUnavailableSerializationRoundtripWorks()
    {
        ErrorDetails value = new CmekContextUnavailableErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void OrgApiKeyLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new OrgApiKeyLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WorkspaceApiKeyLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new WorkspaceApiKeyLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ApiKeyRequesterUnconfirmedSerializationRoundtripWorks()
    {
        ErrorDetails value = new ApiKeyRequesterUnconfirmedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SandboxEgressRestrictedSerializationRoundtripWorks()
    {
        ErrorDetails value = new SandboxEgressRestrictedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserProfileNotFoundSerializationRoundtripWorks()
    {
        ErrorDetails value = new UserProfileNotFoundErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ExternalKeyInWorkspacePolicySerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalKeyInWorkspacePolicyErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AlreadyMemberSerializationRoundtripWorks()
    {
        ErrorDetails value = new AlreadyMemberErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CannotInviteEmailsWithUnverifiedDomainsSerializationRoundtripWorks()
    {
        ErrorDetails value = new CannotInviteEmailsWithUnverifiedDomainsErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EmailDomainNotAllowedSerializationRoundtripWorks()
    {
        ErrorDetails value = new EmailDomainNotAllowedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InviteAlreadyExistsSerializationRoundtripWorks()
    {
        ErrorDetails value = new InviteAlreadyExistsErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void OrgMemberLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new OrgMemberLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RbacGroupGrantsOwnerAccessSerializationRoundtripWorks()
    {
        ErrorDetails value = new RbacGroupGrantsOwnerAccessErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RbacGroupOwnerAccessUnconfirmedSerializationRoundtripWorks()
    {
        ErrorDetails value = new RbacGroupOwnerAccessUnconfirmedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CannotRemoveLastMemberSerializationRoundtripWorks()
    {
        ErrorDetails value = new CannotRemoveLastMemberErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ConcurrentMembershipChangeSerializationRoundtripWorks()
    {
        ErrorDetails value = new ConcurrentMembershipChangeErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ExternalKeyValidationFailedSerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalKeyValidationFailedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ExternalKeyValidationTimedOutSerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalKeyValidationTimedOutErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void KeyProfileMismatchSerializationRoundtripWorks()
    {
        ErrorDetails value = new KeyProfileMismatchErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WorkspacePolicyViolationSerializationRoundtripWorks()
    {
        ErrorDetails value = new WorkspacePolicyViolationErrorDetails(
            WorkspacePolicyField.ExternalKeyID
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ExternalKeyChangedSerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalKeyChangedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WorkspaceCreatedIncompleteSerializationRoundtripWorks()
    {
        ErrorDetails value = new WorkspaceCreatedIncompleteErrorDetails(
            "wrkspc_01AbCdEfGhJkLmNpQrStUvWx"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BaaConfirmationRequiredSerializationRoundtripWorks()
    {
        ErrorDetails value = new BaaConfirmationRequiredErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StorageProfileMismatchSerializationRoundtripWorks()
    {
        ErrorDetails value = new StorageProfileMismatchErrorDetails("field");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserProfileClearedSerializationRoundtripWorks()
    {
        ErrorDetails value = new UserProfileClearedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ChangeOutcomeUnknownSerializationRoundtripWorks()
    {
        ErrorDetails value = new ChangeOutcomeUnknownErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StorageAttachedDuringArchiveSerializationRoundtripWorks()
    {
        ErrorDetails value = new StorageAttachedDuringArchiveErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WorkspaceMemberLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new WorkspaceMemberLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ComplianceApiInUseSerializationRoundtripWorks()
    {
        ErrorDetails value = new ComplianceApiInUseErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void OrganizationTypeNotSupportedSerializationRoundtripWorks()
    {
        ErrorDetails value = new OrganizationTypeNotSupportedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ParentOrganizationRequiredSerializationRoundtripWorks()
    {
        ErrorDetails value = new ParentOrganizationRequiredErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RbacRoleNotFoundSerializationRoundtripWorks()
    {
        ErrorDetails value = new RbacRoleNotFoundErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnsupportedCharsetSerializationRoundtripWorks()
    {
        ErrorDetails value = new UnsupportedCharsetErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PluginNameTakenSerializationRoundtripWorks()
    {
        ErrorDetails value = new PluginNameTakenErrorDetails() { PluginID = "plugin_id" };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SkillNameTakenSerializationRoundtripWorks()
    {
        ErrorDetails value = new SkillNameTakenErrorDetails("skill_name");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RegistrationPendingSerializationRoundtripWorks()
    {
        ErrorDetails value = new RegistrationPendingErrorDetails()
        {
            PluginID = "plugin_id",
            PluginVersionID = "plugin_version_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ScanFailedSerializationRoundtripWorks()
    {
        ErrorDetails value = new ScanFailedErrorDetails("plugin_version_id");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ScanPendingSerializationRoundtripWorks()
    {
        ErrorDetails value = new ScanPendingErrorDetails("plugin_version_id");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaMcpServerNameInvalidSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaMcpServerNameInvalidErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaResumptionRequestChangedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaResumptionRequestChangedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaResumptionTokenInvalidSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaResumptionTokenInvalidErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaResumptionTokenRequiredSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaResumptionTokenRequiredErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaResumptionTokenUnusableSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaResumptionTokenUnusableErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaOrganizationMcpServersDisabledSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaOrganizationMcpServersDisabledErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaResumptionTokenCheckUnavailableSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaResumptionTokenCheckUnavailableErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaEnvironmentCreateDisabledSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaEnvironmentCreateDisabledErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaEnvironmentArchivedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaEnvironmentArchivedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaInvalidConfigTypeChangeSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaInvalidConfigTypeChangeErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaEnvironmentUpdateDisabledSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaEnvironmentUpdateDisabledErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaHeartbeatPreconditionFailedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaHeartbeatPreconditionFailedErrorDetails(
            new BetaWorkLeaseState()
            {
                LastHeartbeat = "last_heartbeat",
                LeaseExtended = true,
                State = BetaWorkLeaseStateState.Queued,
                TtlSeconds = 0,
            }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaInvalidMetadataSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaInvalidMetadataErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaAuthorizationCheckUnavailableSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaAuthorizationCheckUnavailableErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaEligibilityListNotFoundSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaEligibilityListNotFoundErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaEligibilityListFileRetiredSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaEligibilityListFileRetiredErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaGrantRequiredSerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaGrantRequiredErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaOrganizationNotEligibleSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaOrganizationNotEligibleErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaProviderNotAllowedSerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaProviderNotAllowedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaUnsupportedRegionSerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaUnsupportedRegionErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaStorageAlreadyRegisteredSerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageAlreadyRegisteredErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaInvalidStorageArnSerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaInvalidStorageArnErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaExternalStorageInUseSerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaExternalStorageInUseErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaExternalStorageInWorkspacePolicySerializationRoundtripWorks()
    {
        ErrorDetails value =
            new ExternalStorage::BetaExternalStorageInWorkspacePolicyErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaStorageVerificationFailedSerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageVerificationFailedErrorDetails()
        {
            FailedChecks =
            [
                new()
                {
                    Check = ExternalStorage::Check.AlreadyRegistered,
                    Message = "message",
                    Role = ExternalStorage::Role.Ingest,
                },
            ],
            Field = "inference_data_privacy.safeguards_storage",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaExternalKeyNotFoundSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaExternalKeyNotFoundErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaExternalKeyProviderMismatchSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaExternalKeyProviderMismatchErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaGcpProjectNotVerifiedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaGcpProjectNotVerifiedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaRegionNotSupportedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaRegionNotSupportedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaStorageNotApprovedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaStorageNotApprovedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaGcpProjectControlledByAnotherOrganizationSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaGcpProjectControlledByAnotherOrganizationErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaStorageInUseSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaStorageInUseErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCannotSignOutPrimaryOwnerSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaCannotSignOutPrimaryOwnerErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCannotSignOutSelfSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaCannotSignOutSelfErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaOrganizationNotEnrolledInBetaSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaOrganizationNotEnrolledInBetaErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCannotSignOutManagedMemberSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaCannotSignOutManagedMemberErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCannotSignOutMembershipAdminSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaCannotSignOutMembershipAdminErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCannotSignOutOwnerSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaCannotSignOutOwnerErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCannotSignOutPrivilegedMemberSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaCannotSignOutPrivilegedMemberErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaApprovalRequiredSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaApprovalRequiredErrorDetails(
            "inference_data_privacy.human_review"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaExternalStorageNotAvailableSerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaExternalStorageNotAvailableErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaHumanReviewNotAvailableSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaHumanReviewNotAvailableErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaHumanReviewOnWithExternalStorageSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaHumanReviewOnWithExternalStorageErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaStorageCapacityReachedSerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageCapacityReachedErrorDetails(
            "inference_data_privacy.safeguards_storage"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaStorageNotAttachableSerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageNotAttachableErrorDetails(
            "inference_data_privacy.safeguards_storage"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTranscriptsStorageRequiredSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaTranscriptsStorageRequiredErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaStorageAttachLimitReachedSerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageAttachLimitReachedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaStorageProfileStillRequiredSerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageProfileStillRequiredErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaStorageChangedConcurrentlySerializationRoundtripWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageChangedConcurrentlyErrorDetails(
            "inference_data_privacy.safeguards_storage"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaWorkspaceChangedConcurrentlySerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaWorkspaceChangedConcurrentlyErrorDetails(
            BetaWorkspaceChangedConcurrentlyField.InferenceDataPrivacyHumanReview
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaIPNotInAllowedRangeSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaIPNotInAllowedRangeErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaIPAllowlistCannotRemoveLastRangeSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaIPAllowlistCannotRemoveLastRangeErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaIPAllowlistDuplicateRangeSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaIPAllowlistDuplicateRangeErrorDetails("ip_range");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaIPAllowlistRangeTooBroadSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaIPAllowlistRangeTooBroadErrorDetails()
        {
            IPRange = "ip_range",
            MinPrefixLength = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaIPAllowlistTooManyChangesSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaIPAllowlistTooManyChangesErrorDetails()
        {
            Added = 0,
            MaxChanges = 0,
            Removed = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaIPAllowlistTooManyRangesSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaIPAllowlistTooManyRangesErrorDetails(0);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaIPAllowlistWouldLockOutSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaIPAllowlistWouldLockOutErrorDetails("current_ip");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaIPAllowlistChangesDisabledSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaIPAllowlistChangesDisabledErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaIPAllowlistBusySerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaIPAllowlistBusyErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaIPAllowlistVersionMismatchSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaIPAllowlistVersionMismatchErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaReportPageTooLargeSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaReportPageTooLargeErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTooManyReportGroupsSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaTooManyReportGroupsErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaSpendLimitsAdminApiWritesNotEnabledSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTooManyConnectorsSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaTooManyConnectorsErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTooManyConnectorRequestsSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaTooManyConnectorRequestsErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaConnectorPreviouslyRemovedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaConnectorPreviouslyRemovedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaConnectorRequestDeniedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaConnectorRequestDeniedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaConnectorRequiresSetupSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaConnectorRequiresSetupErrorDetails(Setup.OAuthClient);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaConnectorUnavailableSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaConnectorUnavailableErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaLegalAttestationRequiredSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaLegalAttestationRequiredErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaBlockNotRemovedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaBlockNotRemovedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaConnectorRequestApprovedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaConnectorRequestApprovedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaBlockNotRecordedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaBlockNotRecordedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTagKeyNotListSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaTagKeyNotListErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaInvalidTagValueSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaInvalidTagValueErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTagKeyArchivedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaTagKeyArchivedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTooManyListedTagValuesSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaTooManyListedTagValuesErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTagValueArchivedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaTagValueArchivedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTagValueNotOnListSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaTagValueNotOnListErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaTooManyUnlistedTagValuesSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaTooManyUnlistedTagValuesErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaUnknownTagKeySerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaUnknownTagKeyErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaRequestBodyTimeoutSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaRequestBodyTimeoutErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaSettingsDocumentLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaSettingsDocumentLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaSettingsHistoryLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaSettingsHistoryLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCmekFeatureUnsupportedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaCmekFeatureUnsupportedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaRbacGroupManagedSettingsNotFoundSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaRbacGroupManagedSettingsNotFoundErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaRbacGroupOrderLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaRbacGroupOrderLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaRbacGroupNotFoundSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaRbacGroupNotFoundErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaSlackChannelSetUpSettingsRefusedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaSlackChannelSetUpSettingsRefusedErrorDetails(
            "slack_channel_id"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaApiKeyScopeMissingSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaApiKeyScopeMissingErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaClaudeTagWritesNotEnabledSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaClaudeTagWritesNotEnabledErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaComplianceConfigurationRestrictedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaComplianceConfigurationRestrictedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaOrganizationLevelScopedApiKeyRequiredSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaOrganizationLevelScopedApiKeyRequiredErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaEnvironmentNotFoundSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaEnvironmentNotFoundErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaSlackChannelSetUpEnvironmentNotFoundSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails(
            "slack_channel_id"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaSlackChannelSetUpSettingsConflictSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaSlackChannelSetUpSettingsConflictErrorDetails(
            "slack_channel_id"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaBundleLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaBundleLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCmekNotRuledOutSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaCmekNotRuledOutErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCmekOperationUnsupportedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaCmekOperationUnsupportedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaRemoteSessionsNotEnabledSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaRemoteSessionsNotEnabledErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaBundleAttachmentNotSupportedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaBundleAttachmentNotSupportedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaBundleOnCallSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaBundleOnCallErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaPluginLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaPluginLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaPluginNotAvailableSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaPluginNotAvailableErrorDetails(["string"]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaRepositoryLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaRepositoryLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaRepositoryNotAvailableSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaRepositoryNotAvailableErrorDetails(["string"]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaRepositoryReadOnlySerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaRepositoryReadOnlyErrorDetails(["string"]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaRepositoryRenamedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaRepositoryRenamedErrorDetails(
            new Dictionary<string, string>() { { "foo", "string" } }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaRepositoryWritableSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaRepositoryWritableErrorDetails(["string"]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCredentialAuthRequiredSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaCredentialAuthRequiredErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCredentialHostNotAllowedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaCredentialHostNotAllowedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCredentialHostRestrictedSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaCredentialHostRestrictedErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCredentialLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaCredentialLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCredentialAlreadyExistsSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaCredentialAlreadyExistsErrorDetails("credential_id");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCredentialHostInUseSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaCredentialHostInUseErrorDetails("credential_id");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaCredentialReadOnlySerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaCredentialReadOnlyErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaClaudeTagCredentialsNotEnabledSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaClaudeTagCredentialsNotEnabledErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaDomainLimitExceededSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaDomainLimitExceededErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaDomainAlreadyExistsSerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaDomainAlreadyExistsErrorDetails("domain_id");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BetaDomainReadOnlySerializationRoundtripWorks()
    {
        ErrorDetails value = new BetaDomainReadOnlyErrorDetails();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorDetails>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

#if NET
    [Fact]
    public void OrganizationOnHoldSerializationWithoutCopyWorks()
    {
        string text = new('a', 1_000_000);
        using var writer = new Utf8JsonWriter(Stream.Null);
        // Grows the writer's buffer, so that its growth isn't counted below.
        JsonSerializer.Serialize(
            writer,
            new ErrorDetails(
                new OrganizationOnHoldErrorDetails() { AppealUrl = "appeal_url" } with
                {
                    AppealUrl = text,
                }
            ),
            ModelBase.SerializerOptions
        );
        writer.Reset();
        ErrorDetails value = new(
            new OrganizationOnHoldErrorDetails() { AppealUrl = "appeal_url" } with
            {
                AppealUrl = text,
            }
        );
        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();

        JsonSerializer.Serialize(writer, value, ModelBase.SerializerOptions);

        Assert.InRange(
            GC.GetAllocatedBytesForCurrentThread() - allocatedBefore,
            0,
            text.Length - 1
        );
    }
#endif

    [Fact]
    public void AvailableToolsLimitExceededSerializationAfterDocumentDisposalWorks()
    {
        var document = JsonDocument.Parse("true");
        ErrorDetails value = new(
            AvailableToolsLimitExceededErrorDetails.FromRawUnchecked(
                new Dictionary<string, JsonElement> { { "property", document.RootElement } }
            ) with
            { }
        );
        string expected = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);

        document.Dispose();

        Assert.Equal(expected, JsonSerializer.Serialize(value, ModelBase.SerializerOptions));
    }

    [Fact]
    public void AvailableToolsLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new AvailableToolsLimitExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.AvailableToolsLimitExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void ClaudeCodeKeyCreatorNotMemberErrorCodeWorks()
    {
        ErrorDetails value = new ClaudeCodeKeyCreatorNotMemberErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ClaudeCodeKeyCreatorNotMember, value.ErrorCode.Value());
    }

    [Fact]
    public void ClaudeCodeVersionTooOldErrorCodeWorks()
    {
        ErrorDetails value = new ClaudeCodeVersionTooOldErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ClaudeCodeVersionTooOld, value.ErrorCode.Value());
    }

    [Fact]
    public void CmekKeyDisabledErrorCodeWorks()
    {
        ErrorDetails value = new CmekKeyDisabledErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CmekKeyDisabled, value.ErrorCode.Value());
    }

    [Fact]
    public void CmekKeyNetworkBlockedErrorCodeWorks()
    {
        ErrorDetails value = new CmekKeyNetworkBlockedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CmekKeyNetworkBlocked, value.ErrorCode.Value());
    }

    [Fact]
    public void CmekNotApprovedErrorCodeWorks()
    {
        ErrorDetails value = new CmekNotApprovedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CmekNotApproved, value.ErrorCode.Value());
    }

    [Fact]
    public void CompactionBlockAmbiguousErrorCodeWorks()
    {
        ErrorDetails value = new CompactionBlockAmbiguousErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CompactionBlockAmbiguous, value.ErrorCode.Value());
    }

    [Fact]
    public void CompactionBlockMisplacedErrorCodeWorks()
    {
        ErrorDetails value = new CompactionBlockMisplacedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CompactionBlockMisplaced, value.ErrorCode.Value());
    }

    [Fact]
    public void CompactionContentMismatchErrorCodeWorks()
    {
        ErrorDetails value = new CompactionContentMismatchErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CompactionContentMismatch, value.ErrorCode.Value());
    }

    [Fact]
    public void CompactionIncompleteTurnErrorCodeWorks()
    {
        ErrorDetails value = new CompactionIncompleteTurnErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CompactionIncompleteTurn, value.ErrorCode.Value());
    }

    [Fact]
    public void CompactionNothingToSummarizeErrorCodeWorks()
    {
        ErrorDetails value = new CompactionNothingToSummarizeErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CompactionNothingToSummarize, value.ErrorCode.Value());
    }

    [Fact]
    public void CompactionSignatureInvalidErrorCodeWorks()
    {
        ErrorDetails value = new CompactionSignatureInvalidErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CompactionSignatureInvalid, value.ErrorCode.Value());
    }

    [Fact]
    public void CompactionTooManyToolReferencesErrorCodeWorks()
    {
        ErrorDetails value = new CompactionTooManyToolReferencesErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.CompactionTooManyToolReferences,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void CompactionToolChangesMismatchErrorCodeWorks()
    {
        ErrorDetails value = new CompactionToolChangesMismatchErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CompactionToolChangesMismatch, value.ErrorCode.Value());
    }

    [Fact]
    public void ImageDimensionsTooLargeErrorCodeWorks()
    {
        ErrorDetails value = new ImageDimensionsTooLargeErrorDetails()
        {
            MaxSideLengthPixels = 0,
            Paths = ["string"],
        };
        Assert.Equal(ErrorDetailsErrorCode.ImageDimensionsTooLarge, value.ErrorCode.Value());
    }

    [Fact]
    public void InferenceGeoRequiredErrorCodeWorks()
    {
        ErrorDetails value = new InferenceGeoRequiredErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.InferenceGeoRequired, value.ErrorCode.Value());
    }

    [Fact]
    public void MediaDownloadFailedErrorCodeWorks()
    {
        ErrorDetails value = new MediaDownloadFailedErrorDetails(["string"]);
        Assert.Equal(ErrorDetailsErrorCode.MediaDownloadFailed, value.ErrorCode.Value());
    }

    [Fact]
    public void MediaProcessingFailedErrorCodeWorks()
    {
        ErrorDetails value = new MediaProcessingFailedErrorDetails(["string"]);
        Assert.Equal(ErrorDetailsErrorCode.MediaProcessingFailed, value.ErrorCode.Value());
    }

    [Fact]
    public void OrganizationOnHoldErrorCodeWorks()
    {
        ErrorDetails value = new OrganizationOnHoldErrorDetails() { AppealUrl = "appeal_url" };
        Assert.Equal(ErrorDetailsErrorCode.OrganizationOnHold, value.ErrorCode.Value());
    }

    [Fact]
    public void OrganizationUrlFetchDisabledErrorCodeWorks()
    {
        ErrorDetails value = new OrganizationUrlFetchDisabledErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.OrganizationUrlFetchDisabled, value.ErrorCode.Value());
    }

    [Fact]
    public void RequestBodyEncodingInvalidErrorCodeWorks()
    {
        ErrorDetails value = new RequestBodyEncodingInvalidErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.RequestBodyEncodingInvalid, value.ErrorCode.Value());
    }

    [Fact]
    public void RequestBodyEncodingUnsupportedErrorCodeWorks()
    {
        ErrorDetails value = new RequestBodyEncodingUnsupportedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.RequestBodyEncodingUnsupported, value.ErrorCode.Value());
    }

    [Fact]
    public void RequestJsonValuesLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new RequestJsonValuesLimitExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.RequestJsonValuesLimitExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void ThreadAlreadyContinuedErrorCodeWorks()
    {
        ErrorDetails value = new ThreadAlreadyContinuedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ThreadAlreadyContinued, value.ErrorCode.Value());
    }

    [Fact]
    public void ThreadContinueInFlightErrorCodeWorks()
    {
        ErrorDetails value = new ThreadContinueInFlightErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ThreadContinueInFlight, value.ErrorCode.Value());
    }

    [Fact]
    public void ThreadFingerprintMismatchErrorCodeWorks()
    {
        ErrorDetails value = new ThreadFingerprintMismatchErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ThreadFingerprintMismatch, value.ErrorCode.Value());
    }

    [Fact]
    public void ThreadUnsupportedRequestErrorCodeWorks()
    {
        ErrorDetails value = new ThreadUnsupportedRequestErrorDetails()
        {
            Unsupported = [ThreadUnsupportedFeatureName.CacheControl],
        };
        Assert.Equal(ErrorDetailsErrorCode.ThreadUnsupportedRequest, value.ErrorCode.Value());
    }

    [Fact]
    public void ToolNameConflictErrorCodeWorks()
    {
        ErrorDetails value = new ToolNameConflictErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ToolNameConflict, value.ErrorCode.Value());
    }

    [Fact]
    public void ToolReferenceUnresolvedErrorCodeWorks()
    {
        ErrorDetails value = new ToolReferenceUnresolvedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ToolReferenceUnresolved, value.ErrorCode.Value());
    }

    [Fact]
    public void UserProfileRequiredErrorCodeWorks()
    {
        ErrorDetails value = new UserProfileRequiredErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.UserProfileRequired, value.ErrorCode.Value());
    }

    [Fact]
    public void LinkedOrganizationBillingUnavailableErrorCodeWorks()
    {
        ErrorDetails value = new LinkedOrganizationBillingUnavailableErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.LinkedOrganizationBillingUnavailable,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void LinkedOrganizationSpendLimitReachedErrorCodeWorks()
    {
        ErrorDetails value = new LinkedOrganizationSpendLimitReachedErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.LinkedOrganizationSpendLimitReached,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void LinkedBillingRequiredErrorCodeWorks()
    {
        ErrorDetails value = new LinkedBillingRequiredErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.LinkedBillingRequired, value.ErrorCode.Value());
    }

    [Fact]
    public void OrganizationMediaUrlsDisabledErrorCodeWorks()
    {
        ErrorDetails value = new OrganizationMediaUrlsDisabledErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.OrganizationMediaUrlsDisabled, value.ErrorCode.Value());
    }

    [Fact]
    public void UserProfileBillingNotAuthorizedErrorCodeWorks()
    {
        ErrorDetails value = new UserProfileBillingNotAuthorizedErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.UserProfileBillingNotAuthorized,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void UserProfileNotBillableErrorCodeWorks()
    {
        ErrorDetails value = new UserProfileNotBillableErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.UserProfileNotBillable, value.ErrorCode.Value());
    }

    [Fact]
    public void ThreadNotFoundErrorCodeWorks()
    {
        ErrorDetails value = new ThreadNotFoundErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ThreadNotFound, value.ErrorCode.Value());
    }

    [Fact]
    public void SkillReadBlockedUndecryptableErrorCodeWorks()
    {
        ErrorDetails value = new SkillReadBlockedUndecryptableErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.SkillReadBlockedUndecryptable, value.ErrorCode.Value());
    }

    [Fact]
    public void RequestBodyTooLargeAfterDecodingErrorCodeWorks()
    {
        ErrorDetails value = new RequestBodyTooLargeAfterDecodingErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.RequestBodyTooLargeAfterDecoding,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void ContractSpendLimitReachedErrorCodeWorks()
    {
        ErrorDetails value = new ContractSpendLimitReachedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ContractSpendLimitReached, value.ErrorCode.Value());
    }

    [Fact]
    public void EnforcedSpendLimitReachedErrorCodeWorks()
    {
        ErrorDetails value = new EnforcedSpendLimitReachedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.EnforcedSpendLimitReached, value.ErrorCode.Value());
    }

    [Fact]
    public void RampLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new RampLimitExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.RampLimitExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void SchemaCompilationRateLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new SchemaCompilationRateLimitExceededErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.SchemaCompilationRateLimitExceeded,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void CmekKeyUnreachableErrorCodeWorks()
    {
        ErrorDetails value = new CmekKeyUnreachableErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CmekKeyUnreachable, value.ErrorCode.Value());
    }

    [Fact]
    public void StorageNotReadyErrorCodeWorks()
    {
        ErrorDetails value = new StorageNotReadyErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.StorageNotReady, value.ErrorCode.Value());
    }

    [Fact]
    public void CompactionUnavailableErrorCodeWorks()
    {
        ErrorDetails value = new CompactionUnavailableErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CompactionUnavailable, value.ErrorCode.Value());
    }

    [Fact]
    public void DocumentTextLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new DocumentTextLimitExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.DocumentTextLimitExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void WorkspaceHumanReviewDisabledErrorCodeWorks()
    {
        ErrorDetails value = new WorkspaceHumanReviewDisabledErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.WorkspaceHumanReviewDisabled, value.ErrorCode.Value());
    }

    [Fact]
    public void StorageQuotaExceededErrorCodeWorks()
    {
        ErrorDetails value = new StorageQuotaExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.StorageQuotaExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void FileNotDownloadableErrorCodeWorks()
    {
        ErrorDetails value = new FileNotDownloadableErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.FileNotDownloadable, value.ErrorCode.Value());
    }

    [Fact]
    public void FileExpiredErrorCodeWorks()
    {
        ErrorDetails value = new FileExpiredErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.FileExpired, value.ErrorCode.Value());
    }

    [Fact]
    public void CmekContextUnavailableErrorCodeWorks()
    {
        ErrorDetails value = new CmekContextUnavailableErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CmekContextUnavailable, value.ErrorCode.Value());
    }

    [Fact]
    public void OrgApiKeyLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new OrgApiKeyLimitExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.OrgApiKeyLimitExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void WorkspaceApiKeyLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new WorkspaceApiKeyLimitExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.WorkspaceApiKeyLimitExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void ApiKeyRequesterUnconfirmedErrorCodeWorks()
    {
        ErrorDetails value = new ApiKeyRequesterUnconfirmedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ApiKeyRequesterUnconfirmed, value.ErrorCode.Value());
    }

    [Fact]
    public void SandboxEgressRestrictedErrorCodeWorks()
    {
        ErrorDetails value = new SandboxEgressRestrictedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.SandboxEgressRestricted, value.ErrorCode.Value());
    }

    [Fact]
    public void UserProfileNotFoundErrorCodeWorks()
    {
        ErrorDetails value = new UserProfileNotFoundErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.UserProfileNotFound, value.ErrorCode.Value());
    }

    [Fact]
    public void ExternalKeyInWorkspacePolicyErrorCodeWorks()
    {
        ErrorDetails value = new ExternalKeyInWorkspacePolicyErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ExternalKeyInWorkspacePolicy, value.ErrorCode.Value());
    }

    [Fact]
    public void AlreadyMemberErrorCodeWorks()
    {
        ErrorDetails value = new AlreadyMemberErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.AlreadyMember, value.ErrorCode.Value());
    }

    [Fact]
    public void CannotInviteEmailsWithUnverifiedDomainsErrorCodeWorks()
    {
        ErrorDetails value = new CannotInviteEmailsWithUnverifiedDomainsErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.CannotInviteEmailsWithUnverifiedDomains,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void EmailDomainNotAllowedErrorCodeWorks()
    {
        ErrorDetails value = new EmailDomainNotAllowedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.EmailDomainNotAllowed, value.ErrorCode.Value());
    }

    [Fact]
    public void InviteAlreadyExistsErrorCodeWorks()
    {
        ErrorDetails value = new InviteAlreadyExistsErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.InviteAlreadyExists, value.ErrorCode.Value());
    }

    [Fact]
    public void OrgMemberLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new OrgMemberLimitExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.OrgMemberLimitExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void RbacGroupGrantsOwnerAccessErrorCodeWorks()
    {
        ErrorDetails value = new RbacGroupGrantsOwnerAccessErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.RbacGroupGrantsOwnerAccess, value.ErrorCode.Value());
    }

    [Fact]
    public void RbacGroupOwnerAccessUnconfirmedErrorCodeWorks()
    {
        ErrorDetails value = new RbacGroupOwnerAccessUnconfirmedErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.RbacGroupOwnerAccessUnconfirmed,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void CannotRemoveLastMemberErrorCodeWorks()
    {
        ErrorDetails value = new CannotRemoveLastMemberErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CannotRemoveLastMember, value.ErrorCode.Value());
    }

    [Fact]
    public void ConcurrentMembershipChangeErrorCodeWorks()
    {
        ErrorDetails value = new ConcurrentMembershipChangeErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ConcurrentMembershipChange, value.ErrorCode.Value());
    }

    [Fact]
    public void ExternalKeyValidationFailedErrorCodeWorks()
    {
        ErrorDetails value = new ExternalKeyValidationFailedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ExternalKeyValidationFailed, value.ErrorCode.Value());
    }

    [Fact]
    public void ExternalKeyValidationTimedOutErrorCodeWorks()
    {
        ErrorDetails value = new ExternalKeyValidationTimedOutErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ExternalKeyValidationTimedOut, value.ErrorCode.Value());
    }

    [Fact]
    public void KeyProfileMismatchErrorCodeWorks()
    {
        ErrorDetails value = new KeyProfileMismatchErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.KeyProfileMismatch, value.ErrorCode.Value());
    }

    [Fact]
    public void WorkspacePolicyViolationErrorCodeWorks()
    {
        ErrorDetails value = new WorkspacePolicyViolationErrorDetails(
            WorkspacePolicyField.ExternalKeyID
        );
        Assert.Equal(ErrorDetailsErrorCode.WorkspacePolicyViolation, value.ErrorCode.Value());
    }

    [Fact]
    public void ExternalKeyChangedErrorCodeWorks()
    {
        ErrorDetails value = new ExternalKeyChangedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ExternalKeyChanged, value.ErrorCode.Value());
    }

    [Fact]
    public void WorkspaceCreatedIncompleteErrorCodeWorks()
    {
        ErrorDetails value = new WorkspaceCreatedIncompleteErrorDetails(
            "wrkspc_01AbCdEfGhJkLmNpQrStUvWx"
        );
        Assert.Equal(ErrorDetailsErrorCode.WorkspaceCreatedIncomplete, value.ErrorCode.Value());
    }

    [Fact]
    public void BaaConfirmationRequiredErrorCodeWorks()
    {
        ErrorDetails value = new BaaConfirmationRequiredErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.BaaConfirmationRequired, value.ErrorCode.Value());
    }

    [Fact]
    public void StorageProfileMismatchErrorCodeWorks()
    {
        ErrorDetails value = new StorageProfileMismatchErrorDetails("field");
        Assert.Equal(ErrorDetailsErrorCode.StorageProfileMismatch, value.ErrorCode.Value());
    }

    [Fact]
    public void UserProfileClearedErrorCodeWorks()
    {
        ErrorDetails value = new UserProfileClearedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.UserProfileCleared, value.ErrorCode.Value());
    }

    [Fact]
    public void ChangeOutcomeUnknownErrorCodeWorks()
    {
        ErrorDetails value = new ChangeOutcomeUnknownErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ChangeOutcomeUnknown, value.ErrorCode.Value());
    }

    [Fact]
    public void StorageAttachedDuringArchiveErrorCodeWorks()
    {
        ErrorDetails value = new StorageAttachedDuringArchiveErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.StorageAttachedDuringArchive, value.ErrorCode.Value());
    }

    [Fact]
    public void WorkspaceMemberLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new WorkspaceMemberLimitExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.WorkspaceMemberLimitExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void ComplianceApiInUseErrorCodeWorks()
    {
        ErrorDetails value = new ComplianceApiInUseErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ComplianceApiInUse, value.ErrorCode.Value());
    }

    [Fact]
    public void OrganizationTypeNotSupportedErrorCodeWorks()
    {
        ErrorDetails value = new OrganizationTypeNotSupportedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.OrganizationTypeNotSupported, value.ErrorCode.Value());
    }

    [Fact]
    public void ParentOrganizationRequiredErrorCodeWorks()
    {
        ErrorDetails value = new ParentOrganizationRequiredErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ParentOrganizationRequired, value.ErrorCode.Value());
    }

    [Fact]
    public void RbacRoleNotFoundErrorCodeWorks()
    {
        ErrorDetails value = new RbacRoleNotFoundErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.RbacRoleNotFound, value.ErrorCode.Value());
    }

    [Fact]
    public void UnsupportedCharsetErrorCodeWorks()
    {
        ErrorDetails value = new UnsupportedCharsetErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.UnsupportedCharset, value.ErrorCode.Value());
    }

    [Fact]
    public void PluginNameTakenErrorCodeWorks()
    {
        ErrorDetails value = new PluginNameTakenErrorDetails() { PluginID = "plugin_id" };
        Assert.Equal(ErrorDetailsErrorCode.PluginNameTaken, value.ErrorCode.Value());
    }

    [Fact]
    public void SkillNameTakenErrorCodeWorks()
    {
        ErrorDetails value = new SkillNameTakenErrorDetails("skill_name");
        Assert.Equal(ErrorDetailsErrorCode.SkillNameTaken, value.ErrorCode.Value());
    }

    [Fact]
    public void RegistrationPendingErrorCodeWorks()
    {
        ErrorDetails value = new RegistrationPendingErrorDetails()
        {
            PluginID = "plugin_id",
            PluginVersionID = "plugin_version_id",
        };
        Assert.Equal(ErrorDetailsErrorCode.RegistrationPending, value.ErrorCode.Value());
    }

    [Fact]
    public void ScanFailedErrorCodeWorks()
    {
        ErrorDetails value = new ScanFailedErrorDetails("plugin_version_id");
        Assert.Equal(ErrorDetailsErrorCode.ScanFailed, value.ErrorCode.Value());
    }

    [Fact]
    public void ScanPendingErrorCodeWorks()
    {
        ErrorDetails value = new ScanPendingErrorDetails("plugin_version_id");
        Assert.Equal(ErrorDetailsErrorCode.ScanPending, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaMcpServerNameInvalidErrorCodeWorks()
    {
        ErrorDetails value = new BetaMcpServerNameInvalidErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.McpServerNameInvalid, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaResumptionRequestChangedErrorCodeWorks()
    {
        ErrorDetails value = new BetaResumptionRequestChangedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ResumptionRequestChanged, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaResumptionTokenInvalidErrorCodeWorks()
    {
        ErrorDetails value = new BetaResumptionTokenInvalidErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ResumptionTokenInvalid, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaResumptionTokenRequiredErrorCodeWorks()
    {
        ErrorDetails value = new BetaResumptionTokenRequiredErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ResumptionTokenRequired, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaResumptionTokenUnusableErrorCodeWorks()
    {
        ErrorDetails value = new BetaResumptionTokenUnusableErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ResumptionTokenUnusable, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaOrganizationMcpServersDisabledErrorCodeWorks()
    {
        ErrorDetails value = new BetaOrganizationMcpServersDisabledErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.OrganizationMcpServersDisabled, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaResumptionTokenCheckUnavailableErrorCodeWorks()
    {
        ErrorDetails value = new BetaResumptionTokenCheckUnavailableErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.ResumptionTokenCheckUnavailable,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void BetaEnvironmentCreateDisabledErrorCodeWorks()
    {
        ErrorDetails value = new BetaEnvironmentCreateDisabledErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.EnvironmentCreateDisabled, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaEnvironmentArchivedErrorCodeWorks()
    {
        ErrorDetails value = new BetaEnvironmentArchivedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.EnvironmentArchived, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaInvalidConfigTypeChangeErrorCodeWorks()
    {
        ErrorDetails value = new BetaInvalidConfigTypeChangeErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.InvalidConfigTypeChange, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaEnvironmentUpdateDisabledErrorCodeWorks()
    {
        ErrorDetails value = new BetaEnvironmentUpdateDisabledErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.EnvironmentUpdateDisabled, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaHeartbeatPreconditionFailedErrorCodeWorks()
    {
        ErrorDetails value = new BetaHeartbeatPreconditionFailedErrorDetails(
            new BetaWorkLeaseState()
            {
                LastHeartbeat = "last_heartbeat",
                LeaseExtended = true,
                State = BetaWorkLeaseStateState.Queued,
                TtlSeconds = 0,
            }
        );
        Assert.Equal(ErrorDetailsErrorCode.HeartbeatPreconditionFailed, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaInvalidMetadataErrorCodeWorks()
    {
        ErrorDetails value = new BetaInvalidMetadataErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.InvalidMetadata, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaAuthorizationCheckUnavailableErrorCodeWorks()
    {
        ErrorDetails value = new BetaAuthorizationCheckUnavailableErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.AuthorizationCheckUnavailable, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaEligibilityListNotFoundErrorCodeWorks()
    {
        ErrorDetails value = new BetaEligibilityListNotFoundErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.EligibilityListNotFound, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaEligibilityListFileRetiredErrorCodeWorks()
    {
        ErrorDetails value = new BetaEligibilityListFileRetiredErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.EligibilityListFileRetired, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaGrantRequiredErrorCodeWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaGrantRequiredErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.GrantRequired, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaOrganizationNotEligibleErrorCodeWorks()
    {
        ErrorDetails value = new BetaOrganizationNotEligibleErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.OrganizationNotEligible, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaProviderNotAllowedErrorCodeWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaProviderNotAllowedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ProviderNotAllowed, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaUnsupportedRegionErrorCodeWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaUnsupportedRegionErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.UnsupportedRegion, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaStorageAlreadyRegisteredErrorCodeWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageAlreadyRegisteredErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.StorageAlreadyRegistered, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaInvalidStorageArnErrorCodeWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaInvalidStorageArnErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.InvalidStorageArn, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaExternalStorageInUseErrorCodeWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaExternalStorageInUseErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ExternalStorageInUse, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaExternalStorageInWorkspacePolicyErrorCodeWorks()
    {
        ErrorDetails value =
            new ExternalStorage::BetaExternalStorageInWorkspacePolicyErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.ExternalStorageInWorkspacePolicy,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void BetaStorageVerificationFailedErrorCodeWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageVerificationFailedErrorDetails()
        {
            FailedChecks =
            [
                new()
                {
                    Check = ExternalStorage::Check.AlreadyRegistered,
                    Message = "message",
                    Role = ExternalStorage::Role.Ingest,
                },
            ],
            Field = "inference_data_privacy.safeguards_storage",
        };
        Assert.Equal(ErrorDetailsErrorCode.StorageVerificationFailed, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaExternalKeyNotFoundErrorCodeWorks()
    {
        ErrorDetails value = new BetaExternalKeyNotFoundErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ExternalKeyNotFound, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaExternalKeyProviderMismatchErrorCodeWorks()
    {
        ErrorDetails value = new BetaExternalKeyProviderMismatchErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ExternalKeyProviderMismatch, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaGcpProjectNotVerifiedErrorCodeWorks()
    {
        ErrorDetails value = new BetaGcpProjectNotVerifiedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.GcpProjectNotVerified, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaRegionNotSupportedErrorCodeWorks()
    {
        ErrorDetails value = new BetaRegionNotSupportedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.RegionNotSupported, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaStorageNotApprovedErrorCodeWorks()
    {
        ErrorDetails value = new BetaStorageNotApprovedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.StorageNotApproved, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaGcpProjectControlledByAnotherOrganizationErrorCodeWorks()
    {
        ErrorDetails value = new BetaGcpProjectControlledByAnotherOrganizationErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.GcpProjectControlledByAnotherOrganization,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void BetaStorageInUseErrorCodeWorks()
    {
        ErrorDetails value = new BetaStorageInUseErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.StorageInUse, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaCannotSignOutPrimaryOwnerErrorCodeWorks()
    {
        ErrorDetails value = new BetaCannotSignOutPrimaryOwnerErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CannotSignOutPrimaryOwner, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaCannotSignOutSelfErrorCodeWorks()
    {
        ErrorDetails value = new BetaCannotSignOutSelfErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CannotSignOutSelf, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaOrganizationNotEnrolledInBetaErrorCodeWorks()
    {
        ErrorDetails value = new BetaOrganizationNotEnrolledInBetaErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.OrganizationNotEnrolledInBeta, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaCannotSignOutManagedMemberErrorCodeWorks()
    {
        ErrorDetails value = new BetaCannotSignOutManagedMemberErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CannotSignOutManagedMember, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaCannotSignOutMembershipAdminErrorCodeWorks()
    {
        ErrorDetails value = new BetaCannotSignOutMembershipAdminErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CannotSignOutMembershipAdmin, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaCannotSignOutOwnerErrorCodeWorks()
    {
        ErrorDetails value = new BetaCannotSignOutOwnerErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CannotSignOutOwner, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaCannotSignOutPrivilegedMemberErrorCodeWorks()
    {
        ErrorDetails value = new BetaCannotSignOutPrivilegedMemberErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CannotSignOutPrivilegedMember, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaApprovalRequiredErrorCodeWorks()
    {
        ErrorDetails value = new BetaApprovalRequiredErrorDetails(
            "inference_data_privacy.human_review"
        );
        Assert.Equal(ErrorDetailsErrorCode.ApprovalRequired, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaExternalStorageNotAvailableErrorCodeWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaExternalStorageNotAvailableErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ExternalStorageNotAvailable, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaHumanReviewNotAvailableErrorCodeWorks()
    {
        ErrorDetails value = new BetaHumanReviewNotAvailableErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.HumanReviewNotAvailable, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaHumanReviewOnWithExternalStorageErrorCodeWorks()
    {
        ErrorDetails value = new BetaHumanReviewOnWithExternalStorageErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.HumanReviewOnWithExternalStorage,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void BetaStorageCapacityReachedErrorCodeWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageCapacityReachedErrorDetails(
            "inference_data_privacy.safeguards_storage"
        );
        Assert.Equal(ErrorDetailsErrorCode.StorageCapacityReached, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaStorageNotAttachableErrorCodeWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageNotAttachableErrorDetails(
            "inference_data_privacy.safeguards_storage"
        );
        Assert.Equal(ErrorDetailsErrorCode.StorageNotAttachable, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaTranscriptsStorageRequiredErrorCodeWorks()
    {
        ErrorDetails value = new BetaTranscriptsStorageRequiredErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.TranscriptsStorageRequired, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaStorageAttachLimitReachedErrorCodeWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageAttachLimitReachedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.StorageAttachLimitReached, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaStorageProfileStillRequiredErrorCodeWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageProfileStillRequiredErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.StorageProfileStillRequired, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaStorageChangedConcurrentlyErrorCodeWorks()
    {
        ErrorDetails value = new ExternalStorage::BetaStorageChangedConcurrentlyErrorDetails(
            "inference_data_privacy.safeguards_storage"
        );
        Assert.Equal(ErrorDetailsErrorCode.StorageChangedConcurrently, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaWorkspaceChangedConcurrentlyErrorCodeWorks()
    {
        ErrorDetails value = new BetaWorkspaceChangedConcurrentlyErrorDetails(
            BetaWorkspaceChangedConcurrentlyField.InferenceDataPrivacyHumanReview
        );
        Assert.Equal(ErrorDetailsErrorCode.WorkspaceChangedConcurrently, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaIPNotInAllowedRangeErrorCodeWorks()
    {
        ErrorDetails value = new BetaIPNotInAllowedRangeErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.IPNotInAllowedRange, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaIPAllowlistCannotRemoveLastRangeErrorCodeWorks()
    {
        ErrorDetails value = new BetaIPAllowlistCannotRemoveLastRangeErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.IPAllowlistCannotRemoveLastRange,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void BetaIPAllowlistDuplicateRangeErrorCodeWorks()
    {
        ErrorDetails value = new BetaIPAllowlistDuplicateRangeErrorDetails("ip_range");
        Assert.Equal(ErrorDetailsErrorCode.IPAllowlistDuplicateRange, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaIPAllowlistRangeTooBroadErrorCodeWorks()
    {
        ErrorDetails value = new BetaIPAllowlistRangeTooBroadErrorDetails()
        {
            IPRange = "ip_range",
            MinPrefixLength = 0,
        };
        Assert.Equal(ErrorDetailsErrorCode.IPAllowlistRangeTooBroad, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaIPAllowlistTooManyChangesErrorCodeWorks()
    {
        ErrorDetails value = new BetaIPAllowlistTooManyChangesErrorDetails()
        {
            Added = 0,
            MaxChanges = 0,
            Removed = 0,
        };
        Assert.Equal(ErrorDetailsErrorCode.IPAllowlistTooManyChanges, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaIPAllowlistTooManyRangesErrorCodeWorks()
    {
        ErrorDetails value = new BetaIPAllowlistTooManyRangesErrorDetails(0);
        Assert.Equal(ErrorDetailsErrorCode.IPAllowlistTooManyRanges, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaIPAllowlistWouldLockOutErrorCodeWorks()
    {
        ErrorDetails value = new BetaIPAllowlistWouldLockOutErrorDetails("current_ip");
        Assert.Equal(ErrorDetailsErrorCode.IPAllowlistWouldLockOut, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaIPAllowlistChangesDisabledErrorCodeWorks()
    {
        ErrorDetails value = new BetaIPAllowlistChangesDisabledErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.IPAllowlistChangesDisabled, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaIPAllowlistBusyErrorCodeWorks()
    {
        ErrorDetails value = new BetaIPAllowlistBusyErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.IPAllowlistBusy, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaIPAllowlistVersionMismatchErrorCodeWorks()
    {
        ErrorDetails value = new BetaIPAllowlistVersionMismatchErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.IPAllowlistVersionMismatch, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaReportPageTooLargeErrorCodeWorks()
    {
        ErrorDetails value = new BetaReportPageTooLargeErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ReportPageTooLarge, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaTooManyReportGroupsErrorCodeWorks()
    {
        ErrorDetails value = new BetaTooManyReportGroupsErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.TooManyReportGroups, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaSpendLimitsAdminApiWritesNotEnabledErrorCodeWorks()
    {
        ErrorDetails value = new BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.SpendLimitsAdminApiWritesNotEnabled,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void BetaTooManyConnectorsErrorCodeWorks()
    {
        ErrorDetails value = new BetaTooManyConnectorsErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.TooManyConnectors, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaTooManyConnectorRequestsErrorCodeWorks()
    {
        ErrorDetails value = new BetaTooManyConnectorRequestsErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.TooManyConnectorRequests, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaConnectorPreviouslyRemovedErrorCodeWorks()
    {
        ErrorDetails value = new BetaConnectorPreviouslyRemovedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ConnectorPreviouslyRemoved, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaConnectorRequestDeniedErrorCodeWorks()
    {
        ErrorDetails value = new BetaConnectorRequestDeniedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ConnectorRequestDenied, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaConnectorRequiresSetupErrorCodeWorks()
    {
        ErrorDetails value = new BetaConnectorRequiresSetupErrorDetails(Setup.OAuthClient);
        Assert.Equal(ErrorDetailsErrorCode.ConnectorRequiresSetup, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaConnectorUnavailableErrorCodeWorks()
    {
        ErrorDetails value = new BetaConnectorUnavailableErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ConnectorUnavailable, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaLegalAttestationRequiredErrorCodeWorks()
    {
        ErrorDetails value = new BetaLegalAttestationRequiredErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.LegalAttestationRequired, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaBlockNotRemovedErrorCodeWorks()
    {
        ErrorDetails value = new BetaBlockNotRemovedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.BlockNotRemoved, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaConnectorRequestApprovedErrorCodeWorks()
    {
        ErrorDetails value = new BetaConnectorRequestApprovedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ConnectorRequestApproved, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaBlockNotRecordedErrorCodeWorks()
    {
        ErrorDetails value = new BetaBlockNotRecordedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.BlockNotRecorded, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaTagKeyNotListErrorCodeWorks()
    {
        ErrorDetails value = new BetaTagKeyNotListErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.TagKeyNotList, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaInvalidTagValueErrorCodeWorks()
    {
        ErrorDetails value = new BetaInvalidTagValueErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.InvalidTagValue, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaTagKeyArchivedErrorCodeWorks()
    {
        ErrorDetails value = new BetaTagKeyArchivedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.TagKeyArchived, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaTooManyListedTagValuesErrorCodeWorks()
    {
        ErrorDetails value = new BetaTooManyListedTagValuesErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.TooManyListedTagValues, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaTagValueArchivedErrorCodeWorks()
    {
        ErrorDetails value = new BetaTagValueArchivedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.TagValueArchived, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaTagValueNotOnListErrorCodeWorks()
    {
        ErrorDetails value = new BetaTagValueNotOnListErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.TagValueNotOnList, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaTooManyUnlistedTagValuesErrorCodeWorks()
    {
        ErrorDetails value = new BetaTooManyUnlistedTagValuesErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.TooManyUnlistedTagValues, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaUnknownTagKeyErrorCodeWorks()
    {
        ErrorDetails value = new BetaUnknownTagKeyErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.UnknownTagKey, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaRequestBodyTimeoutErrorCodeWorks()
    {
        ErrorDetails value = new BetaRequestBodyTimeoutErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.RequestBodyTimeout, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaSettingsDocumentLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new BetaSettingsDocumentLimitExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.SettingsDocumentLimitExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaSettingsHistoryLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new BetaSettingsHistoryLimitExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.SettingsHistoryLimitExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaCmekFeatureUnsupportedErrorCodeWorks()
    {
        ErrorDetails value = new BetaCmekFeatureUnsupportedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CmekFeatureUnsupported, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaRbacGroupManagedSettingsNotFoundErrorCodeWorks()
    {
        ErrorDetails value = new BetaRbacGroupManagedSettingsNotFoundErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.RbacGroupManagedSettingsNotFound,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void BetaRbacGroupOrderLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new BetaRbacGroupOrderLimitExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.RbacGroupOrderLimitExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaRbacGroupNotFoundErrorCodeWorks()
    {
        ErrorDetails value = new BetaRbacGroupNotFoundErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.RbacGroupNotFound, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaSlackChannelSetUpSettingsRefusedErrorCodeWorks()
    {
        ErrorDetails value = new BetaSlackChannelSetUpSettingsRefusedErrorDetails(
            "slack_channel_id"
        );
        Assert.Equal(
            ErrorDetailsErrorCode.SlackChannelSetUpSettingsRefused,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void BetaApiKeyScopeMissingErrorCodeWorks()
    {
        ErrorDetails value = new BetaApiKeyScopeMissingErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ApiKeyScopeMissing, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaClaudeTagWritesNotEnabledErrorCodeWorks()
    {
        ErrorDetails value = new BetaClaudeTagWritesNotEnabledErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ClaudeTagWritesNotEnabled, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaComplianceConfigurationRestrictedErrorCodeWorks()
    {
        ErrorDetails value = new BetaComplianceConfigurationRestrictedErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.ComplianceConfigurationRestricted,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void BetaOrganizationLevelScopedApiKeyRequiredErrorCodeWorks()
    {
        ErrorDetails value = new BetaOrganizationLevelScopedApiKeyRequiredErrorDetails();
        Assert.Equal(
            ErrorDetailsErrorCode.OrganizationLevelScopedApiKeyRequired,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void BetaEnvironmentNotFoundErrorCodeWorks()
    {
        ErrorDetails value = new BetaEnvironmentNotFoundErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.EnvironmentNotFound, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaSlackChannelSetUpEnvironmentNotFoundErrorCodeWorks()
    {
        ErrorDetails value = new BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails(
            "slack_channel_id"
        );
        Assert.Equal(
            ErrorDetailsErrorCode.SlackChannelSetUpEnvironmentNotFound,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void BetaSlackChannelSetUpSettingsConflictErrorCodeWorks()
    {
        ErrorDetails value = new BetaSlackChannelSetUpSettingsConflictErrorDetails(
            "slack_channel_id"
        );
        Assert.Equal(
            ErrorDetailsErrorCode.SlackChannelSetUpSettingsConflict,
            value.ErrorCode.Value()
        );
    }

    [Fact]
    public void BetaBundleLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new BetaBundleLimitExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.BundleLimitExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaCmekNotRuledOutErrorCodeWorks()
    {
        ErrorDetails value = new BetaCmekNotRuledOutErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CmekNotRuledOut, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaCmekOperationUnsupportedErrorCodeWorks()
    {
        ErrorDetails value = new BetaCmekOperationUnsupportedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CmekOperationUnsupported, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaRemoteSessionsNotEnabledErrorCodeWorks()
    {
        ErrorDetails value = new BetaRemoteSessionsNotEnabledErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.RemoteSessionsNotEnabled, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaBundleAttachmentNotSupportedErrorCodeWorks()
    {
        ErrorDetails value = new BetaBundleAttachmentNotSupportedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.BundleAttachmentNotSupported, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaBundleOnCallErrorCodeWorks()
    {
        ErrorDetails value = new BetaBundleOnCallErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.BundleOnCall, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaPluginLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new BetaPluginLimitExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.PluginLimitExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaPluginNotAvailableErrorCodeWorks()
    {
        ErrorDetails value = new BetaPluginNotAvailableErrorDetails(["string"]);
        Assert.Equal(ErrorDetailsErrorCode.PluginNotAvailable, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaRepositoryLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new BetaRepositoryLimitExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.RepositoryLimitExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaRepositoryNotAvailableErrorCodeWorks()
    {
        ErrorDetails value = new BetaRepositoryNotAvailableErrorDetails(["string"]);
        Assert.Equal(ErrorDetailsErrorCode.RepositoryNotAvailable, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaRepositoryReadOnlyErrorCodeWorks()
    {
        ErrorDetails value = new BetaRepositoryReadOnlyErrorDetails(["string"]);
        Assert.Equal(ErrorDetailsErrorCode.RepositoryReadOnly, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaRepositoryRenamedErrorCodeWorks()
    {
        ErrorDetails value = new BetaRepositoryRenamedErrorDetails(
            new Dictionary<string, string>() { { "foo", "string" } }
        );
        Assert.Equal(ErrorDetailsErrorCode.RepositoryRenamed, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaRepositoryWritableErrorCodeWorks()
    {
        ErrorDetails value = new BetaRepositoryWritableErrorDetails(["string"]);
        Assert.Equal(ErrorDetailsErrorCode.RepositoryWritable, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaCredentialAuthRequiredErrorCodeWorks()
    {
        ErrorDetails value = new BetaCredentialAuthRequiredErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CredentialAuthRequired, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaCredentialHostNotAllowedErrorCodeWorks()
    {
        ErrorDetails value = new BetaCredentialHostNotAllowedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CredentialHostNotAllowed, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaCredentialHostRestrictedErrorCodeWorks()
    {
        ErrorDetails value = new BetaCredentialHostRestrictedErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CredentialHostRestricted, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaCredentialLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new BetaCredentialLimitExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CredentialLimitExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaCredentialAlreadyExistsErrorCodeWorks()
    {
        ErrorDetails value = new BetaCredentialAlreadyExistsErrorDetails("credential_id");
        Assert.Equal(ErrorDetailsErrorCode.CredentialAlreadyExists, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaCredentialHostInUseErrorCodeWorks()
    {
        ErrorDetails value = new BetaCredentialHostInUseErrorDetails("credential_id");
        Assert.Equal(ErrorDetailsErrorCode.CredentialHostInUse, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaCredentialReadOnlyErrorCodeWorks()
    {
        ErrorDetails value = new BetaCredentialReadOnlyErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.CredentialReadOnly, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaClaudeTagCredentialsNotEnabledErrorCodeWorks()
    {
        ErrorDetails value = new BetaClaudeTagCredentialsNotEnabledErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.ClaudeTagCredentialsNotEnabled, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaDomainLimitExceededErrorCodeWorks()
    {
        ErrorDetails value = new BetaDomainLimitExceededErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.DomainLimitExceeded, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaDomainAlreadyExistsErrorCodeWorks()
    {
        ErrorDetails value = new BetaDomainAlreadyExistsErrorDetails("domain_id");
        Assert.Equal(ErrorDetailsErrorCode.DomainAlreadyExists, value.ErrorCode.Value());
    }

    [Fact]
    public void BetaDomainReadOnlyErrorCodeWorks()
    {
        ErrorDetails value = new BetaDomainReadOnlyErrorDetails();
        Assert.Equal(ErrorDetailsErrorCode.DomainReadOnly, value.ErrorCode.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        ErrorDetails value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "error_code": "available_tools_limit_exceeded",
                  "paths": [
                    "string"
                  ],
                  "plugin_id": "plugin_id",
                  "plugin_version_id": "plugin_version_id",
                  "ip_range": "ip_range",
                  "slack_channel_id": "slack_channel_id",
                  "repositories": [
                    "string"
                  ],
                  "credential_id": "credential_id"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, ErrorDetailsErrorCode> expectedErrorCode =
            ErrorDetailsErrorCode.AvailableToolsLimitExceeded;
        List<string> expectedPaths = ["string"];
        string expectedPluginID = "plugin_id";
        string expectedPluginVersionID = "plugin_version_id";
        string expectedIPRange = "ip_range";
        string expectedSlackChannelID = "slack_channel_id";
        List<string> expectedRepositories = ["string"];
        string expectedCredentialID = "credential_id";

        Assert.Equal(expectedErrorCode, value.ErrorCode);
        Assert.NotNull(value.Paths);
        Assert.Equal(expectedPaths.Count, value.Paths.Count);
        for (int i = 0; i < expectedPaths.Count; i++)
        {
            Assert.Equal(expectedPaths[i], value.Paths[i]);
        }
        Assert.Equal(expectedPluginID, value.PluginID);
        Assert.Equal(expectedPluginVersionID, value.PluginVersionID);
        Assert.Equal(expectedIPRange, value.IPRange);
        Assert.Equal(expectedSlackChannelID, value.SlackChannelID);
        Assert.NotNull(value.Repositories);
        Assert.Equal(expectedRepositories.Count, value.Repositories.Count);
        for (int i = 0; i < expectedRepositories.Count; i++)
        {
            Assert.Equal(expectedRepositories[i], value.Repositories[i]);
        }
        Assert.Equal(expectedCredentialID, value.CredentialID);

        ErrorDetails emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.ErrorCode);
        Assert.Null(emptyValue.Paths);
        Assert.Null(emptyValue.PluginID);
        Assert.Null(emptyValue.PluginVersionID);
        Assert.Null(emptyValue.IPRange);
        Assert.Null(emptyValue.SlackChannelID);
        Assert.Null(emptyValue.Repositories);
        Assert.Null(emptyValue.CredentialID);

        ErrorDetails mismatchedValue = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "plugin_id": [
                    "invalid"
                  ],
                  "plugin_version_id": [
                    "invalid"
                  ],
                  "ip_range": [
                    "invalid"
                  ],
                  "slack_channel_id": [
                    "invalid"
                  ],
                  "credential_id": [
                    "invalid"
                  ]
                }
                """
            )
        );

        Assert.Null(mismatchedValue.PluginID);
        Assert.Null(mismatchedValue.PluginVersionID);
        Assert.Null(mismatchedValue.IPRange);
        Assert.Null(mismatchedValue.SlackChannelID);
        Assert.Null(mismatchedValue.CredentialID);
    }
}

public class ErrorDetailsErrorCodeTest : TestBase
{
    [Theory]
    [InlineData(ErrorDetailsErrorCode.AvailableToolsLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.ClaudeCodeKeyCreatorNotMember)]
    [InlineData(ErrorDetailsErrorCode.ClaudeCodeVersionTooOld)]
    [InlineData(ErrorDetailsErrorCode.CmekKeyDisabled)]
    [InlineData(ErrorDetailsErrorCode.CmekKeyNetworkBlocked)]
    [InlineData(ErrorDetailsErrorCode.CmekNotApproved)]
    [InlineData(ErrorDetailsErrorCode.CompactionBlockAmbiguous)]
    [InlineData(ErrorDetailsErrorCode.CompactionBlockMisplaced)]
    [InlineData(ErrorDetailsErrorCode.CompactionContentMismatch)]
    [InlineData(ErrorDetailsErrorCode.CompactionIncompleteTurn)]
    [InlineData(ErrorDetailsErrorCode.CompactionNothingToSummarize)]
    [InlineData(ErrorDetailsErrorCode.CompactionSignatureInvalid)]
    [InlineData(ErrorDetailsErrorCode.CompactionTooManyToolReferences)]
    [InlineData(ErrorDetailsErrorCode.CompactionToolChangesMismatch)]
    [InlineData(ErrorDetailsErrorCode.ImageDimensionsTooLarge)]
    [InlineData(ErrorDetailsErrorCode.InferenceGeoRequired)]
    [InlineData(ErrorDetailsErrorCode.MediaDownloadFailed)]
    [InlineData(ErrorDetailsErrorCode.MediaProcessingFailed)]
    [InlineData(ErrorDetailsErrorCode.OrganizationOnHold)]
    [InlineData(ErrorDetailsErrorCode.OrganizationUrlFetchDisabled)]
    [InlineData(ErrorDetailsErrorCode.RequestBodyEncodingInvalid)]
    [InlineData(ErrorDetailsErrorCode.RequestBodyEncodingUnsupported)]
    [InlineData(ErrorDetailsErrorCode.RequestJsonValuesLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.ThreadAlreadyContinued)]
    [InlineData(ErrorDetailsErrorCode.ThreadContinueInFlight)]
    [InlineData(ErrorDetailsErrorCode.ThreadFingerprintMismatch)]
    [InlineData(ErrorDetailsErrorCode.ThreadUnsupportedRequest)]
    [InlineData(ErrorDetailsErrorCode.ToolNameConflict)]
    [InlineData(ErrorDetailsErrorCode.ToolReferenceUnresolved)]
    [InlineData(ErrorDetailsErrorCode.UserProfileRequired)]
    [InlineData(ErrorDetailsErrorCode.LinkedOrganizationBillingUnavailable)]
    [InlineData(ErrorDetailsErrorCode.LinkedOrganizationSpendLimitReached)]
    [InlineData(ErrorDetailsErrorCode.LinkedBillingRequired)]
    [InlineData(ErrorDetailsErrorCode.OrganizationMediaUrlsDisabled)]
    [InlineData(ErrorDetailsErrorCode.UserProfileBillingNotAuthorized)]
    [InlineData(ErrorDetailsErrorCode.UserProfileNotBillable)]
    [InlineData(ErrorDetailsErrorCode.ThreadNotFound)]
    [InlineData(ErrorDetailsErrorCode.SkillReadBlockedUndecryptable)]
    [InlineData(ErrorDetailsErrorCode.RequestBodyTooLargeAfterDecoding)]
    [InlineData(ErrorDetailsErrorCode.ContractSpendLimitReached)]
    [InlineData(ErrorDetailsErrorCode.EnforcedSpendLimitReached)]
    [InlineData(ErrorDetailsErrorCode.RampLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.SchemaCompilationRateLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.CmekKeyUnreachable)]
    [InlineData(ErrorDetailsErrorCode.StorageNotReady)]
    [InlineData(ErrorDetailsErrorCode.CompactionUnavailable)]
    [InlineData(ErrorDetailsErrorCode.DocumentTextLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.WorkspaceHumanReviewDisabled)]
    [InlineData(ErrorDetailsErrorCode.StorageQuotaExceeded)]
    [InlineData(ErrorDetailsErrorCode.FileNotDownloadable)]
    [InlineData(ErrorDetailsErrorCode.FileExpired)]
    [InlineData(ErrorDetailsErrorCode.CmekContextUnavailable)]
    [InlineData(ErrorDetailsErrorCode.OrgApiKeyLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.WorkspaceApiKeyLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.ApiKeyRequesterUnconfirmed)]
    [InlineData(ErrorDetailsErrorCode.SandboxEgressRestricted)]
    [InlineData(ErrorDetailsErrorCode.UserProfileNotFound)]
    [InlineData(ErrorDetailsErrorCode.ExternalKeyInWorkspacePolicy)]
    [InlineData(ErrorDetailsErrorCode.AlreadyMember)]
    [InlineData(ErrorDetailsErrorCode.CannotInviteEmailsWithUnverifiedDomains)]
    [InlineData(ErrorDetailsErrorCode.EmailDomainNotAllowed)]
    [InlineData(ErrorDetailsErrorCode.InviteAlreadyExists)]
    [InlineData(ErrorDetailsErrorCode.OrgMemberLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.RbacGroupGrantsOwnerAccess)]
    [InlineData(ErrorDetailsErrorCode.RbacGroupOwnerAccessUnconfirmed)]
    [InlineData(ErrorDetailsErrorCode.CannotRemoveLastMember)]
    [InlineData(ErrorDetailsErrorCode.ConcurrentMembershipChange)]
    [InlineData(ErrorDetailsErrorCode.ExternalKeyValidationFailed)]
    [InlineData(ErrorDetailsErrorCode.ExternalKeyValidationTimedOut)]
    [InlineData(ErrorDetailsErrorCode.KeyProfileMismatch)]
    [InlineData(ErrorDetailsErrorCode.WorkspacePolicyViolation)]
    [InlineData(ErrorDetailsErrorCode.ExternalKeyChanged)]
    [InlineData(ErrorDetailsErrorCode.WorkspaceCreatedIncomplete)]
    [InlineData(ErrorDetailsErrorCode.BaaConfirmationRequired)]
    [InlineData(ErrorDetailsErrorCode.StorageProfileMismatch)]
    [InlineData(ErrorDetailsErrorCode.UserProfileCleared)]
    [InlineData(ErrorDetailsErrorCode.ChangeOutcomeUnknown)]
    [InlineData(ErrorDetailsErrorCode.StorageAttachedDuringArchive)]
    [InlineData(ErrorDetailsErrorCode.WorkspaceMemberLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.ComplianceApiInUse)]
    [InlineData(ErrorDetailsErrorCode.OrganizationTypeNotSupported)]
    [InlineData(ErrorDetailsErrorCode.ParentOrganizationRequired)]
    [InlineData(ErrorDetailsErrorCode.RbacRoleNotFound)]
    [InlineData(ErrorDetailsErrorCode.UnsupportedCharset)]
    [InlineData(ErrorDetailsErrorCode.PluginNameTaken)]
    [InlineData(ErrorDetailsErrorCode.SkillNameTaken)]
    [InlineData(ErrorDetailsErrorCode.RegistrationPending)]
    [InlineData(ErrorDetailsErrorCode.ScanFailed)]
    [InlineData(ErrorDetailsErrorCode.ScanPending)]
    [InlineData(ErrorDetailsErrorCode.McpServerNameInvalid)]
    [InlineData(ErrorDetailsErrorCode.ResumptionRequestChanged)]
    [InlineData(ErrorDetailsErrorCode.ResumptionTokenInvalid)]
    [InlineData(ErrorDetailsErrorCode.ResumptionTokenRequired)]
    [InlineData(ErrorDetailsErrorCode.ResumptionTokenUnusable)]
    [InlineData(ErrorDetailsErrorCode.OrganizationMcpServersDisabled)]
    [InlineData(ErrorDetailsErrorCode.ResumptionTokenCheckUnavailable)]
    [InlineData(ErrorDetailsErrorCode.EnvironmentCreateDisabled)]
    [InlineData(ErrorDetailsErrorCode.EnvironmentArchived)]
    [InlineData(ErrorDetailsErrorCode.InvalidConfigTypeChange)]
    [InlineData(ErrorDetailsErrorCode.EnvironmentUpdateDisabled)]
    [InlineData(ErrorDetailsErrorCode.HeartbeatPreconditionFailed)]
    [InlineData(ErrorDetailsErrorCode.InvalidMetadata)]
    [InlineData(ErrorDetailsErrorCode.AuthorizationCheckUnavailable)]
    [InlineData(ErrorDetailsErrorCode.EligibilityListNotFound)]
    [InlineData(ErrorDetailsErrorCode.EligibilityListFileRetired)]
    [InlineData(ErrorDetailsErrorCode.GrantRequired)]
    [InlineData(ErrorDetailsErrorCode.OrganizationNotEligible)]
    [InlineData(ErrorDetailsErrorCode.ProviderNotAllowed)]
    [InlineData(ErrorDetailsErrorCode.UnsupportedRegion)]
    [InlineData(ErrorDetailsErrorCode.StorageAlreadyRegistered)]
    [InlineData(ErrorDetailsErrorCode.InvalidStorageArn)]
    [InlineData(ErrorDetailsErrorCode.ExternalStorageInUse)]
    [InlineData(ErrorDetailsErrorCode.ExternalStorageInWorkspacePolicy)]
    [InlineData(ErrorDetailsErrorCode.StorageVerificationFailed)]
    [InlineData(ErrorDetailsErrorCode.ExternalKeyNotFound)]
    [InlineData(ErrorDetailsErrorCode.ExternalKeyProviderMismatch)]
    [InlineData(ErrorDetailsErrorCode.GcpProjectNotVerified)]
    [InlineData(ErrorDetailsErrorCode.RegionNotSupported)]
    [InlineData(ErrorDetailsErrorCode.StorageNotApproved)]
    [InlineData(ErrorDetailsErrorCode.GcpProjectControlledByAnotherOrganization)]
    [InlineData(ErrorDetailsErrorCode.StorageInUse)]
    [InlineData(ErrorDetailsErrorCode.CannotSignOutPrimaryOwner)]
    [InlineData(ErrorDetailsErrorCode.CannotSignOutSelf)]
    [InlineData(ErrorDetailsErrorCode.OrganizationNotEnrolledInBeta)]
    [InlineData(ErrorDetailsErrorCode.CannotSignOutManagedMember)]
    [InlineData(ErrorDetailsErrorCode.CannotSignOutMembershipAdmin)]
    [InlineData(ErrorDetailsErrorCode.CannotSignOutOwner)]
    [InlineData(ErrorDetailsErrorCode.CannotSignOutPrivilegedMember)]
    [InlineData(ErrorDetailsErrorCode.ApprovalRequired)]
    [InlineData(ErrorDetailsErrorCode.ExternalStorageNotAvailable)]
    [InlineData(ErrorDetailsErrorCode.HumanReviewNotAvailable)]
    [InlineData(ErrorDetailsErrorCode.HumanReviewOnWithExternalStorage)]
    [InlineData(ErrorDetailsErrorCode.StorageCapacityReached)]
    [InlineData(ErrorDetailsErrorCode.StorageNotAttachable)]
    [InlineData(ErrorDetailsErrorCode.TranscriptsStorageRequired)]
    [InlineData(ErrorDetailsErrorCode.StorageAttachLimitReached)]
    [InlineData(ErrorDetailsErrorCode.StorageProfileStillRequired)]
    [InlineData(ErrorDetailsErrorCode.StorageChangedConcurrently)]
    [InlineData(ErrorDetailsErrorCode.WorkspaceChangedConcurrently)]
    [InlineData(ErrorDetailsErrorCode.IPNotInAllowedRange)]
    [InlineData(ErrorDetailsErrorCode.IPAllowlistCannotRemoveLastRange)]
    [InlineData(ErrorDetailsErrorCode.IPAllowlistDuplicateRange)]
    [InlineData(ErrorDetailsErrorCode.IPAllowlistRangeTooBroad)]
    [InlineData(ErrorDetailsErrorCode.IPAllowlistTooManyChanges)]
    [InlineData(ErrorDetailsErrorCode.IPAllowlistTooManyRanges)]
    [InlineData(ErrorDetailsErrorCode.IPAllowlistWouldLockOut)]
    [InlineData(ErrorDetailsErrorCode.IPAllowlistChangesDisabled)]
    [InlineData(ErrorDetailsErrorCode.IPAllowlistBusy)]
    [InlineData(ErrorDetailsErrorCode.IPAllowlistVersionMismatch)]
    [InlineData(ErrorDetailsErrorCode.ReportPageTooLarge)]
    [InlineData(ErrorDetailsErrorCode.TooManyReportGroups)]
    [InlineData(ErrorDetailsErrorCode.SpendLimitsAdminApiWritesNotEnabled)]
    [InlineData(ErrorDetailsErrorCode.TooManyConnectors)]
    [InlineData(ErrorDetailsErrorCode.TooManyConnectorRequests)]
    [InlineData(ErrorDetailsErrorCode.ConnectorPreviouslyRemoved)]
    [InlineData(ErrorDetailsErrorCode.ConnectorRequestDenied)]
    [InlineData(ErrorDetailsErrorCode.ConnectorRequiresSetup)]
    [InlineData(ErrorDetailsErrorCode.ConnectorUnavailable)]
    [InlineData(ErrorDetailsErrorCode.LegalAttestationRequired)]
    [InlineData(ErrorDetailsErrorCode.BlockNotRemoved)]
    [InlineData(ErrorDetailsErrorCode.ConnectorRequestApproved)]
    [InlineData(ErrorDetailsErrorCode.BlockNotRecorded)]
    [InlineData(ErrorDetailsErrorCode.TagKeyNotList)]
    [InlineData(ErrorDetailsErrorCode.InvalidTagValue)]
    [InlineData(ErrorDetailsErrorCode.TagKeyArchived)]
    [InlineData(ErrorDetailsErrorCode.TooManyListedTagValues)]
    [InlineData(ErrorDetailsErrorCode.TagValueArchived)]
    [InlineData(ErrorDetailsErrorCode.TagValueNotOnList)]
    [InlineData(ErrorDetailsErrorCode.TooManyUnlistedTagValues)]
    [InlineData(ErrorDetailsErrorCode.UnknownTagKey)]
    [InlineData(ErrorDetailsErrorCode.RequestBodyTimeout)]
    [InlineData(ErrorDetailsErrorCode.SettingsDocumentLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.SettingsHistoryLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.CmekFeatureUnsupported)]
    [InlineData(ErrorDetailsErrorCode.RbacGroupManagedSettingsNotFound)]
    [InlineData(ErrorDetailsErrorCode.RbacGroupOrderLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.RbacGroupNotFound)]
    [InlineData(ErrorDetailsErrorCode.SlackChannelSetUpSettingsRefused)]
    [InlineData(ErrorDetailsErrorCode.ApiKeyScopeMissing)]
    [InlineData(ErrorDetailsErrorCode.ClaudeTagWritesNotEnabled)]
    [InlineData(ErrorDetailsErrorCode.ComplianceConfigurationRestricted)]
    [InlineData(ErrorDetailsErrorCode.OrganizationLevelScopedApiKeyRequired)]
    [InlineData(ErrorDetailsErrorCode.EnvironmentNotFound)]
    [InlineData(ErrorDetailsErrorCode.SlackChannelSetUpEnvironmentNotFound)]
    [InlineData(ErrorDetailsErrorCode.SlackChannelSetUpSettingsConflict)]
    [InlineData(ErrorDetailsErrorCode.BundleLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.CmekNotRuledOut)]
    [InlineData(ErrorDetailsErrorCode.CmekOperationUnsupported)]
    [InlineData(ErrorDetailsErrorCode.RemoteSessionsNotEnabled)]
    [InlineData(ErrorDetailsErrorCode.BundleAttachmentNotSupported)]
    [InlineData(ErrorDetailsErrorCode.BundleOnCall)]
    [InlineData(ErrorDetailsErrorCode.PluginLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.PluginNotAvailable)]
    [InlineData(ErrorDetailsErrorCode.RepositoryLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.RepositoryNotAvailable)]
    [InlineData(ErrorDetailsErrorCode.RepositoryReadOnly)]
    [InlineData(ErrorDetailsErrorCode.RepositoryRenamed)]
    [InlineData(ErrorDetailsErrorCode.RepositoryWritable)]
    [InlineData(ErrorDetailsErrorCode.CredentialAuthRequired)]
    [InlineData(ErrorDetailsErrorCode.CredentialHostNotAllowed)]
    [InlineData(ErrorDetailsErrorCode.CredentialHostRestricted)]
    [InlineData(ErrorDetailsErrorCode.CredentialLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.CredentialAlreadyExists)]
    [InlineData(ErrorDetailsErrorCode.CredentialHostInUse)]
    [InlineData(ErrorDetailsErrorCode.CredentialReadOnly)]
    [InlineData(ErrorDetailsErrorCode.ClaudeTagCredentialsNotEnabled)]
    [InlineData(ErrorDetailsErrorCode.DomainLimitExceeded)]
    [InlineData(ErrorDetailsErrorCode.DomainAlreadyExists)]
    [InlineData(ErrorDetailsErrorCode.DomainReadOnly)]
    public void Validation_Works(ErrorDetailsErrorCode rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ErrorDetailsErrorCode> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ErrorDetailsErrorCode>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        ErrorDetailsErrorCode.AvailableToolsLimitExceeded,
        0,
        "available_tools_limit_exceeded"
    )]
    [InlineData(
        ErrorDetailsErrorCode.ClaudeCodeKeyCreatorNotMember,
        1,
        "claude_code_key_creator_not_member"
    )]
    [InlineData(ErrorDetailsErrorCode.ClaudeCodeVersionTooOld, 2, "claude_code_version_too_old")]
    [InlineData(ErrorDetailsErrorCode.CmekKeyDisabled, 3, "cmek_key_disabled")]
    [InlineData(ErrorDetailsErrorCode.CmekKeyNetworkBlocked, 4, "cmek_key_network_blocked")]
    [InlineData(ErrorDetailsErrorCode.CmekNotApproved, 1038548484, "cmek_not_approved")]
    [InlineData(ErrorDetailsErrorCode.CompactionBlockAmbiguous, 5, "compaction_block_ambiguous")]
    [InlineData(ErrorDetailsErrorCode.CompactionBlockMisplaced, 6, "compaction_block_misplaced")]
    [InlineData(ErrorDetailsErrorCode.CompactionContentMismatch, 7, "compaction_content_mismatch")]
    [InlineData(ErrorDetailsErrorCode.CompactionIncompleteTurn, 8, "compaction_incomplete_turn")]
    [InlineData(
        ErrorDetailsErrorCode.CompactionNothingToSummarize,
        9,
        "compaction_nothing_to_summarize"
    )]
    [InlineData(
        ErrorDetailsErrorCode.CompactionSignatureInvalid,
        10,
        "compaction_signature_invalid"
    )]
    [InlineData(
        ErrorDetailsErrorCode.CompactionTooManyToolReferences,
        11,
        "compaction_too_many_tool_references"
    )]
    [InlineData(
        ErrorDetailsErrorCode.CompactionToolChangesMismatch,
        12,
        "compaction_tool_changes_mismatch"
    )]
    [InlineData(
        ErrorDetailsErrorCode.ImageDimensionsTooLarge,
        643211828,
        "image_dimensions_too_large"
    )]
    [InlineData(ErrorDetailsErrorCode.InferenceGeoRequired, 1184471430, "inference_geo_required")]
    [InlineData(ErrorDetailsErrorCode.MediaDownloadFailed, 1803038722, "media_download_failed")]
    [InlineData(ErrorDetailsErrorCode.MediaProcessingFailed, 600678351, "media_processing_failed")]
    [InlineData(ErrorDetailsErrorCode.OrganizationOnHold, 13, "organization_on_hold")]
    [InlineData(
        ErrorDetailsErrorCode.OrganizationUrlFetchDisabled,
        1454133132,
        "organization_url_fetch_disabled"
    )]
    [InlineData(
        ErrorDetailsErrorCode.RequestBodyEncodingInvalid,
        14,
        "request_body_encoding_invalid"
    )]
    [InlineData(
        ErrorDetailsErrorCode.RequestBodyEncodingUnsupported,
        15,
        "request_body_encoding_unsupported"
    )]
    [InlineData(
        ErrorDetailsErrorCode.RequestJsonValuesLimitExceeded,
        1705579921,
        "request_json_values_limit_exceeded"
    )]
    [InlineData(ErrorDetailsErrorCode.ThreadAlreadyContinued, 16, "thread_already_continued")]
    [InlineData(ErrorDetailsErrorCode.ThreadContinueInFlight, 17, "thread_continue_in_flight")]
    [InlineData(ErrorDetailsErrorCode.ThreadFingerprintMismatch, 18, "thread_fingerprint_mismatch")]
    [InlineData(ErrorDetailsErrorCode.ThreadUnsupportedRequest, 19, "thread_unsupported_request")]
    [InlineData(ErrorDetailsErrorCode.ToolNameConflict, 20, "tool_name_conflict")]
    [InlineData(ErrorDetailsErrorCode.ToolReferenceUnresolved, 21, "tool_reference_unresolved")]
    [InlineData(ErrorDetailsErrorCode.UserProfileRequired, 22, "user_profile_required")]
    [InlineData(
        ErrorDetailsErrorCode.LinkedOrganizationBillingUnavailable,
        23,
        "linked_organization_billing_unavailable"
    )]
    [InlineData(
        ErrorDetailsErrorCode.LinkedOrganizationSpendLimitReached,
        24,
        "linked_organization_spend_limit_reached"
    )]
    [InlineData(ErrorDetailsErrorCode.LinkedBillingRequired, 1904427794, "linked_billing_required")]
    [InlineData(
        ErrorDetailsErrorCode.OrganizationMediaUrlsDisabled,
        1075490380,
        "organization_media_urls_disabled"
    )]
    [InlineData(
        ErrorDetailsErrorCode.UserProfileBillingNotAuthorized,
        25,
        "user_profile_billing_not_authorized"
    )]
    [InlineData(ErrorDetailsErrorCode.UserProfileNotBillable, 26, "user_profile_not_billable")]
    [InlineData(ErrorDetailsErrorCode.ThreadNotFound, 27, "thread_not_found")]
    [InlineData(
        ErrorDetailsErrorCode.SkillReadBlockedUndecryptable,
        28,
        "skill_read_blocked_undecryptable"
    )]
    [InlineData(
        ErrorDetailsErrorCode.RequestBodyTooLargeAfterDecoding,
        29,
        "request_body_too_large_after_decoding"
    )]
    [InlineData(
        ErrorDetailsErrorCode.ContractSpendLimitReached,
        30,
        "contract_spend_limit_reached"
    )]
    [InlineData(
        ErrorDetailsErrorCode.EnforcedSpendLimitReached,
        31,
        "enforced_spend_limit_reached"
    )]
    [InlineData(ErrorDetailsErrorCode.RampLimitExceeded, 32, "ramp_limit_exceeded")]
    [InlineData(
        ErrorDetailsErrorCode.SchemaCompilationRateLimitExceeded,
        1923338202,
        "schema_compilation_rate_limit_exceeded"
    )]
    [InlineData(ErrorDetailsErrorCode.CmekKeyUnreachable, 33, "cmek_key_unreachable")]
    [InlineData(ErrorDetailsErrorCode.StorageNotReady, 534107173, "storage_not_ready")]
    [InlineData(ErrorDetailsErrorCode.CompactionUnavailable, 34, "compaction_unavailable")]
    [InlineData(
        ErrorDetailsErrorCode.DocumentTextLimitExceeded,
        252495999,
        "document_text_limit_exceeded"
    )]
    [InlineData(
        ErrorDetailsErrorCode.WorkspaceHumanReviewDisabled,
        668512369,
        "workspace_human_review_disabled"
    )]
    [InlineData(ErrorDetailsErrorCode.StorageQuotaExceeded, 35, "storage_quota_exceeded")]
    [InlineData(ErrorDetailsErrorCode.FileNotDownloadable, 36, "file_not_downloadable")]
    [InlineData(ErrorDetailsErrorCode.FileExpired, 37, "file_expired")]
    [InlineData(ErrorDetailsErrorCode.CmekContextUnavailable, 38, "cmek_context_unavailable")]
    [InlineData(ErrorDetailsErrorCode.OrgApiKeyLimitExceeded, 39, "org_api_key_limit_exceeded")]
    [InlineData(
        ErrorDetailsErrorCode.WorkspaceApiKeyLimitExceeded,
        40,
        "workspace_api_key_limit_exceeded"
    )]
    [InlineData(
        ErrorDetailsErrorCode.ApiKeyRequesterUnconfirmed,
        922615582,
        "api_key_requester_unconfirmed"
    )]
    [InlineData(ErrorDetailsErrorCode.SandboxEgressRestricted, 41, "sandbox_egress_restricted")]
    [InlineData(ErrorDetailsErrorCode.UserProfileNotFound, 42, "user_profile_not_found")]
    [InlineData(
        ErrorDetailsErrorCode.ExternalKeyInWorkspacePolicy,
        43,
        "external_key_in_workspace_policy"
    )]
    [InlineData(ErrorDetailsErrorCode.AlreadyMember, 44, "already_member")]
    [InlineData(
        ErrorDetailsErrorCode.CannotInviteEmailsWithUnverifiedDomains,
        45,
        "cannot_invite_emails_with_unverified_domains"
    )]
    [InlineData(ErrorDetailsErrorCode.EmailDomainNotAllowed, 46, "email_domain_not_allowed")]
    [InlineData(ErrorDetailsErrorCode.InviteAlreadyExists, 47, "invite_already_exists")]
    [InlineData(ErrorDetailsErrorCode.OrgMemberLimitExceeded, 48, "org_member_limit_exceeded")]
    [InlineData(
        ErrorDetailsErrorCode.RbacGroupGrantsOwnerAccess,
        49,
        "rbac_group_grants_owner_access"
    )]
    [InlineData(
        ErrorDetailsErrorCode.RbacGroupOwnerAccessUnconfirmed,
        50,
        "rbac_group_owner_access_unconfirmed"
    )]
    [InlineData(ErrorDetailsErrorCode.CannotRemoveLastMember, 51, "cannot_remove_last_member")]
    [InlineData(
        ErrorDetailsErrorCode.ConcurrentMembershipChange,
        52,
        "concurrent_membership_change"
    )]
    [InlineData(
        ErrorDetailsErrorCode.ExternalKeyValidationFailed,
        53,
        "external_key_validation_failed"
    )]
    [InlineData(
        ErrorDetailsErrorCode.ExternalKeyValidationTimedOut,
        54,
        "external_key_validation_timed_out"
    )]
    [InlineData(ErrorDetailsErrorCode.KeyProfileMismatch, 55, "key_profile_mismatch")]
    [InlineData(ErrorDetailsErrorCode.WorkspacePolicyViolation, 56, "workspace_policy_violation")]
    [InlineData(ErrorDetailsErrorCode.ExternalKeyChanged, 57, "external_key_changed")]
    [InlineData(
        ErrorDetailsErrorCode.WorkspaceCreatedIncomplete,
        724555190,
        "workspace_created_incomplete"
    )]
    [InlineData(
        ErrorDetailsErrorCode.BaaConfirmationRequired,
        1927025541,
        "baa_confirmation_required"
    )]
    [InlineData(
        ErrorDetailsErrorCode.StorageProfileMismatch,
        679510682,
        "storage_profile_mismatch"
    )]
    [InlineData(ErrorDetailsErrorCode.UserProfileCleared, 1274031717, "user_profile_cleared")]
    [InlineData(ErrorDetailsErrorCode.ChangeOutcomeUnknown, 538157612, "change_outcome_unknown")]
    [InlineData(
        ErrorDetailsErrorCode.StorageAttachedDuringArchive,
        492893123,
        "storage_attached_during_archive"
    )]
    [InlineData(
        ErrorDetailsErrorCode.WorkspaceMemberLimitExceeded,
        58,
        "workspace_member_limit_exceeded"
    )]
    [InlineData(ErrorDetailsErrorCode.ComplianceApiInUse, 319972089, "compliance_api_in_use")]
    [InlineData(
        ErrorDetailsErrorCode.OrganizationTypeNotSupported,
        59,
        "organization_type_not_supported"
    )]
    [InlineData(
        ErrorDetailsErrorCode.ParentOrganizationRequired,
        60,
        "parent_organization_required"
    )]
    [InlineData(ErrorDetailsErrorCode.RbacRoleNotFound, 61, "rbac_role_not_found")]
    [InlineData(ErrorDetailsErrorCode.UnsupportedCharset, 76, "unsupported_charset")]
    [InlineData(ErrorDetailsErrorCode.PluginNameTaken, 77, "plugin_name_taken")]
    [InlineData(ErrorDetailsErrorCode.SkillNameTaken, 78, "skill_name_taken")]
    [InlineData(ErrorDetailsErrorCode.RegistrationPending, 79, "registration_pending")]
    [InlineData(ErrorDetailsErrorCode.ScanFailed, 80, "scan_failed")]
    [InlineData(ErrorDetailsErrorCode.ScanPending, 81, "scan_pending")]
    [InlineData(ErrorDetailsErrorCode.McpServerNameInvalid, 1186859428, "mcp_server_name_invalid")]
    [InlineData(
        ErrorDetailsErrorCode.ResumptionRequestChanged,
        759023239,
        "resumption_request_changed"
    )]
    [InlineData(
        ErrorDetailsErrorCode.ResumptionTokenInvalid,
        277451311,
        "resumption_token_invalid"
    )]
    [InlineData(
        ErrorDetailsErrorCode.ResumptionTokenRequired,
        2075776301,
        "resumption_token_required"
    )]
    [InlineData(
        ErrorDetailsErrorCode.ResumptionTokenUnusable,
        2125359790,
        "resumption_token_unusable"
    )]
    [InlineData(
        ErrorDetailsErrorCode.OrganizationMcpServersDisabled,
        2119587580,
        "organization_mcp_servers_disabled"
    )]
    [InlineData(
        ErrorDetailsErrorCode.ResumptionTokenCheckUnavailable,
        1700468013,
        "resumption_token_check_unavailable"
    )]
    [InlineData(ErrorDetailsErrorCode.EnvironmentCreateDisabled, 62, "environment_create_disabled")]
    [InlineData(ErrorDetailsErrorCode.EnvironmentArchived, 63, "environment_archived")]
    [InlineData(ErrorDetailsErrorCode.InvalidConfigTypeChange, 64, "invalid_config_type_change")]
    [InlineData(ErrorDetailsErrorCode.EnvironmentUpdateDisabled, 65, "environment_update_disabled")]
    [InlineData(
        ErrorDetailsErrorCode.HeartbeatPreconditionFailed,
        66,
        "heartbeat_precondition_failed"
    )]
    [InlineData(ErrorDetailsErrorCode.InvalidMetadata, 67, "invalid_metadata")]
    [InlineData(
        ErrorDetailsErrorCode.AuthorizationCheckUnavailable,
        479660100,
        "authorization_check_unavailable"
    )]
    [InlineData(
        ErrorDetailsErrorCode.EligibilityListNotFound,
        805478569,
        "eligibility_list_not_found"
    )]
    [InlineData(
        ErrorDetailsErrorCode.EligibilityListFileRetired,
        1167985769,
        "eligibility_list_file_retired"
    )]
    [InlineData(ErrorDetailsErrorCode.GrantRequired, 1832381458, "grant_required")]
    [InlineData(
        ErrorDetailsErrorCode.OrganizationNotEligible,
        473330095,
        "organization_not_eligible"
    )]
    [InlineData(ErrorDetailsErrorCode.ProviderNotAllowed, 1396900855, "provider_not_allowed")]
    [InlineData(ErrorDetailsErrorCode.UnsupportedRegion, 2119195443, "unsupported_region")]
    [InlineData(
        ErrorDetailsErrorCode.StorageAlreadyRegistered,
        1005495766,
        "storage_already_registered"
    )]
    [InlineData(ErrorDetailsErrorCode.InvalidStorageArn, 2026729190, "invalid_storage_arn")]
    [InlineData(ErrorDetailsErrorCode.ExternalStorageInUse, 1557296840, "external_storage_in_use")]
    [InlineData(
        ErrorDetailsErrorCode.ExternalStorageInWorkspacePolicy,
        1392417940,
        "external_storage_in_workspace_policy"
    )]
    [InlineData(
        ErrorDetailsErrorCode.StorageVerificationFailed,
        2088159786,
        "storage_verification_failed"
    )]
    [InlineData(ErrorDetailsErrorCode.ExternalKeyNotFound, 1658390889, "external_key_not_found")]
    [InlineData(
        ErrorDetailsErrorCode.ExternalKeyProviderMismatch,
        1506305217,
        "external_key_provider_mismatch"
    )]
    [InlineData(ErrorDetailsErrorCode.GcpProjectNotVerified, 320507479, "gcp_project_not_verified")]
    [InlineData(ErrorDetailsErrorCode.RegionNotSupported, 796967125, "region_not_supported")]
    [InlineData(ErrorDetailsErrorCode.StorageNotApproved, 954219448, "storage_not_approved")]
    [InlineData(
        ErrorDetailsErrorCode.GcpProjectControlledByAnotherOrganization,
        397868983,
        "gcp_project_controlled_by_another_organization"
    )]
    [InlineData(ErrorDetailsErrorCode.StorageInUse, 1815481125, "storage_in_use")]
    [InlineData(
        ErrorDetailsErrorCode.CannotSignOutPrimaryOwner,
        68,
        "cannot_sign_out_primary_owner"
    )]
    [InlineData(ErrorDetailsErrorCode.CannotSignOutSelf, 69, "cannot_sign_out_self")]
    [InlineData(
        ErrorDetailsErrorCode.OrganizationNotEnrolledInBeta,
        70,
        "organization_not_enrolled_in_beta"
    )]
    [InlineData(
        ErrorDetailsErrorCode.CannotSignOutManagedMember,
        71,
        "cannot_sign_out_managed_member"
    )]
    [InlineData(
        ErrorDetailsErrorCode.CannotSignOutMembershipAdmin,
        72,
        "cannot_sign_out_membership_admin"
    )]
    [InlineData(ErrorDetailsErrorCode.CannotSignOutOwner, 73, "cannot_sign_out_owner")]
    [InlineData(
        ErrorDetailsErrorCode.CannotSignOutPrivilegedMember,
        74,
        "cannot_sign_out_privileged_member"
    )]
    [InlineData(ErrorDetailsErrorCode.ApprovalRequired, 311948738, "approval_required")]
    [InlineData(
        ErrorDetailsErrorCode.ExternalStorageNotAvailable,
        1659550957,
        "external_storage_not_available"
    )]
    [InlineData(
        ErrorDetailsErrorCode.HumanReviewNotAvailable,
        42139857,
        "human_review_not_available"
    )]
    [InlineData(
        ErrorDetailsErrorCode.HumanReviewOnWithExternalStorage,
        1172875179,
        "human_review_on_with_external_storage"
    )]
    [InlineData(
        ErrorDetailsErrorCode.StorageCapacityReached,
        2081805101,
        "storage_capacity_reached"
    )]
    [InlineData(ErrorDetailsErrorCode.StorageNotAttachable, 681479952, "storage_not_attachable")]
    [InlineData(
        ErrorDetailsErrorCode.TranscriptsStorageRequired,
        1311301351,
        "transcripts_storage_required"
    )]
    [InlineData(
        ErrorDetailsErrorCode.StorageAttachLimitReached,
        1233466145,
        "storage_attach_limit_reached"
    )]
    [InlineData(
        ErrorDetailsErrorCode.StorageProfileStillRequired,
        488961029,
        "storage_profile_still_required"
    )]
    [InlineData(
        ErrorDetailsErrorCode.StorageChangedConcurrently,
        1131762667,
        "storage_changed_concurrently"
    )]
    [InlineData(
        ErrorDetailsErrorCode.WorkspaceChangedConcurrently,
        1043618038,
        "workspace_changed_concurrently"
    )]
    [InlineData(ErrorDetailsErrorCode.IPNotInAllowedRange, 587095783, "ip_not_in_allowed_range")]
    [InlineData(
        ErrorDetailsErrorCode.IPAllowlistCannotRemoveLastRange,
        209349061,
        "ip_allowlist_cannot_remove_last_range"
    )]
    [InlineData(
        ErrorDetailsErrorCode.IPAllowlistDuplicateRange,
        1433083178,
        "ip_allowlist_duplicate_range"
    )]
    [InlineData(
        ErrorDetailsErrorCode.IPAllowlistRangeTooBroad,
        2003919063,
        "ip_allowlist_range_too_broad"
    )]
    [InlineData(
        ErrorDetailsErrorCode.IPAllowlistTooManyChanges,
        8708497,
        "ip_allowlist_too_many_changes"
    )]
    [InlineData(
        ErrorDetailsErrorCode.IPAllowlistTooManyRanges,
        670695816,
        "ip_allowlist_too_many_ranges"
    )]
    [InlineData(
        ErrorDetailsErrorCode.IPAllowlistWouldLockOut,
        1935194151,
        "ip_allowlist_would_lock_out"
    )]
    [InlineData(
        ErrorDetailsErrorCode.IPAllowlistChangesDisabled,
        683837239,
        "ip_allowlist_changes_disabled"
    )]
    [InlineData(ErrorDetailsErrorCode.IPAllowlistBusy, 470067474, "ip_allowlist_busy")]
    [InlineData(
        ErrorDetailsErrorCode.IPAllowlistVersionMismatch,
        1294497933,
        "ip_allowlist_version_mismatch"
    )]
    [InlineData(ErrorDetailsErrorCode.ReportPageTooLarge, 1839073878, "report_page_too_large")]
    [InlineData(ErrorDetailsErrorCode.TooManyReportGroups, 742100333, "too_many_report_groups")]
    [InlineData(
        ErrorDetailsErrorCode.SpendLimitsAdminApiWritesNotEnabled,
        75,
        "spend_limits_admin_api_writes_not_enabled"
    )]
    [InlineData(ErrorDetailsErrorCode.TooManyConnectors, 503410607, "too_many_connectors")]
    [InlineData(
        ErrorDetailsErrorCode.TooManyConnectorRequests,
        1355190543,
        "too_many_connector_requests"
    )]
    [InlineData(
        ErrorDetailsErrorCode.ConnectorPreviouslyRemoved,
        356295432,
        "connector_previously_removed"
    )]
    [InlineData(
        ErrorDetailsErrorCode.ConnectorRequestDenied,
        1469493993,
        "connector_request_denied"
    )]
    [InlineData(
        ErrorDetailsErrorCode.ConnectorRequiresSetup,
        1668827077,
        "connector_requires_setup"
    )]
    [InlineData(ErrorDetailsErrorCode.ConnectorUnavailable, 1736607202, "connector_unavailable")]
    [InlineData(
        ErrorDetailsErrorCode.LegalAttestationRequired,
        2071474109,
        "legal_attestation_required"
    )]
    [InlineData(ErrorDetailsErrorCode.BlockNotRemoved, 1562048944, "block_not_removed")]
    [InlineData(
        ErrorDetailsErrorCode.ConnectorRequestApproved,
        1768217817,
        "connector_request_approved"
    )]
    [InlineData(ErrorDetailsErrorCode.BlockNotRecorded, 1404885692, "block_not_recorded")]
    [InlineData(ErrorDetailsErrorCode.TagKeyNotList, 69894102, "tag_key_not_list")]
    [InlineData(ErrorDetailsErrorCode.InvalidTagValue, 620051946, "invalid_tag_value")]
    [InlineData(ErrorDetailsErrorCode.TagKeyArchived, 199075331, "tag_key_archived")]
    [InlineData(
        ErrorDetailsErrorCode.TooManyListedTagValues,
        596264464,
        "too_many_listed_tag_values"
    )]
    [InlineData(ErrorDetailsErrorCode.TagValueArchived, 1546351146, "tag_value_archived")]
    [InlineData(ErrorDetailsErrorCode.TagValueNotOnList, 1459489503, "tag_value_not_on_list")]
    [InlineData(
        ErrorDetailsErrorCode.TooManyUnlistedTagValues,
        733669282,
        "too_many_unlisted_tag_values"
    )]
    [InlineData(ErrorDetailsErrorCode.UnknownTagKey, 1412909597, "unknown_tag_key")]
    [InlineData(ErrorDetailsErrorCode.RequestBodyTimeout, 82, "request_body_timeout")]
    [InlineData(
        ErrorDetailsErrorCode.SettingsDocumentLimitExceeded,
        83,
        "settings_document_limit_exceeded"
    )]
    [InlineData(
        ErrorDetailsErrorCode.SettingsHistoryLimitExceeded,
        84,
        "settings_history_limit_exceeded"
    )]
    [InlineData(ErrorDetailsErrorCode.CmekFeatureUnsupported, 85, "cmek_feature_unsupported")]
    [InlineData(
        ErrorDetailsErrorCode.RbacGroupManagedSettingsNotFound,
        86,
        "rbac_group_managed_settings_not_found"
    )]
    [InlineData(
        ErrorDetailsErrorCode.RbacGroupOrderLimitExceeded,
        87,
        "rbac_group_order_limit_exceeded"
    )]
    [InlineData(ErrorDetailsErrorCode.RbacGroupNotFound, 88, "rbac_group_not_found")]
    [InlineData(
        ErrorDetailsErrorCode.SlackChannelSetUpSettingsRefused,
        89,
        "slack_channel_set_up_settings_refused"
    )]
    [InlineData(ErrorDetailsErrorCode.ApiKeyScopeMissing, 90, "api_key_scope_missing")]
    [InlineData(
        ErrorDetailsErrorCode.ClaudeTagWritesNotEnabled,
        91,
        "claude_tag_writes_not_enabled"
    )]
    [InlineData(
        ErrorDetailsErrorCode.ComplianceConfigurationRestricted,
        92,
        "compliance_configuration_restricted"
    )]
    [InlineData(
        ErrorDetailsErrorCode.OrganizationLevelScopedApiKeyRequired,
        93,
        "organization_level_scoped_api_key_required"
    )]
    [InlineData(ErrorDetailsErrorCode.EnvironmentNotFound, 94, "environment_not_found")]
    [InlineData(
        ErrorDetailsErrorCode.SlackChannelSetUpEnvironmentNotFound,
        95,
        "slack_channel_set_up_environment_not_found"
    )]
    [InlineData(
        ErrorDetailsErrorCode.SlackChannelSetUpSettingsConflict,
        96,
        "slack_channel_set_up_settings_conflict"
    )]
    [InlineData(ErrorDetailsErrorCode.BundleLimitExceeded, 204297133, "bundle_limit_exceeded")]
    [InlineData(ErrorDetailsErrorCode.CmekNotRuledOut, 2079387732, "cmek_not_ruled_out")]
    [InlineData(
        ErrorDetailsErrorCode.CmekOperationUnsupported,
        621016883,
        "cmek_operation_unsupported"
    )]
    [InlineData(
        ErrorDetailsErrorCode.RemoteSessionsNotEnabled,
        1707623115,
        "remote_sessions_not_enabled"
    )]
    [InlineData(
        ErrorDetailsErrorCode.BundleAttachmentNotSupported,
        97,
        "bundle_attachment_not_supported"
    )]
    [InlineData(ErrorDetailsErrorCode.BundleOnCall, 98, "bundle_on_call")]
    [InlineData(ErrorDetailsErrorCode.PluginLimitExceeded, 1734397026, "plugin_limit_exceeded")]
    [InlineData(ErrorDetailsErrorCode.PluginNotAvailable, 544599364, "plugin_not_available")]
    [InlineData(
        ErrorDetailsErrorCode.RepositoryLimitExceeded,
        1155042771,
        "repository_limit_exceeded"
    )]
    [InlineData(
        ErrorDetailsErrorCode.RepositoryNotAvailable,
        406078499,
        "repository_not_available"
    )]
    [InlineData(ErrorDetailsErrorCode.RepositoryReadOnly, 12211854, "repository_read_only")]
    [InlineData(ErrorDetailsErrorCode.RepositoryRenamed, 455353979, "repository_renamed")]
    [InlineData(ErrorDetailsErrorCode.RepositoryWritable, 1564829779, "repository_writable")]
    [InlineData(
        ErrorDetailsErrorCode.CredentialAuthRequired,
        1011412296,
        "credential_auth_required"
    )]
    [InlineData(
        ErrorDetailsErrorCode.CredentialHostNotAllowed,
        1899529415,
        "credential_host_not_allowed"
    )]
    [InlineData(
        ErrorDetailsErrorCode.CredentialHostRestricted,
        1138061299,
        "credential_host_restricted"
    )]
    [InlineData(
        ErrorDetailsErrorCode.CredentialLimitExceeded,
        467701302,
        "credential_limit_exceeded"
    )]
    [InlineData(
        ErrorDetailsErrorCode.CredentialAlreadyExists,
        620682391,
        "credential_already_exists"
    )]
    [InlineData(ErrorDetailsErrorCode.CredentialHostInUse, 1904050639, "credential_host_in_use")]
    [InlineData(ErrorDetailsErrorCode.CredentialReadOnly, 2032550300, "credential_read_only")]
    [InlineData(
        ErrorDetailsErrorCode.ClaudeTagCredentialsNotEnabled,
        37450694,
        "claude_tag_credentials_not_enabled"
    )]
    [InlineData(ErrorDetailsErrorCode.DomainLimitExceeded, 1597657822, "domain_limit_exceeded")]
    [InlineData(ErrorDetailsErrorCode.DomainAlreadyExists, 1912518322, "domain_already_exists")]
    [InlineData(ErrorDetailsErrorCode.DomainReadOnly, 1455849651, "domain_read_only")]
    public void EnumMemberSerializationRoundtrip_Works(
        ErrorDetailsErrorCode rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ErrorDetailsErrorCode> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ErrorDetailsErrorCode>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, ErrorDetailsErrorCode>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ErrorDetailsErrorCode>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
