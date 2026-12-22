using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Environments.Work;
using Anthropic.Models.Beta.Organization;
using Anthropic.Models.Beta.Organization.Apps.ProjectTagKeys;
using Anthropic.Models.Beta.Organization.ClaudeCode.ManagedSettings;
using Anthropic.Models.Beta.Organization.ClaudeTag;
using Anthropic.Models.Beta.Organization.ConnectorRequestBlocks;
using Anthropic.Models.Beta.Organization.ConnectorRequests;
using Anthropic.Models.Beta.Organization.Connectors;
using Anthropic.Models.Beta.Organization.ExternalStorage;
using Anthropic.Models.Beta.Organization.IPAllowlist;
using Anthropic.Models.Beta.Organization.RbacGroups;
using Anthropic.Models.Beta.Organization.SpendLimits;
using Anthropic.Models.Beta.Organization.Users;
using Anthropic.Models.Beta.UserProfiles.EligibilityLists;
using Anthropic.Models.Organization;
using Anthropic.Models.Organization.ComplianceSettings;
using Anthropic.Models.Organization.ExternalKeys;
using Anthropic.Models.Organization.Invites;
using Anthropic.Models.Organization.Plugins;
using Anthropic.Models.Organization.RbacGroups;
using Anthropic.Models.Organization.Users;
using Anthropic.Models.Organization.Workspaces;
using Anthropic.Models.UserProfiles;
using ApiKeys = Anthropic.Models.Organization.ApiKeys;
using BetaMessages = Anthropic.Models.Beta.Messages;
using Environments = Anthropic.Models.Beta.Environments;
using Files = Anthropic.Models.Files;
using Messages = Anthropic.Models.Messages;
using Skills = Anthropic.Models.Skills;
using Workspaces = Anthropic.Models.Beta.Organization.Workspaces;

namespace Anthropic.Models;

[JsonConverter(typeof(ErrorDetailsConverter))]
public record class ErrorDetails : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, ErrorDetailsErrorCode> ErrorCode
    {
        get
        {
            return this.Value switch
            {
                Messages::AvailableToolsLimitExceededErrorDetails _ =>
                    ErrorDetailsErrorCode.AvailableToolsLimitExceeded,
                ClaudeCodeKeyCreatorNotMemberErrorDetails _ =>
                    ErrorDetailsErrorCode.ClaudeCodeKeyCreatorNotMember,
                ClaudeCodeVersionTooOldErrorDetails _ =>
                    ErrorDetailsErrorCode.ClaudeCodeVersionTooOld,
                CmekKeyDisabledErrorDetails _ => ErrorDetailsErrorCode.CmekKeyDisabled,
                CmekKeyNetworkBlockedErrorDetails _ => ErrorDetailsErrorCode.CmekKeyNetworkBlocked,
                CmekNotApprovedErrorDetails _ => ErrorDetailsErrorCode.CmekNotApproved,
                Messages::CompactionBlockAmbiguousErrorDetails _ =>
                    ErrorDetailsErrorCode.CompactionBlockAmbiguous,
                Messages::CompactionBlockMisplacedErrorDetails _ =>
                    ErrorDetailsErrorCode.CompactionBlockMisplaced,
                Messages::CompactionContentMismatchErrorDetails _ =>
                    ErrorDetailsErrorCode.CompactionContentMismatch,
                Messages::CompactionIncompleteTurnErrorDetails _ =>
                    ErrorDetailsErrorCode.CompactionIncompleteTurn,
                Messages::CompactionNothingToSummarizeErrorDetails _ =>
                    ErrorDetailsErrorCode.CompactionNothingToSummarize,
                Messages::CompactionSignatureInvalidErrorDetails _ =>
                    ErrorDetailsErrorCode.CompactionSignatureInvalid,
                Messages::CompactionTooManyToolReferencesErrorDetails _ =>
                    ErrorDetailsErrorCode.CompactionTooManyToolReferences,
                Messages::CompactionToolChangesMismatchErrorDetails _ =>
                    ErrorDetailsErrorCode.CompactionToolChangesMismatch,
                Messages::ImageDimensionsTooLargeErrorDetails _ =>
                    ErrorDetailsErrorCode.ImageDimensionsTooLarge,
                InferenceGeoRequiredErrorDetails _ => ErrorDetailsErrorCode.InferenceGeoRequired,
                Messages::MediaDownloadFailedErrorDetails _ =>
                    ErrorDetailsErrorCode.MediaDownloadFailed,
                Messages::MediaProcessingFailedErrorDetails _ =>
                    ErrorDetailsErrorCode.MediaProcessingFailed,
                OrganizationOnHoldErrorDetails _ => ErrorDetailsErrorCode.OrganizationOnHold,
                OrganizationUrlFetchDisabledErrorDetails _ =>
                    ErrorDetailsErrorCode.OrganizationUrlFetchDisabled,
                RequestBodyEncodingInvalidErrorDetails _ =>
                    ErrorDetailsErrorCode.RequestBodyEncodingInvalid,
                RequestBodyEncodingUnsupportedErrorDetails _ =>
                    ErrorDetailsErrorCode.RequestBodyEncodingUnsupported,
                RequestJsonValuesLimitExceededErrorDetails _ =>
                    ErrorDetailsErrorCode.RequestJsonValuesLimitExceeded,
                Messages::ThreadAlreadyContinuedErrorDetails _ =>
                    ErrorDetailsErrorCode.ThreadAlreadyContinued,
                Messages::ThreadContinueInFlightErrorDetails _ =>
                    ErrorDetailsErrorCode.ThreadContinueInFlight,
                Messages::ThreadFingerprintMismatchErrorDetails _ =>
                    ErrorDetailsErrorCode.ThreadFingerprintMismatch,
                Messages::ThreadUnsupportedRequestErrorDetails _ =>
                    ErrorDetailsErrorCode.ThreadUnsupportedRequest,
                Messages::ToolNameConflictErrorDetails _ => ErrorDetailsErrorCode.ToolNameConflict,
                Messages::ToolReferenceUnresolvedErrorDetails _ =>
                    ErrorDetailsErrorCode.ToolReferenceUnresolved,
                UserProfileRequiredErrorDetails _ => ErrorDetailsErrorCode.UserProfileRequired,
                LinkedOrganizationBillingUnavailableErrorDetails _ =>
                    ErrorDetailsErrorCode.LinkedOrganizationBillingUnavailable,
                LinkedOrganizationSpendLimitReachedErrorDetails _ =>
                    ErrorDetailsErrorCode.LinkedOrganizationSpendLimitReached,
                LinkedBillingRequiredErrorDetails _ => ErrorDetailsErrorCode.LinkedBillingRequired,
                OrganizationMediaUrlsDisabledErrorDetails _ =>
                    ErrorDetailsErrorCode.OrganizationMediaUrlsDisabled,
                UserProfileBillingNotAuthorizedErrorDetails _ =>
                    ErrorDetailsErrorCode.UserProfileBillingNotAuthorized,
                UserProfileNotBillableErrorDetails _ =>
                    ErrorDetailsErrorCode.UserProfileNotBillable,
                Messages::ThreadNotFoundErrorDetails _ => ErrorDetailsErrorCode.ThreadNotFound,
                Skills::SkillReadBlockedUndecryptableErrorDetails _ =>
                    ErrorDetailsErrorCode.SkillReadBlockedUndecryptable,
                RequestBodyTooLargeAfterDecodingErrorDetails _ =>
                    ErrorDetailsErrorCode.RequestBodyTooLargeAfterDecoding,
                ContractSpendLimitReachedErrorDetails _ =>
                    ErrorDetailsErrorCode.ContractSpendLimitReached,
                EnforcedSpendLimitReachedErrorDetails _ =>
                    ErrorDetailsErrorCode.EnforcedSpendLimitReached,
                RampLimitExceededErrorDetails _ => ErrorDetailsErrorCode.RampLimitExceeded,
                Messages::SchemaCompilationRateLimitExceededErrorDetails _ =>
                    ErrorDetailsErrorCode.SchemaCompilationRateLimitExceeded,
                CmekKeyUnreachableErrorDetails _ => ErrorDetailsErrorCode.CmekKeyUnreachable,
                StorageNotReadyErrorDetails _ => ErrorDetailsErrorCode.StorageNotReady,
                Messages::CompactionUnavailableErrorDetails _ =>
                    ErrorDetailsErrorCode.CompactionUnavailable,
                Messages::DocumentTextLimitExceededErrorDetails _ =>
                    ErrorDetailsErrorCode.DocumentTextLimitExceeded,
                WorkspaceHumanReviewDisabledErrorDetails _ =>
                    ErrorDetailsErrorCode.WorkspaceHumanReviewDisabled,
                Files::StorageQuotaExceededErrorDetails _ =>
                    ErrorDetailsErrorCode.StorageQuotaExceeded,
                Files::FileNotDownloadableErrorDetails _ =>
                    ErrorDetailsErrorCode.FileNotDownloadable,
                Files::FileExpiredErrorDetails _ => ErrorDetailsErrorCode.FileExpired,
                CmekContextUnavailableErrorDetails _ =>
                    ErrorDetailsErrorCode.CmekContextUnavailable,
                ApiKeys::OrgApiKeyLimitExceededErrorDetails _ =>
                    ErrorDetailsErrorCode.OrgApiKeyLimitExceeded,
                ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails _ =>
                    ErrorDetailsErrorCode.WorkspaceApiKeyLimitExceeded,
                ApiKeyRequesterUnconfirmedErrorDetails _ =>
                    ErrorDetailsErrorCode.ApiKeyRequesterUnconfirmed,
                SandboxEgressRestrictedErrorDetails _ =>
                    ErrorDetailsErrorCode.SandboxEgressRestricted,
                UserProfileNotFoundErrorDetails _ => ErrorDetailsErrorCode.UserProfileNotFound,
                ExternalKeyInWorkspacePolicyErrorDetails _ =>
                    ErrorDetailsErrorCode.ExternalKeyInWorkspacePolicy,
                AlreadyMemberErrorDetails _ => ErrorDetailsErrorCode.AlreadyMember,
                CannotInviteEmailsWithUnverifiedDomainsErrorDetails _ =>
                    ErrorDetailsErrorCode.CannotInviteEmailsWithUnverifiedDomains,
                EmailDomainNotAllowedErrorDetails _ => ErrorDetailsErrorCode.EmailDomainNotAllowed,
                InviteAlreadyExistsErrorDetails _ => ErrorDetailsErrorCode.InviteAlreadyExists,
                OrgMemberLimitExceededErrorDetails _ =>
                    ErrorDetailsErrorCode.OrgMemberLimitExceeded,
                RbacGroupGrantsOwnerAccessErrorDetails _ =>
                    ErrorDetailsErrorCode.RbacGroupGrantsOwnerAccess,
                RbacGroupOwnerAccessUnconfirmedErrorDetails _ =>
                    ErrorDetailsErrorCode.RbacGroupOwnerAccessUnconfirmed,
                CannotRemoveLastMemberErrorDetails _ =>
                    ErrorDetailsErrorCode.CannotRemoveLastMember,
                ConcurrentMembershipChangeErrorDetails _ =>
                    ErrorDetailsErrorCode.ConcurrentMembershipChange,
                ExternalKeyValidationFailedErrorDetails _ =>
                    ErrorDetailsErrorCode.ExternalKeyValidationFailed,
                ExternalKeyValidationTimedOutErrorDetails _ =>
                    ErrorDetailsErrorCode.ExternalKeyValidationTimedOut,
                KeyProfileMismatchErrorDetails _ => ErrorDetailsErrorCode.KeyProfileMismatch,
                WorkspacePolicyViolationErrorDetails _ =>
                    ErrorDetailsErrorCode.WorkspacePolicyViolation,
                ExternalKeyChangedErrorDetails _ => ErrorDetailsErrorCode.ExternalKeyChanged,
                WorkspaceCreatedIncompleteErrorDetails _ =>
                    ErrorDetailsErrorCode.WorkspaceCreatedIncomplete,
                BaaConfirmationRequiredErrorDetails _ =>
                    ErrorDetailsErrorCode.BaaConfirmationRequired,
                StorageProfileMismatchErrorDetails _ =>
                    ErrorDetailsErrorCode.StorageProfileMismatch,
                UserProfileClearedErrorDetails _ => ErrorDetailsErrorCode.UserProfileCleared,
                ChangeOutcomeUnknownErrorDetails _ => ErrorDetailsErrorCode.ChangeOutcomeUnknown,
                StorageAttachedDuringArchiveErrorDetails _ =>
                    ErrorDetailsErrorCode.StorageAttachedDuringArchive,
                WorkspaceMemberLimitExceededErrorDetails _ =>
                    ErrorDetailsErrorCode.WorkspaceMemberLimitExceeded,
                ComplianceApiInUseErrorDetails _ => ErrorDetailsErrorCode.ComplianceApiInUse,
                OrganizationTypeNotSupportedErrorDetails _ =>
                    ErrorDetailsErrorCode.OrganizationTypeNotSupported,
                ParentOrganizationRequiredErrorDetails _ =>
                    ErrorDetailsErrorCode.ParentOrganizationRequired,
                RbacRoleNotFoundErrorDetails _ => ErrorDetailsErrorCode.RbacRoleNotFound,
                UnsupportedCharsetErrorDetails _ => ErrorDetailsErrorCode.UnsupportedCharset,
                PluginNameTakenErrorDetails _ => ErrorDetailsErrorCode.PluginNameTaken,
                SkillNameTakenErrorDetails _ => ErrorDetailsErrorCode.SkillNameTaken,
                RegistrationPendingErrorDetails _ => ErrorDetailsErrorCode.RegistrationPending,
                ScanFailedErrorDetails _ => ErrorDetailsErrorCode.ScanFailed,
                ScanPendingErrorDetails _ => ErrorDetailsErrorCode.ScanPending,
                BetaMcpServerNameInvalidErrorDetails _ =>
                    ErrorDetailsErrorCode.McpServerNameInvalid,
                BetaMessages::BetaResumptionRequestChangedErrorDetails _ =>
                    ErrorDetailsErrorCode.ResumptionRequestChanged,
                BetaMessages::BetaResumptionTokenInvalidErrorDetails _ =>
                    ErrorDetailsErrorCode.ResumptionTokenInvalid,
                BetaMessages::BetaResumptionTokenRequiredErrorDetails _ =>
                    ErrorDetailsErrorCode.ResumptionTokenRequired,
                BetaMessages::BetaResumptionTokenUnusableErrorDetails _ =>
                    ErrorDetailsErrorCode.ResumptionTokenUnusable,
                BetaOrganizationMcpServersDisabledErrorDetails _ =>
                    ErrorDetailsErrorCode.OrganizationMcpServersDisabled,
                BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails _ =>
                    ErrorDetailsErrorCode.ResumptionTokenCheckUnavailable,
                Environments::BetaEnvironmentCreateDisabledErrorDetails _ =>
                    ErrorDetailsErrorCode.EnvironmentCreateDisabled,
                Environments::BetaEnvironmentArchivedErrorDetails _ =>
                    ErrorDetailsErrorCode.EnvironmentArchived,
                Environments::BetaInvalidConfigTypeChangeErrorDetails _ =>
                    ErrorDetailsErrorCode.InvalidConfigTypeChange,
                Environments::BetaEnvironmentUpdateDisabledErrorDetails _ =>
                    ErrorDetailsErrorCode.EnvironmentUpdateDisabled,
                BetaHeartbeatPreconditionFailedErrorDetails _ =>
                    ErrorDetailsErrorCode.HeartbeatPreconditionFailed,
                Environments::BetaInvalidMetadataErrorDetails _ =>
                    ErrorDetailsErrorCode.InvalidMetadata,
                BetaAuthorizationCheckUnavailableErrorDetails _ =>
                    ErrorDetailsErrorCode.AuthorizationCheckUnavailable,
                BetaEligibilityListNotFoundErrorDetails _ =>
                    ErrorDetailsErrorCode.EligibilityListNotFound,
                BetaEligibilityListFileRetiredErrorDetails _ =>
                    ErrorDetailsErrorCode.EligibilityListFileRetired,
                BetaGrantRequiredErrorDetails _ => ErrorDetailsErrorCode.GrantRequired,
                BetaOrganizationNotEligibleErrorDetails _ =>
                    ErrorDetailsErrorCode.OrganizationNotEligible,
                BetaProviderNotAllowedErrorDetails _ => ErrorDetailsErrorCode.ProviderNotAllowed,
                BetaUnsupportedRegionErrorDetails _ => ErrorDetailsErrorCode.UnsupportedRegion,
                BetaStorageAlreadyRegisteredErrorDetails _ =>
                    ErrorDetailsErrorCode.StorageAlreadyRegistered,
                BetaInvalidStorageArnErrorDetails _ => ErrorDetailsErrorCode.InvalidStorageArn,
                BetaExternalStorageInUseErrorDetails _ =>
                    ErrorDetailsErrorCode.ExternalStorageInUse,
                BetaExternalStorageInWorkspacePolicyErrorDetails _ =>
                    ErrorDetailsErrorCode.ExternalStorageInWorkspacePolicy,
                BetaStorageVerificationFailedErrorDetails _ =>
                    ErrorDetailsErrorCode.StorageVerificationFailed,
                BetaExternalKeyNotFoundErrorDetails _ => ErrorDetailsErrorCode.ExternalKeyNotFound,
                BetaExternalKeyProviderMismatchErrorDetails _ =>
                    ErrorDetailsErrorCode.ExternalKeyProviderMismatch,
                BetaGcpProjectNotVerifiedErrorDetails _ =>
                    ErrorDetailsErrorCode.GcpProjectNotVerified,
                BetaRegionNotSupportedErrorDetails _ => ErrorDetailsErrorCode.RegionNotSupported,
                BetaStorageNotApprovedErrorDetails _ => ErrorDetailsErrorCode.StorageNotApproved,
                BetaGcpProjectControlledByAnotherOrganizationErrorDetails _ =>
                    ErrorDetailsErrorCode.GcpProjectControlledByAnotherOrganization,
                BetaStorageInUseErrorDetails _ => ErrorDetailsErrorCode.StorageInUse,
                BetaCannotSignOutPrimaryOwnerErrorDetails _ =>
                    ErrorDetailsErrorCode.CannotSignOutPrimaryOwner,
                BetaCannotSignOutSelfErrorDetails _ => ErrorDetailsErrorCode.CannotSignOutSelf,
                BetaOrganizationNotEnrolledInBetaErrorDetails _ =>
                    ErrorDetailsErrorCode.OrganizationNotEnrolledInBeta,
                BetaCannotSignOutManagedMemberErrorDetails _ =>
                    ErrorDetailsErrorCode.CannotSignOutManagedMember,
                BetaCannotSignOutMembershipAdminErrorDetails _ =>
                    ErrorDetailsErrorCode.CannotSignOutMembershipAdmin,
                BetaCannotSignOutOwnerErrorDetails _ => ErrorDetailsErrorCode.CannotSignOutOwner,
                BetaCannotSignOutPrivilegedMemberErrorDetails _ =>
                    ErrorDetailsErrorCode.CannotSignOutPrivilegedMember,
                BetaApprovalRequiredErrorDetails _ => ErrorDetailsErrorCode.ApprovalRequired,
                BetaExternalStorageNotAvailableErrorDetails _ =>
                    ErrorDetailsErrorCode.ExternalStorageNotAvailable,
                BetaHumanReviewNotAvailableErrorDetails _ =>
                    ErrorDetailsErrorCode.HumanReviewNotAvailable,
                Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails _ =>
                    ErrorDetailsErrorCode.HumanReviewOnWithExternalStorage,
                BetaStorageCapacityReachedErrorDetails _ =>
                    ErrorDetailsErrorCode.StorageCapacityReached,
                BetaStorageNotAttachableErrorDetails _ =>
                    ErrorDetailsErrorCode.StorageNotAttachable,
                Workspaces::BetaTranscriptsStorageRequiredErrorDetails _ =>
                    ErrorDetailsErrorCode.TranscriptsStorageRequired,
                BetaStorageAttachLimitReachedErrorDetails _ =>
                    ErrorDetailsErrorCode.StorageAttachLimitReached,
                BetaStorageProfileStillRequiredErrorDetails _ =>
                    ErrorDetailsErrorCode.StorageProfileStillRequired,
                BetaStorageChangedConcurrentlyErrorDetails _ =>
                    ErrorDetailsErrorCode.StorageChangedConcurrently,
                Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails _ =>
                    ErrorDetailsErrorCode.WorkspaceChangedConcurrently,
                BetaIPNotInAllowedRangeErrorDetails _ => ErrorDetailsErrorCode.IPNotInAllowedRange,
                BetaIPAllowlistCannotRemoveLastRangeErrorDetails _ =>
                    ErrorDetailsErrorCode.IPAllowlistCannotRemoveLastRange,
                BetaIPAllowlistDuplicateRangeErrorDetails _ =>
                    ErrorDetailsErrorCode.IPAllowlistDuplicateRange,
                BetaIPAllowlistRangeTooBroadErrorDetails _ =>
                    ErrorDetailsErrorCode.IPAllowlistRangeTooBroad,
                BetaIPAllowlistTooManyChangesErrorDetails _ =>
                    ErrorDetailsErrorCode.IPAllowlistTooManyChanges,
                BetaIPAllowlistTooManyRangesErrorDetails _ =>
                    ErrorDetailsErrorCode.IPAllowlistTooManyRanges,
                BetaIPAllowlistWouldLockOutErrorDetails _ =>
                    ErrorDetailsErrorCode.IPAllowlistWouldLockOut,
                BetaIPAllowlistChangesDisabledErrorDetails _ =>
                    ErrorDetailsErrorCode.IPAllowlistChangesDisabled,
                BetaIPAllowlistBusyErrorDetails _ => ErrorDetailsErrorCode.IPAllowlistBusy,
                BetaIPAllowlistVersionMismatchErrorDetails _ =>
                    ErrorDetailsErrorCode.IPAllowlistVersionMismatch,
                BetaReportPageTooLargeErrorDetails _ => ErrorDetailsErrorCode.ReportPageTooLarge,
                BetaTooManyReportGroupsErrorDetails _ => ErrorDetailsErrorCode.TooManyReportGroups,
                BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails _ =>
                    ErrorDetailsErrorCode.SpendLimitsAdminApiWritesNotEnabled,
                BetaTooManyConnectorsErrorDetails _ => ErrorDetailsErrorCode.TooManyConnectors,
                BetaTooManyConnectorRequestsErrorDetails _ =>
                    ErrorDetailsErrorCode.TooManyConnectorRequests,
                BetaConnectorPreviouslyRemovedErrorDetails _ =>
                    ErrorDetailsErrorCode.ConnectorPreviouslyRemoved,
                BetaConnectorRequestDeniedErrorDetails _ =>
                    ErrorDetailsErrorCode.ConnectorRequestDenied,
                BetaConnectorRequiresSetupErrorDetails _ =>
                    ErrorDetailsErrorCode.ConnectorRequiresSetup,
                BetaConnectorUnavailableErrorDetails _ =>
                    ErrorDetailsErrorCode.ConnectorUnavailable,
                BetaLegalAttestationRequiredErrorDetails _ =>
                    ErrorDetailsErrorCode.LegalAttestationRequired,
                BetaBlockNotRemovedErrorDetails _ => ErrorDetailsErrorCode.BlockNotRemoved,
                BetaConnectorRequestApprovedErrorDetails _ =>
                    ErrorDetailsErrorCode.ConnectorRequestApproved,
                BetaBlockNotRecordedErrorDetails _ => ErrorDetailsErrorCode.BlockNotRecorded,
                BetaTagKeyNotListErrorDetails _ => ErrorDetailsErrorCode.TagKeyNotList,
                BetaInvalidTagValueErrorDetails _ => ErrorDetailsErrorCode.InvalidTagValue,
                BetaTagKeyArchivedErrorDetails _ => ErrorDetailsErrorCode.TagKeyArchived,
                BetaTooManyListedTagValuesErrorDetails _ =>
                    ErrorDetailsErrorCode.TooManyListedTagValues,
                BetaTagValueArchivedErrorDetails _ => ErrorDetailsErrorCode.TagValueArchived,
                BetaTagValueNotOnListErrorDetails _ => ErrorDetailsErrorCode.TagValueNotOnList,
                BetaTooManyUnlistedTagValuesErrorDetails _ =>
                    ErrorDetailsErrorCode.TooManyUnlistedTagValues,
                BetaUnknownTagKeyErrorDetails _ => ErrorDetailsErrorCode.UnknownTagKey,
                BetaRequestBodyTimeoutErrorDetails _ => ErrorDetailsErrorCode.RequestBodyTimeout,
                BetaSettingsDocumentLimitExceededErrorDetails _ =>
                    ErrorDetailsErrorCode.SettingsDocumentLimitExceeded,
                BetaSettingsHistoryLimitExceededErrorDetails _ =>
                    ErrorDetailsErrorCode.SettingsHistoryLimitExceeded,
                BetaCmekFeatureUnsupportedErrorDetails _ =>
                    ErrorDetailsErrorCode.CmekFeatureUnsupported,
                BetaRbacGroupManagedSettingsNotFoundErrorDetails _ =>
                    ErrorDetailsErrorCode.RbacGroupManagedSettingsNotFound,
                BetaRbacGroupOrderLimitExceededErrorDetails _ =>
                    ErrorDetailsErrorCode.RbacGroupOrderLimitExceeded,
                BetaRbacGroupNotFoundErrorDetails _ => ErrorDetailsErrorCode.RbacGroupNotFound,
                BetaSlackChannelSetUpSettingsRefusedErrorDetails _ =>
                    ErrorDetailsErrorCode.SlackChannelSetUpSettingsRefused,
                BetaApiKeyScopeMissingErrorDetails _ => ErrorDetailsErrorCode.ApiKeyScopeMissing,
                BetaClaudeTagWritesNotEnabledErrorDetails _ =>
                    ErrorDetailsErrorCode.ClaudeTagWritesNotEnabled,
                BetaComplianceConfigurationRestrictedErrorDetails _ =>
                    ErrorDetailsErrorCode.ComplianceConfigurationRestricted,
                BetaOrganizationLevelScopedApiKeyRequiredErrorDetails _ =>
                    ErrorDetailsErrorCode.OrganizationLevelScopedApiKeyRequired,
                Environments::BetaEnvironmentNotFoundErrorDetails _ =>
                    ErrorDetailsErrorCode.EnvironmentNotFound,
                BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails _ =>
                    ErrorDetailsErrorCode.SlackChannelSetUpEnvironmentNotFound,
                BetaSlackChannelSetUpSettingsConflictErrorDetails _ =>
                    ErrorDetailsErrorCode.SlackChannelSetUpSettingsConflict,
                BetaBundleLimitExceededErrorDetails _ => ErrorDetailsErrorCode.BundleLimitExceeded,
                BetaCmekNotRuledOutErrorDetails _ => ErrorDetailsErrorCode.CmekNotRuledOut,
                BetaCmekOperationUnsupportedErrorDetails _ =>
                    ErrorDetailsErrorCode.CmekOperationUnsupported,
                BetaRemoteSessionsNotEnabledErrorDetails _ =>
                    ErrorDetailsErrorCode.RemoteSessionsNotEnabled,
                BetaBundleAttachmentNotSupportedErrorDetails _ =>
                    ErrorDetailsErrorCode.BundleAttachmentNotSupported,
                BetaBundleOnCallErrorDetails _ => ErrorDetailsErrorCode.BundleOnCall,
                BetaPluginLimitExceededErrorDetails _ => ErrorDetailsErrorCode.PluginLimitExceeded,
                BetaPluginNotAvailableErrorDetails _ => ErrorDetailsErrorCode.PluginNotAvailable,
                BetaRepositoryLimitExceededErrorDetails _ =>
                    ErrorDetailsErrorCode.RepositoryLimitExceeded,
                BetaRepositoryNotAvailableErrorDetails _ =>
                    ErrorDetailsErrorCode.RepositoryNotAvailable,
                BetaRepositoryReadOnlyErrorDetails _ => ErrorDetailsErrorCode.RepositoryReadOnly,
                BetaRepositoryRenamedErrorDetails _ => ErrorDetailsErrorCode.RepositoryRenamed,
                BetaRepositoryWritableErrorDetails _ => ErrorDetailsErrorCode.RepositoryWritable,
                BetaCredentialAuthRequiredErrorDetails _ =>
                    ErrorDetailsErrorCode.CredentialAuthRequired,
                BetaCredentialHostNotAllowedErrorDetails _ =>
                    ErrorDetailsErrorCode.CredentialHostNotAllowed,
                BetaCredentialHostRestrictedErrorDetails _ =>
                    ErrorDetailsErrorCode.CredentialHostRestricted,
                BetaCredentialLimitExceededErrorDetails _ =>
                    ErrorDetailsErrorCode.CredentialLimitExceeded,
                BetaCredentialAlreadyExistsErrorDetails _ =>
                    ErrorDetailsErrorCode.CredentialAlreadyExists,
                BetaCredentialHostInUseErrorDetails _ => ErrorDetailsErrorCode.CredentialHostInUse,
                BetaCredentialReadOnlyErrorDetails _ => ErrorDetailsErrorCode.CredentialReadOnly,
                BetaClaudeTagCredentialsNotEnabledErrorDetails _ =>
                    ErrorDetailsErrorCode.ClaudeTagCredentialsNotEnabled,
                BetaDomainLimitExceededErrorDetails _ => ErrorDetailsErrorCode.DomainLimitExceeded,
                BetaDomainAlreadyExistsErrorDetails _ => ErrorDetailsErrorCode.DomainAlreadyExists,
                BetaDomainReadOnlyErrorDetails _ => ErrorDetailsErrorCode.DomainReadOnly,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<
                    ApiEnum<string, ErrorDetailsErrorCode>
                >(this.Json, "error_code"),
            };
        }
    }

    public IReadOnlyList<string>? Paths
    {
        get
        {
            return this.Value switch
            {
                Messages::AvailableToolsLimitExceededErrorDetails _ => null,
                ClaudeCodeKeyCreatorNotMemberErrorDetails _ => null,
                ClaudeCodeVersionTooOldErrorDetails _ => null,
                CmekKeyDisabledErrorDetails _ => null,
                CmekKeyNetworkBlockedErrorDetails _ => null,
                CmekNotApprovedErrorDetails _ => null,
                Messages::CompactionBlockAmbiguousErrorDetails _ => null,
                Messages::CompactionBlockMisplacedErrorDetails _ => null,
                Messages::CompactionContentMismatchErrorDetails _ => null,
                Messages::CompactionIncompleteTurnErrorDetails _ => null,
                Messages::CompactionNothingToSummarizeErrorDetails _ => null,
                Messages::CompactionSignatureInvalidErrorDetails _ => null,
                Messages::CompactionTooManyToolReferencesErrorDetails _ => null,
                Messages::CompactionToolChangesMismatchErrorDetails _ => null,
                Messages::ImageDimensionsTooLargeErrorDetails x => x.Paths,
                InferenceGeoRequiredErrorDetails _ => null,
                Messages::MediaDownloadFailedErrorDetails x => x.Paths,
                Messages::MediaProcessingFailedErrorDetails x => x.Paths,
                OrganizationOnHoldErrorDetails _ => null,
                OrganizationUrlFetchDisabledErrorDetails _ => null,
                RequestBodyEncodingInvalidErrorDetails _ => null,
                RequestBodyEncodingUnsupportedErrorDetails _ => null,
                RequestJsonValuesLimitExceededErrorDetails _ => null,
                Messages::ThreadAlreadyContinuedErrorDetails _ => null,
                Messages::ThreadContinueInFlightErrorDetails _ => null,
                Messages::ThreadFingerprintMismatchErrorDetails _ => null,
                Messages::ThreadUnsupportedRequestErrorDetails _ => null,
                Messages::ToolNameConflictErrorDetails _ => null,
                Messages::ToolReferenceUnresolvedErrorDetails _ => null,
                UserProfileRequiredErrorDetails _ => null,
                LinkedOrganizationBillingUnavailableErrorDetails _ => null,
                LinkedOrganizationSpendLimitReachedErrorDetails _ => null,
                LinkedBillingRequiredErrorDetails _ => null,
                OrganizationMediaUrlsDisabledErrorDetails _ => null,
                UserProfileBillingNotAuthorizedErrorDetails _ => null,
                UserProfileNotBillableErrorDetails _ => null,
                Messages::ThreadNotFoundErrorDetails _ => null,
                Skills::SkillReadBlockedUndecryptableErrorDetails _ => null,
                RequestBodyTooLargeAfterDecodingErrorDetails _ => null,
                ContractSpendLimitReachedErrorDetails _ => null,
                EnforcedSpendLimitReachedErrorDetails _ => null,
                RampLimitExceededErrorDetails _ => null,
                Messages::SchemaCompilationRateLimitExceededErrorDetails _ => null,
                CmekKeyUnreachableErrorDetails _ => null,
                StorageNotReadyErrorDetails _ => null,
                Messages::CompactionUnavailableErrorDetails _ => null,
                Messages::DocumentTextLimitExceededErrorDetails _ => null,
                WorkspaceHumanReviewDisabledErrorDetails _ => null,
                Files::StorageQuotaExceededErrorDetails _ => null,
                Files::FileNotDownloadableErrorDetails _ => null,
                Files::FileExpiredErrorDetails _ => null,
                CmekContextUnavailableErrorDetails _ => null,
                ApiKeys::OrgApiKeyLimitExceededErrorDetails _ => null,
                ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails _ => null,
                ApiKeyRequesterUnconfirmedErrorDetails _ => null,
                SandboxEgressRestrictedErrorDetails _ => null,
                UserProfileNotFoundErrorDetails _ => null,
                ExternalKeyInWorkspacePolicyErrorDetails _ => null,
                AlreadyMemberErrorDetails _ => null,
                CannotInviteEmailsWithUnverifiedDomainsErrorDetails _ => null,
                EmailDomainNotAllowedErrorDetails _ => null,
                InviteAlreadyExistsErrorDetails _ => null,
                OrgMemberLimitExceededErrorDetails _ => null,
                RbacGroupGrantsOwnerAccessErrorDetails _ => null,
                RbacGroupOwnerAccessUnconfirmedErrorDetails _ => null,
                CannotRemoveLastMemberErrorDetails _ => null,
                ConcurrentMembershipChangeErrorDetails _ => null,
                ExternalKeyValidationFailedErrorDetails _ => null,
                ExternalKeyValidationTimedOutErrorDetails _ => null,
                KeyProfileMismatchErrorDetails _ => null,
                WorkspacePolicyViolationErrorDetails _ => null,
                ExternalKeyChangedErrorDetails _ => null,
                WorkspaceCreatedIncompleteErrorDetails _ => null,
                BaaConfirmationRequiredErrorDetails _ => null,
                StorageProfileMismatchErrorDetails _ => null,
                UserProfileClearedErrorDetails _ => null,
                ChangeOutcomeUnknownErrorDetails _ => null,
                StorageAttachedDuringArchiveErrorDetails _ => null,
                WorkspaceMemberLimitExceededErrorDetails _ => null,
                ComplianceApiInUseErrorDetails _ => null,
                OrganizationTypeNotSupportedErrorDetails _ => null,
                ParentOrganizationRequiredErrorDetails _ => null,
                RbacRoleNotFoundErrorDetails _ => null,
                UnsupportedCharsetErrorDetails _ => null,
                PluginNameTakenErrorDetails _ => null,
                SkillNameTakenErrorDetails _ => null,
                RegistrationPendingErrorDetails _ => null,
                ScanFailedErrorDetails _ => null,
                ScanPendingErrorDetails _ => null,
                BetaMcpServerNameInvalidErrorDetails _ => null,
                BetaMessages::BetaResumptionRequestChangedErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenInvalidErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenRequiredErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenUnusableErrorDetails _ => null,
                BetaOrganizationMcpServersDisabledErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails _ => null,
                Environments::BetaEnvironmentCreateDisabledErrorDetails _ => null,
                Environments::BetaEnvironmentArchivedErrorDetails _ => null,
                Environments::BetaInvalidConfigTypeChangeErrorDetails _ => null,
                Environments::BetaEnvironmentUpdateDisabledErrorDetails _ => null,
                BetaHeartbeatPreconditionFailedErrorDetails _ => null,
                Environments::BetaInvalidMetadataErrorDetails _ => null,
                BetaAuthorizationCheckUnavailableErrorDetails _ => null,
                BetaEligibilityListNotFoundErrorDetails _ => null,
                BetaEligibilityListFileRetiredErrorDetails _ => null,
                BetaGrantRequiredErrorDetails _ => null,
                BetaOrganizationNotEligibleErrorDetails _ => null,
                BetaProviderNotAllowedErrorDetails _ => null,
                BetaUnsupportedRegionErrorDetails _ => null,
                BetaStorageAlreadyRegisteredErrorDetails _ => null,
                BetaInvalidStorageArnErrorDetails _ => null,
                BetaExternalStorageInUseErrorDetails _ => null,
                BetaExternalStorageInWorkspacePolicyErrorDetails _ => null,
                BetaStorageVerificationFailedErrorDetails _ => null,
                BetaExternalKeyNotFoundErrorDetails _ => null,
                BetaExternalKeyProviderMismatchErrorDetails _ => null,
                BetaGcpProjectNotVerifiedErrorDetails _ => null,
                BetaRegionNotSupportedErrorDetails _ => null,
                BetaStorageNotApprovedErrorDetails _ => null,
                BetaGcpProjectControlledByAnotherOrganizationErrorDetails _ => null,
                BetaStorageInUseErrorDetails _ => null,
                BetaCannotSignOutPrimaryOwnerErrorDetails _ => null,
                BetaCannotSignOutSelfErrorDetails _ => null,
                BetaOrganizationNotEnrolledInBetaErrorDetails _ => null,
                BetaCannotSignOutManagedMemberErrorDetails _ => null,
                BetaCannotSignOutMembershipAdminErrorDetails _ => null,
                BetaCannotSignOutOwnerErrorDetails _ => null,
                BetaCannotSignOutPrivilegedMemberErrorDetails _ => null,
                BetaApprovalRequiredErrorDetails _ => null,
                BetaExternalStorageNotAvailableErrorDetails _ => null,
                BetaHumanReviewNotAvailableErrorDetails _ => null,
                Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails _ => null,
                BetaStorageCapacityReachedErrorDetails _ => null,
                BetaStorageNotAttachableErrorDetails _ => null,
                Workspaces::BetaTranscriptsStorageRequiredErrorDetails _ => null,
                BetaStorageAttachLimitReachedErrorDetails _ => null,
                BetaStorageProfileStillRequiredErrorDetails _ => null,
                BetaStorageChangedConcurrentlyErrorDetails _ => null,
                Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails _ => null,
                BetaIPNotInAllowedRangeErrorDetails _ => null,
                BetaIPAllowlistCannotRemoveLastRangeErrorDetails _ => null,
                BetaIPAllowlistDuplicateRangeErrorDetails _ => null,
                BetaIPAllowlistRangeTooBroadErrorDetails _ => null,
                BetaIPAllowlistTooManyChangesErrorDetails _ => null,
                BetaIPAllowlistTooManyRangesErrorDetails _ => null,
                BetaIPAllowlistWouldLockOutErrorDetails _ => null,
                BetaIPAllowlistChangesDisabledErrorDetails _ => null,
                BetaIPAllowlistBusyErrorDetails _ => null,
                BetaIPAllowlistVersionMismatchErrorDetails _ => null,
                BetaReportPageTooLargeErrorDetails _ => null,
                BetaTooManyReportGroupsErrorDetails _ => null,
                BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails _ => null,
                BetaTooManyConnectorsErrorDetails _ => null,
                BetaTooManyConnectorRequestsErrorDetails _ => null,
                BetaConnectorPreviouslyRemovedErrorDetails _ => null,
                BetaConnectorRequestDeniedErrorDetails _ => null,
                BetaConnectorRequiresSetupErrorDetails _ => null,
                BetaConnectorUnavailableErrorDetails _ => null,
                BetaLegalAttestationRequiredErrorDetails _ => null,
                BetaBlockNotRemovedErrorDetails _ => null,
                BetaConnectorRequestApprovedErrorDetails _ => null,
                BetaBlockNotRecordedErrorDetails _ => null,
                BetaTagKeyNotListErrorDetails _ => null,
                BetaInvalidTagValueErrorDetails _ => null,
                BetaTagKeyArchivedErrorDetails _ => null,
                BetaTooManyListedTagValuesErrorDetails _ => null,
                BetaTagValueArchivedErrorDetails _ => null,
                BetaTagValueNotOnListErrorDetails _ => null,
                BetaTooManyUnlistedTagValuesErrorDetails _ => null,
                BetaUnknownTagKeyErrorDetails _ => null,
                BetaRequestBodyTimeoutErrorDetails _ => null,
                BetaSettingsDocumentLimitExceededErrorDetails _ => null,
                BetaSettingsHistoryLimitExceededErrorDetails _ => null,
                BetaCmekFeatureUnsupportedErrorDetails _ => null,
                BetaRbacGroupManagedSettingsNotFoundErrorDetails _ => null,
                BetaRbacGroupOrderLimitExceededErrorDetails _ => null,
                BetaRbacGroupNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpSettingsRefusedErrorDetails _ => null,
                BetaApiKeyScopeMissingErrorDetails _ => null,
                BetaClaudeTagWritesNotEnabledErrorDetails _ => null,
                BetaComplianceConfigurationRestrictedErrorDetails _ => null,
                BetaOrganizationLevelScopedApiKeyRequiredErrorDetails _ => null,
                Environments::BetaEnvironmentNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpSettingsConflictErrorDetails _ => null,
                BetaBundleLimitExceededErrorDetails _ => null,
                BetaCmekNotRuledOutErrorDetails _ => null,
                BetaCmekOperationUnsupportedErrorDetails _ => null,
                BetaRemoteSessionsNotEnabledErrorDetails _ => null,
                BetaBundleAttachmentNotSupportedErrorDetails _ => null,
                BetaBundleOnCallErrorDetails _ => null,
                BetaPluginLimitExceededErrorDetails _ => null,
                BetaPluginNotAvailableErrorDetails _ => null,
                BetaRepositoryLimitExceededErrorDetails _ => null,
                BetaRepositoryNotAvailableErrorDetails _ => null,
                BetaRepositoryReadOnlyErrorDetails _ => null,
                BetaRepositoryRenamedErrorDetails _ => null,
                BetaRepositoryWritableErrorDetails _ => null,
                BetaCredentialAuthRequiredErrorDetails _ => null,
                BetaCredentialHostNotAllowedErrorDetails _ => null,
                BetaCredentialHostRestrictedErrorDetails _ => null,
                BetaCredentialLimitExceededErrorDetails _ => null,
                BetaCredentialAlreadyExistsErrorDetails _ => null,
                BetaCredentialHostInUseErrorDetails _ => null,
                BetaCredentialReadOnlyErrorDetails _ => null,
                BetaClaudeTagCredentialsNotEnabledErrorDetails _ => null,
                BetaDomainLimitExceededErrorDetails _ => null,
                BetaDomainAlreadyExistsErrorDetails _ => null,
                BetaDomainReadOnlyErrorDetails _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<IReadOnlyList<string>>(
                    this.Json,
                    "paths"
                ),
            };
        }
    }

    public string? PluginID
    {
        get
        {
            return this.Value switch
            {
                Messages::AvailableToolsLimitExceededErrorDetails _ => null,
                ClaudeCodeKeyCreatorNotMemberErrorDetails _ => null,
                ClaudeCodeVersionTooOldErrorDetails _ => null,
                CmekKeyDisabledErrorDetails _ => null,
                CmekKeyNetworkBlockedErrorDetails _ => null,
                CmekNotApprovedErrorDetails _ => null,
                Messages::CompactionBlockAmbiguousErrorDetails _ => null,
                Messages::CompactionBlockMisplacedErrorDetails _ => null,
                Messages::CompactionContentMismatchErrorDetails _ => null,
                Messages::CompactionIncompleteTurnErrorDetails _ => null,
                Messages::CompactionNothingToSummarizeErrorDetails _ => null,
                Messages::CompactionSignatureInvalidErrorDetails _ => null,
                Messages::CompactionTooManyToolReferencesErrorDetails _ => null,
                Messages::CompactionToolChangesMismatchErrorDetails _ => null,
                Messages::ImageDimensionsTooLargeErrorDetails _ => null,
                InferenceGeoRequiredErrorDetails _ => null,
                Messages::MediaDownloadFailedErrorDetails _ => null,
                Messages::MediaProcessingFailedErrorDetails _ => null,
                OrganizationOnHoldErrorDetails _ => null,
                OrganizationUrlFetchDisabledErrorDetails _ => null,
                RequestBodyEncodingInvalidErrorDetails _ => null,
                RequestBodyEncodingUnsupportedErrorDetails _ => null,
                RequestJsonValuesLimitExceededErrorDetails _ => null,
                Messages::ThreadAlreadyContinuedErrorDetails _ => null,
                Messages::ThreadContinueInFlightErrorDetails _ => null,
                Messages::ThreadFingerprintMismatchErrorDetails _ => null,
                Messages::ThreadUnsupportedRequestErrorDetails _ => null,
                Messages::ToolNameConflictErrorDetails _ => null,
                Messages::ToolReferenceUnresolvedErrorDetails _ => null,
                UserProfileRequiredErrorDetails _ => null,
                LinkedOrganizationBillingUnavailableErrorDetails _ => null,
                LinkedOrganizationSpendLimitReachedErrorDetails _ => null,
                LinkedBillingRequiredErrorDetails _ => null,
                OrganizationMediaUrlsDisabledErrorDetails _ => null,
                UserProfileBillingNotAuthorizedErrorDetails _ => null,
                UserProfileNotBillableErrorDetails _ => null,
                Messages::ThreadNotFoundErrorDetails _ => null,
                Skills::SkillReadBlockedUndecryptableErrorDetails _ => null,
                RequestBodyTooLargeAfterDecodingErrorDetails _ => null,
                ContractSpendLimitReachedErrorDetails _ => null,
                EnforcedSpendLimitReachedErrorDetails _ => null,
                RampLimitExceededErrorDetails _ => null,
                Messages::SchemaCompilationRateLimitExceededErrorDetails _ => null,
                CmekKeyUnreachableErrorDetails _ => null,
                StorageNotReadyErrorDetails _ => null,
                Messages::CompactionUnavailableErrorDetails _ => null,
                Messages::DocumentTextLimitExceededErrorDetails _ => null,
                WorkspaceHumanReviewDisabledErrorDetails _ => null,
                Files::StorageQuotaExceededErrorDetails _ => null,
                Files::FileNotDownloadableErrorDetails _ => null,
                Files::FileExpiredErrorDetails _ => null,
                CmekContextUnavailableErrorDetails _ => null,
                ApiKeys::OrgApiKeyLimitExceededErrorDetails _ => null,
                ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails _ => null,
                ApiKeyRequesterUnconfirmedErrorDetails _ => null,
                SandboxEgressRestrictedErrorDetails _ => null,
                UserProfileNotFoundErrorDetails _ => null,
                ExternalKeyInWorkspacePolicyErrorDetails _ => null,
                AlreadyMemberErrorDetails _ => null,
                CannotInviteEmailsWithUnverifiedDomainsErrorDetails _ => null,
                EmailDomainNotAllowedErrorDetails _ => null,
                InviteAlreadyExistsErrorDetails _ => null,
                OrgMemberLimitExceededErrorDetails _ => null,
                RbacGroupGrantsOwnerAccessErrorDetails _ => null,
                RbacGroupOwnerAccessUnconfirmedErrorDetails _ => null,
                CannotRemoveLastMemberErrorDetails _ => null,
                ConcurrentMembershipChangeErrorDetails _ => null,
                ExternalKeyValidationFailedErrorDetails _ => null,
                ExternalKeyValidationTimedOutErrorDetails _ => null,
                KeyProfileMismatchErrorDetails _ => null,
                WorkspacePolicyViolationErrorDetails _ => null,
                ExternalKeyChangedErrorDetails _ => null,
                WorkspaceCreatedIncompleteErrorDetails _ => null,
                BaaConfirmationRequiredErrorDetails _ => null,
                StorageProfileMismatchErrorDetails _ => null,
                UserProfileClearedErrorDetails _ => null,
                ChangeOutcomeUnknownErrorDetails _ => null,
                StorageAttachedDuringArchiveErrorDetails _ => null,
                WorkspaceMemberLimitExceededErrorDetails _ => null,
                ComplianceApiInUseErrorDetails _ => null,
                OrganizationTypeNotSupportedErrorDetails _ => null,
                ParentOrganizationRequiredErrorDetails _ => null,
                RbacRoleNotFoundErrorDetails _ => null,
                UnsupportedCharsetErrorDetails _ => null,
                PluginNameTakenErrorDetails x => x.PluginID,
                SkillNameTakenErrorDetails _ => null,
                RegistrationPendingErrorDetails x => x.PluginID,
                ScanFailedErrorDetails _ => null,
                ScanPendingErrorDetails _ => null,
                BetaMcpServerNameInvalidErrorDetails _ => null,
                BetaMessages::BetaResumptionRequestChangedErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenInvalidErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenRequiredErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenUnusableErrorDetails _ => null,
                BetaOrganizationMcpServersDisabledErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails _ => null,
                Environments::BetaEnvironmentCreateDisabledErrorDetails _ => null,
                Environments::BetaEnvironmentArchivedErrorDetails _ => null,
                Environments::BetaInvalidConfigTypeChangeErrorDetails _ => null,
                Environments::BetaEnvironmentUpdateDisabledErrorDetails _ => null,
                BetaHeartbeatPreconditionFailedErrorDetails _ => null,
                Environments::BetaInvalidMetadataErrorDetails _ => null,
                BetaAuthorizationCheckUnavailableErrorDetails _ => null,
                BetaEligibilityListNotFoundErrorDetails _ => null,
                BetaEligibilityListFileRetiredErrorDetails _ => null,
                BetaGrantRequiredErrorDetails _ => null,
                BetaOrganizationNotEligibleErrorDetails _ => null,
                BetaProviderNotAllowedErrorDetails _ => null,
                BetaUnsupportedRegionErrorDetails _ => null,
                BetaStorageAlreadyRegisteredErrorDetails _ => null,
                BetaInvalidStorageArnErrorDetails _ => null,
                BetaExternalStorageInUseErrorDetails _ => null,
                BetaExternalStorageInWorkspacePolicyErrorDetails _ => null,
                BetaStorageVerificationFailedErrorDetails _ => null,
                BetaExternalKeyNotFoundErrorDetails _ => null,
                BetaExternalKeyProviderMismatchErrorDetails _ => null,
                BetaGcpProjectNotVerifiedErrorDetails _ => null,
                BetaRegionNotSupportedErrorDetails _ => null,
                BetaStorageNotApprovedErrorDetails _ => null,
                BetaGcpProjectControlledByAnotherOrganizationErrorDetails _ => null,
                BetaStorageInUseErrorDetails _ => null,
                BetaCannotSignOutPrimaryOwnerErrorDetails _ => null,
                BetaCannotSignOutSelfErrorDetails _ => null,
                BetaOrganizationNotEnrolledInBetaErrorDetails _ => null,
                BetaCannotSignOutManagedMemberErrorDetails _ => null,
                BetaCannotSignOutMembershipAdminErrorDetails _ => null,
                BetaCannotSignOutOwnerErrorDetails _ => null,
                BetaCannotSignOutPrivilegedMemberErrorDetails _ => null,
                BetaApprovalRequiredErrorDetails _ => null,
                BetaExternalStorageNotAvailableErrorDetails _ => null,
                BetaHumanReviewNotAvailableErrorDetails _ => null,
                Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails _ => null,
                BetaStorageCapacityReachedErrorDetails _ => null,
                BetaStorageNotAttachableErrorDetails _ => null,
                Workspaces::BetaTranscriptsStorageRequiredErrorDetails _ => null,
                BetaStorageAttachLimitReachedErrorDetails _ => null,
                BetaStorageProfileStillRequiredErrorDetails _ => null,
                BetaStorageChangedConcurrentlyErrorDetails _ => null,
                Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails _ => null,
                BetaIPNotInAllowedRangeErrorDetails _ => null,
                BetaIPAllowlistCannotRemoveLastRangeErrorDetails _ => null,
                BetaIPAllowlistDuplicateRangeErrorDetails _ => null,
                BetaIPAllowlistRangeTooBroadErrorDetails _ => null,
                BetaIPAllowlistTooManyChangesErrorDetails _ => null,
                BetaIPAllowlistTooManyRangesErrorDetails _ => null,
                BetaIPAllowlistWouldLockOutErrorDetails _ => null,
                BetaIPAllowlistChangesDisabledErrorDetails _ => null,
                BetaIPAllowlistBusyErrorDetails _ => null,
                BetaIPAllowlistVersionMismatchErrorDetails _ => null,
                BetaReportPageTooLargeErrorDetails _ => null,
                BetaTooManyReportGroupsErrorDetails _ => null,
                BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails _ => null,
                BetaTooManyConnectorsErrorDetails _ => null,
                BetaTooManyConnectorRequestsErrorDetails _ => null,
                BetaConnectorPreviouslyRemovedErrorDetails _ => null,
                BetaConnectorRequestDeniedErrorDetails _ => null,
                BetaConnectorRequiresSetupErrorDetails _ => null,
                BetaConnectorUnavailableErrorDetails _ => null,
                BetaLegalAttestationRequiredErrorDetails _ => null,
                BetaBlockNotRemovedErrorDetails _ => null,
                BetaConnectorRequestApprovedErrorDetails _ => null,
                BetaBlockNotRecordedErrorDetails _ => null,
                BetaTagKeyNotListErrorDetails _ => null,
                BetaInvalidTagValueErrorDetails _ => null,
                BetaTagKeyArchivedErrorDetails _ => null,
                BetaTooManyListedTagValuesErrorDetails _ => null,
                BetaTagValueArchivedErrorDetails _ => null,
                BetaTagValueNotOnListErrorDetails _ => null,
                BetaTooManyUnlistedTagValuesErrorDetails _ => null,
                BetaUnknownTagKeyErrorDetails _ => null,
                BetaRequestBodyTimeoutErrorDetails _ => null,
                BetaSettingsDocumentLimitExceededErrorDetails _ => null,
                BetaSettingsHistoryLimitExceededErrorDetails _ => null,
                BetaCmekFeatureUnsupportedErrorDetails _ => null,
                BetaRbacGroupManagedSettingsNotFoundErrorDetails _ => null,
                BetaRbacGroupOrderLimitExceededErrorDetails _ => null,
                BetaRbacGroupNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpSettingsRefusedErrorDetails _ => null,
                BetaApiKeyScopeMissingErrorDetails _ => null,
                BetaClaudeTagWritesNotEnabledErrorDetails _ => null,
                BetaComplianceConfigurationRestrictedErrorDetails _ => null,
                BetaOrganizationLevelScopedApiKeyRequiredErrorDetails _ => null,
                Environments::BetaEnvironmentNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpSettingsConflictErrorDetails _ => null,
                BetaBundleLimitExceededErrorDetails _ => null,
                BetaCmekNotRuledOutErrorDetails _ => null,
                BetaCmekOperationUnsupportedErrorDetails _ => null,
                BetaRemoteSessionsNotEnabledErrorDetails _ => null,
                BetaBundleAttachmentNotSupportedErrorDetails _ => null,
                BetaBundleOnCallErrorDetails _ => null,
                BetaPluginLimitExceededErrorDetails _ => null,
                BetaPluginNotAvailableErrorDetails _ => null,
                BetaRepositoryLimitExceededErrorDetails _ => null,
                BetaRepositoryNotAvailableErrorDetails _ => null,
                BetaRepositoryReadOnlyErrorDetails _ => null,
                BetaRepositoryRenamedErrorDetails _ => null,
                BetaRepositoryWritableErrorDetails _ => null,
                BetaCredentialAuthRequiredErrorDetails _ => null,
                BetaCredentialHostNotAllowedErrorDetails _ => null,
                BetaCredentialHostRestrictedErrorDetails _ => null,
                BetaCredentialLimitExceededErrorDetails _ => null,
                BetaCredentialAlreadyExistsErrorDetails _ => null,
                BetaCredentialHostInUseErrorDetails _ => null,
                BetaCredentialReadOnlyErrorDetails _ => null,
                BetaClaudeTagCredentialsNotEnabledErrorDetails _ => null,
                BetaDomainLimitExceededErrorDetails _ => null,
                BetaDomainAlreadyExistsErrorDetails _ => null,
                BetaDomainReadOnlyErrorDetails _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "plugin_id"),
            };
        }
    }

    public string? PluginVersionID
    {
        get
        {
            return this.Value switch
            {
                Messages::AvailableToolsLimitExceededErrorDetails _ => null,
                ClaudeCodeKeyCreatorNotMemberErrorDetails _ => null,
                ClaudeCodeVersionTooOldErrorDetails _ => null,
                CmekKeyDisabledErrorDetails _ => null,
                CmekKeyNetworkBlockedErrorDetails _ => null,
                CmekNotApprovedErrorDetails _ => null,
                Messages::CompactionBlockAmbiguousErrorDetails _ => null,
                Messages::CompactionBlockMisplacedErrorDetails _ => null,
                Messages::CompactionContentMismatchErrorDetails _ => null,
                Messages::CompactionIncompleteTurnErrorDetails _ => null,
                Messages::CompactionNothingToSummarizeErrorDetails _ => null,
                Messages::CompactionSignatureInvalidErrorDetails _ => null,
                Messages::CompactionTooManyToolReferencesErrorDetails _ => null,
                Messages::CompactionToolChangesMismatchErrorDetails _ => null,
                Messages::ImageDimensionsTooLargeErrorDetails _ => null,
                InferenceGeoRequiredErrorDetails _ => null,
                Messages::MediaDownloadFailedErrorDetails _ => null,
                Messages::MediaProcessingFailedErrorDetails _ => null,
                OrganizationOnHoldErrorDetails _ => null,
                OrganizationUrlFetchDisabledErrorDetails _ => null,
                RequestBodyEncodingInvalidErrorDetails _ => null,
                RequestBodyEncodingUnsupportedErrorDetails _ => null,
                RequestJsonValuesLimitExceededErrorDetails _ => null,
                Messages::ThreadAlreadyContinuedErrorDetails _ => null,
                Messages::ThreadContinueInFlightErrorDetails _ => null,
                Messages::ThreadFingerprintMismatchErrorDetails _ => null,
                Messages::ThreadUnsupportedRequestErrorDetails _ => null,
                Messages::ToolNameConflictErrorDetails _ => null,
                Messages::ToolReferenceUnresolvedErrorDetails _ => null,
                UserProfileRequiredErrorDetails _ => null,
                LinkedOrganizationBillingUnavailableErrorDetails _ => null,
                LinkedOrganizationSpendLimitReachedErrorDetails _ => null,
                LinkedBillingRequiredErrorDetails _ => null,
                OrganizationMediaUrlsDisabledErrorDetails _ => null,
                UserProfileBillingNotAuthorizedErrorDetails _ => null,
                UserProfileNotBillableErrorDetails _ => null,
                Messages::ThreadNotFoundErrorDetails _ => null,
                Skills::SkillReadBlockedUndecryptableErrorDetails _ => null,
                RequestBodyTooLargeAfterDecodingErrorDetails _ => null,
                ContractSpendLimitReachedErrorDetails _ => null,
                EnforcedSpendLimitReachedErrorDetails _ => null,
                RampLimitExceededErrorDetails _ => null,
                Messages::SchemaCompilationRateLimitExceededErrorDetails _ => null,
                CmekKeyUnreachableErrorDetails _ => null,
                StorageNotReadyErrorDetails _ => null,
                Messages::CompactionUnavailableErrorDetails _ => null,
                Messages::DocumentTextLimitExceededErrorDetails _ => null,
                WorkspaceHumanReviewDisabledErrorDetails _ => null,
                Files::StorageQuotaExceededErrorDetails _ => null,
                Files::FileNotDownloadableErrorDetails _ => null,
                Files::FileExpiredErrorDetails _ => null,
                CmekContextUnavailableErrorDetails _ => null,
                ApiKeys::OrgApiKeyLimitExceededErrorDetails _ => null,
                ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails _ => null,
                ApiKeyRequesterUnconfirmedErrorDetails _ => null,
                SandboxEgressRestrictedErrorDetails _ => null,
                UserProfileNotFoundErrorDetails _ => null,
                ExternalKeyInWorkspacePolicyErrorDetails _ => null,
                AlreadyMemberErrorDetails _ => null,
                CannotInviteEmailsWithUnverifiedDomainsErrorDetails _ => null,
                EmailDomainNotAllowedErrorDetails _ => null,
                InviteAlreadyExistsErrorDetails _ => null,
                OrgMemberLimitExceededErrorDetails _ => null,
                RbacGroupGrantsOwnerAccessErrorDetails _ => null,
                RbacGroupOwnerAccessUnconfirmedErrorDetails _ => null,
                CannotRemoveLastMemberErrorDetails _ => null,
                ConcurrentMembershipChangeErrorDetails _ => null,
                ExternalKeyValidationFailedErrorDetails _ => null,
                ExternalKeyValidationTimedOutErrorDetails _ => null,
                KeyProfileMismatchErrorDetails _ => null,
                WorkspacePolicyViolationErrorDetails _ => null,
                ExternalKeyChangedErrorDetails _ => null,
                WorkspaceCreatedIncompleteErrorDetails _ => null,
                BaaConfirmationRequiredErrorDetails _ => null,
                StorageProfileMismatchErrorDetails _ => null,
                UserProfileClearedErrorDetails _ => null,
                ChangeOutcomeUnknownErrorDetails _ => null,
                StorageAttachedDuringArchiveErrorDetails _ => null,
                WorkspaceMemberLimitExceededErrorDetails _ => null,
                ComplianceApiInUseErrorDetails _ => null,
                OrganizationTypeNotSupportedErrorDetails _ => null,
                ParentOrganizationRequiredErrorDetails _ => null,
                RbacRoleNotFoundErrorDetails _ => null,
                UnsupportedCharsetErrorDetails _ => null,
                PluginNameTakenErrorDetails _ => null,
                SkillNameTakenErrorDetails _ => null,
                RegistrationPendingErrorDetails x => x.PluginVersionID,
                ScanFailedErrorDetails x => x.PluginVersionID,
                ScanPendingErrorDetails x => x.PluginVersionID,
                BetaMcpServerNameInvalidErrorDetails _ => null,
                BetaMessages::BetaResumptionRequestChangedErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenInvalidErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenRequiredErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenUnusableErrorDetails _ => null,
                BetaOrganizationMcpServersDisabledErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails _ => null,
                Environments::BetaEnvironmentCreateDisabledErrorDetails _ => null,
                Environments::BetaEnvironmentArchivedErrorDetails _ => null,
                Environments::BetaInvalidConfigTypeChangeErrorDetails _ => null,
                Environments::BetaEnvironmentUpdateDisabledErrorDetails _ => null,
                BetaHeartbeatPreconditionFailedErrorDetails _ => null,
                Environments::BetaInvalidMetadataErrorDetails _ => null,
                BetaAuthorizationCheckUnavailableErrorDetails _ => null,
                BetaEligibilityListNotFoundErrorDetails _ => null,
                BetaEligibilityListFileRetiredErrorDetails _ => null,
                BetaGrantRequiredErrorDetails _ => null,
                BetaOrganizationNotEligibleErrorDetails _ => null,
                BetaProviderNotAllowedErrorDetails _ => null,
                BetaUnsupportedRegionErrorDetails _ => null,
                BetaStorageAlreadyRegisteredErrorDetails _ => null,
                BetaInvalidStorageArnErrorDetails _ => null,
                BetaExternalStorageInUseErrorDetails _ => null,
                BetaExternalStorageInWorkspacePolicyErrorDetails _ => null,
                BetaStorageVerificationFailedErrorDetails _ => null,
                BetaExternalKeyNotFoundErrorDetails _ => null,
                BetaExternalKeyProviderMismatchErrorDetails _ => null,
                BetaGcpProjectNotVerifiedErrorDetails _ => null,
                BetaRegionNotSupportedErrorDetails _ => null,
                BetaStorageNotApprovedErrorDetails _ => null,
                BetaGcpProjectControlledByAnotherOrganizationErrorDetails _ => null,
                BetaStorageInUseErrorDetails _ => null,
                BetaCannotSignOutPrimaryOwnerErrorDetails _ => null,
                BetaCannotSignOutSelfErrorDetails _ => null,
                BetaOrganizationNotEnrolledInBetaErrorDetails _ => null,
                BetaCannotSignOutManagedMemberErrorDetails _ => null,
                BetaCannotSignOutMembershipAdminErrorDetails _ => null,
                BetaCannotSignOutOwnerErrorDetails _ => null,
                BetaCannotSignOutPrivilegedMemberErrorDetails _ => null,
                BetaApprovalRequiredErrorDetails _ => null,
                BetaExternalStorageNotAvailableErrorDetails _ => null,
                BetaHumanReviewNotAvailableErrorDetails _ => null,
                Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails _ => null,
                BetaStorageCapacityReachedErrorDetails _ => null,
                BetaStorageNotAttachableErrorDetails _ => null,
                Workspaces::BetaTranscriptsStorageRequiredErrorDetails _ => null,
                BetaStorageAttachLimitReachedErrorDetails _ => null,
                BetaStorageProfileStillRequiredErrorDetails _ => null,
                BetaStorageChangedConcurrentlyErrorDetails _ => null,
                Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails _ => null,
                BetaIPNotInAllowedRangeErrorDetails _ => null,
                BetaIPAllowlistCannotRemoveLastRangeErrorDetails _ => null,
                BetaIPAllowlistDuplicateRangeErrorDetails _ => null,
                BetaIPAllowlistRangeTooBroadErrorDetails _ => null,
                BetaIPAllowlistTooManyChangesErrorDetails _ => null,
                BetaIPAllowlistTooManyRangesErrorDetails _ => null,
                BetaIPAllowlistWouldLockOutErrorDetails _ => null,
                BetaIPAllowlistChangesDisabledErrorDetails _ => null,
                BetaIPAllowlistBusyErrorDetails _ => null,
                BetaIPAllowlistVersionMismatchErrorDetails _ => null,
                BetaReportPageTooLargeErrorDetails _ => null,
                BetaTooManyReportGroupsErrorDetails _ => null,
                BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails _ => null,
                BetaTooManyConnectorsErrorDetails _ => null,
                BetaTooManyConnectorRequestsErrorDetails _ => null,
                BetaConnectorPreviouslyRemovedErrorDetails _ => null,
                BetaConnectorRequestDeniedErrorDetails _ => null,
                BetaConnectorRequiresSetupErrorDetails _ => null,
                BetaConnectorUnavailableErrorDetails _ => null,
                BetaLegalAttestationRequiredErrorDetails _ => null,
                BetaBlockNotRemovedErrorDetails _ => null,
                BetaConnectorRequestApprovedErrorDetails _ => null,
                BetaBlockNotRecordedErrorDetails _ => null,
                BetaTagKeyNotListErrorDetails _ => null,
                BetaInvalidTagValueErrorDetails _ => null,
                BetaTagKeyArchivedErrorDetails _ => null,
                BetaTooManyListedTagValuesErrorDetails _ => null,
                BetaTagValueArchivedErrorDetails _ => null,
                BetaTagValueNotOnListErrorDetails _ => null,
                BetaTooManyUnlistedTagValuesErrorDetails _ => null,
                BetaUnknownTagKeyErrorDetails _ => null,
                BetaRequestBodyTimeoutErrorDetails _ => null,
                BetaSettingsDocumentLimitExceededErrorDetails _ => null,
                BetaSettingsHistoryLimitExceededErrorDetails _ => null,
                BetaCmekFeatureUnsupportedErrorDetails _ => null,
                BetaRbacGroupManagedSettingsNotFoundErrorDetails _ => null,
                BetaRbacGroupOrderLimitExceededErrorDetails _ => null,
                BetaRbacGroupNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpSettingsRefusedErrorDetails _ => null,
                BetaApiKeyScopeMissingErrorDetails _ => null,
                BetaClaudeTagWritesNotEnabledErrorDetails _ => null,
                BetaComplianceConfigurationRestrictedErrorDetails _ => null,
                BetaOrganizationLevelScopedApiKeyRequiredErrorDetails _ => null,
                Environments::BetaEnvironmentNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpSettingsConflictErrorDetails _ => null,
                BetaBundleLimitExceededErrorDetails _ => null,
                BetaCmekNotRuledOutErrorDetails _ => null,
                BetaCmekOperationUnsupportedErrorDetails _ => null,
                BetaRemoteSessionsNotEnabledErrorDetails _ => null,
                BetaBundleAttachmentNotSupportedErrorDetails _ => null,
                BetaBundleOnCallErrorDetails _ => null,
                BetaPluginLimitExceededErrorDetails _ => null,
                BetaPluginNotAvailableErrorDetails _ => null,
                BetaRepositoryLimitExceededErrorDetails _ => null,
                BetaRepositoryNotAvailableErrorDetails _ => null,
                BetaRepositoryReadOnlyErrorDetails _ => null,
                BetaRepositoryRenamedErrorDetails _ => null,
                BetaRepositoryWritableErrorDetails _ => null,
                BetaCredentialAuthRequiredErrorDetails _ => null,
                BetaCredentialHostNotAllowedErrorDetails _ => null,
                BetaCredentialHostRestrictedErrorDetails _ => null,
                BetaCredentialLimitExceededErrorDetails _ => null,
                BetaCredentialAlreadyExistsErrorDetails _ => null,
                BetaCredentialHostInUseErrorDetails _ => null,
                BetaCredentialReadOnlyErrorDetails _ => null,
                BetaClaudeTagCredentialsNotEnabledErrorDetails _ => null,
                BetaDomainLimitExceededErrorDetails _ => null,
                BetaDomainAlreadyExistsErrorDetails _ => null,
                BetaDomainReadOnlyErrorDetails _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "plugin_version_id"
                ),
            };
        }
    }

    public string? IPRange
    {
        get
        {
            return this.Value switch
            {
                Messages::AvailableToolsLimitExceededErrorDetails _ => null,
                ClaudeCodeKeyCreatorNotMemberErrorDetails _ => null,
                ClaudeCodeVersionTooOldErrorDetails _ => null,
                CmekKeyDisabledErrorDetails _ => null,
                CmekKeyNetworkBlockedErrorDetails _ => null,
                CmekNotApprovedErrorDetails _ => null,
                Messages::CompactionBlockAmbiguousErrorDetails _ => null,
                Messages::CompactionBlockMisplacedErrorDetails _ => null,
                Messages::CompactionContentMismatchErrorDetails _ => null,
                Messages::CompactionIncompleteTurnErrorDetails _ => null,
                Messages::CompactionNothingToSummarizeErrorDetails _ => null,
                Messages::CompactionSignatureInvalidErrorDetails _ => null,
                Messages::CompactionTooManyToolReferencesErrorDetails _ => null,
                Messages::CompactionToolChangesMismatchErrorDetails _ => null,
                Messages::ImageDimensionsTooLargeErrorDetails _ => null,
                InferenceGeoRequiredErrorDetails _ => null,
                Messages::MediaDownloadFailedErrorDetails _ => null,
                Messages::MediaProcessingFailedErrorDetails _ => null,
                OrganizationOnHoldErrorDetails _ => null,
                OrganizationUrlFetchDisabledErrorDetails _ => null,
                RequestBodyEncodingInvalidErrorDetails _ => null,
                RequestBodyEncodingUnsupportedErrorDetails _ => null,
                RequestJsonValuesLimitExceededErrorDetails _ => null,
                Messages::ThreadAlreadyContinuedErrorDetails _ => null,
                Messages::ThreadContinueInFlightErrorDetails _ => null,
                Messages::ThreadFingerprintMismatchErrorDetails _ => null,
                Messages::ThreadUnsupportedRequestErrorDetails _ => null,
                Messages::ToolNameConflictErrorDetails _ => null,
                Messages::ToolReferenceUnresolvedErrorDetails _ => null,
                UserProfileRequiredErrorDetails _ => null,
                LinkedOrganizationBillingUnavailableErrorDetails _ => null,
                LinkedOrganizationSpendLimitReachedErrorDetails _ => null,
                LinkedBillingRequiredErrorDetails _ => null,
                OrganizationMediaUrlsDisabledErrorDetails _ => null,
                UserProfileBillingNotAuthorizedErrorDetails _ => null,
                UserProfileNotBillableErrorDetails _ => null,
                Messages::ThreadNotFoundErrorDetails _ => null,
                Skills::SkillReadBlockedUndecryptableErrorDetails _ => null,
                RequestBodyTooLargeAfterDecodingErrorDetails _ => null,
                ContractSpendLimitReachedErrorDetails _ => null,
                EnforcedSpendLimitReachedErrorDetails _ => null,
                RampLimitExceededErrorDetails _ => null,
                Messages::SchemaCompilationRateLimitExceededErrorDetails _ => null,
                CmekKeyUnreachableErrorDetails _ => null,
                StorageNotReadyErrorDetails _ => null,
                Messages::CompactionUnavailableErrorDetails _ => null,
                Messages::DocumentTextLimitExceededErrorDetails _ => null,
                WorkspaceHumanReviewDisabledErrorDetails _ => null,
                Files::StorageQuotaExceededErrorDetails _ => null,
                Files::FileNotDownloadableErrorDetails _ => null,
                Files::FileExpiredErrorDetails _ => null,
                CmekContextUnavailableErrorDetails _ => null,
                ApiKeys::OrgApiKeyLimitExceededErrorDetails _ => null,
                ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails _ => null,
                ApiKeyRequesterUnconfirmedErrorDetails _ => null,
                SandboxEgressRestrictedErrorDetails _ => null,
                UserProfileNotFoundErrorDetails _ => null,
                ExternalKeyInWorkspacePolicyErrorDetails _ => null,
                AlreadyMemberErrorDetails _ => null,
                CannotInviteEmailsWithUnverifiedDomainsErrorDetails _ => null,
                EmailDomainNotAllowedErrorDetails _ => null,
                InviteAlreadyExistsErrorDetails _ => null,
                OrgMemberLimitExceededErrorDetails _ => null,
                RbacGroupGrantsOwnerAccessErrorDetails _ => null,
                RbacGroupOwnerAccessUnconfirmedErrorDetails _ => null,
                CannotRemoveLastMemberErrorDetails _ => null,
                ConcurrentMembershipChangeErrorDetails _ => null,
                ExternalKeyValidationFailedErrorDetails _ => null,
                ExternalKeyValidationTimedOutErrorDetails _ => null,
                KeyProfileMismatchErrorDetails _ => null,
                WorkspacePolicyViolationErrorDetails _ => null,
                ExternalKeyChangedErrorDetails _ => null,
                WorkspaceCreatedIncompleteErrorDetails _ => null,
                BaaConfirmationRequiredErrorDetails _ => null,
                StorageProfileMismatchErrorDetails _ => null,
                UserProfileClearedErrorDetails _ => null,
                ChangeOutcomeUnknownErrorDetails _ => null,
                StorageAttachedDuringArchiveErrorDetails _ => null,
                WorkspaceMemberLimitExceededErrorDetails _ => null,
                ComplianceApiInUseErrorDetails _ => null,
                OrganizationTypeNotSupportedErrorDetails _ => null,
                ParentOrganizationRequiredErrorDetails _ => null,
                RbacRoleNotFoundErrorDetails _ => null,
                UnsupportedCharsetErrorDetails _ => null,
                PluginNameTakenErrorDetails _ => null,
                SkillNameTakenErrorDetails _ => null,
                RegistrationPendingErrorDetails _ => null,
                ScanFailedErrorDetails _ => null,
                ScanPendingErrorDetails _ => null,
                BetaMcpServerNameInvalidErrorDetails _ => null,
                BetaMessages::BetaResumptionRequestChangedErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenInvalidErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenRequiredErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenUnusableErrorDetails _ => null,
                BetaOrganizationMcpServersDisabledErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails _ => null,
                Environments::BetaEnvironmentCreateDisabledErrorDetails _ => null,
                Environments::BetaEnvironmentArchivedErrorDetails _ => null,
                Environments::BetaInvalidConfigTypeChangeErrorDetails _ => null,
                Environments::BetaEnvironmentUpdateDisabledErrorDetails _ => null,
                BetaHeartbeatPreconditionFailedErrorDetails _ => null,
                Environments::BetaInvalidMetadataErrorDetails _ => null,
                BetaAuthorizationCheckUnavailableErrorDetails _ => null,
                BetaEligibilityListNotFoundErrorDetails _ => null,
                BetaEligibilityListFileRetiredErrorDetails _ => null,
                BetaGrantRequiredErrorDetails _ => null,
                BetaOrganizationNotEligibleErrorDetails _ => null,
                BetaProviderNotAllowedErrorDetails _ => null,
                BetaUnsupportedRegionErrorDetails _ => null,
                BetaStorageAlreadyRegisteredErrorDetails _ => null,
                BetaInvalidStorageArnErrorDetails _ => null,
                BetaExternalStorageInUseErrorDetails _ => null,
                BetaExternalStorageInWorkspacePolicyErrorDetails _ => null,
                BetaStorageVerificationFailedErrorDetails _ => null,
                BetaExternalKeyNotFoundErrorDetails _ => null,
                BetaExternalKeyProviderMismatchErrorDetails _ => null,
                BetaGcpProjectNotVerifiedErrorDetails _ => null,
                BetaRegionNotSupportedErrorDetails _ => null,
                BetaStorageNotApprovedErrorDetails _ => null,
                BetaGcpProjectControlledByAnotherOrganizationErrorDetails _ => null,
                BetaStorageInUseErrorDetails _ => null,
                BetaCannotSignOutPrimaryOwnerErrorDetails _ => null,
                BetaCannotSignOutSelfErrorDetails _ => null,
                BetaOrganizationNotEnrolledInBetaErrorDetails _ => null,
                BetaCannotSignOutManagedMemberErrorDetails _ => null,
                BetaCannotSignOutMembershipAdminErrorDetails _ => null,
                BetaCannotSignOutOwnerErrorDetails _ => null,
                BetaCannotSignOutPrivilegedMemberErrorDetails _ => null,
                BetaApprovalRequiredErrorDetails _ => null,
                BetaExternalStorageNotAvailableErrorDetails _ => null,
                BetaHumanReviewNotAvailableErrorDetails _ => null,
                Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails _ => null,
                BetaStorageCapacityReachedErrorDetails _ => null,
                BetaStorageNotAttachableErrorDetails _ => null,
                Workspaces::BetaTranscriptsStorageRequiredErrorDetails _ => null,
                BetaStorageAttachLimitReachedErrorDetails _ => null,
                BetaStorageProfileStillRequiredErrorDetails _ => null,
                BetaStorageChangedConcurrentlyErrorDetails _ => null,
                Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails _ => null,
                BetaIPNotInAllowedRangeErrorDetails _ => null,
                BetaIPAllowlistCannotRemoveLastRangeErrorDetails _ => null,
                BetaIPAllowlistDuplicateRangeErrorDetails x => x.IPRange,
                BetaIPAllowlistRangeTooBroadErrorDetails x => x.IPRange,
                BetaIPAllowlistTooManyChangesErrorDetails _ => null,
                BetaIPAllowlistTooManyRangesErrorDetails _ => null,
                BetaIPAllowlistWouldLockOutErrorDetails _ => null,
                BetaIPAllowlistChangesDisabledErrorDetails _ => null,
                BetaIPAllowlistBusyErrorDetails _ => null,
                BetaIPAllowlistVersionMismatchErrorDetails _ => null,
                BetaReportPageTooLargeErrorDetails _ => null,
                BetaTooManyReportGroupsErrorDetails _ => null,
                BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails _ => null,
                BetaTooManyConnectorsErrorDetails _ => null,
                BetaTooManyConnectorRequestsErrorDetails _ => null,
                BetaConnectorPreviouslyRemovedErrorDetails _ => null,
                BetaConnectorRequestDeniedErrorDetails _ => null,
                BetaConnectorRequiresSetupErrorDetails _ => null,
                BetaConnectorUnavailableErrorDetails _ => null,
                BetaLegalAttestationRequiredErrorDetails _ => null,
                BetaBlockNotRemovedErrorDetails _ => null,
                BetaConnectorRequestApprovedErrorDetails _ => null,
                BetaBlockNotRecordedErrorDetails _ => null,
                BetaTagKeyNotListErrorDetails _ => null,
                BetaInvalidTagValueErrorDetails _ => null,
                BetaTagKeyArchivedErrorDetails _ => null,
                BetaTooManyListedTagValuesErrorDetails _ => null,
                BetaTagValueArchivedErrorDetails _ => null,
                BetaTagValueNotOnListErrorDetails _ => null,
                BetaTooManyUnlistedTagValuesErrorDetails _ => null,
                BetaUnknownTagKeyErrorDetails _ => null,
                BetaRequestBodyTimeoutErrorDetails _ => null,
                BetaSettingsDocumentLimitExceededErrorDetails _ => null,
                BetaSettingsHistoryLimitExceededErrorDetails _ => null,
                BetaCmekFeatureUnsupportedErrorDetails _ => null,
                BetaRbacGroupManagedSettingsNotFoundErrorDetails _ => null,
                BetaRbacGroupOrderLimitExceededErrorDetails _ => null,
                BetaRbacGroupNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpSettingsRefusedErrorDetails _ => null,
                BetaApiKeyScopeMissingErrorDetails _ => null,
                BetaClaudeTagWritesNotEnabledErrorDetails _ => null,
                BetaComplianceConfigurationRestrictedErrorDetails _ => null,
                BetaOrganizationLevelScopedApiKeyRequiredErrorDetails _ => null,
                Environments::BetaEnvironmentNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpSettingsConflictErrorDetails _ => null,
                BetaBundleLimitExceededErrorDetails _ => null,
                BetaCmekNotRuledOutErrorDetails _ => null,
                BetaCmekOperationUnsupportedErrorDetails _ => null,
                BetaRemoteSessionsNotEnabledErrorDetails _ => null,
                BetaBundleAttachmentNotSupportedErrorDetails _ => null,
                BetaBundleOnCallErrorDetails _ => null,
                BetaPluginLimitExceededErrorDetails _ => null,
                BetaPluginNotAvailableErrorDetails _ => null,
                BetaRepositoryLimitExceededErrorDetails _ => null,
                BetaRepositoryNotAvailableErrorDetails _ => null,
                BetaRepositoryReadOnlyErrorDetails _ => null,
                BetaRepositoryRenamedErrorDetails _ => null,
                BetaRepositoryWritableErrorDetails _ => null,
                BetaCredentialAuthRequiredErrorDetails _ => null,
                BetaCredentialHostNotAllowedErrorDetails _ => null,
                BetaCredentialHostRestrictedErrorDetails _ => null,
                BetaCredentialLimitExceededErrorDetails _ => null,
                BetaCredentialAlreadyExistsErrorDetails _ => null,
                BetaCredentialHostInUseErrorDetails _ => null,
                BetaCredentialReadOnlyErrorDetails _ => null,
                BetaClaudeTagCredentialsNotEnabledErrorDetails _ => null,
                BetaDomainLimitExceededErrorDetails _ => null,
                BetaDomainAlreadyExistsErrorDetails _ => null,
                BetaDomainReadOnlyErrorDetails _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(this.Json, "ip_range"),
            };
        }
    }

    public string? SlackChannelID
    {
        get
        {
            return this.Value switch
            {
                Messages::AvailableToolsLimitExceededErrorDetails _ => null,
                ClaudeCodeKeyCreatorNotMemberErrorDetails _ => null,
                ClaudeCodeVersionTooOldErrorDetails _ => null,
                CmekKeyDisabledErrorDetails _ => null,
                CmekKeyNetworkBlockedErrorDetails _ => null,
                CmekNotApprovedErrorDetails _ => null,
                Messages::CompactionBlockAmbiguousErrorDetails _ => null,
                Messages::CompactionBlockMisplacedErrorDetails _ => null,
                Messages::CompactionContentMismatchErrorDetails _ => null,
                Messages::CompactionIncompleteTurnErrorDetails _ => null,
                Messages::CompactionNothingToSummarizeErrorDetails _ => null,
                Messages::CompactionSignatureInvalidErrorDetails _ => null,
                Messages::CompactionTooManyToolReferencesErrorDetails _ => null,
                Messages::CompactionToolChangesMismatchErrorDetails _ => null,
                Messages::ImageDimensionsTooLargeErrorDetails _ => null,
                InferenceGeoRequiredErrorDetails _ => null,
                Messages::MediaDownloadFailedErrorDetails _ => null,
                Messages::MediaProcessingFailedErrorDetails _ => null,
                OrganizationOnHoldErrorDetails _ => null,
                OrganizationUrlFetchDisabledErrorDetails _ => null,
                RequestBodyEncodingInvalidErrorDetails _ => null,
                RequestBodyEncodingUnsupportedErrorDetails _ => null,
                RequestJsonValuesLimitExceededErrorDetails _ => null,
                Messages::ThreadAlreadyContinuedErrorDetails _ => null,
                Messages::ThreadContinueInFlightErrorDetails _ => null,
                Messages::ThreadFingerprintMismatchErrorDetails _ => null,
                Messages::ThreadUnsupportedRequestErrorDetails _ => null,
                Messages::ToolNameConflictErrorDetails _ => null,
                Messages::ToolReferenceUnresolvedErrorDetails _ => null,
                UserProfileRequiredErrorDetails _ => null,
                LinkedOrganizationBillingUnavailableErrorDetails _ => null,
                LinkedOrganizationSpendLimitReachedErrorDetails _ => null,
                LinkedBillingRequiredErrorDetails _ => null,
                OrganizationMediaUrlsDisabledErrorDetails _ => null,
                UserProfileBillingNotAuthorizedErrorDetails _ => null,
                UserProfileNotBillableErrorDetails _ => null,
                Messages::ThreadNotFoundErrorDetails _ => null,
                Skills::SkillReadBlockedUndecryptableErrorDetails _ => null,
                RequestBodyTooLargeAfterDecodingErrorDetails _ => null,
                ContractSpendLimitReachedErrorDetails _ => null,
                EnforcedSpendLimitReachedErrorDetails _ => null,
                RampLimitExceededErrorDetails _ => null,
                Messages::SchemaCompilationRateLimitExceededErrorDetails _ => null,
                CmekKeyUnreachableErrorDetails _ => null,
                StorageNotReadyErrorDetails _ => null,
                Messages::CompactionUnavailableErrorDetails _ => null,
                Messages::DocumentTextLimitExceededErrorDetails _ => null,
                WorkspaceHumanReviewDisabledErrorDetails _ => null,
                Files::StorageQuotaExceededErrorDetails _ => null,
                Files::FileNotDownloadableErrorDetails _ => null,
                Files::FileExpiredErrorDetails _ => null,
                CmekContextUnavailableErrorDetails _ => null,
                ApiKeys::OrgApiKeyLimitExceededErrorDetails _ => null,
                ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails _ => null,
                ApiKeyRequesterUnconfirmedErrorDetails _ => null,
                SandboxEgressRestrictedErrorDetails _ => null,
                UserProfileNotFoundErrorDetails _ => null,
                ExternalKeyInWorkspacePolicyErrorDetails _ => null,
                AlreadyMemberErrorDetails _ => null,
                CannotInviteEmailsWithUnverifiedDomainsErrorDetails _ => null,
                EmailDomainNotAllowedErrorDetails _ => null,
                InviteAlreadyExistsErrorDetails _ => null,
                OrgMemberLimitExceededErrorDetails _ => null,
                RbacGroupGrantsOwnerAccessErrorDetails _ => null,
                RbacGroupOwnerAccessUnconfirmedErrorDetails _ => null,
                CannotRemoveLastMemberErrorDetails _ => null,
                ConcurrentMembershipChangeErrorDetails _ => null,
                ExternalKeyValidationFailedErrorDetails _ => null,
                ExternalKeyValidationTimedOutErrorDetails _ => null,
                KeyProfileMismatchErrorDetails _ => null,
                WorkspacePolicyViolationErrorDetails _ => null,
                ExternalKeyChangedErrorDetails _ => null,
                WorkspaceCreatedIncompleteErrorDetails _ => null,
                BaaConfirmationRequiredErrorDetails _ => null,
                StorageProfileMismatchErrorDetails _ => null,
                UserProfileClearedErrorDetails _ => null,
                ChangeOutcomeUnknownErrorDetails _ => null,
                StorageAttachedDuringArchiveErrorDetails _ => null,
                WorkspaceMemberLimitExceededErrorDetails _ => null,
                ComplianceApiInUseErrorDetails _ => null,
                OrganizationTypeNotSupportedErrorDetails _ => null,
                ParentOrganizationRequiredErrorDetails _ => null,
                RbacRoleNotFoundErrorDetails _ => null,
                UnsupportedCharsetErrorDetails _ => null,
                PluginNameTakenErrorDetails _ => null,
                SkillNameTakenErrorDetails _ => null,
                RegistrationPendingErrorDetails _ => null,
                ScanFailedErrorDetails _ => null,
                ScanPendingErrorDetails _ => null,
                BetaMcpServerNameInvalidErrorDetails _ => null,
                BetaMessages::BetaResumptionRequestChangedErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenInvalidErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenRequiredErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenUnusableErrorDetails _ => null,
                BetaOrganizationMcpServersDisabledErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails _ => null,
                Environments::BetaEnvironmentCreateDisabledErrorDetails _ => null,
                Environments::BetaEnvironmentArchivedErrorDetails _ => null,
                Environments::BetaInvalidConfigTypeChangeErrorDetails _ => null,
                Environments::BetaEnvironmentUpdateDisabledErrorDetails _ => null,
                BetaHeartbeatPreconditionFailedErrorDetails _ => null,
                Environments::BetaInvalidMetadataErrorDetails _ => null,
                BetaAuthorizationCheckUnavailableErrorDetails _ => null,
                BetaEligibilityListNotFoundErrorDetails _ => null,
                BetaEligibilityListFileRetiredErrorDetails _ => null,
                BetaGrantRequiredErrorDetails _ => null,
                BetaOrganizationNotEligibleErrorDetails _ => null,
                BetaProviderNotAllowedErrorDetails _ => null,
                BetaUnsupportedRegionErrorDetails _ => null,
                BetaStorageAlreadyRegisteredErrorDetails _ => null,
                BetaInvalidStorageArnErrorDetails _ => null,
                BetaExternalStorageInUseErrorDetails _ => null,
                BetaExternalStorageInWorkspacePolicyErrorDetails _ => null,
                BetaStorageVerificationFailedErrorDetails _ => null,
                BetaExternalKeyNotFoundErrorDetails _ => null,
                BetaExternalKeyProviderMismatchErrorDetails _ => null,
                BetaGcpProjectNotVerifiedErrorDetails _ => null,
                BetaRegionNotSupportedErrorDetails _ => null,
                BetaStorageNotApprovedErrorDetails _ => null,
                BetaGcpProjectControlledByAnotherOrganizationErrorDetails _ => null,
                BetaStorageInUseErrorDetails _ => null,
                BetaCannotSignOutPrimaryOwnerErrorDetails _ => null,
                BetaCannotSignOutSelfErrorDetails _ => null,
                BetaOrganizationNotEnrolledInBetaErrorDetails _ => null,
                BetaCannotSignOutManagedMemberErrorDetails _ => null,
                BetaCannotSignOutMembershipAdminErrorDetails _ => null,
                BetaCannotSignOutOwnerErrorDetails _ => null,
                BetaCannotSignOutPrivilegedMemberErrorDetails _ => null,
                BetaApprovalRequiredErrorDetails _ => null,
                BetaExternalStorageNotAvailableErrorDetails _ => null,
                BetaHumanReviewNotAvailableErrorDetails _ => null,
                Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails _ => null,
                BetaStorageCapacityReachedErrorDetails _ => null,
                BetaStorageNotAttachableErrorDetails _ => null,
                Workspaces::BetaTranscriptsStorageRequiredErrorDetails _ => null,
                BetaStorageAttachLimitReachedErrorDetails _ => null,
                BetaStorageProfileStillRequiredErrorDetails _ => null,
                BetaStorageChangedConcurrentlyErrorDetails _ => null,
                Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails _ => null,
                BetaIPNotInAllowedRangeErrorDetails _ => null,
                BetaIPAllowlistCannotRemoveLastRangeErrorDetails _ => null,
                BetaIPAllowlistDuplicateRangeErrorDetails _ => null,
                BetaIPAllowlistRangeTooBroadErrorDetails _ => null,
                BetaIPAllowlistTooManyChangesErrorDetails _ => null,
                BetaIPAllowlistTooManyRangesErrorDetails _ => null,
                BetaIPAllowlistWouldLockOutErrorDetails _ => null,
                BetaIPAllowlistChangesDisabledErrorDetails _ => null,
                BetaIPAllowlistBusyErrorDetails _ => null,
                BetaIPAllowlistVersionMismatchErrorDetails _ => null,
                BetaReportPageTooLargeErrorDetails _ => null,
                BetaTooManyReportGroupsErrorDetails _ => null,
                BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails _ => null,
                BetaTooManyConnectorsErrorDetails _ => null,
                BetaTooManyConnectorRequestsErrorDetails _ => null,
                BetaConnectorPreviouslyRemovedErrorDetails _ => null,
                BetaConnectorRequestDeniedErrorDetails _ => null,
                BetaConnectorRequiresSetupErrorDetails _ => null,
                BetaConnectorUnavailableErrorDetails _ => null,
                BetaLegalAttestationRequiredErrorDetails _ => null,
                BetaBlockNotRemovedErrorDetails _ => null,
                BetaConnectorRequestApprovedErrorDetails _ => null,
                BetaBlockNotRecordedErrorDetails _ => null,
                BetaTagKeyNotListErrorDetails _ => null,
                BetaInvalidTagValueErrorDetails _ => null,
                BetaTagKeyArchivedErrorDetails _ => null,
                BetaTooManyListedTagValuesErrorDetails _ => null,
                BetaTagValueArchivedErrorDetails _ => null,
                BetaTagValueNotOnListErrorDetails _ => null,
                BetaTooManyUnlistedTagValuesErrorDetails _ => null,
                BetaUnknownTagKeyErrorDetails _ => null,
                BetaRequestBodyTimeoutErrorDetails _ => null,
                BetaSettingsDocumentLimitExceededErrorDetails _ => null,
                BetaSettingsHistoryLimitExceededErrorDetails _ => null,
                BetaCmekFeatureUnsupportedErrorDetails _ => null,
                BetaRbacGroupManagedSettingsNotFoundErrorDetails _ => null,
                BetaRbacGroupOrderLimitExceededErrorDetails _ => null,
                BetaRbacGroupNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpSettingsRefusedErrorDetails x => x.SlackChannelID,
                BetaApiKeyScopeMissingErrorDetails _ => null,
                BetaClaudeTagWritesNotEnabledErrorDetails _ => null,
                BetaComplianceConfigurationRestrictedErrorDetails _ => null,
                BetaOrganizationLevelScopedApiKeyRequiredErrorDetails _ => null,
                Environments::BetaEnvironmentNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails x => x.SlackChannelID,
                BetaSlackChannelSetUpSettingsConflictErrorDetails x => x.SlackChannelID,
                BetaBundleLimitExceededErrorDetails _ => null,
                BetaCmekNotRuledOutErrorDetails _ => null,
                BetaCmekOperationUnsupportedErrorDetails _ => null,
                BetaRemoteSessionsNotEnabledErrorDetails _ => null,
                BetaBundleAttachmentNotSupportedErrorDetails _ => null,
                BetaBundleOnCallErrorDetails _ => null,
                BetaPluginLimitExceededErrorDetails _ => null,
                BetaPluginNotAvailableErrorDetails _ => null,
                BetaRepositoryLimitExceededErrorDetails _ => null,
                BetaRepositoryNotAvailableErrorDetails _ => null,
                BetaRepositoryReadOnlyErrorDetails _ => null,
                BetaRepositoryRenamedErrorDetails _ => null,
                BetaRepositoryWritableErrorDetails _ => null,
                BetaCredentialAuthRequiredErrorDetails _ => null,
                BetaCredentialHostNotAllowedErrorDetails _ => null,
                BetaCredentialHostRestrictedErrorDetails _ => null,
                BetaCredentialLimitExceededErrorDetails _ => null,
                BetaCredentialAlreadyExistsErrorDetails _ => null,
                BetaCredentialHostInUseErrorDetails _ => null,
                BetaCredentialReadOnlyErrorDetails _ => null,
                BetaClaudeTagCredentialsNotEnabledErrorDetails _ => null,
                BetaDomainLimitExceededErrorDetails _ => null,
                BetaDomainAlreadyExistsErrorDetails _ => null,
                BetaDomainReadOnlyErrorDetails _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "slack_channel_id"
                ),
            };
        }
    }

    public IReadOnlyList<string>? Repositories
    {
        get
        {
            return this.Value switch
            {
                Messages::AvailableToolsLimitExceededErrorDetails _ => null,
                ClaudeCodeKeyCreatorNotMemberErrorDetails _ => null,
                ClaudeCodeVersionTooOldErrorDetails _ => null,
                CmekKeyDisabledErrorDetails _ => null,
                CmekKeyNetworkBlockedErrorDetails _ => null,
                CmekNotApprovedErrorDetails _ => null,
                Messages::CompactionBlockAmbiguousErrorDetails _ => null,
                Messages::CompactionBlockMisplacedErrorDetails _ => null,
                Messages::CompactionContentMismatchErrorDetails _ => null,
                Messages::CompactionIncompleteTurnErrorDetails _ => null,
                Messages::CompactionNothingToSummarizeErrorDetails _ => null,
                Messages::CompactionSignatureInvalidErrorDetails _ => null,
                Messages::CompactionTooManyToolReferencesErrorDetails _ => null,
                Messages::CompactionToolChangesMismatchErrorDetails _ => null,
                Messages::ImageDimensionsTooLargeErrorDetails _ => null,
                InferenceGeoRequiredErrorDetails _ => null,
                Messages::MediaDownloadFailedErrorDetails _ => null,
                Messages::MediaProcessingFailedErrorDetails _ => null,
                OrganizationOnHoldErrorDetails _ => null,
                OrganizationUrlFetchDisabledErrorDetails _ => null,
                RequestBodyEncodingInvalidErrorDetails _ => null,
                RequestBodyEncodingUnsupportedErrorDetails _ => null,
                RequestJsonValuesLimitExceededErrorDetails _ => null,
                Messages::ThreadAlreadyContinuedErrorDetails _ => null,
                Messages::ThreadContinueInFlightErrorDetails _ => null,
                Messages::ThreadFingerprintMismatchErrorDetails _ => null,
                Messages::ThreadUnsupportedRequestErrorDetails _ => null,
                Messages::ToolNameConflictErrorDetails _ => null,
                Messages::ToolReferenceUnresolvedErrorDetails _ => null,
                UserProfileRequiredErrorDetails _ => null,
                LinkedOrganizationBillingUnavailableErrorDetails _ => null,
                LinkedOrganizationSpendLimitReachedErrorDetails _ => null,
                LinkedBillingRequiredErrorDetails _ => null,
                OrganizationMediaUrlsDisabledErrorDetails _ => null,
                UserProfileBillingNotAuthorizedErrorDetails _ => null,
                UserProfileNotBillableErrorDetails _ => null,
                Messages::ThreadNotFoundErrorDetails _ => null,
                Skills::SkillReadBlockedUndecryptableErrorDetails _ => null,
                RequestBodyTooLargeAfterDecodingErrorDetails _ => null,
                ContractSpendLimitReachedErrorDetails _ => null,
                EnforcedSpendLimitReachedErrorDetails _ => null,
                RampLimitExceededErrorDetails _ => null,
                Messages::SchemaCompilationRateLimitExceededErrorDetails _ => null,
                CmekKeyUnreachableErrorDetails _ => null,
                StorageNotReadyErrorDetails _ => null,
                Messages::CompactionUnavailableErrorDetails _ => null,
                Messages::DocumentTextLimitExceededErrorDetails _ => null,
                WorkspaceHumanReviewDisabledErrorDetails _ => null,
                Files::StorageQuotaExceededErrorDetails _ => null,
                Files::FileNotDownloadableErrorDetails _ => null,
                Files::FileExpiredErrorDetails _ => null,
                CmekContextUnavailableErrorDetails _ => null,
                ApiKeys::OrgApiKeyLimitExceededErrorDetails _ => null,
                ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails _ => null,
                ApiKeyRequesterUnconfirmedErrorDetails _ => null,
                SandboxEgressRestrictedErrorDetails _ => null,
                UserProfileNotFoundErrorDetails _ => null,
                ExternalKeyInWorkspacePolicyErrorDetails _ => null,
                AlreadyMemberErrorDetails _ => null,
                CannotInviteEmailsWithUnverifiedDomainsErrorDetails _ => null,
                EmailDomainNotAllowedErrorDetails _ => null,
                InviteAlreadyExistsErrorDetails _ => null,
                OrgMemberLimitExceededErrorDetails _ => null,
                RbacGroupGrantsOwnerAccessErrorDetails _ => null,
                RbacGroupOwnerAccessUnconfirmedErrorDetails _ => null,
                CannotRemoveLastMemberErrorDetails _ => null,
                ConcurrentMembershipChangeErrorDetails _ => null,
                ExternalKeyValidationFailedErrorDetails _ => null,
                ExternalKeyValidationTimedOutErrorDetails _ => null,
                KeyProfileMismatchErrorDetails _ => null,
                WorkspacePolicyViolationErrorDetails _ => null,
                ExternalKeyChangedErrorDetails _ => null,
                WorkspaceCreatedIncompleteErrorDetails _ => null,
                BaaConfirmationRequiredErrorDetails _ => null,
                StorageProfileMismatchErrorDetails _ => null,
                UserProfileClearedErrorDetails _ => null,
                ChangeOutcomeUnknownErrorDetails _ => null,
                StorageAttachedDuringArchiveErrorDetails _ => null,
                WorkspaceMemberLimitExceededErrorDetails _ => null,
                ComplianceApiInUseErrorDetails _ => null,
                OrganizationTypeNotSupportedErrorDetails _ => null,
                ParentOrganizationRequiredErrorDetails _ => null,
                RbacRoleNotFoundErrorDetails _ => null,
                UnsupportedCharsetErrorDetails _ => null,
                PluginNameTakenErrorDetails _ => null,
                SkillNameTakenErrorDetails _ => null,
                RegistrationPendingErrorDetails _ => null,
                ScanFailedErrorDetails _ => null,
                ScanPendingErrorDetails _ => null,
                BetaMcpServerNameInvalidErrorDetails _ => null,
                BetaMessages::BetaResumptionRequestChangedErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenInvalidErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenRequiredErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenUnusableErrorDetails _ => null,
                BetaOrganizationMcpServersDisabledErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails _ => null,
                Environments::BetaEnvironmentCreateDisabledErrorDetails _ => null,
                Environments::BetaEnvironmentArchivedErrorDetails _ => null,
                Environments::BetaInvalidConfigTypeChangeErrorDetails _ => null,
                Environments::BetaEnvironmentUpdateDisabledErrorDetails _ => null,
                BetaHeartbeatPreconditionFailedErrorDetails _ => null,
                Environments::BetaInvalidMetadataErrorDetails _ => null,
                BetaAuthorizationCheckUnavailableErrorDetails _ => null,
                BetaEligibilityListNotFoundErrorDetails _ => null,
                BetaEligibilityListFileRetiredErrorDetails _ => null,
                BetaGrantRequiredErrorDetails _ => null,
                BetaOrganizationNotEligibleErrorDetails _ => null,
                BetaProviderNotAllowedErrorDetails _ => null,
                BetaUnsupportedRegionErrorDetails _ => null,
                BetaStorageAlreadyRegisteredErrorDetails _ => null,
                BetaInvalidStorageArnErrorDetails _ => null,
                BetaExternalStorageInUseErrorDetails _ => null,
                BetaExternalStorageInWorkspacePolicyErrorDetails _ => null,
                BetaStorageVerificationFailedErrorDetails _ => null,
                BetaExternalKeyNotFoundErrorDetails _ => null,
                BetaExternalKeyProviderMismatchErrorDetails _ => null,
                BetaGcpProjectNotVerifiedErrorDetails _ => null,
                BetaRegionNotSupportedErrorDetails _ => null,
                BetaStorageNotApprovedErrorDetails _ => null,
                BetaGcpProjectControlledByAnotherOrganizationErrorDetails _ => null,
                BetaStorageInUseErrorDetails _ => null,
                BetaCannotSignOutPrimaryOwnerErrorDetails _ => null,
                BetaCannotSignOutSelfErrorDetails _ => null,
                BetaOrganizationNotEnrolledInBetaErrorDetails _ => null,
                BetaCannotSignOutManagedMemberErrorDetails _ => null,
                BetaCannotSignOutMembershipAdminErrorDetails _ => null,
                BetaCannotSignOutOwnerErrorDetails _ => null,
                BetaCannotSignOutPrivilegedMemberErrorDetails _ => null,
                BetaApprovalRequiredErrorDetails _ => null,
                BetaExternalStorageNotAvailableErrorDetails _ => null,
                BetaHumanReviewNotAvailableErrorDetails _ => null,
                Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails _ => null,
                BetaStorageCapacityReachedErrorDetails _ => null,
                BetaStorageNotAttachableErrorDetails _ => null,
                Workspaces::BetaTranscriptsStorageRequiredErrorDetails _ => null,
                BetaStorageAttachLimitReachedErrorDetails _ => null,
                BetaStorageProfileStillRequiredErrorDetails _ => null,
                BetaStorageChangedConcurrentlyErrorDetails _ => null,
                Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails _ => null,
                BetaIPNotInAllowedRangeErrorDetails _ => null,
                BetaIPAllowlistCannotRemoveLastRangeErrorDetails _ => null,
                BetaIPAllowlistDuplicateRangeErrorDetails _ => null,
                BetaIPAllowlistRangeTooBroadErrorDetails _ => null,
                BetaIPAllowlistTooManyChangesErrorDetails _ => null,
                BetaIPAllowlistTooManyRangesErrorDetails _ => null,
                BetaIPAllowlistWouldLockOutErrorDetails _ => null,
                BetaIPAllowlistChangesDisabledErrorDetails _ => null,
                BetaIPAllowlistBusyErrorDetails _ => null,
                BetaIPAllowlistVersionMismatchErrorDetails _ => null,
                BetaReportPageTooLargeErrorDetails _ => null,
                BetaTooManyReportGroupsErrorDetails _ => null,
                BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails _ => null,
                BetaTooManyConnectorsErrorDetails _ => null,
                BetaTooManyConnectorRequestsErrorDetails _ => null,
                BetaConnectorPreviouslyRemovedErrorDetails _ => null,
                BetaConnectorRequestDeniedErrorDetails _ => null,
                BetaConnectorRequiresSetupErrorDetails _ => null,
                BetaConnectorUnavailableErrorDetails _ => null,
                BetaLegalAttestationRequiredErrorDetails _ => null,
                BetaBlockNotRemovedErrorDetails _ => null,
                BetaConnectorRequestApprovedErrorDetails _ => null,
                BetaBlockNotRecordedErrorDetails _ => null,
                BetaTagKeyNotListErrorDetails _ => null,
                BetaInvalidTagValueErrorDetails _ => null,
                BetaTagKeyArchivedErrorDetails _ => null,
                BetaTooManyListedTagValuesErrorDetails _ => null,
                BetaTagValueArchivedErrorDetails _ => null,
                BetaTagValueNotOnListErrorDetails _ => null,
                BetaTooManyUnlistedTagValuesErrorDetails _ => null,
                BetaUnknownTagKeyErrorDetails _ => null,
                BetaRequestBodyTimeoutErrorDetails _ => null,
                BetaSettingsDocumentLimitExceededErrorDetails _ => null,
                BetaSettingsHistoryLimitExceededErrorDetails _ => null,
                BetaCmekFeatureUnsupportedErrorDetails _ => null,
                BetaRbacGroupManagedSettingsNotFoundErrorDetails _ => null,
                BetaRbacGroupOrderLimitExceededErrorDetails _ => null,
                BetaRbacGroupNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpSettingsRefusedErrorDetails _ => null,
                BetaApiKeyScopeMissingErrorDetails _ => null,
                BetaClaudeTagWritesNotEnabledErrorDetails _ => null,
                BetaComplianceConfigurationRestrictedErrorDetails _ => null,
                BetaOrganizationLevelScopedApiKeyRequiredErrorDetails _ => null,
                Environments::BetaEnvironmentNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpSettingsConflictErrorDetails _ => null,
                BetaBundleLimitExceededErrorDetails _ => null,
                BetaCmekNotRuledOutErrorDetails _ => null,
                BetaCmekOperationUnsupportedErrorDetails _ => null,
                BetaRemoteSessionsNotEnabledErrorDetails _ => null,
                BetaBundleAttachmentNotSupportedErrorDetails _ => null,
                BetaBundleOnCallErrorDetails _ => null,
                BetaPluginLimitExceededErrorDetails _ => null,
                BetaPluginNotAvailableErrorDetails _ => null,
                BetaRepositoryLimitExceededErrorDetails _ => null,
                BetaRepositoryNotAvailableErrorDetails x => x.Repositories,
                BetaRepositoryReadOnlyErrorDetails x => x.Repositories,
                BetaRepositoryRenamedErrorDetails _ => null,
                BetaRepositoryWritableErrorDetails x => x.Repositories,
                BetaCredentialAuthRequiredErrorDetails _ => null,
                BetaCredentialHostNotAllowedErrorDetails _ => null,
                BetaCredentialHostRestrictedErrorDetails _ => null,
                BetaCredentialLimitExceededErrorDetails _ => null,
                BetaCredentialAlreadyExistsErrorDetails _ => null,
                BetaCredentialHostInUseErrorDetails _ => null,
                BetaCredentialReadOnlyErrorDetails _ => null,
                BetaClaudeTagCredentialsNotEnabledErrorDetails _ => null,
                BetaDomainLimitExceededErrorDetails _ => null,
                BetaDomainAlreadyExistsErrorDetails _ => null,
                BetaDomainReadOnlyErrorDetails _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<IReadOnlyList<string>>(
                    this.Json,
                    "repositories"
                ),
            };
        }
    }

    public string? CredentialID
    {
        get
        {
            return this.Value switch
            {
                Messages::AvailableToolsLimitExceededErrorDetails _ => null,
                ClaudeCodeKeyCreatorNotMemberErrorDetails _ => null,
                ClaudeCodeVersionTooOldErrorDetails _ => null,
                CmekKeyDisabledErrorDetails _ => null,
                CmekKeyNetworkBlockedErrorDetails _ => null,
                CmekNotApprovedErrorDetails _ => null,
                Messages::CompactionBlockAmbiguousErrorDetails _ => null,
                Messages::CompactionBlockMisplacedErrorDetails _ => null,
                Messages::CompactionContentMismatchErrorDetails _ => null,
                Messages::CompactionIncompleteTurnErrorDetails _ => null,
                Messages::CompactionNothingToSummarizeErrorDetails _ => null,
                Messages::CompactionSignatureInvalidErrorDetails _ => null,
                Messages::CompactionTooManyToolReferencesErrorDetails _ => null,
                Messages::CompactionToolChangesMismatchErrorDetails _ => null,
                Messages::ImageDimensionsTooLargeErrorDetails _ => null,
                InferenceGeoRequiredErrorDetails _ => null,
                Messages::MediaDownloadFailedErrorDetails _ => null,
                Messages::MediaProcessingFailedErrorDetails _ => null,
                OrganizationOnHoldErrorDetails _ => null,
                OrganizationUrlFetchDisabledErrorDetails _ => null,
                RequestBodyEncodingInvalidErrorDetails _ => null,
                RequestBodyEncodingUnsupportedErrorDetails _ => null,
                RequestJsonValuesLimitExceededErrorDetails _ => null,
                Messages::ThreadAlreadyContinuedErrorDetails _ => null,
                Messages::ThreadContinueInFlightErrorDetails _ => null,
                Messages::ThreadFingerprintMismatchErrorDetails _ => null,
                Messages::ThreadUnsupportedRequestErrorDetails _ => null,
                Messages::ToolNameConflictErrorDetails _ => null,
                Messages::ToolReferenceUnresolvedErrorDetails _ => null,
                UserProfileRequiredErrorDetails _ => null,
                LinkedOrganizationBillingUnavailableErrorDetails _ => null,
                LinkedOrganizationSpendLimitReachedErrorDetails _ => null,
                LinkedBillingRequiredErrorDetails _ => null,
                OrganizationMediaUrlsDisabledErrorDetails _ => null,
                UserProfileBillingNotAuthorizedErrorDetails _ => null,
                UserProfileNotBillableErrorDetails _ => null,
                Messages::ThreadNotFoundErrorDetails _ => null,
                Skills::SkillReadBlockedUndecryptableErrorDetails _ => null,
                RequestBodyTooLargeAfterDecodingErrorDetails _ => null,
                ContractSpendLimitReachedErrorDetails _ => null,
                EnforcedSpendLimitReachedErrorDetails _ => null,
                RampLimitExceededErrorDetails _ => null,
                Messages::SchemaCompilationRateLimitExceededErrorDetails _ => null,
                CmekKeyUnreachableErrorDetails _ => null,
                StorageNotReadyErrorDetails _ => null,
                Messages::CompactionUnavailableErrorDetails _ => null,
                Messages::DocumentTextLimitExceededErrorDetails _ => null,
                WorkspaceHumanReviewDisabledErrorDetails _ => null,
                Files::StorageQuotaExceededErrorDetails _ => null,
                Files::FileNotDownloadableErrorDetails _ => null,
                Files::FileExpiredErrorDetails _ => null,
                CmekContextUnavailableErrorDetails _ => null,
                ApiKeys::OrgApiKeyLimitExceededErrorDetails _ => null,
                ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails _ => null,
                ApiKeyRequesterUnconfirmedErrorDetails _ => null,
                SandboxEgressRestrictedErrorDetails _ => null,
                UserProfileNotFoundErrorDetails _ => null,
                ExternalKeyInWorkspacePolicyErrorDetails _ => null,
                AlreadyMemberErrorDetails _ => null,
                CannotInviteEmailsWithUnverifiedDomainsErrorDetails _ => null,
                EmailDomainNotAllowedErrorDetails _ => null,
                InviteAlreadyExistsErrorDetails _ => null,
                OrgMemberLimitExceededErrorDetails _ => null,
                RbacGroupGrantsOwnerAccessErrorDetails _ => null,
                RbacGroupOwnerAccessUnconfirmedErrorDetails _ => null,
                CannotRemoveLastMemberErrorDetails _ => null,
                ConcurrentMembershipChangeErrorDetails _ => null,
                ExternalKeyValidationFailedErrorDetails _ => null,
                ExternalKeyValidationTimedOutErrorDetails _ => null,
                KeyProfileMismatchErrorDetails _ => null,
                WorkspacePolicyViolationErrorDetails _ => null,
                ExternalKeyChangedErrorDetails _ => null,
                WorkspaceCreatedIncompleteErrorDetails _ => null,
                BaaConfirmationRequiredErrorDetails _ => null,
                StorageProfileMismatchErrorDetails _ => null,
                UserProfileClearedErrorDetails _ => null,
                ChangeOutcomeUnknownErrorDetails _ => null,
                StorageAttachedDuringArchiveErrorDetails _ => null,
                WorkspaceMemberLimitExceededErrorDetails _ => null,
                ComplianceApiInUseErrorDetails _ => null,
                OrganizationTypeNotSupportedErrorDetails _ => null,
                ParentOrganizationRequiredErrorDetails _ => null,
                RbacRoleNotFoundErrorDetails _ => null,
                UnsupportedCharsetErrorDetails _ => null,
                PluginNameTakenErrorDetails _ => null,
                SkillNameTakenErrorDetails _ => null,
                RegistrationPendingErrorDetails _ => null,
                ScanFailedErrorDetails _ => null,
                ScanPendingErrorDetails _ => null,
                BetaMcpServerNameInvalidErrorDetails _ => null,
                BetaMessages::BetaResumptionRequestChangedErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenInvalidErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenRequiredErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenUnusableErrorDetails _ => null,
                BetaOrganizationMcpServersDisabledErrorDetails _ => null,
                BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails _ => null,
                Environments::BetaEnvironmentCreateDisabledErrorDetails _ => null,
                Environments::BetaEnvironmentArchivedErrorDetails _ => null,
                Environments::BetaInvalidConfigTypeChangeErrorDetails _ => null,
                Environments::BetaEnvironmentUpdateDisabledErrorDetails _ => null,
                BetaHeartbeatPreconditionFailedErrorDetails _ => null,
                Environments::BetaInvalidMetadataErrorDetails _ => null,
                BetaAuthorizationCheckUnavailableErrorDetails _ => null,
                BetaEligibilityListNotFoundErrorDetails _ => null,
                BetaEligibilityListFileRetiredErrorDetails _ => null,
                BetaGrantRequiredErrorDetails _ => null,
                BetaOrganizationNotEligibleErrorDetails _ => null,
                BetaProviderNotAllowedErrorDetails _ => null,
                BetaUnsupportedRegionErrorDetails _ => null,
                BetaStorageAlreadyRegisteredErrorDetails _ => null,
                BetaInvalidStorageArnErrorDetails _ => null,
                BetaExternalStorageInUseErrorDetails _ => null,
                BetaExternalStorageInWorkspacePolicyErrorDetails _ => null,
                BetaStorageVerificationFailedErrorDetails _ => null,
                BetaExternalKeyNotFoundErrorDetails _ => null,
                BetaExternalKeyProviderMismatchErrorDetails _ => null,
                BetaGcpProjectNotVerifiedErrorDetails _ => null,
                BetaRegionNotSupportedErrorDetails _ => null,
                BetaStorageNotApprovedErrorDetails _ => null,
                BetaGcpProjectControlledByAnotherOrganizationErrorDetails _ => null,
                BetaStorageInUseErrorDetails _ => null,
                BetaCannotSignOutPrimaryOwnerErrorDetails _ => null,
                BetaCannotSignOutSelfErrorDetails _ => null,
                BetaOrganizationNotEnrolledInBetaErrorDetails _ => null,
                BetaCannotSignOutManagedMemberErrorDetails _ => null,
                BetaCannotSignOutMembershipAdminErrorDetails _ => null,
                BetaCannotSignOutOwnerErrorDetails _ => null,
                BetaCannotSignOutPrivilegedMemberErrorDetails _ => null,
                BetaApprovalRequiredErrorDetails _ => null,
                BetaExternalStorageNotAvailableErrorDetails _ => null,
                BetaHumanReviewNotAvailableErrorDetails _ => null,
                Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails _ => null,
                BetaStorageCapacityReachedErrorDetails _ => null,
                BetaStorageNotAttachableErrorDetails _ => null,
                Workspaces::BetaTranscriptsStorageRequiredErrorDetails _ => null,
                BetaStorageAttachLimitReachedErrorDetails _ => null,
                BetaStorageProfileStillRequiredErrorDetails _ => null,
                BetaStorageChangedConcurrentlyErrorDetails _ => null,
                Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails _ => null,
                BetaIPNotInAllowedRangeErrorDetails _ => null,
                BetaIPAllowlistCannotRemoveLastRangeErrorDetails _ => null,
                BetaIPAllowlistDuplicateRangeErrorDetails _ => null,
                BetaIPAllowlistRangeTooBroadErrorDetails _ => null,
                BetaIPAllowlistTooManyChangesErrorDetails _ => null,
                BetaIPAllowlistTooManyRangesErrorDetails _ => null,
                BetaIPAllowlistWouldLockOutErrorDetails _ => null,
                BetaIPAllowlistChangesDisabledErrorDetails _ => null,
                BetaIPAllowlistBusyErrorDetails _ => null,
                BetaIPAllowlistVersionMismatchErrorDetails _ => null,
                BetaReportPageTooLargeErrorDetails _ => null,
                BetaTooManyReportGroupsErrorDetails _ => null,
                BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails _ => null,
                BetaTooManyConnectorsErrorDetails _ => null,
                BetaTooManyConnectorRequestsErrorDetails _ => null,
                BetaConnectorPreviouslyRemovedErrorDetails _ => null,
                BetaConnectorRequestDeniedErrorDetails _ => null,
                BetaConnectorRequiresSetupErrorDetails _ => null,
                BetaConnectorUnavailableErrorDetails _ => null,
                BetaLegalAttestationRequiredErrorDetails _ => null,
                BetaBlockNotRemovedErrorDetails _ => null,
                BetaConnectorRequestApprovedErrorDetails _ => null,
                BetaBlockNotRecordedErrorDetails _ => null,
                BetaTagKeyNotListErrorDetails _ => null,
                BetaInvalidTagValueErrorDetails _ => null,
                BetaTagKeyArchivedErrorDetails _ => null,
                BetaTooManyListedTagValuesErrorDetails _ => null,
                BetaTagValueArchivedErrorDetails _ => null,
                BetaTagValueNotOnListErrorDetails _ => null,
                BetaTooManyUnlistedTagValuesErrorDetails _ => null,
                BetaUnknownTagKeyErrorDetails _ => null,
                BetaRequestBodyTimeoutErrorDetails _ => null,
                BetaSettingsDocumentLimitExceededErrorDetails _ => null,
                BetaSettingsHistoryLimitExceededErrorDetails _ => null,
                BetaCmekFeatureUnsupportedErrorDetails _ => null,
                BetaRbacGroupManagedSettingsNotFoundErrorDetails _ => null,
                BetaRbacGroupOrderLimitExceededErrorDetails _ => null,
                BetaRbacGroupNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpSettingsRefusedErrorDetails _ => null,
                BetaApiKeyScopeMissingErrorDetails _ => null,
                BetaClaudeTagWritesNotEnabledErrorDetails _ => null,
                BetaComplianceConfigurationRestrictedErrorDetails _ => null,
                BetaOrganizationLevelScopedApiKeyRequiredErrorDetails _ => null,
                Environments::BetaEnvironmentNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails _ => null,
                BetaSlackChannelSetUpSettingsConflictErrorDetails _ => null,
                BetaBundleLimitExceededErrorDetails _ => null,
                BetaCmekNotRuledOutErrorDetails _ => null,
                BetaCmekOperationUnsupportedErrorDetails _ => null,
                BetaRemoteSessionsNotEnabledErrorDetails _ => null,
                BetaBundleAttachmentNotSupportedErrorDetails _ => null,
                BetaBundleOnCallErrorDetails _ => null,
                BetaPluginLimitExceededErrorDetails _ => null,
                BetaPluginNotAvailableErrorDetails _ => null,
                BetaRepositoryLimitExceededErrorDetails _ => null,
                BetaRepositoryNotAvailableErrorDetails _ => null,
                BetaRepositoryReadOnlyErrorDetails _ => null,
                BetaRepositoryRenamedErrorDetails _ => null,
                BetaRepositoryWritableErrorDetails _ => null,
                BetaCredentialAuthRequiredErrorDetails _ => null,
                BetaCredentialHostNotAllowedErrorDetails _ => null,
                BetaCredentialHostRestrictedErrorDetails _ => null,
                BetaCredentialLimitExceededErrorDetails _ => null,
                BetaCredentialAlreadyExistsErrorDetails x => x.CredentialID,
                BetaCredentialHostInUseErrorDetails x => x.CredentialID,
                BetaCredentialReadOnlyErrorDetails _ => null,
                BetaClaudeTagCredentialsNotEnabledErrorDetails _ => null,
                BetaDomainLimitExceededErrorDetails _ => null,
                BetaDomainAlreadyExistsErrorDetails _ => null,
                BetaDomainReadOnlyErrorDetails _ => null,
                _ => WrappedJsonSerializer.GetNullableClassProperty<string>(
                    this.Json,
                    "credential_id"
                ),
            };
        }
    }

    public ErrorDetails(
        Messages::AvailableToolsLimitExceededErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        ClaudeCodeKeyCreatorNotMemberErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(ClaudeCodeVersionTooOldErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(CmekKeyDisabledErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(CmekKeyNetworkBlockedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(CmekNotApprovedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::CompactionBlockAmbiguousErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::CompactionBlockMisplacedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::CompactionContentMismatchErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::CompactionIncompleteTurnErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::CompactionNothingToSummarizeErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::CompactionSignatureInvalidErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::CompactionTooManyToolReferencesErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::CompactionToolChangesMismatchErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::ImageDimensionsTooLargeErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(InferenceGeoRequiredErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::MediaDownloadFailedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::MediaProcessingFailedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(OrganizationOnHoldErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(OrganizationUrlFetchDisabledErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(RequestBodyEncodingInvalidErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        RequestBodyEncodingUnsupportedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        RequestJsonValuesLimitExceededErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::ThreadAlreadyContinuedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::ThreadContinueInFlightErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::ThreadFingerprintMismatchErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::ThreadUnsupportedRequestErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(Messages::ToolNameConflictErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::ToolReferenceUnresolvedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(UserProfileRequiredErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        LinkedOrganizationBillingUnavailableErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        LinkedOrganizationSpendLimitReachedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(LinkedBillingRequiredErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        OrganizationMediaUrlsDisabledErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        UserProfileBillingNotAuthorizedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(UserProfileNotBillableErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(Messages::ThreadNotFoundErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Skills::SkillReadBlockedUndecryptableErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        RequestBodyTooLargeAfterDecodingErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(ContractSpendLimitReachedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(EnforcedSpendLimitReachedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(RampLimitExceededErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::SchemaCompilationRateLimitExceededErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(CmekKeyUnreachableErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(StorageNotReadyErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::CompactionUnavailableErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Messages::DocumentTextLimitExceededErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(WorkspaceHumanReviewDisabledErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(Files::StorageQuotaExceededErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(Files::FileNotDownloadableErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(Files::FileExpiredErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(CmekContextUnavailableErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        ApiKeys::OrgApiKeyLimitExceededErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(ApiKeyRequesterUnconfirmedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(SandboxEgressRestrictedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(UserProfileNotFoundErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(ExternalKeyInWorkspacePolicyErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(AlreadyMemberErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        CannotInviteEmailsWithUnverifiedDomainsErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(EmailDomainNotAllowedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(InviteAlreadyExistsErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(OrgMemberLimitExceededErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(RbacGroupGrantsOwnerAccessErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        RbacGroupOwnerAccessUnconfirmedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(CannotRemoveLastMemberErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(ConcurrentMembershipChangeErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(ExternalKeyValidationFailedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        ExternalKeyValidationTimedOutErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(KeyProfileMismatchErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(WorkspacePolicyViolationErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(ExternalKeyChangedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(WorkspaceCreatedIncompleteErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BaaConfirmationRequiredErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(StorageProfileMismatchErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(UserProfileClearedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(ChangeOutcomeUnknownErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(StorageAttachedDuringArchiveErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(WorkspaceMemberLimitExceededErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(ComplianceApiInUseErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(OrganizationTypeNotSupportedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(ParentOrganizationRequiredErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(RbacRoleNotFoundErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(UnsupportedCharsetErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(PluginNameTakenErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(SkillNameTakenErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(RegistrationPendingErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(ScanFailedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(ScanPendingErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaMcpServerNameInvalidErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaMessages::BetaResumptionRequestChangedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaMessages::BetaResumptionTokenInvalidErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaMessages::BetaResumptionTokenRequiredErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaMessages::BetaResumptionTokenUnusableErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaOrganizationMcpServersDisabledErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Environments::BetaEnvironmentCreateDisabledErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Environments::BetaEnvironmentArchivedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Environments::BetaInvalidConfigTypeChangeErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Environments::BetaEnvironmentUpdateDisabledErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaHeartbeatPreconditionFailedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Environments::BetaInvalidMetadataErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaAuthorizationCheckUnavailableErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaEligibilityListNotFoundErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaEligibilityListFileRetiredErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaGrantRequiredErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaOrganizationNotEligibleErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaProviderNotAllowedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaUnsupportedRegionErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaStorageAlreadyRegisteredErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaInvalidStorageArnErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaExternalStorageInUseErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaExternalStorageInWorkspacePolicyErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaStorageVerificationFailedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaExternalKeyNotFoundErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaExternalKeyProviderMismatchErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaGcpProjectNotVerifiedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaRegionNotSupportedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaStorageNotApprovedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaGcpProjectControlledByAnotherOrganizationErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaStorageInUseErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaCannotSignOutPrimaryOwnerErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaCannotSignOutSelfErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaOrganizationNotEnrolledInBetaErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaCannotSignOutManagedMemberErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaCannotSignOutMembershipAdminErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaCannotSignOutOwnerErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaCannotSignOutPrivilegedMemberErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaApprovalRequiredErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaExternalStorageNotAvailableErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaHumanReviewNotAvailableErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaStorageCapacityReachedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaStorageNotAttachableErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Workspaces::BetaTranscriptsStorageRequiredErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaStorageAttachLimitReachedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaStorageProfileStillRequiredErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaStorageChangedConcurrentlyErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaIPNotInAllowedRangeErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaIPAllowlistCannotRemoveLastRangeErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaIPAllowlistDuplicateRangeErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaIPAllowlistRangeTooBroadErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaIPAllowlistTooManyChangesErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaIPAllowlistTooManyRangesErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaIPAllowlistWouldLockOutErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaIPAllowlistChangesDisabledErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaIPAllowlistBusyErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaIPAllowlistVersionMismatchErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaReportPageTooLargeErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaTooManyReportGroupsErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaTooManyConnectorsErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaTooManyConnectorRequestsErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaConnectorPreviouslyRemovedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaConnectorRequestDeniedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaConnectorRequiresSetupErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaConnectorUnavailableErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaLegalAttestationRequiredErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaBlockNotRemovedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaConnectorRequestApprovedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaBlockNotRecordedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaTagKeyNotListErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaInvalidTagValueErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaTagKeyArchivedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaTooManyListedTagValuesErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaTagValueArchivedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaTagValueNotOnListErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaTooManyUnlistedTagValuesErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaUnknownTagKeyErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaRequestBodyTimeoutErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaSettingsDocumentLimitExceededErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaSettingsHistoryLimitExceededErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaCmekFeatureUnsupportedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaRbacGroupManagedSettingsNotFoundErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaRbacGroupOrderLimitExceededErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaRbacGroupNotFoundErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaSlackChannelSetUpSettingsRefusedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaApiKeyScopeMissingErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaClaudeTagWritesNotEnabledErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaComplianceConfigurationRestrictedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaOrganizationLevelScopedApiKeyRequiredErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        Environments::BetaEnvironmentNotFoundErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaSlackChannelSetUpSettingsConflictErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaBundleLimitExceededErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaCmekNotRuledOutErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaCmekOperationUnsupportedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaRemoteSessionsNotEnabledErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaBundleAttachmentNotSupportedErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaBundleOnCallErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaPluginLimitExceededErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaPluginNotAvailableErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaRepositoryLimitExceededErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaRepositoryNotAvailableErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaRepositoryReadOnlyErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaRepositoryRenamedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaRepositoryWritableErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaCredentialAuthRequiredErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaCredentialHostNotAllowedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaCredentialHostRestrictedErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaCredentialLimitExceededErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaCredentialAlreadyExistsErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaCredentialHostInUseErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaCredentialReadOnlyErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(
        BetaClaudeTagCredentialsNotEnabledErrorDetails value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaDomainLimitExceededErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaDomainAlreadyExistsErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(BetaDomainReadOnlyErrorDetails value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ErrorDetails(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::AvailableToolsLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAvailableToolsLimitExceeded(out var value)) {
    ///     // `value` is of type `Messages::AvailableToolsLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAvailableToolsLimitExceeded(
        [NotNullWhen(true)] out Messages::AvailableToolsLimitExceededErrorDetails? value
    )
    {
        value = this.Value as Messages::AvailableToolsLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ClaudeCodeKeyCreatorNotMemberErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickClaudeCodeKeyCreatorNotMember(out var value)) {
    ///     // `value` is of type `ClaudeCodeKeyCreatorNotMemberErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickClaudeCodeKeyCreatorNotMember(
        [NotNullWhen(true)] out ClaudeCodeKeyCreatorNotMemberErrorDetails? value
    )
    {
        value = this.Value as ClaudeCodeKeyCreatorNotMemberErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ClaudeCodeVersionTooOldErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickClaudeCodeVersionTooOld(out var value)) {
    ///     // `value` is of type `ClaudeCodeVersionTooOldErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickClaudeCodeVersionTooOld(
        [NotNullWhen(true)] out ClaudeCodeVersionTooOldErrorDetails? value
    )
    {
        value = this.Value as ClaudeCodeVersionTooOldErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CmekKeyDisabledErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCmekKeyDisabled(out var value)) {
    ///     // `value` is of type `CmekKeyDisabledErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCmekKeyDisabled([NotNullWhen(true)] out CmekKeyDisabledErrorDetails? value)
    {
        value = this.Value as CmekKeyDisabledErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CmekKeyNetworkBlockedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCmekKeyNetworkBlocked(out var value)) {
    ///     // `value` is of type `CmekKeyNetworkBlockedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCmekKeyNetworkBlocked(
        [NotNullWhen(true)] out CmekKeyNetworkBlockedErrorDetails? value
    )
    {
        value = this.Value as CmekKeyNetworkBlockedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CmekNotApprovedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCmekNotApproved(out var value)) {
    ///     // `value` is of type `CmekNotApprovedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCmekNotApproved([NotNullWhen(true)] out CmekNotApprovedErrorDetails? value)
    {
        value = this.Value as CmekNotApprovedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::CompactionBlockAmbiguousErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCompactionBlockAmbiguous(out var value)) {
    ///     // `value` is of type `Messages::CompactionBlockAmbiguousErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCompactionBlockAmbiguous(
        [NotNullWhen(true)] out Messages::CompactionBlockAmbiguousErrorDetails? value
    )
    {
        value = this.Value as Messages::CompactionBlockAmbiguousErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::CompactionBlockMisplacedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCompactionBlockMisplaced(out var value)) {
    ///     // `value` is of type `Messages::CompactionBlockMisplacedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCompactionBlockMisplaced(
        [NotNullWhen(true)] out Messages::CompactionBlockMisplacedErrorDetails? value
    )
    {
        value = this.Value as Messages::CompactionBlockMisplacedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::CompactionContentMismatchErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCompactionContentMismatch(out var value)) {
    ///     // `value` is of type `Messages::CompactionContentMismatchErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCompactionContentMismatch(
        [NotNullWhen(true)] out Messages::CompactionContentMismatchErrorDetails? value
    )
    {
        value = this.Value as Messages::CompactionContentMismatchErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::CompactionIncompleteTurnErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCompactionIncompleteTurn(out var value)) {
    ///     // `value` is of type `Messages::CompactionIncompleteTurnErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCompactionIncompleteTurn(
        [NotNullWhen(true)] out Messages::CompactionIncompleteTurnErrorDetails? value
    )
    {
        value = this.Value as Messages::CompactionIncompleteTurnErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::CompactionNothingToSummarizeErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCompactionNothingToSummarize(out var value)) {
    ///     // `value` is of type `Messages::CompactionNothingToSummarizeErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCompactionNothingToSummarize(
        [NotNullWhen(true)] out Messages::CompactionNothingToSummarizeErrorDetails? value
    )
    {
        value = this.Value as Messages::CompactionNothingToSummarizeErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::CompactionSignatureInvalidErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCompactionSignatureInvalid(out var value)) {
    ///     // `value` is of type `Messages::CompactionSignatureInvalidErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCompactionSignatureInvalid(
        [NotNullWhen(true)] out Messages::CompactionSignatureInvalidErrorDetails? value
    )
    {
        value = this.Value as Messages::CompactionSignatureInvalidErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::CompactionTooManyToolReferencesErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCompactionTooManyToolReferences(out var value)) {
    ///     // `value` is of type `Messages::CompactionTooManyToolReferencesErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCompactionTooManyToolReferences(
        [NotNullWhen(true)] out Messages::CompactionTooManyToolReferencesErrorDetails? value
    )
    {
        value = this.Value as Messages::CompactionTooManyToolReferencesErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::CompactionToolChangesMismatchErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCompactionToolChangesMismatch(out var value)) {
    ///     // `value` is of type `Messages::CompactionToolChangesMismatchErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCompactionToolChangesMismatch(
        [NotNullWhen(true)] out Messages::CompactionToolChangesMismatchErrorDetails? value
    )
    {
        value = this.Value as Messages::CompactionToolChangesMismatchErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::ImageDimensionsTooLargeErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickImageDimensionsTooLarge(out var value)) {
    ///     // `value` is of type `Messages::ImageDimensionsTooLargeErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickImageDimensionsTooLarge(
        [NotNullWhen(true)] out Messages::ImageDimensionsTooLargeErrorDetails? value
    )
    {
        value = this.Value as Messages::ImageDimensionsTooLargeErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InferenceGeoRequiredErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInferenceGeoRequired(out var value)) {
    ///     // `value` is of type `InferenceGeoRequiredErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInferenceGeoRequired(
        [NotNullWhen(true)] out InferenceGeoRequiredErrorDetails? value
    )
    {
        value = this.Value as InferenceGeoRequiredErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::MediaDownloadFailedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMediaDownloadFailed(out var value)) {
    ///     // `value` is of type `Messages::MediaDownloadFailedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMediaDownloadFailed(
        [NotNullWhen(true)] out Messages::MediaDownloadFailedErrorDetails? value
    )
    {
        value = this.Value as Messages::MediaDownloadFailedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::MediaProcessingFailedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMediaProcessingFailed(out var value)) {
    ///     // `value` is of type `Messages::MediaProcessingFailedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMediaProcessingFailed(
        [NotNullWhen(true)] out Messages::MediaProcessingFailedErrorDetails? value
    )
    {
        value = this.Value as Messages::MediaProcessingFailedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="OrganizationOnHoldErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickOrganizationOnHold(out var value)) {
    ///     // `value` is of type `OrganizationOnHoldErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickOrganizationOnHold(
        [NotNullWhen(true)] out OrganizationOnHoldErrorDetails? value
    )
    {
        value = this.Value as OrganizationOnHoldErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="OrganizationUrlFetchDisabledErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickOrganizationUrlFetchDisabled(out var value)) {
    ///     // `value` is of type `OrganizationUrlFetchDisabledErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickOrganizationUrlFetchDisabled(
        [NotNullWhen(true)] out OrganizationUrlFetchDisabledErrorDetails? value
    )
    {
        value = this.Value as OrganizationUrlFetchDisabledErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RequestBodyEncodingInvalidErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRequestBodyEncodingInvalid(out var value)) {
    ///     // `value` is of type `RequestBodyEncodingInvalidErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRequestBodyEncodingInvalid(
        [NotNullWhen(true)] out RequestBodyEncodingInvalidErrorDetails? value
    )
    {
        value = this.Value as RequestBodyEncodingInvalidErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RequestBodyEncodingUnsupportedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRequestBodyEncodingUnsupported(out var value)) {
    ///     // `value` is of type `RequestBodyEncodingUnsupportedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRequestBodyEncodingUnsupported(
        [NotNullWhen(true)] out RequestBodyEncodingUnsupportedErrorDetails? value
    )
    {
        value = this.Value as RequestBodyEncodingUnsupportedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RequestJsonValuesLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRequestJsonValuesLimitExceeded(out var value)) {
    ///     // `value` is of type `RequestJsonValuesLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRequestJsonValuesLimitExceeded(
        [NotNullWhen(true)] out RequestJsonValuesLimitExceededErrorDetails? value
    )
    {
        value = this.Value as RequestJsonValuesLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::ThreadAlreadyContinuedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickThreadAlreadyContinued(out var value)) {
    ///     // `value` is of type `Messages::ThreadAlreadyContinuedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickThreadAlreadyContinued(
        [NotNullWhen(true)] out Messages::ThreadAlreadyContinuedErrorDetails? value
    )
    {
        value = this.Value as Messages::ThreadAlreadyContinuedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::ThreadContinueInFlightErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickThreadContinueInFlight(out var value)) {
    ///     // `value` is of type `Messages::ThreadContinueInFlightErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickThreadContinueInFlight(
        [NotNullWhen(true)] out Messages::ThreadContinueInFlightErrorDetails? value
    )
    {
        value = this.Value as Messages::ThreadContinueInFlightErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::ThreadFingerprintMismatchErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickThreadFingerprintMismatch(out var value)) {
    ///     // `value` is of type `Messages::ThreadFingerprintMismatchErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickThreadFingerprintMismatch(
        [NotNullWhen(true)] out Messages::ThreadFingerprintMismatchErrorDetails? value
    )
    {
        value = this.Value as Messages::ThreadFingerprintMismatchErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::ThreadUnsupportedRequestErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickThreadUnsupportedRequest(out var value)) {
    ///     // `value` is of type `Messages::ThreadUnsupportedRequestErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickThreadUnsupportedRequest(
        [NotNullWhen(true)] out Messages::ThreadUnsupportedRequestErrorDetails? value
    )
    {
        value = this.Value as Messages::ThreadUnsupportedRequestErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::ToolNameConflictErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolNameConflict(out var value)) {
    ///     // `value` is of type `Messages::ToolNameConflictErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolNameConflict(
        [NotNullWhen(true)] out Messages::ToolNameConflictErrorDetails? value
    )
    {
        value = this.Value as Messages::ToolNameConflictErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::ToolReferenceUnresolvedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickToolReferenceUnresolved(out var value)) {
    ///     // `value` is of type `Messages::ToolReferenceUnresolvedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickToolReferenceUnresolved(
        [NotNullWhen(true)] out Messages::ToolReferenceUnresolvedErrorDetails? value
    )
    {
        value = this.Value as Messages::ToolReferenceUnresolvedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UserProfileRequiredErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserProfileRequired(out var value)) {
    ///     // `value` is of type `UserProfileRequiredErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserProfileRequired(
        [NotNullWhen(true)] out UserProfileRequiredErrorDetails? value
    )
    {
        value = this.Value as UserProfileRequiredErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="LinkedOrganizationBillingUnavailableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLinkedOrganizationBillingUnavailable(out var value)) {
    ///     // `value` is of type `LinkedOrganizationBillingUnavailableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLinkedOrganizationBillingUnavailable(
        [NotNullWhen(true)] out LinkedOrganizationBillingUnavailableErrorDetails? value
    )
    {
        value = this.Value as LinkedOrganizationBillingUnavailableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="LinkedOrganizationSpendLimitReachedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLinkedOrganizationSpendLimitReached(out var value)) {
    ///     // `value` is of type `LinkedOrganizationSpendLimitReachedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLinkedOrganizationSpendLimitReached(
        [NotNullWhen(true)] out LinkedOrganizationSpendLimitReachedErrorDetails? value
    )
    {
        value = this.Value as LinkedOrganizationSpendLimitReachedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="LinkedBillingRequiredErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLinkedBillingRequired(out var value)) {
    ///     // `value` is of type `LinkedBillingRequiredErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLinkedBillingRequired(
        [NotNullWhen(true)] out LinkedBillingRequiredErrorDetails? value
    )
    {
        value = this.Value as LinkedBillingRequiredErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="OrganizationMediaUrlsDisabledErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickOrganizationMediaUrlsDisabled(out var value)) {
    ///     // `value` is of type `OrganizationMediaUrlsDisabledErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickOrganizationMediaUrlsDisabled(
        [NotNullWhen(true)] out OrganizationMediaUrlsDisabledErrorDetails? value
    )
    {
        value = this.Value as OrganizationMediaUrlsDisabledErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UserProfileBillingNotAuthorizedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserProfileBillingNotAuthorized(out var value)) {
    ///     // `value` is of type `UserProfileBillingNotAuthorizedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserProfileBillingNotAuthorized(
        [NotNullWhen(true)] out UserProfileBillingNotAuthorizedErrorDetails? value
    )
    {
        value = this.Value as UserProfileBillingNotAuthorizedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UserProfileNotBillableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserProfileNotBillable(out var value)) {
    ///     // `value` is of type `UserProfileNotBillableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserProfileNotBillable(
        [NotNullWhen(true)] out UserProfileNotBillableErrorDetails? value
    )
    {
        value = this.Value as UserProfileNotBillableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::ThreadNotFoundErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickThreadNotFound(out var value)) {
    ///     // `value` is of type `Messages::ThreadNotFoundErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickThreadNotFound(
        [NotNullWhen(true)] out Messages::ThreadNotFoundErrorDetails? value
    )
    {
        value = this.Value as Messages::ThreadNotFoundErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Skills::SkillReadBlockedUndecryptableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSkillReadBlockedUndecryptable(out var value)) {
    ///     // `value` is of type `Skills::SkillReadBlockedUndecryptableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSkillReadBlockedUndecryptable(
        [NotNullWhen(true)] out Skills::SkillReadBlockedUndecryptableErrorDetails? value
    )
    {
        value = this.Value as Skills::SkillReadBlockedUndecryptableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RequestBodyTooLargeAfterDecodingErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRequestBodyTooLargeAfterDecoding(out var value)) {
    ///     // `value` is of type `RequestBodyTooLargeAfterDecodingErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRequestBodyTooLargeAfterDecoding(
        [NotNullWhen(true)] out RequestBodyTooLargeAfterDecodingErrorDetails? value
    )
    {
        value = this.Value as RequestBodyTooLargeAfterDecodingErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ContractSpendLimitReachedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickContractSpendLimitReached(out var value)) {
    ///     // `value` is of type `ContractSpendLimitReachedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickContractSpendLimitReached(
        [NotNullWhen(true)] out ContractSpendLimitReachedErrorDetails? value
    )
    {
        value = this.Value as ContractSpendLimitReachedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="EnforcedSpendLimitReachedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEnforcedSpendLimitReached(out var value)) {
    ///     // `value` is of type `EnforcedSpendLimitReachedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEnforcedSpendLimitReached(
        [NotNullWhen(true)] out EnforcedSpendLimitReachedErrorDetails? value
    )
    {
        value = this.Value as EnforcedSpendLimitReachedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RampLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRampLimitExceeded(out var value)) {
    ///     // `value` is of type `RampLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRampLimitExceeded(
        [NotNullWhen(true)] out RampLimitExceededErrorDetails? value
    )
    {
        value = this.Value as RampLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::SchemaCompilationRateLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSchemaCompilationRateLimitExceeded(out var value)) {
    ///     // `value` is of type `Messages::SchemaCompilationRateLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSchemaCompilationRateLimitExceeded(
        [NotNullWhen(true)] out Messages::SchemaCompilationRateLimitExceededErrorDetails? value
    )
    {
        value = this.Value as Messages::SchemaCompilationRateLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CmekKeyUnreachableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCmekKeyUnreachable(out var value)) {
    ///     // `value` is of type `CmekKeyUnreachableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCmekKeyUnreachable(
        [NotNullWhen(true)] out CmekKeyUnreachableErrorDetails? value
    )
    {
        value = this.Value as CmekKeyUnreachableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="StorageNotReadyErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStorageNotReady(out var value)) {
    ///     // `value` is of type `StorageNotReadyErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStorageNotReady([NotNullWhen(true)] out StorageNotReadyErrorDetails? value)
    {
        value = this.Value as StorageNotReadyErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::CompactionUnavailableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCompactionUnavailable(out var value)) {
    ///     // `value` is of type `Messages::CompactionUnavailableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCompactionUnavailable(
        [NotNullWhen(true)] out Messages::CompactionUnavailableErrorDetails? value
    )
    {
        value = this.Value as Messages::CompactionUnavailableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Messages::DocumentTextLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDocumentTextLimitExceeded(out var value)) {
    ///     // `value` is of type `Messages::DocumentTextLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDocumentTextLimitExceeded(
        [NotNullWhen(true)] out Messages::DocumentTextLimitExceededErrorDetails? value
    )
    {
        value = this.Value as Messages::DocumentTextLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WorkspaceHumanReviewDisabledErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWorkspaceHumanReviewDisabled(out var value)) {
    ///     // `value` is of type `WorkspaceHumanReviewDisabledErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWorkspaceHumanReviewDisabled(
        [NotNullWhen(true)] out WorkspaceHumanReviewDisabledErrorDetails? value
    )
    {
        value = this.Value as WorkspaceHumanReviewDisabledErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Files::StorageQuotaExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStorageQuotaExceeded(out var value)) {
    ///     // `value` is of type `Files::StorageQuotaExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStorageQuotaExceeded(
        [NotNullWhen(true)] out Files::StorageQuotaExceededErrorDetails? value
    )
    {
        value = this.Value as Files::StorageQuotaExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Files::FileNotDownloadableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFileNotDownloadable(out var value)) {
    ///     // `value` is of type `Files::FileNotDownloadableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFileNotDownloadable(
        [NotNullWhen(true)] out Files::FileNotDownloadableErrorDetails? value
    )
    {
        value = this.Value as Files::FileNotDownloadableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Files::FileExpiredErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFileExpired(out var value)) {
    ///     // `value` is of type `Files::FileExpiredErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFileExpired([NotNullWhen(true)] out Files::FileExpiredErrorDetails? value)
    {
        value = this.Value as Files::FileExpiredErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CmekContextUnavailableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCmekContextUnavailable(out var value)) {
    ///     // `value` is of type `CmekContextUnavailableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCmekContextUnavailable(
        [NotNullWhen(true)] out CmekContextUnavailableErrorDetails? value
    )
    {
        value = this.Value as CmekContextUnavailableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ApiKeys::OrgApiKeyLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickOrgApiKeyLimitExceeded(out var value)) {
    ///     // `value` is of type `ApiKeys::OrgApiKeyLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickOrgApiKeyLimitExceeded(
        [NotNullWhen(true)] out ApiKeys::OrgApiKeyLimitExceededErrorDetails? value
    )
    {
        value = this.Value as ApiKeys::OrgApiKeyLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWorkspaceApiKeyLimitExceeded(out var value)) {
    ///     // `value` is of type `ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWorkspaceApiKeyLimitExceeded(
        [NotNullWhen(true)] out ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails? value
    )
    {
        value = this.Value as ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ApiKeyRequesterUnconfirmedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickApiKeyRequesterUnconfirmed(out var value)) {
    ///     // `value` is of type `ApiKeyRequesterUnconfirmedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickApiKeyRequesterUnconfirmed(
        [NotNullWhen(true)] out ApiKeyRequesterUnconfirmedErrorDetails? value
    )
    {
        value = this.Value as ApiKeyRequesterUnconfirmedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SandboxEgressRestrictedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSandboxEgressRestricted(out var value)) {
    ///     // `value` is of type `SandboxEgressRestrictedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSandboxEgressRestricted(
        [NotNullWhen(true)] out SandboxEgressRestrictedErrorDetails? value
    )
    {
        value = this.Value as SandboxEgressRestrictedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UserProfileNotFoundErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserProfileNotFound(out var value)) {
    ///     // `value` is of type `UserProfileNotFoundErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserProfileNotFound(
        [NotNullWhen(true)] out UserProfileNotFoundErrorDetails? value
    )
    {
        value = this.Value as UserProfileNotFoundErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ExternalKeyInWorkspacePolicyErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickExternalKeyInWorkspacePolicy(out var value)) {
    ///     // `value` is of type `ExternalKeyInWorkspacePolicyErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickExternalKeyInWorkspacePolicy(
        [NotNullWhen(true)] out ExternalKeyInWorkspacePolicyErrorDetails? value
    )
    {
        value = this.Value as ExternalKeyInWorkspacePolicyErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="AlreadyMemberErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAlreadyMember(out var value)) {
    ///     // `value` is of type `AlreadyMemberErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAlreadyMember([NotNullWhen(true)] out AlreadyMemberErrorDetails? value)
    {
        value = this.Value as AlreadyMemberErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CannotInviteEmailsWithUnverifiedDomainsErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCannotInviteEmailsWithUnverifiedDomains(out var value)) {
    ///     // `value` is of type `CannotInviteEmailsWithUnverifiedDomainsErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCannotInviteEmailsWithUnverifiedDomains(
        [NotNullWhen(true)] out CannotInviteEmailsWithUnverifiedDomainsErrorDetails? value
    )
    {
        value = this.Value as CannotInviteEmailsWithUnverifiedDomainsErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="EmailDomainNotAllowedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEmailDomainNotAllowed(out var value)) {
    ///     // `value` is of type `EmailDomainNotAllowedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEmailDomainNotAllowed(
        [NotNullWhen(true)] out EmailDomainNotAllowedErrorDetails? value
    )
    {
        value = this.Value as EmailDomainNotAllowedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InviteAlreadyExistsErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInviteAlreadyExists(out var value)) {
    ///     // `value` is of type `InviteAlreadyExistsErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInviteAlreadyExists(
        [NotNullWhen(true)] out InviteAlreadyExistsErrorDetails? value
    )
    {
        value = this.Value as InviteAlreadyExistsErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="OrgMemberLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickOrgMemberLimitExceeded(out var value)) {
    ///     // `value` is of type `OrgMemberLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickOrgMemberLimitExceeded(
        [NotNullWhen(true)] out OrgMemberLimitExceededErrorDetails? value
    )
    {
        value = this.Value as OrgMemberLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RbacGroupGrantsOwnerAccessErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRbacGroupGrantsOwnerAccess(out var value)) {
    ///     // `value` is of type `RbacGroupGrantsOwnerAccessErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRbacGroupGrantsOwnerAccess(
        [NotNullWhen(true)] out RbacGroupGrantsOwnerAccessErrorDetails? value
    )
    {
        value = this.Value as RbacGroupGrantsOwnerAccessErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RbacGroupOwnerAccessUnconfirmedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRbacGroupOwnerAccessUnconfirmed(out var value)) {
    ///     // `value` is of type `RbacGroupOwnerAccessUnconfirmedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRbacGroupOwnerAccessUnconfirmed(
        [NotNullWhen(true)] out RbacGroupOwnerAccessUnconfirmedErrorDetails? value
    )
    {
        value = this.Value as RbacGroupOwnerAccessUnconfirmedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CannotRemoveLastMemberErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCannotRemoveLastMember(out var value)) {
    ///     // `value` is of type `CannotRemoveLastMemberErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCannotRemoveLastMember(
        [NotNullWhen(true)] out CannotRemoveLastMemberErrorDetails? value
    )
    {
        value = this.Value as CannotRemoveLastMemberErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ConcurrentMembershipChangeErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickConcurrentMembershipChange(out var value)) {
    ///     // `value` is of type `ConcurrentMembershipChangeErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickConcurrentMembershipChange(
        [NotNullWhen(true)] out ConcurrentMembershipChangeErrorDetails? value
    )
    {
        value = this.Value as ConcurrentMembershipChangeErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ExternalKeyValidationFailedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickExternalKeyValidationFailed(out var value)) {
    ///     // `value` is of type `ExternalKeyValidationFailedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickExternalKeyValidationFailed(
        [NotNullWhen(true)] out ExternalKeyValidationFailedErrorDetails? value
    )
    {
        value = this.Value as ExternalKeyValidationFailedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ExternalKeyValidationTimedOutErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickExternalKeyValidationTimedOut(out var value)) {
    ///     // `value` is of type `ExternalKeyValidationTimedOutErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickExternalKeyValidationTimedOut(
        [NotNullWhen(true)] out ExternalKeyValidationTimedOutErrorDetails? value
    )
    {
        value = this.Value as ExternalKeyValidationTimedOutErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="KeyProfileMismatchErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickKeyProfileMismatch(out var value)) {
    ///     // `value` is of type `KeyProfileMismatchErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickKeyProfileMismatch(
        [NotNullWhen(true)] out KeyProfileMismatchErrorDetails? value
    )
    {
        value = this.Value as KeyProfileMismatchErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WorkspacePolicyViolationErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWorkspacePolicyViolation(out var value)) {
    ///     // `value` is of type `WorkspacePolicyViolationErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWorkspacePolicyViolation(
        [NotNullWhen(true)] out WorkspacePolicyViolationErrorDetails? value
    )
    {
        value = this.Value as WorkspacePolicyViolationErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ExternalKeyChangedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickExternalKeyChanged(out var value)) {
    ///     // `value` is of type `ExternalKeyChangedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickExternalKeyChanged(
        [NotNullWhen(true)] out ExternalKeyChangedErrorDetails? value
    )
    {
        value = this.Value as ExternalKeyChangedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WorkspaceCreatedIncompleteErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWorkspaceCreatedIncomplete(out var value)) {
    ///     // `value` is of type `WorkspaceCreatedIncompleteErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWorkspaceCreatedIncomplete(
        [NotNullWhen(true)] out WorkspaceCreatedIncompleteErrorDetails? value
    )
    {
        value = this.Value as WorkspaceCreatedIncompleteErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BaaConfirmationRequiredErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBaaConfirmationRequired(out var value)) {
    ///     // `value` is of type `BaaConfirmationRequiredErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBaaConfirmationRequired(
        [NotNullWhen(true)] out BaaConfirmationRequiredErrorDetails? value
    )
    {
        value = this.Value as BaaConfirmationRequiredErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="StorageProfileMismatchErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStorageProfileMismatch(out var value)) {
    ///     // `value` is of type `StorageProfileMismatchErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStorageProfileMismatch(
        [NotNullWhen(true)] out StorageProfileMismatchErrorDetails? value
    )
    {
        value = this.Value as StorageProfileMismatchErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UserProfileClearedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUserProfileCleared(out var value)) {
    ///     // `value` is of type `UserProfileClearedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUserProfileCleared(
        [NotNullWhen(true)] out UserProfileClearedErrorDetails? value
    )
    {
        value = this.Value as UserProfileClearedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ChangeOutcomeUnknownErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickChangeOutcomeUnknown(out var value)) {
    ///     // `value` is of type `ChangeOutcomeUnknownErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickChangeOutcomeUnknown(
        [NotNullWhen(true)] out ChangeOutcomeUnknownErrorDetails? value
    )
    {
        value = this.Value as ChangeOutcomeUnknownErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="StorageAttachedDuringArchiveErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStorageAttachedDuringArchive(out var value)) {
    ///     // `value` is of type `StorageAttachedDuringArchiveErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStorageAttachedDuringArchive(
        [NotNullWhen(true)] out StorageAttachedDuringArchiveErrorDetails? value
    )
    {
        value = this.Value as StorageAttachedDuringArchiveErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="WorkspaceMemberLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWorkspaceMemberLimitExceeded(out var value)) {
    ///     // `value` is of type `WorkspaceMemberLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWorkspaceMemberLimitExceeded(
        [NotNullWhen(true)] out WorkspaceMemberLimitExceededErrorDetails? value
    )
    {
        value = this.Value as WorkspaceMemberLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ComplianceApiInUseErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickComplianceApiInUse(out var value)) {
    ///     // `value` is of type `ComplianceApiInUseErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickComplianceApiInUse(
        [NotNullWhen(true)] out ComplianceApiInUseErrorDetails? value
    )
    {
        value = this.Value as ComplianceApiInUseErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="OrganizationTypeNotSupportedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickOrganizationTypeNotSupported(out var value)) {
    ///     // `value` is of type `OrganizationTypeNotSupportedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickOrganizationTypeNotSupported(
        [NotNullWhen(true)] out OrganizationTypeNotSupportedErrorDetails? value
    )
    {
        value = this.Value as OrganizationTypeNotSupportedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ParentOrganizationRequiredErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickParentOrganizationRequired(out var value)) {
    ///     // `value` is of type `ParentOrganizationRequiredErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickParentOrganizationRequired(
        [NotNullWhen(true)] out ParentOrganizationRequiredErrorDetails? value
    )
    {
        value = this.Value as ParentOrganizationRequiredErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RbacRoleNotFoundErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRbacRoleNotFound(out var value)) {
    ///     // `value` is of type `RbacRoleNotFoundErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRbacRoleNotFound([NotNullWhen(true)] out RbacRoleNotFoundErrorDetails? value)
    {
        value = this.Value as RbacRoleNotFoundErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UnsupportedCharsetErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUnsupportedCharset(out var value)) {
    ///     // `value` is of type `UnsupportedCharsetErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUnsupportedCharset(
        [NotNullWhen(true)] out UnsupportedCharsetErrorDetails? value
    )
    {
        value = this.Value as UnsupportedCharsetErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PluginNameTakenErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPluginNameTaken(out var value)) {
    ///     // `value` is of type `PluginNameTakenErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPluginNameTaken([NotNullWhen(true)] out PluginNameTakenErrorDetails? value)
    {
        value = this.Value as PluginNameTakenErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SkillNameTakenErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSkillNameTaken(out var value)) {
    ///     // `value` is of type `SkillNameTakenErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSkillNameTaken([NotNullWhen(true)] out SkillNameTakenErrorDetails? value)
    {
        value = this.Value as SkillNameTakenErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RegistrationPendingErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRegistrationPending(out var value)) {
    ///     // `value` is of type `RegistrationPendingErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRegistrationPending(
        [NotNullWhen(true)] out RegistrationPendingErrorDetails? value
    )
    {
        value = this.Value as RegistrationPendingErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ScanFailedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickScanFailed(out var value)) {
    ///     // `value` is of type `ScanFailedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickScanFailed([NotNullWhen(true)] out ScanFailedErrorDetails? value)
    {
        value = this.Value as ScanFailedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ScanPendingErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickScanPending(out var value)) {
    ///     // `value` is of type `ScanPendingErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickScanPending([NotNullWhen(true)] out ScanPendingErrorDetails? value)
    {
        value = this.Value as ScanPendingErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMcpServerNameInvalidErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaMcpServerNameInvalid(out var value)) {
    ///     // `value` is of type `BetaMcpServerNameInvalidErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaMcpServerNameInvalid(
        [NotNullWhen(true)] out BetaMcpServerNameInvalidErrorDetails? value
    )
    {
        value = this.Value as BetaMcpServerNameInvalidErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMessages::BetaResumptionRequestChangedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaResumptionRequestChanged(out var value)) {
    ///     // `value` is of type `BetaMessages::BetaResumptionRequestChangedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaResumptionRequestChanged(
        [NotNullWhen(true)] out BetaMessages::BetaResumptionRequestChangedErrorDetails? value
    )
    {
        value = this.Value as BetaMessages::BetaResumptionRequestChangedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMessages::BetaResumptionTokenInvalidErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaResumptionTokenInvalid(out var value)) {
    ///     // `value` is of type `BetaMessages::BetaResumptionTokenInvalidErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaResumptionTokenInvalid(
        [NotNullWhen(true)] out BetaMessages::BetaResumptionTokenInvalidErrorDetails? value
    )
    {
        value = this.Value as BetaMessages::BetaResumptionTokenInvalidErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMessages::BetaResumptionTokenRequiredErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaResumptionTokenRequired(out var value)) {
    ///     // `value` is of type `BetaMessages::BetaResumptionTokenRequiredErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaResumptionTokenRequired(
        [NotNullWhen(true)] out BetaMessages::BetaResumptionTokenRequiredErrorDetails? value
    )
    {
        value = this.Value as BetaMessages::BetaResumptionTokenRequiredErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMessages::BetaResumptionTokenUnusableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaResumptionTokenUnusable(out var value)) {
    ///     // `value` is of type `BetaMessages::BetaResumptionTokenUnusableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaResumptionTokenUnusable(
        [NotNullWhen(true)] out BetaMessages::BetaResumptionTokenUnusableErrorDetails? value
    )
    {
        value = this.Value as BetaMessages::BetaResumptionTokenUnusableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaOrganizationMcpServersDisabledErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaOrganizationMcpServersDisabled(out var value)) {
    ///     // `value` is of type `BetaOrganizationMcpServersDisabledErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaOrganizationMcpServersDisabled(
        [NotNullWhen(true)] out BetaOrganizationMcpServersDisabledErrorDetails? value
    )
    {
        value = this.Value as BetaOrganizationMcpServersDisabledErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaResumptionTokenCheckUnavailable(out var value)) {
    ///     // `value` is of type `BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaResumptionTokenCheckUnavailable(
        [NotNullWhen(true)] out BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails? value
    )
    {
        value = this.Value as BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Environments::BetaEnvironmentCreateDisabledErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaEnvironmentCreateDisabled(out var value)) {
    ///     // `value` is of type `Environments::BetaEnvironmentCreateDisabledErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaEnvironmentCreateDisabled(
        [NotNullWhen(true)] out Environments::BetaEnvironmentCreateDisabledErrorDetails? value
    )
    {
        value = this.Value as Environments::BetaEnvironmentCreateDisabledErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Environments::BetaEnvironmentArchivedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaEnvironmentArchived(out var value)) {
    ///     // `value` is of type `Environments::BetaEnvironmentArchivedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaEnvironmentArchived(
        [NotNullWhen(true)] out Environments::BetaEnvironmentArchivedErrorDetails? value
    )
    {
        value = this.Value as Environments::BetaEnvironmentArchivedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Environments::BetaInvalidConfigTypeChangeErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaInvalidConfigTypeChange(out var value)) {
    ///     // `value` is of type `Environments::BetaInvalidConfigTypeChangeErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaInvalidConfigTypeChange(
        [NotNullWhen(true)] out Environments::BetaInvalidConfigTypeChangeErrorDetails? value
    )
    {
        value = this.Value as Environments::BetaInvalidConfigTypeChangeErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Environments::BetaEnvironmentUpdateDisabledErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaEnvironmentUpdateDisabled(out var value)) {
    ///     // `value` is of type `Environments::BetaEnvironmentUpdateDisabledErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaEnvironmentUpdateDisabled(
        [NotNullWhen(true)] out Environments::BetaEnvironmentUpdateDisabledErrorDetails? value
    )
    {
        value = this.Value as Environments::BetaEnvironmentUpdateDisabledErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaHeartbeatPreconditionFailedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaHeartbeatPreconditionFailed(out var value)) {
    ///     // `value` is of type `BetaHeartbeatPreconditionFailedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaHeartbeatPreconditionFailed(
        [NotNullWhen(true)] out BetaHeartbeatPreconditionFailedErrorDetails? value
    )
    {
        value = this.Value as BetaHeartbeatPreconditionFailedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Environments::BetaInvalidMetadataErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaInvalidMetadata(out var value)) {
    ///     // `value` is of type `Environments::BetaInvalidMetadataErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaInvalidMetadata(
        [NotNullWhen(true)] out Environments::BetaInvalidMetadataErrorDetails? value
    )
    {
        value = this.Value as Environments::BetaInvalidMetadataErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaAuthorizationCheckUnavailableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaAuthorizationCheckUnavailable(out var value)) {
    ///     // `value` is of type `BetaAuthorizationCheckUnavailableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaAuthorizationCheckUnavailable(
        [NotNullWhen(true)] out BetaAuthorizationCheckUnavailableErrorDetails? value
    )
    {
        value = this.Value as BetaAuthorizationCheckUnavailableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaEligibilityListNotFoundErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaEligibilityListNotFound(out var value)) {
    ///     // `value` is of type `BetaEligibilityListNotFoundErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaEligibilityListNotFound(
        [NotNullWhen(true)] out BetaEligibilityListNotFoundErrorDetails? value
    )
    {
        value = this.Value as BetaEligibilityListNotFoundErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaEligibilityListFileRetiredErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaEligibilityListFileRetired(out var value)) {
    ///     // `value` is of type `BetaEligibilityListFileRetiredErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaEligibilityListFileRetired(
        [NotNullWhen(true)] out BetaEligibilityListFileRetiredErrorDetails? value
    )
    {
        value = this.Value as BetaEligibilityListFileRetiredErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaGrantRequiredErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaGrantRequired(out var value)) {
    ///     // `value` is of type `BetaGrantRequiredErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaGrantRequired(
        [NotNullWhen(true)] out BetaGrantRequiredErrorDetails? value
    )
    {
        value = this.Value as BetaGrantRequiredErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaOrganizationNotEligibleErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaOrganizationNotEligible(out var value)) {
    ///     // `value` is of type `BetaOrganizationNotEligibleErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaOrganizationNotEligible(
        [NotNullWhen(true)] out BetaOrganizationNotEligibleErrorDetails? value
    )
    {
        value = this.Value as BetaOrganizationNotEligibleErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaProviderNotAllowedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaProviderNotAllowed(out var value)) {
    ///     // `value` is of type `BetaProviderNotAllowedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaProviderNotAllowed(
        [NotNullWhen(true)] out BetaProviderNotAllowedErrorDetails? value
    )
    {
        value = this.Value as BetaProviderNotAllowedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaUnsupportedRegionErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaUnsupportedRegion(out var value)) {
    ///     // `value` is of type `BetaUnsupportedRegionErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaUnsupportedRegion(
        [NotNullWhen(true)] out BetaUnsupportedRegionErrorDetails? value
    )
    {
        value = this.Value as BetaUnsupportedRegionErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaStorageAlreadyRegisteredErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaStorageAlreadyRegistered(out var value)) {
    ///     // `value` is of type `BetaStorageAlreadyRegisteredErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaStorageAlreadyRegistered(
        [NotNullWhen(true)] out BetaStorageAlreadyRegisteredErrorDetails? value
    )
    {
        value = this.Value as BetaStorageAlreadyRegisteredErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaInvalidStorageArnErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaInvalidStorageArn(out var value)) {
    ///     // `value` is of type `BetaInvalidStorageArnErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaInvalidStorageArn(
        [NotNullWhen(true)] out BetaInvalidStorageArnErrorDetails? value
    )
    {
        value = this.Value as BetaInvalidStorageArnErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaExternalStorageInUseErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaExternalStorageInUse(out var value)) {
    ///     // `value` is of type `BetaExternalStorageInUseErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaExternalStorageInUse(
        [NotNullWhen(true)] out BetaExternalStorageInUseErrorDetails? value
    )
    {
        value = this.Value as BetaExternalStorageInUseErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaExternalStorageInWorkspacePolicyErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaExternalStorageInWorkspacePolicy(out var value)) {
    ///     // `value` is of type `BetaExternalStorageInWorkspacePolicyErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaExternalStorageInWorkspacePolicy(
        [NotNullWhen(true)] out BetaExternalStorageInWorkspacePolicyErrorDetails? value
    )
    {
        value = this.Value as BetaExternalStorageInWorkspacePolicyErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaStorageVerificationFailedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaStorageVerificationFailed(out var value)) {
    ///     // `value` is of type `BetaStorageVerificationFailedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaStorageVerificationFailed(
        [NotNullWhen(true)] out BetaStorageVerificationFailedErrorDetails? value
    )
    {
        value = this.Value as BetaStorageVerificationFailedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaExternalKeyNotFoundErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaExternalKeyNotFound(out var value)) {
    ///     // `value` is of type `BetaExternalKeyNotFoundErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaExternalKeyNotFound(
        [NotNullWhen(true)] out BetaExternalKeyNotFoundErrorDetails? value
    )
    {
        value = this.Value as BetaExternalKeyNotFoundErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaExternalKeyProviderMismatchErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaExternalKeyProviderMismatch(out var value)) {
    ///     // `value` is of type `BetaExternalKeyProviderMismatchErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaExternalKeyProviderMismatch(
        [NotNullWhen(true)] out BetaExternalKeyProviderMismatchErrorDetails? value
    )
    {
        value = this.Value as BetaExternalKeyProviderMismatchErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaGcpProjectNotVerifiedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaGcpProjectNotVerified(out var value)) {
    ///     // `value` is of type `BetaGcpProjectNotVerifiedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaGcpProjectNotVerified(
        [NotNullWhen(true)] out BetaGcpProjectNotVerifiedErrorDetails? value
    )
    {
        value = this.Value as BetaGcpProjectNotVerifiedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRegionNotSupportedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaRegionNotSupported(out var value)) {
    ///     // `value` is of type `BetaRegionNotSupportedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaRegionNotSupported(
        [NotNullWhen(true)] out BetaRegionNotSupportedErrorDetails? value
    )
    {
        value = this.Value as BetaRegionNotSupportedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaStorageNotApprovedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaStorageNotApproved(out var value)) {
    ///     // `value` is of type `BetaStorageNotApprovedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaStorageNotApproved(
        [NotNullWhen(true)] out BetaStorageNotApprovedErrorDetails? value
    )
    {
        value = this.Value as BetaStorageNotApprovedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaGcpProjectControlledByAnotherOrganizationErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaGcpProjectControlledByAnotherOrganization(out var value)) {
    ///     // `value` is of type `BetaGcpProjectControlledByAnotherOrganizationErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaGcpProjectControlledByAnotherOrganization(
        [NotNullWhen(true)] out BetaGcpProjectControlledByAnotherOrganizationErrorDetails? value
    )
    {
        value = this.Value as BetaGcpProjectControlledByAnotherOrganizationErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaStorageInUseErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaStorageInUse(out var value)) {
    ///     // `value` is of type `BetaStorageInUseErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaStorageInUse([NotNullWhen(true)] out BetaStorageInUseErrorDetails? value)
    {
        value = this.Value as BetaStorageInUseErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCannotSignOutPrimaryOwnerErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCannotSignOutPrimaryOwner(out var value)) {
    ///     // `value` is of type `BetaCannotSignOutPrimaryOwnerErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCannotSignOutPrimaryOwner(
        [NotNullWhen(true)] out BetaCannotSignOutPrimaryOwnerErrorDetails? value
    )
    {
        value = this.Value as BetaCannotSignOutPrimaryOwnerErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCannotSignOutSelfErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCannotSignOutSelf(out var value)) {
    ///     // `value` is of type `BetaCannotSignOutSelfErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCannotSignOutSelf(
        [NotNullWhen(true)] out BetaCannotSignOutSelfErrorDetails? value
    )
    {
        value = this.Value as BetaCannotSignOutSelfErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaOrganizationNotEnrolledInBetaErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaOrganizationNotEnrolledInBeta(out var value)) {
    ///     // `value` is of type `BetaOrganizationNotEnrolledInBetaErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaOrganizationNotEnrolledInBeta(
        [NotNullWhen(true)] out BetaOrganizationNotEnrolledInBetaErrorDetails? value
    )
    {
        value = this.Value as BetaOrganizationNotEnrolledInBetaErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCannotSignOutManagedMemberErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCannotSignOutManagedMember(out var value)) {
    ///     // `value` is of type `BetaCannotSignOutManagedMemberErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCannotSignOutManagedMember(
        [NotNullWhen(true)] out BetaCannotSignOutManagedMemberErrorDetails? value
    )
    {
        value = this.Value as BetaCannotSignOutManagedMemberErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCannotSignOutMembershipAdminErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCannotSignOutMembershipAdmin(out var value)) {
    ///     // `value` is of type `BetaCannotSignOutMembershipAdminErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCannotSignOutMembershipAdmin(
        [NotNullWhen(true)] out BetaCannotSignOutMembershipAdminErrorDetails? value
    )
    {
        value = this.Value as BetaCannotSignOutMembershipAdminErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCannotSignOutOwnerErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCannotSignOutOwner(out var value)) {
    ///     // `value` is of type `BetaCannotSignOutOwnerErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCannotSignOutOwner(
        [NotNullWhen(true)] out BetaCannotSignOutOwnerErrorDetails? value
    )
    {
        value = this.Value as BetaCannotSignOutOwnerErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCannotSignOutPrivilegedMemberErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCannotSignOutPrivilegedMember(out var value)) {
    ///     // `value` is of type `BetaCannotSignOutPrivilegedMemberErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCannotSignOutPrivilegedMember(
        [NotNullWhen(true)] out BetaCannotSignOutPrivilegedMemberErrorDetails? value
    )
    {
        value = this.Value as BetaCannotSignOutPrivilegedMemberErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaApprovalRequiredErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaApprovalRequired(out var value)) {
    ///     // `value` is of type `BetaApprovalRequiredErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaApprovalRequired(
        [NotNullWhen(true)] out BetaApprovalRequiredErrorDetails? value
    )
    {
        value = this.Value as BetaApprovalRequiredErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaExternalStorageNotAvailableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaExternalStorageNotAvailable(out var value)) {
    ///     // `value` is of type `BetaExternalStorageNotAvailableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaExternalStorageNotAvailable(
        [NotNullWhen(true)] out BetaExternalStorageNotAvailableErrorDetails? value
    )
    {
        value = this.Value as BetaExternalStorageNotAvailableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaHumanReviewNotAvailableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaHumanReviewNotAvailable(out var value)) {
    ///     // `value` is of type `BetaHumanReviewNotAvailableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaHumanReviewNotAvailable(
        [NotNullWhen(true)] out BetaHumanReviewNotAvailableErrorDetails? value
    )
    {
        value = this.Value as BetaHumanReviewNotAvailableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaHumanReviewOnWithExternalStorage(out var value)) {
    ///     // `value` is of type `Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaHumanReviewOnWithExternalStorage(
        [NotNullWhen(true)] out Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails? value
    )
    {
        value = this.Value as Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaStorageCapacityReachedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaStorageCapacityReached(out var value)) {
    ///     // `value` is of type `BetaStorageCapacityReachedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaStorageCapacityReached(
        [NotNullWhen(true)] out BetaStorageCapacityReachedErrorDetails? value
    )
    {
        value = this.Value as BetaStorageCapacityReachedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaStorageNotAttachableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaStorageNotAttachable(out var value)) {
    ///     // `value` is of type `BetaStorageNotAttachableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaStorageNotAttachable(
        [NotNullWhen(true)] out BetaStorageNotAttachableErrorDetails? value
    )
    {
        value = this.Value as BetaStorageNotAttachableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Workspaces::BetaTranscriptsStorageRequiredErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaTranscriptsStorageRequired(out var value)) {
    ///     // `value` is of type `Workspaces::BetaTranscriptsStorageRequiredErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaTranscriptsStorageRequired(
        [NotNullWhen(true)] out Workspaces::BetaTranscriptsStorageRequiredErrorDetails? value
    )
    {
        value = this.Value as Workspaces::BetaTranscriptsStorageRequiredErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaStorageAttachLimitReachedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaStorageAttachLimitReached(out var value)) {
    ///     // `value` is of type `BetaStorageAttachLimitReachedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaStorageAttachLimitReached(
        [NotNullWhen(true)] out BetaStorageAttachLimitReachedErrorDetails? value
    )
    {
        value = this.Value as BetaStorageAttachLimitReachedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaStorageProfileStillRequiredErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaStorageProfileStillRequired(out var value)) {
    ///     // `value` is of type `BetaStorageProfileStillRequiredErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaStorageProfileStillRequired(
        [NotNullWhen(true)] out BetaStorageProfileStillRequiredErrorDetails? value
    )
    {
        value = this.Value as BetaStorageProfileStillRequiredErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaStorageChangedConcurrentlyErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaStorageChangedConcurrently(out var value)) {
    ///     // `value` is of type `BetaStorageChangedConcurrentlyErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaStorageChangedConcurrently(
        [NotNullWhen(true)] out BetaStorageChangedConcurrentlyErrorDetails? value
    )
    {
        value = this.Value as BetaStorageChangedConcurrentlyErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaWorkspaceChangedConcurrently(out var value)) {
    ///     // `value` is of type `Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaWorkspaceChangedConcurrently(
        [NotNullWhen(true)] out Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails? value
    )
    {
        value = this.Value as Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIPNotInAllowedRangeErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaIPNotInAllowedRange(out var value)) {
    ///     // `value` is of type `BetaIPNotInAllowedRangeErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaIPNotInAllowedRange(
        [NotNullWhen(true)] out BetaIPNotInAllowedRangeErrorDetails? value
    )
    {
        value = this.Value as BetaIPNotInAllowedRangeErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIPAllowlistCannotRemoveLastRangeErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaIPAllowlistCannotRemoveLastRange(out var value)) {
    ///     // `value` is of type `BetaIPAllowlistCannotRemoveLastRangeErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaIPAllowlistCannotRemoveLastRange(
        [NotNullWhen(true)] out BetaIPAllowlistCannotRemoveLastRangeErrorDetails? value
    )
    {
        value = this.Value as BetaIPAllowlistCannotRemoveLastRangeErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIPAllowlistDuplicateRangeErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaIPAllowlistDuplicateRange(out var value)) {
    ///     // `value` is of type `BetaIPAllowlistDuplicateRangeErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaIPAllowlistDuplicateRange(
        [NotNullWhen(true)] out BetaIPAllowlistDuplicateRangeErrorDetails? value
    )
    {
        value = this.Value as BetaIPAllowlistDuplicateRangeErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIPAllowlistRangeTooBroadErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaIPAllowlistRangeTooBroad(out var value)) {
    ///     // `value` is of type `BetaIPAllowlistRangeTooBroadErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaIPAllowlistRangeTooBroad(
        [NotNullWhen(true)] out BetaIPAllowlistRangeTooBroadErrorDetails? value
    )
    {
        value = this.Value as BetaIPAllowlistRangeTooBroadErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIPAllowlistTooManyChangesErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaIPAllowlistTooManyChanges(out var value)) {
    ///     // `value` is of type `BetaIPAllowlistTooManyChangesErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaIPAllowlistTooManyChanges(
        [NotNullWhen(true)] out BetaIPAllowlistTooManyChangesErrorDetails? value
    )
    {
        value = this.Value as BetaIPAllowlistTooManyChangesErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIPAllowlistTooManyRangesErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaIPAllowlistTooManyRanges(out var value)) {
    ///     // `value` is of type `BetaIPAllowlistTooManyRangesErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaIPAllowlistTooManyRanges(
        [NotNullWhen(true)] out BetaIPAllowlistTooManyRangesErrorDetails? value
    )
    {
        value = this.Value as BetaIPAllowlistTooManyRangesErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIPAllowlistWouldLockOutErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaIPAllowlistWouldLockOut(out var value)) {
    ///     // `value` is of type `BetaIPAllowlistWouldLockOutErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaIPAllowlistWouldLockOut(
        [NotNullWhen(true)] out BetaIPAllowlistWouldLockOutErrorDetails? value
    )
    {
        value = this.Value as BetaIPAllowlistWouldLockOutErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIPAllowlistChangesDisabledErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaIPAllowlistChangesDisabled(out var value)) {
    ///     // `value` is of type `BetaIPAllowlistChangesDisabledErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaIPAllowlistChangesDisabled(
        [NotNullWhen(true)] out BetaIPAllowlistChangesDisabledErrorDetails? value
    )
    {
        value = this.Value as BetaIPAllowlistChangesDisabledErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIPAllowlistBusyErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaIPAllowlistBusy(out var value)) {
    ///     // `value` is of type `BetaIPAllowlistBusyErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaIPAllowlistBusy(
        [NotNullWhen(true)] out BetaIPAllowlistBusyErrorDetails? value
    )
    {
        value = this.Value as BetaIPAllowlistBusyErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaIPAllowlistVersionMismatchErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaIPAllowlistVersionMismatch(out var value)) {
    ///     // `value` is of type `BetaIPAllowlistVersionMismatchErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaIPAllowlistVersionMismatch(
        [NotNullWhen(true)] out BetaIPAllowlistVersionMismatchErrorDetails? value
    )
    {
        value = this.Value as BetaIPAllowlistVersionMismatchErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaReportPageTooLargeErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaReportPageTooLarge(out var value)) {
    ///     // `value` is of type `BetaReportPageTooLargeErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaReportPageTooLarge(
        [NotNullWhen(true)] out BetaReportPageTooLargeErrorDetails? value
    )
    {
        value = this.Value as BetaReportPageTooLargeErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTooManyReportGroupsErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaTooManyReportGroups(out var value)) {
    ///     // `value` is of type `BetaTooManyReportGroupsErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaTooManyReportGroups(
        [NotNullWhen(true)] out BetaTooManyReportGroupsErrorDetails? value
    )
    {
        value = this.Value as BetaTooManyReportGroupsErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaSpendLimitsAdminApiWritesNotEnabled(out var value)) {
    ///     // `value` is of type `BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaSpendLimitsAdminApiWritesNotEnabled(
        [NotNullWhen(true)] out BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails? value
    )
    {
        value = this.Value as BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTooManyConnectorsErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaTooManyConnectors(out var value)) {
    ///     // `value` is of type `BetaTooManyConnectorsErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaTooManyConnectors(
        [NotNullWhen(true)] out BetaTooManyConnectorsErrorDetails? value
    )
    {
        value = this.Value as BetaTooManyConnectorsErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTooManyConnectorRequestsErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaTooManyConnectorRequests(out var value)) {
    ///     // `value` is of type `BetaTooManyConnectorRequestsErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaTooManyConnectorRequests(
        [NotNullWhen(true)] out BetaTooManyConnectorRequestsErrorDetails? value
    )
    {
        value = this.Value as BetaTooManyConnectorRequestsErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaConnectorPreviouslyRemovedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaConnectorPreviouslyRemoved(out var value)) {
    ///     // `value` is of type `BetaConnectorPreviouslyRemovedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaConnectorPreviouslyRemoved(
        [NotNullWhen(true)] out BetaConnectorPreviouslyRemovedErrorDetails? value
    )
    {
        value = this.Value as BetaConnectorPreviouslyRemovedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaConnectorRequestDeniedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaConnectorRequestDenied(out var value)) {
    ///     // `value` is of type `BetaConnectorRequestDeniedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaConnectorRequestDenied(
        [NotNullWhen(true)] out BetaConnectorRequestDeniedErrorDetails? value
    )
    {
        value = this.Value as BetaConnectorRequestDeniedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaConnectorRequiresSetupErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaConnectorRequiresSetup(out var value)) {
    ///     // `value` is of type `BetaConnectorRequiresSetupErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaConnectorRequiresSetup(
        [NotNullWhen(true)] out BetaConnectorRequiresSetupErrorDetails? value
    )
    {
        value = this.Value as BetaConnectorRequiresSetupErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaConnectorUnavailableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaConnectorUnavailable(out var value)) {
    ///     // `value` is of type `BetaConnectorUnavailableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaConnectorUnavailable(
        [NotNullWhen(true)] out BetaConnectorUnavailableErrorDetails? value
    )
    {
        value = this.Value as BetaConnectorUnavailableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaLegalAttestationRequiredErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaLegalAttestationRequired(out var value)) {
    ///     // `value` is of type `BetaLegalAttestationRequiredErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaLegalAttestationRequired(
        [NotNullWhen(true)] out BetaLegalAttestationRequiredErrorDetails? value
    )
    {
        value = this.Value as BetaLegalAttestationRequiredErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaBlockNotRemovedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaBlockNotRemoved(out var value)) {
    ///     // `value` is of type `BetaBlockNotRemovedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaBlockNotRemoved(
        [NotNullWhen(true)] out BetaBlockNotRemovedErrorDetails? value
    )
    {
        value = this.Value as BetaBlockNotRemovedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaConnectorRequestApprovedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaConnectorRequestApproved(out var value)) {
    ///     // `value` is of type `BetaConnectorRequestApprovedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaConnectorRequestApproved(
        [NotNullWhen(true)] out BetaConnectorRequestApprovedErrorDetails? value
    )
    {
        value = this.Value as BetaConnectorRequestApprovedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaBlockNotRecordedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaBlockNotRecorded(out var value)) {
    ///     // `value` is of type `BetaBlockNotRecordedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaBlockNotRecorded(
        [NotNullWhen(true)] out BetaBlockNotRecordedErrorDetails? value
    )
    {
        value = this.Value as BetaBlockNotRecordedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTagKeyNotListErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaTagKeyNotList(out var value)) {
    ///     // `value` is of type `BetaTagKeyNotListErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaTagKeyNotList(
        [NotNullWhen(true)] out BetaTagKeyNotListErrorDetails? value
    )
    {
        value = this.Value as BetaTagKeyNotListErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaInvalidTagValueErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaInvalidTagValue(out var value)) {
    ///     // `value` is of type `BetaInvalidTagValueErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaInvalidTagValue(
        [NotNullWhen(true)] out BetaInvalidTagValueErrorDetails? value
    )
    {
        value = this.Value as BetaInvalidTagValueErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTagKeyArchivedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaTagKeyArchived(out var value)) {
    ///     // `value` is of type `BetaTagKeyArchivedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaTagKeyArchived(
        [NotNullWhen(true)] out BetaTagKeyArchivedErrorDetails? value
    )
    {
        value = this.Value as BetaTagKeyArchivedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTooManyListedTagValuesErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaTooManyListedTagValues(out var value)) {
    ///     // `value` is of type `BetaTooManyListedTagValuesErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaTooManyListedTagValues(
        [NotNullWhen(true)] out BetaTooManyListedTagValuesErrorDetails? value
    )
    {
        value = this.Value as BetaTooManyListedTagValuesErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTagValueArchivedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaTagValueArchived(out var value)) {
    ///     // `value` is of type `BetaTagValueArchivedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaTagValueArchived(
        [NotNullWhen(true)] out BetaTagValueArchivedErrorDetails? value
    )
    {
        value = this.Value as BetaTagValueArchivedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTagValueNotOnListErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaTagValueNotOnList(out var value)) {
    ///     // `value` is of type `BetaTagValueNotOnListErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaTagValueNotOnList(
        [NotNullWhen(true)] out BetaTagValueNotOnListErrorDetails? value
    )
    {
        value = this.Value as BetaTagValueNotOnListErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaTooManyUnlistedTagValuesErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaTooManyUnlistedTagValues(out var value)) {
    ///     // `value` is of type `BetaTooManyUnlistedTagValuesErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaTooManyUnlistedTagValues(
        [NotNullWhen(true)] out BetaTooManyUnlistedTagValuesErrorDetails? value
    )
    {
        value = this.Value as BetaTooManyUnlistedTagValuesErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaUnknownTagKeyErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaUnknownTagKey(out var value)) {
    ///     // `value` is of type `BetaUnknownTagKeyErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaUnknownTagKey(
        [NotNullWhen(true)] out BetaUnknownTagKeyErrorDetails? value
    )
    {
        value = this.Value as BetaUnknownTagKeyErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRequestBodyTimeoutErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaRequestBodyTimeout(out var value)) {
    ///     // `value` is of type `BetaRequestBodyTimeoutErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaRequestBodyTimeout(
        [NotNullWhen(true)] out BetaRequestBodyTimeoutErrorDetails? value
    )
    {
        value = this.Value as BetaRequestBodyTimeoutErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaSettingsDocumentLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaSettingsDocumentLimitExceeded(out var value)) {
    ///     // `value` is of type `BetaSettingsDocumentLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaSettingsDocumentLimitExceeded(
        [NotNullWhen(true)] out BetaSettingsDocumentLimitExceededErrorDetails? value
    )
    {
        value = this.Value as BetaSettingsDocumentLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaSettingsHistoryLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaSettingsHistoryLimitExceeded(out var value)) {
    ///     // `value` is of type `BetaSettingsHistoryLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaSettingsHistoryLimitExceeded(
        [NotNullWhen(true)] out BetaSettingsHistoryLimitExceededErrorDetails? value
    )
    {
        value = this.Value as BetaSettingsHistoryLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCmekFeatureUnsupportedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCmekFeatureUnsupported(out var value)) {
    ///     // `value` is of type `BetaCmekFeatureUnsupportedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCmekFeatureUnsupported(
        [NotNullWhen(true)] out BetaCmekFeatureUnsupportedErrorDetails? value
    )
    {
        value = this.Value as BetaCmekFeatureUnsupportedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRbacGroupManagedSettingsNotFoundErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaRbacGroupManagedSettingsNotFound(out var value)) {
    ///     // `value` is of type `BetaRbacGroupManagedSettingsNotFoundErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaRbacGroupManagedSettingsNotFound(
        [NotNullWhen(true)] out BetaRbacGroupManagedSettingsNotFoundErrorDetails? value
    )
    {
        value = this.Value as BetaRbacGroupManagedSettingsNotFoundErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRbacGroupOrderLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaRbacGroupOrderLimitExceeded(out var value)) {
    ///     // `value` is of type `BetaRbacGroupOrderLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaRbacGroupOrderLimitExceeded(
        [NotNullWhen(true)] out BetaRbacGroupOrderLimitExceededErrorDetails? value
    )
    {
        value = this.Value as BetaRbacGroupOrderLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRbacGroupNotFoundErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaRbacGroupNotFound(out var value)) {
    ///     // `value` is of type `BetaRbacGroupNotFoundErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaRbacGroupNotFound(
        [NotNullWhen(true)] out BetaRbacGroupNotFoundErrorDetails? value
    )
    {
        value = this.Value as BetaRbacGroupNotFoundErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaSlackChannelSetUpSettingsRefusedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaSlackChannelSetUpSettingsRefused(out var value)) {
    ///     // `value` is of type `BetaSlackChannelSetUpSettingsRefusedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaSlackChannelSetUpSettingsRefused(
        [NotNullWhen(true)] out BetaSlackChannelSetUpSettingsRefusedErrorDetails? value
    )
    {
        value = this.Value as BetaSlackChannelSetUpSettingsRefusedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaApiKeyScopeMissingErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaApiKeyScopeMissing(out var value)) {
    ///     // `value` is of type `BetaApiKeyScopeMissingErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaApiKeyScopeMissing(
        [NotNullWhen(true)] out BetaApiKeyScopeMissingErrorDetails? value
    )
    {
        value = this.Value as BetaApiKeyScopeMissingErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagWritesNotEnabledErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaClaudeTagWritesNotEnabled(out var value)) {
    ///     // `value` is of type `BetaClaudeTagWritesNotEnabledErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaClaudeTagWritesNotEnabled(
        [NotNullWhen(true)] out BetaClaudeTagWritesNotEnabledErrorDetails? value
    )
    {
        value = this.Value as BetaClaudeTagWritesNotEnabledErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaComplianceConfigurationRestrictedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaComplianceConfigurationRestricted(out var value)) {
    ///     // `value` is of type `BetaComplianceConfigurationRestrictedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaComplianceConfigurationRestricted(
        [NotNullWhen(true)] out BetaComplianceConfigurationRestrictedErrorDetails? value
    )
    {
        value = this.Value as BetaComplianceConfigurationRestrictedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaOrganizationLevelScopedApiKeyRequiredErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaOrganizationLevelScopedApiKeyRequired(out var value)) {
    ///     // `value` is of type `BetaOrganizationLevelScopedApiKeyRequiredErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaOrganizationLevelScopedApiKeyRequired(
        [NotNullWhen(true)] out BetaOrganizationLevelScopedApiKeyRequiredErrorDetails? value
    )
    {
        value = this.Value as BetaOrganizationLevelScopedApiKeyRequiredErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Environments::BetaEnvironmentNotFoundErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaEnvironmentNotFound(out var value)) {
    ///     // `value` is of type `Environments::BetaEnvironmentNotFoundErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaEnvironmentNotFound(
        [NotNullWhen(true)] out Environments::BetaEnvironmentNotFoundErrorDetails? value
    )
    {
        value = this.Value as Environments::BetaEnvironmentNotFoundErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaSlackChannelSetUpEnvironmentNotFound(out var value)) {
    ///     // `value` is of type `BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaSlackChannelSetUpEnvironmentNotFound(
        [NotNullWhen(true)] out BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails? value
    )
    {
        value = this.Value as BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaSlackChannelSetUpSettingsConflictErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaSlackChannelSetUpSettingsConflict(out var value)) {
    ///     // `value` is of type `BetaSlackChannelSetUpSettingsConflictErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaSlackChannelSetUpSettingsConflict(
        [NotNullWhen(true)] out BetaSlackChannelSetUpSettingsConflictErrorDetails? value
    )
    {
        value = this.Value as BetaSlackChannelSetUpSettingsConflictErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaBundleLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaBundleLimitExceeded(out var value)) {
    ///     // `value` is of type `BetaBundleLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaBundleLimitExceeded(
        [NotNullWhen(true)] out BetaBundleLimitExceededErrorDetails? value
    )
    {
        value = this.Value as BetaBundleLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCmekNotRuledOutErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCmekNotRuledOut(out var value)) {
    ///     // `value` is of type `BetaCmekNotRuledOutErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCmekNotRuledOut(
        [NotNullWhen(true)] out BetaCmekNotRuledOutErrorDetails? value
    )
    {
        value = this.Value as BetaCmekNotRuledOutErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCmekOperationUnsupportedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCmekOperationUnsupported(out var value)) {
    ///     // `value` is of type `BetaCmekOperationUnsupportedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCmekOperationUnsupported(
        [NotNullWhen(true)] out BetaCmekOperationUnsupportedErrorDetails? value
    )
    {
        value = this.Value as BetaCmekOperationUnsupportedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRemoteSessionsNotEnabledErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaRemoteSessionsNotEnabled(out var value)) {
    ///     // `value` is of type `BetaRemoteSessionsNotEnabledErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaRemoteSessionsNotEnabled(
        [NotNullWhen(true)] out BetaRemoteSessionsNotEnabledErrorDetails? value
    )
    {
        value = this.Value as BetaRemoteSessionsNotEnabledErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaBundleAttachmentNotSupportedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaBundleAttachmentNotSupported(out var value)) {
    ///     // `value` is of type `BetaBundleAttachmentNotSupportedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaBundleAttachmentNotSupported(
        [NotNullWhen(true)] out BetaBundleAttachmentNotSupportedErrorDetails? value
    )
    {
        value = this.Value as BetaBundleAttachmentNotSupportedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaBundleOnCallErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaBundleOnCall(out var value)) {
    ///     // `value` is of type `BetaBundleOnCallErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaBundleOnCall([NotNullWhen(true)] out BetaBundleOnCallErrorDetails? value)
    {
        value = this.Value as BetaBundleOnCallErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaPluginLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaPluginLimitExceeded(out var value)) {
    ///     // `value` is of type `BetaPluginLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaPluginLimitExceeded(
        [NotNullWhen(true)] out BetaPluginLimitExceededErrorDetails? value
    )
    {
        value = this.Value as BetaPluginLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaPluginNotAvailableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaPluginNotAvailable(out var value)) {
    ///     // `value` is of type `BetaPluginNotAvailableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaPluginNotAvailable(
        [NotNullWhen(true)] out BetaPluginNotAvailableErrorDetails? value
    )
    {
        value = this.Value as BetaPluginNotAvailableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRepositoryLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaRepositoryLimitExceeded(out var value)) {
    ///     // `value` is of type `BetaRepositoryLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaRepositoryLimitExceeded(
        [NotNullWhen(true)] out BetaRepositoryLimitExceededErrorDetails? value
    )
    {
        value = this.Value as BetaRepositoryLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRepositoryNotAvailableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaRepositoryNotAvailable(out var value)) {
    ///     // `value` is of type `BetaRepositoryNotAvailableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaRepositoryNotAvailable(
        [NotNullWhen(true)] out BetaRepositoryNotAvailableErrorDetails? value
    )
    {
        value = this.Value as BetaRepositoryNotAvailableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRepositoryReadOnlyErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaRepositoryReadOnly(out var value)) {
    ///     // `value` is of type `BetaRepositoryReadOnlyErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaRepositoryReadOnly(
        [NotNullWhen(true)] out BetaRepositoryReadOnlyErrorDetails? value
    )
    {
        value = this.Value as BetaRepositoryReadOnlyErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRepositoryRenamedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaRepositoryRenamed(out var value)) {
    ///     // `value` is of type `BetaRepositoryRenamedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaRepositoryRenamed(
        [NotNullWhen(true)] out BetaRepositoryRenamedErrorDetails? value
    )
    {
        value = this.Value as BetaRepositoryRenamedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaRepositoryWritableErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaRepositoryWritable(out var value)) {
    ///     // `value` is of type `BetaRepositoryWritableErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaRepositoryWritable(
        [NotNullWhen(true)] out BetaRepositoryWritableErrorDetails? value
    )
    {
        value = this.Value as BetaRepositoryWritableErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCredentialAuthRequiredErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCredentialAuthRequired(out var value)) {
    ///     // `value` is of type `BetaCredentialAuthRequiredErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCredentialAuthRequired(
        [NotNullWhen(true)] out BetaCredentialAuthRequiredErrorDetails? value
    )
    {
        value = this.Value as BetaCredentialAuthRequiredErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCredentialHostNotAllowedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCredentialHostNotAllowed(out var value)) {
    ///     // `value` is of type `BetaCredentialHostNotAllowedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCredentialHostNotAllowed(
        [NotNullWhen(true)] out BetaCredentialHostNotAllowedErrorDetails? value
    )
    {
        value = this.Value as BetaCredentialHostNotAllowedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCredentialHostRestrictedErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCredentialHostRestricted(out var value)) {
    ///     // `value` is of type `BetaCredentialHostRestrictedErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCredentialHostRestricted(
        [NotNullWhen(true)] out BetaCredentialHostRestrictedErrorDetails? value
    )
    {
        value = this.Value as BetaCredentialHostRestrictedErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCredentialLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCredentialLimitExceeded(out var value)) {
    ///     // `value` is of type `BetaCredentialLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCredentialLimitExceeded(
        [NotNullWhen(true)] out BetaCredentialLimitExceededErrorDetails? value
    )
    {
        value = this.Value as BetaCredentialLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCredentialAlreadyExistsErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCredentialAlreadyExists(out var value)) {
    ///     // `value` is of type `BetaCredentialAlreadyExistsErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCredentialAlreadyExists(
        [NotNullWhen(true)] out BetaCredentialAlreadyExistsErrorDetails? value
    )
    {
        value = this.Value as BetaCredentialAlreadyExistsErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCredentialHostInUseErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCredentialHostInUse(out var value)) {
    ///     // `value` is of type `BetaCredentialHostInUseErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCredentialHostInUse(
        [NotNullWhen(true)] out BetaCredentialHostInUseErrorDetails? value
    )
    {
        value = this.Value as BetaCredentialHostInUseErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaCredentialReadOnlyErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaCredentialReadOnly(out var value)) {
    ///     // `value` is of type `BetaCredentialReadOnlyErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaCredentialReadOnly(
        [NotNullWhen(true)] out BetaCredentialReadOnlyErrorDetails? value
    )
    {
        value = this.Value as BetaCredentialReadOnlyErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaClaudeTagCredentialsNotEnabledErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaClaudeTagCredentialsNotEnabled(out var value)) {
    ///     // `value` is of type `BetaClaudeTagCredentialsNotEnabledErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaClaudeTagCredentialsNotEnabled(
        [NotNullWhen(true)] out BetaClaudeTagCredentialsNotEnabledErrorDetails? value
    )
    {
        value = this.Value as BetaClaudeTagCredentialsNotEnabledErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaDomainLimitExceededErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaDomainLimitExceeded(out var value)) {
    ///     // `value` is of type `BetaDomainLimitExceededErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaDomainLimitExceeded(
        [NotNullWhen(true)] out BetaDomainLimitExceededErrorDetails? value
    )
    {
        value = this.Value as BetaDomainLimitExceededErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaDomainAlreadyExistsErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaDomainAlreadyExists(out var value)) {
    ///     // `value` is of type `BetaDomainAlreadyExistsErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaDomainAlreadyExists(
        [NotNullWhen(true)] out BetaDomainAlreadyExistsErrorDetails? value
    )
    {
        value = this.Value as BetaDomainAlreadyExistsErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaDomainReadOnlyErrorDetails"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaDomainReadOnly(out var value)) {
    ///     // `value` is of type `BetaDomainReadOnlyErrorDetails`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaDomainReadOnly(
        [NotNullWhen(true)] out BetaDomainReadOnlyErrorDetails? value
    )
    {
        value = this.Value as BetaDomainReadOnlyErrorDetails;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (Messages::AvailableToolsLimitExceededErrorDetails value) =&gt; {...},
    ///     (ClaudeCodeKeyCreatorNotMemberErrorDetails value) =&gt; {...},
    ///     (ClaudeCodeVersionTooOldErrorDetails value) =&gt; {...},
    ///     (CmekKeyDisabledErrorDetails value) =&gt; {...},
    ///     (CmekKeyNetworkBlockedErrorDetails value) =&gt; {...},
    ///     (CmekNotApprovedErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionBlockAmbiguousErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionBlockMisplacedErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionContentMismatchErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionIncompleteTurnErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionNothingToSummarizeErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionSignatureInvalidErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionTooManyToolReferencesErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionToolChangesMismatchErrorDetails value) =&gt; {...},
    ///     (Messages::ImageDimensionsTooLargeErrorDetails value) =&gt; {...},
    ///     (InferenceGeoRequiredErrorDetails value) =&gt; {...},
    ///     (Messages::MediaDownloadFailedErrorDetails value) =&gt; {...},
    ///     (Messages::MediaProcessingFailedErrorDetails value) =&gt; {...},
    ///     (OrganizationOnHoldErrorDetails value) =&gt; {...},
    ///     (OrganizationUrlFetchDisabledErrorDetails value) =&gt; {...},
    ///     (RequestBodyEncodingInvalidErrorDetails value) =&gt; {...},
    ///     (RequestBodyEncodingUnsupportedErrorDetails value) =&gt; {...},
    ///     (RequestJsonValuesLimitExceededErrorDetails value) =&gt; {...},
    ///     (Messages::ThreadAlreadyContinuedErrorDetails value) =&gt; {...},
    ///     (Messages::ThreadContinueInFlightErrorDetails value) =&gt; {...},
    ///     (Messages::ThreadFingerprintMismatchErrorDetails value) =&gt; {...},
    ///     (Messages::ThreadUnsupportedRequestErrorDetails value) =&gt; {...},
    ///     (Messages::ToolNameConflictErrorDetails value) =&gt; {...},
    ///     (Messages::ToolReferenceUnresolvedErrorDetails value) =&gt; {...},
    ///     (UserProfileRequiredErrorDetails value) =&gt; {...},
    ///     (LinkedOrganizationBillingUnavailableErrorDetails value) =&gt; {...},
    ///     (LinkedOrganizationSpendLimitReachedErrorDetails value) =&gt; {...},
    ///     (LinkedBillingRequiredErrorDetails value) =&gt; {...},
    ///     (OrganizationMediaUrlsDisabledErrorDetails value) =&gt; {...},
    ///     (UserProfileBillingNotAuthorizedErrorDetails value) =&gt; {...},
    ///     (UserProfileNotBillableErrorDetails value) =&gt; {...},
    ///     (Messages::ThreadNotFoundErrorDetails value) =&gt; {...},
    ///     (Skills::SkillReadBlockedUndecryptableErrorDetails value) =&gt; {...},
    ///     (RequestBodyTooLargeAfterDecodingErrorDetails value) =&gt; {...},
    ///     (ContractSpendLimitReachedErrorDetails value) =&gt; {...},
    ///     (EnforcedSpendLimitReachedErrorDetails value) =&gt; {...},
    ///     (RampLimitExceededErrorDetails value) =&gt; {...},
    ///     (Messages::SchemaCompilationRateLimitExceededErrorDetails value) =&gt; {...},
    ///     (CmekKeyUnreachableErrorDetails value) =&gt; {...},
    ///     (StorageNotReadyErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionUnavailableErrorDetails value) =&gt; {...},
    ///     (Messages::DocumentTextLimitExceededErrorDetails value) =&gt; {...},
    ///     (WorkspaceHumanReviewDisabledErrorDetails value) =&gt; {...},
    ///     (Files::StorageQuotaExceededErrorDetails value) =&gt; {...},
    ///     (Files::FileNotDownloadableErrorDetails value) =&gt; {...},
    ///     (Files::FileExpiredErrorDetails value) =&gt; {...},
    ///     (CmekContextUnavailableErrorDetails value) =&gt; {...},
    ///     (ApiKeys::OrgApiKeyLimitExceededErrorDetails value) =&gt; {...},
    ///     (ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails value) =&gt; {...},
    ///     (ApiKeyRequesterUnconfirmedErrorDetails value) =&gt; {...},
    ///     (SandboxEgressRestrictedErrorDetails value) =&gt; {...},
    ///     (UserProfileNotFoundErrorDetails value) =&gt; {...},
    ///     (ExternalKeyInWorkspacePolicyErrorDetails value) =&gt; {...},
    ///     (AlreadyMemberErrorDetails value) =&gt; {...},
    ///     (CannotInviteEmailsWithUnverifiedDomainsErrorDetails value) =&gt; {...},
    ///     (EmailDomainNotAllowedErrorDetails value) =&gt; {...},
    ///     (InviteAlreadyExistsErrorDetails value) =&gt; {...},
    ///     (OrgMemberLimitExceededErrorDetails value) =&gt; {...},
    ///     (RbacGroupGrantsOwnerAccessErrorDetails value) =&gt; {...},
    ///     (RbacGroupOwnerAccessUnconfirmedErrorDetails value) =&gt; {...},
    ///     (CannotRemoveLastMemberErrorDetails value) =&gt; {...},
    ///     (ConcurrentMembershipChangeErrorDetails value) =&gt; {...},
    ///     (ExternalKeyValidationFailedErrorDetails value) =&gt; {...},
    ///     (ExternalKeyValidationTimedOutErrorDetails value) =&gt; {...},
    ///     (KeyProfileMismatchErrorDetails value) =&gt; {...},
    ///     (WorkspacePolicyViolationErrorDetails value) =&gt; {...},
    ///     (ExternalKeyChangedErrorDetails value) =&gt; {...},
    ///     (WorkspaceCreatedIncompleteErrorDetails value) =&gt; {...},
    ///     (BaaConfirmationRequiredErrorDetails value) =&gt; {...},
    ///     (StorageProfileMismatchErrorDetails value) =&gt; {...},
    ///     (UserProfileClearedErrorDetails value) =&gt; {...},
    ///     (ChangeOutcomeUnknownErrorDetails value) =&gt; {...},
    ///     (StorageAttachedDuringArchiveErrorDetails value) =&gt; {...},
    ///     (WorkspaceMemberLimitExceededErrorDetails value) =&gt; {...},
    ///     (ComplianceApiInUseErrorDetails value) =&gt; {...},
    ///     (OrganizationTypeNotSupportedErrorDetails value) =&gt; {...},
    ///     (ParentOrganizationRequiredErrorDetails value) =&gt; {...},
    ///     (RbacRoleNotFoundErrorDetails value) =&gt; {...},
    ///     (UnsupportedCharsetErrorDetails value) =&gt; {...},
    ///     (PluginNameTakenErrorDetails value) =&gt; {...},
    ///     (SkillNameTakenErrorDetails value) =&gt; {...},
    ///     (RegistrationPendingErrorDetails value) =&gt; {...},
    ///     (ScanFailedErrorDetails value) =&gt; {...},
    ///     (ScanPendingErrorDetails value) =&gt; {...},
    ///     (BetaMcpServerNameInvalidErrorDetails value) =&gt; {...},
    ///     (BetaMessages::BetaResumptionRequestChangedErrorDetails value) =&gt; {...},
    ///     (BetaMessages::BetaResumptionTokenInvalidErrorDetails value) =&gt; {...},
    ///     (BetaMessages::BetaResumptionTokenRequiredErrorDetails value) =&gt; {...},
    ///     (BetaMessages::BetaResumptionTokenUnusableErrorDetails value) =&gt; {...},
    ///     (BetaOrganizationMcpServersDisabledErrorDetails value) =&gt; {...},
    ///     (BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails value) =&gt; {...},
    ///     (Environments::BetaEnvironmentCreateDisabledErrorDetails value) =&gt; {...},
    ///     (Environments::BetaEnvironmentArchivedErrorDetails value) =&gt; {...},
    ///     (Environments::BetaInvalidConfigTypeChangeErrorDetails value) =&gt; {...},
    ///     (Environments::BetaEnvironmentUpdateDisabledErrorDetails value) =&gt; {...},
    ///     (BetaHeartbeatPreconditionFailedErrorDetails value) =&gt; {...},
    ///     (Environments::BetaInvalidMetadataErrorDetails value) =&gt; {...},
    ///     (BetaAuthorizationCheckUnavailableErrorDetails value) =&gt; {...},
    ///     (BetaEligibilityListNotFoundErrorDetails value) =&gt; {...},
    ///     (BetaEligibilityListFileRetiredErrorDetails value) =&gt; {...},
    ///     (BetaGrantRequiredErrorDetails value) =&gt; {...},
    ///     (BetaOrganizationNotEligibleErrorDetails value) =&gt; {...},
    ///     (BetaProviderNotAllowedErrorDetails value) =&gt; {...},
    ///     (BetaUnsupportedRegionErrorDetails value) =&gt; {...},
    ///     (BetaStorageAlreadyRegisteredErrorDetails value) =&gt; {...},
    ///     (BetaInvalidStorageArnErrorDetails value) =&gt; {...},
    ///     (BetaExternalStorageInUseErrorDetails value) =&gt; {...},
    ///     (BetaExternalStorageInWorkspacePolicyErrorDetails value) =&gt; {...},
    ///     (BetaStorageVerificationFailedErrorDetails value) =&gt; {...},
    ///     (BetaExternalKeyNotFoundErrorDetails value) =&gt; {...},
    ///     (BetaExternalKeyProviderMismatchErrorDetails value) =&gt; {...},
    ///     (BetaGcpProjectNotVerifiedErrorDetails value) =&gt; {...},
    ///     (BetaRegionNotSupportedErrorDetails value) =&gt; {...},
    ///     (BetaStorageNotApprovedErrorDetails value) =&gt; {...},
    ///     (BetaGcpProjectControlledByAnotherOrganizationErrorDetails value) =&gt; {...},
    ///     (BetaStorageInUseErrorDetails value) =&gt; {...},
    ///     (BetaCannotSignOutPrimaryOwnerErrorDetails value) =&gt; {...},
    ///     (BetaCannotSignOutSelfErrorDetails value) =&gt; {...},
    ///     (BetaOrganizationNotEnrolledInBetaErrorDetails value) =&gt; {...},
    ///     (BetaCannotSignOutManagedMemberErrorDetails value) =&gt; {...},
    ///     (BetaCannotSignOutMembershipAdminErrorDetails value) =&gt; {...},
    ///     (BetaCannotSignOutOwnerErrorDetails value) =&gt; {...},
    ///     (BetaCannotSignOutPrivilegedMemberErrorDetails value) =&gt; {...},
    ///     (BetaApprovalRequiredErrorDetails value) =&gt; {...},
    ///     (BetaExternalStorageNotAvailableErrorDetails value) =&gt; {...},
    ///     (BetaHumanReviewNotAvailableErrorDetails value) =&gt; {...},
    ///     (Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails value) =&gt; {...},
    ///     (BetaStorageCapacityReachedErrorDetails value) =&gt; {...},
    ///     (BetaStorageNotAttachableErrorDetails value) =&gt; {...},
    ///     (Workspaces::BetaTranscriptsStorageRequiredErrorDetails value) =&gt; {...},
    ///     (BetaStorageAttachLimitReachedErrorDetails value) =&gt; {...},
    ///     (BetaStorageProfileStillRequiredErrorDetails value) =&gt; {...},
    ///     (BetaStorageChangedConcurrentlyErrorDetails value) =&gt; {...},
    ///     (Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails value) =&gt; {...},
    ///     (BetaIPNotInAllowedRangeErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistCannotRemoveLastRangeErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistDuplicateRangeErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistRangeTooBroadErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistTooManyChangesErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistTooManyRangesErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistWouldLockOutErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistChangesDisabledErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistBusyErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistVersionMismatchErrorDetails value) =&gt; {...},
    ///     (BetaReportPageTooLargeErrorDetails value) =&gt; {...},
    ///     (BetaTooManyReportGroupsErrorDetails value) =&gt; {...},
    ///     (BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails value) =&gt; {...},
    ///     (BetaTooManyConnectorsErrorDetails value) =&gt; {...},
    ///     (BetaTooManyConnectorRequestsErrorDetails value) =&gt; {...},
    ///     (BetaConnectorPreviouslyRemovedErrorDetails value) =&gt; {...},
    ///     (BetaConnectorRequestDeniedErrorDetails value) =&gt; {...},
    ///     (BetaConnectorRequiresSetupErrorDetails value) =&gt; {...},
    ///     (BetaConnectorUnavailableErrorDetails value) =&gt; {...},
    ///     (BetaLegalAttestationRequiredErrorDetails value) =&gt; {...},
    ///     (BetaBlockNotRemovedErrorDetails value) =&gt; {...},
    ///     (BetaConnectorRequestApprovedErrorDetails value) =&gt; {...},
    ///     (BetaBlockNotRecordedErrorDetails value) =&gt; {...},
    ///     (BetaTagKeyNotListErrorDetails value) =&gt; {...},
    ///     (BetaInvalidTagValueErrorDetails value) =&gt; {...},
    ///     (BetaTagKeyArchivedErrorDetails value) =&gt; {...},
    ///     (BetaTooManyListedTagValuesErrorDetails value) =&gt; {...},
    ///     (BetaTagValueArchivedErrorDetails value) =&gt; {...},
    ///     (BetaTagValueNotOnListErrorDetails value) =&gt; {...},
    ///     (BetaTooManyUnlistedTagValuesErrorDetails value) =&gt; {...},
    ///     (BetaUnknownTagKeyErrorDetails value) =&gt; {...},
    ///     (BetaRequestBodyTimeoutErrorDetails value) =&gt; {...},
    ///     (BetaSettingsDocumentLimitExceededErrorDetails value) =&gt; {...},
    ///     (BetaSettingsHistoryLimitExceededErrorDetails value) =&gt; {...},
    ///     (BetaCmekFeatureUnsupportedErrorDetails value) =&gt; {...},
    ///     (BetaRbacGroupManagedSettingsNotFoundErrorDetails value) =&gt; {...},
    ///     (BetaRbacGroupOrderLimitExceededErrorDetails value) =&gt; {...},
    ///     (BetaRbacGroupNotFoundErrorDetails value) =&gt; {...},
    ///     (BetaSlackChannelSetUpSettingsRefusedErrorDetails value) =&gt; {...},
    ///     (BetaApiKeyScopeMissingErrorDetails value) =&gt; {...},
    ///     (BetaClaudeTagWritesNotEnabledErrorDetails value) =&gt; {...},
    ///     (BetaComplianceConfigurationRestrictedErrorDetails value) =&gt; {...},
    ///     (BetaOrganizationLevelScopedApiKeyRequiredErrorDetails value) =&gt; {...},
    ///     (Environments::BetaEnvironmentNotFoundErrorDetails value) =&gt; {...},
    ///     (BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails value) =&gt; {...},
    ///     (BetaSlackChannelSetUpSettingsConflictErrorDetails value) =&gt; {...},
    ///     (BetaBundleLimitExceededErrorDetails value) =&gt; {...},
    ///     (BetaCmekNotRuledOutErrorDetails value) =&gt; {...},
    ///     (BetaCmekOperationUnsupportedErrorDetails value) =&gt; {...},
    ///     (BetaRemoteSessionsNotEnabledErrorDetails value) =&gt; {...},
    ///     (BetaBundleAttachmentNotSupportedErrorDetails value) =&gt; {...},
    ///     (BetaBundleOnCallErrorDetails value) =&gt; {...},
    ///     (BetaPluginLimitExceededErrorDetails value) =&gt; {...},
    ///     (BetaPluginNotAvailableErrorDetails value) =&gt; {...},
    ///     (BetaRepositoryLimitExceededErrorDetails value) =&gt; {...},
    ///     (BetaRepositoryNotAvailableErrorDetails value) =&gt; {...},
    ///     (BetaRepositoryReadOnlyErrorDetails value) =&gt; {...},
    ///     (BetaRepositoryRenamedErrorDetails value) =&gt; {...},
    ///     (BetaRepositoryWritableErrorDetails value) =&gt; {...},
    ///     (BetaCredentialAuthRequiredErrorDetails value) =&gt; {...},
    ///     (BetaCredentialHostNotAllowedErrorDetails value) =&gt; {...},
    ///     (BetaCredentialHostRestrictedErrorDetails value) =&gt; {...},
    ///     (BetaCredentialLimitExceededErrorDetails value) =&gt; {...},
    ///     (BetaCredentialAlreadyExistsErrorDetails value) =&gt; {...},
    ///     (BetaCredentialHostInUseErrorDetails value) =&gt; {...},
    ///     (BetaCredentialReadOnlyErrorDetails value) =&gt; {...},
    ///     (BetaClaudeTagCredentialsNotEnabledErrorDetails value) =&gt; {...},
    ///     (BetaDomainLimitExceededErrorDetails value) =&gt; {...},
    ///     (BetaDomainAlreadyExistsErrorDetails value) =&gt; {...},
    ///     (BetaDomainReadOnlyErrorDetails value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<Messages::AvailableToolsLimitExceededErrorDetails> availableToolsLimitExceeded,
        Action<ClaudeCodeKeyCreatorNotMemberErrorDetails> claudeCodeKeyCreatorNotMember,
        Action<ClaudeCodeVersionTooOldErrorDetails> claudeCodeVersionTooOld,
        Action<CmekKeyDisabledErrorDetails> cmekKeyDisabled,
        Action<CmekKeyNetworkBlockedErrorDetails> cmekKeyNetworkBlocked,
        Action<CmekNotApprovedErrorDetails> cmekNotApproved,
        Action<Messages::CompactionBlockAmbiguousErrorDetails> compactionBlockAmbiguous,
        Action<Messages::CompactionBlockMisplacedErrorDetails> compactionBlockMisplaced,
        Action<Messages::CompactionContentMismatchErrorDetails> compactionContentMismatch,
        Action<Messages::CompactionIncompleteTurnErrorDetails> compactionIncompleteTurn,
        Action<Messages::CompactionNothingToSummarizeErrorDetails> compactionNothingToSummarize,
        Action<Messages::CompactionSignatureInvalidErrorDetails> compactionSignatureInvalid,
        Action<Messages::CompactionTooManyToolReferencesErrorDetails> compactionTooManyToolReferences,
        Action<Messages::CompactionToolChangesMismatchErrorDetails> compactionToolChangesMismatch,
        Action<Messages::ImageDimensionsTooLargeErrorDetails> imageDimensionsTooLarge,
        Action<InferenceGeoRequiredErrorDetails> inferenceGeoRequired,
        Action<Messages::MediaDownloadFailedErrorDetails> mediaDownloadFailed,
        Action<Messages::MediaProcessingFailedErrorDetails> mediaProcessingFailed,
        Action<OrganizationOnHoldErrorDetails> organizationOnHold,
        Action<OrganizationUrlFetchDisabledErrorDetails> organizationUrlFetchDisabled,
        Action<RequestBodyEncodingInvalidErrorDetails> requestBodyEncodingInvalid,
        Action<RequestBodyEncodingUnsupportedErrorDetails> requestBodyEncodingUnsupported,
        Action<RequestJsonValuesLimitExceededErrorDetails> requestJsonValuesLimitExceeded,
        Action<Messages::ThreadAlreadyContinuedErrorDetails> threadAlreadyContinued,
        Action<Messages::ThreadContinueInFlightErrorDetails> threadContinueInFlight,
        Action<Messages::ThreadFingerprintMismatchErrorDetails> threadFingerprintMismatch,
        Action<Messages::ThreadUnsupportedRequestErrorDetails> threadUnsupportedRequest,
        Action<Messages::ToolNameConflictErrorDetails> toolNameConflict,
        Action<Messages::ToolReferenceUnresolvedErrorDetails> toolReferenceUnresolved,
        Action<UserProfileRequiredErrorDetails> userProfileRequired,
        Action<LinkedOrganizationBillingUnavailableErrorDetails> linkedOrganizationBillingUnavailable,
        Action<LinkedOrganizationSpendLimitReachedErrorDetails> linkedOrganizationSpendLimitReached,
        Action<LinkedBillingRequiredErrorDetails> linkedBillingRequired,
        Action<OrganizationMediaUrlsDisabledErrorDetails> organizationMediaUrlsDisabled,
        Action<UserProfileBillingNotAuthorizedErrorDetails> userProfileBillingNotAuthorized,
        Action<UserProfileNotBillableErrorDetails> userProfileNotBillable,
        Action<Messages::ThreadNotFoundErrorDetails> threadNotFound,
        Action<Skills::SkillReadBlockedUndecryptableErrorDetails> skillReadBlockedUndecryptable,
        Action<RequestBodyTooLargeAfterDecodingErrorDetails> requestBodyTooLargeAfterDecoding,
        Action<ContractSpendLimitReachedErrorDetails> contractSpendLimitReached,
        Action<EnforcedSpendLimitReachedErrorDetails> enforcedSpendLimitReached,
        Action<RampLimitExceededErrorDetails> rampLimitExceeded,
        Action<Messages::SchemaCompilationRateLimitExceededErrorDetails> schemaCompilationRateLimitExceeded,
        Action<CmekKeyUnreachableErrorDetails> cmekKeyUnreachable,
        Action<StorageNotReadyErrorDetails> storageNotReady,
        Action<Messages::CompactionUnavailableErrorDetails> compactionUnavailable,
        Action<Messages::DocumentTextLimitExceededErrorDetails> documentTextLimitExceeded,
        Action<WorkspaceHumanReviewDisabledErrorDetails> workspaceHumanReviewDisabled,
        Action<Files::StorageQuotaExceededErrorDetails> storageQuotaExceeded,
        Action<Files::FileNotDownloadableErrorDetails> fileNotDownloadable,
        Action<Files::FileExpiredErrorDetails> fileExpired,
        Action<CmekContextUnavailableErrorDetails> cmekContextUnavailable,
        Action<ApiKeys::OrgApiKeyLimitExceededErrorDetails> orgApiKeyLimitExceeded,
        Action<ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails> workspaceApiKeyLimitExceeded,
        Action<ApiKeyRequesterUnconfirmedErrorDetails> apiKeyRequesterUnconfirmed,
        Action<SandboxEgressRestrictedErrorDetails> sandboxEgressRestricted,
        Action<UserProfileNotFoundErrorDetails> userProfileNotFound,
        Action<ExternalKeyInWorkspacePolicyErrorDetails> externalKeyInWorkspacePolicy,
        Action<AlreadyMemberErrorDetails> alreadyMember,
        Action<CannotInviteEmailsWithUnverifiedDomainsErrorDetails> cannotInviteEmailsWithUnverifiedDomains,
        Action<EmailDomainNotAllowedErrorDetails> emailDomainNotAllowed,
        Action<InviteAlreadyExistsErrorDetails> inviteAlreadyExists,
        Action<OrgMemberLimitExceededErrorDetails> orgMemberLimitExceeded,
        Action<RbacGroupGrantsOwnerAccessErrorDetails> rbacGroupGrantsOwnerAccess,
        Action<RbacGroupOwnerAccessUnconfirmedErrorDetails> rbacGroupOwnerAccessUnconfirmed,
        Action<CannotRemoveLastMemberErrorDetails> cannotRemoveLastMember,
        Action<ConcurrentMembershipChangeErrorDetails> concurrentMembershipChange,
        Action<ExternalKeyValidationFailedErrorDetails> externalKeyValidationFailed,
        Action<ExternalKeyValidationTimedOutErrorDetails> externalKeyValidationTimedOut,
        Action<KeyProfileMismatchErrorDetails> keyProfileMismatch,
        Action<WorkspacePolicyViolationErrorDetails> workspacePolicyViolation,
        Action<ExternalKeyChangedErrorDetails> externalKeyChanged,
        Action<WorkspaceCreatedIncompleteErrorDetails> workspaceCreatedIncomplete,
        Action<BaaConfirmationRequiredErrorDetails> baaConfirmationRequired,
        Action<StorageProfileMismatchErrorDetails> storageProfileMismatch,
        Action<UserProfileClearedErrorDetails> userProfileCleared,
        Action<ChangeOutcomeUnknownErrorDetails> changeOutcomeUnknown,
        Action<StorageAttachedDuringArchiveErrorDetails> storageAttachedDuringArchive,
        Action<WorkspaceMemberLimitExceededErrorDetails> workspaceMemberLimitExceeded,
        Action<ComplianceApiInUseErrorDetails> complianceApiInUse,
        Action<OrganizationTypeNotSupportedErrorDetails> organizationTypeNotSupported,
        Action<ParentOrganizationRequiredErrorDetails> parentOrganizationRequired,
        Action<RbacRoleNotFoundErrorDetails> rbacRoleNotFound,
        Action<UnsupportedCharsetErrorDetails> unsupportedCharset,
        Action<PluginNameTakenErrorDetails> pluginNameTaken,
        Action<SkillNameTakenErrorDetails> skillNameTaken,
        Action<RegistrationPendingErrorDetails> registrationPending,
        Action<ScanFailedErrorDetails> scanFailed,
        Action<ScanPendingErrorDetails> scanPending,
        Action<BetaMcpServerNameInvalidErrorDetails> betaMcpServerNameInvalid,
        Action<BetaMessages::BetaResumptionRequestChangedErrorDetails> betaResumptionRequestChanged,
        Action<BetaMessages::BetaResumptionTokenInvalidErrorDetails> betaResumptionTokenInvalid,
        Action<BetaMessages::BetaResumptionTokenRequiredErrorDetails> betaResumptionTokenRequired,
        Action<BetaMessages::BetaResumptionTokenUnusableErrorDetails> betaResumptionTokenUnusable,
        Action<BetaOrganizationMcpServersDisabledErrorDetails> betaOrganizationMcpServersDisabled,
        Action<BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails> betaResumptionTokenCheckUnavailable,
        Action<Environments::BetaEnvironmentCreateDisabledErrorDetails> betaEnvironmentCreateDisabled,
        Action<Environments::BetaEnvironmentArchivedErrorDetails> betaEnvironmentArchived,
        Action<Environments::BetaInvalidConfigTypeChangeErrorDetails> betaInvalidConfigTypeChange,
        Action<Environments::BetaEnvironmentUpdateDisabledErrorDetails> betaEnvironmentUpdateDisabled,
        Action<BetaHeartbeatPreconditionFailedErrorDetails> betaHeartbeatPreconditionFailed,
        Action<Environments::BetaInvalidMetadataErrorDetails> betaInvalidMetadata,
        Action<BetaAuthorizationCheckUnavailableErrorDetails> betaAuthorizationCheckUnavailable,
        Action<BetaEligibilityListNotFoundErrorDetails> betaEligibilityListNotFound,
        Action<BetaEligibilityListFileRetiredErrorDetails> betaEligibilityListFileRetired,
        Action<BetaGrantRequiredErrorDetails> betaGrantRequired,
        Action<BetaOrganizationNotEligibleErrorDetails> betaOrganizationNotEligible,
        Action<BetaProviderNotAllowedErrorDetails> betaProviderNotAllowed,
        Action<BetaUnsupportedRegionErrorDetails> betaUnsupportedRegion,
        Action<BetaStorageAlreadyRegisteredErrorDetails> betaStorageAlreadyRegistered,
        Action<BetaInvalidStorageArnErrorDetails> betaInvalidStorageArn,
        Action<BetaExternalStorageInUseErrorDetails> betaExternalStorageInUse,
        Action<BetaExternalStorageInWorkspacePolicyErrorDetails> betaExternalStorageInWorkspacePolicy,
        Action<BetaStorageVerificationFailedErrorDetails> betaStorageVerificationFailed,
        Action<BetaExternalKeyNotFoundErrorDetails> betaExternalKeyNotFound,
        Action<BetaExternalKeyProviderMismatchErrorDetails> betaExternalKeyProviderMismatch,
        Action<BetaGcpProjectNotVerifiedErrorDetails> betaGcpProjectNotVerified,
        Action<BetaRegionNotSupportedErrorDetails> betaRegionNotSupported,
        Action<BetaStorageNotApprovedErrorDetails> betaStorageNotApproved,
        Action<BetaGcpProjectControlledByAnotherOrganizationErrorDetails> betaGcpProjectControlledByAnotherOrganization,
        Action<BetaStorageInUseErrorDetails> betaStorageInUse,
        Action<BetaCannotSignOutPrimaryOwnerErrorDetails> betaCannotSignOutPrimaryOwner,
        Action<BetaCannotSignOutSelfErrorDetails> betaCannotSignOutSelf,
        Action<BetaOrganizationNotEnrolledInBetaErrorDetails> betaOrganizationNotEnrolledInBeta,
        Action<BetaCannotSignOutManagedMemberErrorDetails> betaCannotSignOutManagedMember,
        Action<BetaCannotSignOutMembershipAdminErrorDetails> betaCannotSignOutMembershipAdmin,
        Action<BetaCannotSignOutOwnerErrorDetails> betaCannotSignOutOwner,
        Action<BetaCannotSignOutPrivilegedMemberErrorDetails> betaCannotSignOutPrivilegedMember,
        Action<BetaApprovalRequiredErrorDetails> betaApprovalRequired,
        Action<BetaExternalStorageNotAvailableErrorDetails> betaExternalStorageNotAvailable,
        Action<BetaHumanReviewNotAvailableErrorDetails> betaHumanReviewNotAvailable,
        Action<Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails> betaHumanReviewOnWithExternalStorage,
        Action<BetaStorageCapacityReachedErrorDetails> betaStorageCapacityReached,
        Action<BetaStorageNotAttachableErrorDetails> betaStorageNotAttachable,
        Action<Workspaces::BetaTranscriptsStorageRequiredErrorDetails> betaTranscriptsStorageRequired,
        Action<BetaStorageAttachLimitReachedErrorDetails> betaStorageAttachLimitReached,
        Action<BetaStorageProfileStillRequiredErrorDetails> betaStorageProfileStillRequired,
        Action<BetaStorageChangedConcurrentlyErrorDetails> betaStorageChangedConcurrently,
        Action<Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails> betaWorkspaceChangedConcurrently,
        Action<BetaIPNotInAllowedRangeErrorDetails> betaIPNotInAllowedRange,
        Action<BetaIPAllowlistCannotRemoveLastRangeErrorDetails> betaIPAllowlistCannotRemoveLastRange,
        Action<BetaIPAllowlistDuplicateRangeErrorDetails> betaIPAllowlistDuplicateRange,
        Action<BetaIPAllowlistRangeTooBroadErrorDetails> betaIPAllowlistRangeTooBroad,
        Action<BetaIPAllowlistTooManyChangesErrorDetails> betaIPAllowlistTooManyChanges,
        Action<BetaIPAllowlistTooManyRangesErrorDetails> betaIPAllowlistTooManyRanges,
        Action<BetaIPAllowlistWouldLockOutErrorDetails> betaIPAllowlistWouldLockOut,
        Action<BetaIPAllowlistChangesDisabledErrorDetails> betaIPAllowlistChangesDisabled,
        Action<BetaIPAllowlistBusyErrorDetails> betaIPAllowlistBusy,
        Action<BetaIPAllowlistVersionMismatchErrorDetails> betaIPAllowlistVersionMismatch,
        Action<BetaReportPageTooLargeErrorDetails> betaReportPageTooLarge,
        Action<BetaTooManyReportGroupsErrorDetails> betaTooManyReportGroups,
        Action<BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails> betaSpendLimitsAdminApiWritesNotEnabled,
        Action<BetaTooManyConnectorsErrorDetails> betaTooManyConnectors,
        Action<BetaTooManyConnectorRequestsErrorDetails> betaTooManyConnectorRequests,
        Action<BetaConnectorPreviouslyRemovedErrorDetails> betaConnectorPreviouslyRemoved,
        Action<BetaConnectorRequestDeniedErrorDetails> betaConnectorRequestDenied,
        Action<BetaConnectorRequiresSetupErrorDetails> betaConnectorRequiresSetup,
        Action<BetaConnectorUnavailableErrorDetails> betaConnectorUnavailable,
        Action<BetaLegalAttestationRequiredErrorDetails> betaLegalAttestationRequired,
        Action<BetaBlockNotRemovedErrorDetails> betaBlockNotRemoved,
        Action<BetaConnectorRequestApprovedErrorDetails> betaConnectorRequestApproved,
        Action<BetaBlockNotRecordedErrorDetails> betaBlockNotRecorded,
        Action<BetaTagKeyNotListErrorDetails> betaTagKeyNotList,
        Action<BetaInvalidTagValueErrorDetails> betaInvalidTagValue,
        Action<BetaTagKeyArchivedErrorDetails> betaTagKeyArchived,
        Action<BetaTooManyListedTagValuesErrorDetails> betaTooManyListedTagValues,
        Action<BetaTagValueArchivedErrorDetails> betaTagValueArchived,
        Action<BetaTagValueNotOnListErrorDetails> betaTagValueNotOnList,
        Action<BetaTooManyUnlistedTagValuesErrorDetails> betaTooManyUnlistedTagValues,
        Action<BetaUnknownTagKeyErrorDetails> betaUnknownTagKey,
        Action<BetaRequestBodyTimeoutErrorDetails> betaRequestBodyTimeout,
        Action<BetaSettingsDocumentLimitExceededErrorDetails> betaSettingsDocumentLimitExceeded,
        Action<BetaSettingsHistoryLimitExceededErrorDetails> betaSettingsHistoryLimitExceeded,
        Action<BetaCmekFeatureUnsupportedErrorDetails> betaCmekFeatureUnsupported,
        Action<BetaRbacGroupManagedSettingsNotFoundErrorDetails> betaRbacGroupManagedSettingsNotFound,
        Action<BetaRbacGroupOrderLimitExceededErrorDetails> betaRbacGroupOrderLimitExceeded,
        Action<BetaRbacGroupNotFoundErrorDetails> betaRbacGroupNotFound,
        Action<BetaSlackChannelSetUpSettingsRefusedErrorDetails> betaSlackChannelSetUpSettingsRefused,
        Action<BetaApiKeyScopeMissingErrorDetails> betaApiKeyScopeMissing,
        Action<BetaClaudeTagWritesNotEnabledErrorDetails> betaClaudeTagWritesNotEnabled,
        Action<BetaComplianceConfigurationRestrictedErrorDetails> betaComplianceConfigurationRestricted,
        Action<BetaOrganizationLevelScopedApiKeyRequiredErrorDetails> betaOrganizationLevelScopedApiKeyRequired,
        Action<Environments::BetaEnvironmentNotFoundErrorDetails> betaEnvironmentNotFound,
        Action<BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails> betaSlackChannelSetUpEnvironmentNotFound,
        Action<BetaSlackChannelSetUpSettingsConflictErrorDetails> betaSlackChannelSetUpSettingsConflict,
        Action<BetaBundleLimitExceededErrorDetails> betaBundleLimitExceeded,
        Action<BetaCmekNotRuledOutErrorDetails> betaCmekNotRuledOut,
        Action<BetaCmekOperationUnsupportedErrorDetails> betaCmekOperationUnsupported,
        Action<BetaRemoteSessionsNotEnabledErrorDetails> betaRemoteSessionsNotEnabled,
        Action<BetaBundleAttachmentNotSupportedErrorDetails> betaBundleAttachmentNotSupported,
        Action<BetaBundleOnCallErrorDetails> betaBundleOnCall,
        Action<BetaPluginLimitExceededErrorDetails> betaPluginLimitExceeded,
        Action<BetaPluginNotAvailableErrorDetails> betaPluginNotAvailable,
        Action<BetaRepositoryLimitExceededErrorDetails> betaRepositoryLimitExceeded,
        Action<BetaRepositoryNotAvailableErrorDetails> betaRepositoryNotAvailable,
        Action<BetaRepositoryReadOnlyErrorDetails> betaRepositoryReadOnly,
        Action<BetaRepositoryRenamedErrorDetails> betaRepositoryRenamed,
        Action<BetaRepositoryWritableErrorDetails> betaRepositoryWritable,
        Action<BetaCredentialAuthRequiredErrorDetails> betaCredentialAuthRequired,
        Action<BetaCredentialHostNotAllowedErrorDetails> betaCredentialHostNotAllowed,
        Action<BetaCredentialHostRestrictedErrorDetails> betaCredentialHostRestricted,
        Action<BetaCredentialLimitExceededErrorDetails> betaCredentialLimitExceeded,
        Action<BetaCredentialAlreadyExistsErrorDetails> betaCredentialAlreadyExists,
        Action<BetaCredentialHostInUseErrorDetails> betaCredentialHostInUse,
        Action<BetaCredentialReadOnlyErrorDetails> betaCredentialReadOnly,
        Action<BetaClaudeTagCredentialsNotEnabledErrorDetails> betaClaudeTagCredentialsNotEnabled,
        Action<BetaDomainLimitExceededErrorDetails> betaDomainLimitExceeded,
        Action<BetaDomainAlreadyExistsErrorDetails> betaDomainAlreadyExists,
        Action<BetaDomainReadOnlyErrorDetails> betaDomainReadOnly
    )
    {
        switch (this.Value)
        {
            case Messages::AvailableToolsLimitExceededErrorDetails value:
                availableToolsLimitExceeded(value);
                break;
            case ClaudeCodeKeyCreatorNotMemberErrorDetails value:
                claudeCodeKeyCreatorNotMember(value);
                break;
            case ClaudeCodeVersionTooOldErrorDetails value:
                claudeCodeVersionTooOld(value);
                break;
            case CmekKeyDisabledErrorDetails value:
                cmekKeyDisabled(value);
                break;
            case CmekKeyNetworkBlockedErrorDetails value:
                cmekKeyNetworkBlocked(value);
                break;
            case CmekNotApprovedErrorDetails value:
                cmekNotApproved(value);
                break;
            case Messages::CompactionBlockAmbiguousErrorDetails value:
                compactionBlockAmbiguous(value);
                break;
            case Messages::CompactionBlockMisplacedErrorDetails value:
                compactionBlockMisplaced(value);
                break;
            case Messages::CompactionContentMismatchErrorDetails value:
                compactionContentMismatch(value);
                break;
            case Messages::CompactionIncompleteTurnErrorDetails value:
                compactionIncompleteTurn(value);
                break;
            case Messages::CompactionNothingToSummarizeErrorDetails value:
                compactionNothingToSummarize(value);
                break;
            case Messages::CompactionSignatureInvalidErrorDetails value:
                compactionSignatureInvalid(value);
                break;
            case Messages::CompactionTooManyToolReferencesErrorDetails value:
                compactionTooManyToolReferences(value);
                break;
            case Messages::CompactionToolChangesMismatchErrorDetails value:
                compactionToolChangesMismatch(value);
                break;
            case Messages::ImageDimensionsTooLargeErrorDetails value:
                imageDimensionsTooLarge(value);
                break;
            case InferenceGeoRequiredErrorDetails value:
                inferenceGeoRequired(value);
                break;
            case Messages::MediaDownloadFailedErrorDetails value:
                mediaDownloadFailed(value);
                break;
            case Messages::MediaProcessingFailedErrorDetails value:
                mediaProcessingFailed(value);
                break;
            case OrganizationOnHoldErrorDetails value:
                organizationOnHold(value);
                break;
            case OrganizationUrlFetchDisabledErrorDetails value:
                organizationUrlFetchDisabled(value);
                break;
            case RequestBodyEncodingInvalidErrorDetails value:
                requestBodyEncodingInvalid(value);
                break;
            case RequestBodyEncodingUnsupportedErrorDetails value:
                requestBodyEncodingUnsupported(value);
                break;
            case RequestJsonValuesLimitExceededErrorDetails value:
                requestJsonValuesLimitExceeded(value);
                break;
            case Messages::ThreadAlreadyContinuedErrorDetails value:
                threadAlreadyContinued(value);
                break;
            case Messages::ThreadContinueInFlightErrorDetails value:
                threadContinueInFlight(value);
                break;
            case Messages::ThreadFingerprintMismatchErrorDetails value:
                threadFingerprintMismatch(value);
                break;
            case Messages::ThreadUnsupportedRequestErrorDetails value:
                threadUnsupportedRequest(value);
                break;
            case Messages::ToolNameConflictErrorDetails value:
                toolNameConflict(value);
                break;
            case Messages::ToolReferenceUnresolvedErrorDetails value:
                toolReferenceUnresolved(value);
                break;
            case UserProfileRequiredErrorDetails value:
                userProfileRequired(value);
                break;
            case LinkedOrganizationBillingUnavailableErrorDetails value:
                linkedOrganizationBillingUnavailable(value);
                break;
            case LinkedOrganizationSpendLimitReachedErrorDetails value:
                linkedOrganizationSpendLimitReached(value);
                break;
            case LinkedBillingRequiredErrorDetails value:
                linkedBillingRequired(value);
                break;
            case OrganizationMediaUrlsDisabledErrorDetails value:
                organizationMediaUrlsDisabled(value);
                break;
            case UserProfileBillingNotAuthorizedErrorDetails value:
                userProfileBillingNotAuthorized(value);
                break;
            case UserProfileNotBillableErrorDetails value:
                userProfileNotBillable(value);
                break;
            case Messages::ThreadNotFoundErrorDetails value:
                threadNotFound(value);
                break;
            case Skills::SkillReadBlockedUndecryptableErrorDetails value:
                skillReadBlockedUndecryptable(value);
                break;
            case RequestBodyTooLargeAfterDecodingErrorDetails value:
                requestBodyTooLargeAfterDecoding(value);
                break;
            case ContractSpendLimitReachedErrorDetails value:
                contractSpendLimitReached(value);
                break;
            case EnforcedSpendLimitReachedErrorDetails value:
                enforcedSpendLimitReached(value);
                break;
            case RampLimitExceededErrorDetails value:
                rampLimitExceeded(value);
                break;
            case Messages::SchemaCompilationRateLimitExceededErrorDetails value:
                schemaCompilationRateLimitExceeded(value);
                break;
            case CmekKeyUnreachableErrorDetails value:
                cmekKeyUnreachable(value);
                break;
            case StorageNotReadyErrorDetails value:
                storageNotReady(value);
                break;
            case Messages::CompactionUnavailableErrorDetails value:
                compactionUnavailable(value);
                break;
            case Messages::DocumentTextLimitExceededErrorDetails value:
                documentTextLimitExceeded(value);
                break;
            case WorkspaceHumanReviewDisabledErrorDetails value:
                workspaceHumanReviewDisabled(value);
                break;
            case Files::StorageQuotaExceededErrorDetails value:
                storageQuotaExceeded(value);
                break;
            case Files::FileNotDownloadableErrorDetails value:
                fileNotDownloadable(value);
                break;
            case Files::FileExpiredErrorDetails value:
                fileExpired(value);
                break;
            case CmekContextUnavailableErrorDetails value:
                cmekContextUnavailable(value);
                break;
            case ApiKeys::OrgApiKeyLimitExceededErrorDetails value:
                orgApiKeyLimitExceeded(value);
                break;
            case ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails value:
                workspaceApiKeyLimitExceeded(value);
                break;
            case ApiKeyRequesterUnconfirmedErrorDetails value:
                apiKeyRequesterUnconfirmed(value);
                break;
            case SandboxEgressRestrictedErrorDetails value:
                sandboxEgressRestricted(value);
                break;
            case UserProfileNotFoundErrorDetails value:
                userProfileNotFound(value);
                break;
            case ExternalKeyInWorkspacePolicyErrorDetails value:
                externalKeyInWorkspacePolicy(value);
                break;
            case AlreadyMemberErrorDetails value:
                alreadyMember(value);
                break;
            case CannotInviteEmailsWithUnverifiedDomainsErrorDetails value:
                cannotInviteEmailsWithUnverifiedDomains(value);
                break;
            case EmailDomainNotAllowedErrorDetails value:
                emailDomainNotAllowed(value);
                break;
            case InviteAlreadyExistsErrorDetails value:
                inviteAlreadyExists(value);
                break;
            case OrgMemberLimitExceededErrorDetails value:
                orgMemberLimitExceeded(value);
                break;
            case RbacGroupGrantsOwnerAccessErrorDetails value:
                rbacGroupGrantsOwnerAccess(value);
                break;
            case RbacGroupOwnerAccessUnconfirmedErrorDetails value:
                rbacGroupOwnerAccessUnconfirmed(value);
                break;
            case CannotRemoveLastMemberErrorDetails value:
                cannotRemoveLastMember(value);
                break;
            case ConcurrentMembershipChangeErrorDetails value:
                concurrentMembershipChange(value);
                break;
            case ExternalKeyValidationFailedErrorDetails value:
                externalKeyValidationFailed(value);
                break;
            case ExternalKeyValidationTimedOutErrorDetails value:
                externalKeyValidationTimedOut(value);
                break;
            case KeyProfileMismatchErrorDetails value:
                keyProfileMismatch(value);
                break;
            case WorkspacePolicyViolationErrorDetails value:
                workspacePolicyViolation(value);
                break;
            case ExternalKeyChangedErrorDetails value:
                externalKeyChanged(value);
                break;
            case WorkspaceCreatedIncompleteErrorDetails value:
                workspaceCreatedIncomplete(value);
                break;
            case BaaConfirmationRequiredErrorDetails value:
                baaConfirmationRequired(value);
                break;
            case StorageProfileMismatchErrorDetails value:
                storageProfileMismatch(value);
                break;
            case UserProfileClearedErrorDetails value:
                userProfileCleared(value);
                break;
            case ChangeOutcomeUnknownErrorDetails value:
                changeOutcomeUnknown(value);
                break;
            case StorageAttachedDuringArchiveErrorDetails value:
                storageAttachedDuringArchive(value);
                break;
            case WorkspaceMemberLimitExceededErrorDetails value:
                workspaceMemberLimitExceeded(value);
                break;
            case ComplianceApiInUseErrorDetails value:
                complianceApiInUse(value);
                break;
            case OrganizationTypeNotSupportedErrorDetails value:
                organizationTypeNotSupported(value);
                break;
            case ParentOrganizationRequiredErrorDetails value:
                parentOrganizationRequired(value);
                break;
            case RbacRoleNotFoundErrorDetails value:
                rbacRoleNotFound(value);
                break;
            case UnsupportedCharsetErrorDetails value:
                unsupportedCharset(value);
                break;
            case PluginNameTakenErrorDetails value:
                pluginNameTaken(value);
                break;
            case SkillNameTakenErrorDetails value:
                skillNameTaken(value);
                break;
            case RegistrationPendingErrorDetails value:
                registrationPending(value);
                break;
            case ScanFailedErrorDetails value:
                scanFailed(value);
                break;
            case ScanPendingErrorDetails value:
                scanPending(value);
                break;
            case BetaMcpServerNameInvalidErrorDetails value:
                betaMcpServerNameInvalid(value);
                break;
            case BetaMessages::BetaResumptionRequestChangedErrorDetails value:
                betaResumptionRequestChanged(value);
                break;
            case BetaMessages::BetaResumptionTokenInvalidErrorDetails value:
                betaResumptionTokenInvalid(value);
                break;
            case BetaMessages::BetaResumptionTokenRequiredErrorDetails value:
                betaResumptionTokenRequired(value);
                break;
            case BetaMessages::BetaResumptionTokenUnusableErrorDetails value:
                betaResumptionTokenUnusable(value);
                break;
            case BetaOrganizationMcpServersDisabledErrorDetails value:
                betaOrganizationMcpServersDisabled(value);
                break;
            case BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails value:
                betaResumptionTokenCheckUnavailable(value);
                break;
            case Environments::BetaEnvironmentCreateDisabledErrorDetails value:
                betaEnvironmentCreateDisabled(value);
                break;
            case Environments::BetaEnvironmentArchivedErrorDetails value:
                betaEnvironmentArchived(value);
                break;
            case Environments::BetaInvalidConfigTypeChangeErrorDetails value:
                betaInvalidConfigTypeChange(value);
                break;
            case Environments::BetaEnvironmentUpdateDisabledErrorDetails value:
                betaEnvironmentUpdateDisabled(value);
                break;
            case BetaHeartbeatPreconditionFailedErrorDetails value:
                betaHeartbeatPreconditionFailed(value);
                break;
            case Environments::BetaInvalidMetadataErrorDetails value:
                betaInvalidMetadata(value);
                break;
            case BetaAuthorizationCheckUnavailableErrorDetails value:
                betaAuthorizationCheckUnavailable(value);
                break;
            case BetaEligibilityListNotFoundErrorDetails value:
                betaEligibilityListNotFound(value);
                break;
            case BetaEligibilityListFileRetiredErrorDetails value:
                betaEligibilityListFileRetired(value);
                break;
            case BetaGrantRequiredErrorDetails value:
                betaGrantRequired(value);
                break;
            case BetaOrganizationNotEligibleErrorDetails value:
                betaOrganizationNotEligible(value);
                break;
            case BetaProviderNotAllowedErrorDetails value:
                betaProviderNotAllowed(value);
                break;
            case BetaUnsupportedRegionErrorDetails value:
                betaUnsupportedRegion(value);
                break;
            case BetaStorageAlreadyRegisteredErrorDetails value:
                betaStorageAlreadyRegistered(value);
                break;
            case BetaInvalidStorageArnErrorDetails value:
                betaInvalidStorageArn(value);
                break;
            case BetaExternalStorageInUseErrorDetails value:
                betaExternalStorageInUse(value);
                break;
            case BetaExternalStorageInWorkspacePolicyErrorDetails value:
                betaExternalStorageInWorkspacePolicy(value);
                break;
            case BetaStorageVerificationFailedErrorDetails value:
                betaStorageVerificationFailed(value);
                break;
            case BetaExternalKeyNotFoundErrorDetails value:
                betaExternalKeyNotFound(value);
                break;
            case BetaExternalKeyProviderMismatchErrorDetails value:
                betaExternalKeyProviderMismatch(value);
                break;
            case BetaGcpProjectNotVerifiedErrorDetails value:
                betaGcpProjectNotVerified(value);
                break;
            case BetaRegionNotSupportedErrorDetails value:
                betaRegionNotSupported(value);
                break;
            case BetaStorageNotApprovedErrorDetails value:
                betaStorageNotApproved(value);
                break;
            case BetaGcpProjectControlledByAnotherOrganizationErrorDetails value:
                betaGcpProjectControlledByAnotherOrganization(value);
                break;
            case BetaStorageInUseErrorDetails value:
                betaStorageInUse(value);
                break;
            case BetaCannotSignOutPrimaryOwnerErrorDetails value:
                betaCannotSignOutPrimaryOwner(value);
                break;
            case BetaCannotSignOutSelfErrorDetails value:
                betaCannotSignOutSelf(value);
                break;
            case BetaOrganizationNotEnrolledInBetaErrorDetails value:
                betaOrganizationNotEnrolledInBeta(value);
                break;
            case BetaCannotSignOutManagedMemberErrorDetails value:
                betaCannotSignOutManagedMember(value);
                break;
            case BetaCannotSignOutMembershipAdminErrorDetails value:
                betaCannotSignOutMembershipAdmin(value);
                break;
            case BetaCannotSignOutOwnerErrorDetails value:
                betaCannotSignOutOwner(value);
                break;
            case BetaCannotSignOutPrivilegedMemberErrorDetails value:
                betaCannotSignOutPrivilegedMember(value);
                break;
            case BetaApprovalRequiredErrorDetails value:
                betaApprovalRequired(value);
                break;
            case BetaExternalStorageNotAvailableErrorDetails value:
                betaExternalStorageNotAvailable(value);
                break;
            case BetaHumanReviewNotAvailableErrorDetails value:
                betaHumanReviewNotAvailable(value);
                break;
            case Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails value:
                betaHumanReviewOnWithExternalStorage(value);
                break;
            case BetaStorageCapacityReachedErrorDetails value:
                betaStorageCapacityReached(value);
                break;
            case BetaStorageNotAttachableErrorDetails value:
                betaStorageNotAttachable(value);
                break;
            case Workspaces::BetaTranscriptsStorageRequiredErrorDetails value:
                betaTranscriptsStorageRequired(value);
                break;
            case BetaStorageAttachLimitReachedErrorDetails value:
                betaStorageAttachLimitReached(value);
                break;
            case BetaStorageProfileStillRequiredErrorDetails value:
                betaStorageProfileStillRequired(value);
                break;
            case BetaStorageChangedConcurrentlyErrorDetails value:
                betaStorageChangedConcurrently(value);
                break;
            case Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails value:
                betaWorkspaceChangedConcurrently(value);
                break;
            case BetaIPNotInAllowedRangeErrorDetails value:
                betaIPNotInAllowedRange(value);
                break;
            case BetaIPAllowlistCannotRemoveLastRangeErrorDetails value:
                betaIPAllowlistCannotRemoveLastRange(value);
                break;
            case BetaIPAllowlistDuplicateRangeErrorDetails value:
                betaIPAllowlistDuplicateRange(value);
                break;
            case BetaIPAllowlistRangeTooBroadErrorDetails value:
                betaIPAllowlistRangeTooBroad(value);
                break;
            case BetaIPAllowlistTooManyChangesErrorDetails value:
                betaIPAllowlistTooManyChanges(value);
                break;
            case BetaIPAllowlistTooManyRangesErrorDetails value:
                betaIPAllowlistTooManyRanges(value);
                break;
            case BetaIPAllowlistWouldLockOutErrorDetails value:
                betaIPAllowlistWouldLockOut(value);
                break;
            case BetaIPAllowlistChangesDisabledErrorDetails value:
                betaIPAllowlistChangesDisabled(value);
                break;
            case BetaIPAllowlistBusyErrorDetails value:
                betaIPAllowlistBusy(value);
                break;
            case BetaIPAllowlistVersionMismatchErrorDetails value:
                betaIPAllowlistVersionMismatch(value);
                break;
            case BetaReportPageTooLargeErrorDetails value:
                betaReportPageTooLarge(value);
                break;
            case BetaTooManyReportGroupsErrorDetails value:
                betaTooManyReportGroups(value);
                break;
            case BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails value:
                betaSpendLimitsAdminApiWritesNotEnabled(value);
                break;
            case BetaTooManyConnectorsErrorDetails value:
                betaTooManyConnectors(value);
                break;
            case BetaTooManyConnectorRequestsErrorDetails value:
                betaTooManyConnectorRequests(value);
                break;
            case BetaConnectorPreviouslyRemovedErrorDetails value:
                betaConnectorPreviouslyRemoved(value);
                break;
            case BetaConnectorRequestDeniedErrorDetails value:
                betaConnectorRequestDenied(value);
                break;
            case BetaConnectorRequiresSetupErrorDetails value:
                betaConnectorRequiresSetup(value);
                break;
            case BetaConnectorUnavailableErrorDetails value:
                betaConnectorUnavailable(value);
                break;
            case BetaLegalAttestationRequiredErrorDetails value:
                betaLegalAttestationRequired(value);
                break;
            case BetaBlockNotRemovedErrorDetails value:
                betaBlockNotRemoved(value);
                break;
            case BetaConnectorRequestApprovedErrorDetails value:
                betaConnectorRequestApproved(value);
                break;
            case BetaBlockNotRecordedErrorDetails value:
                betaBlockNotRecorded(value);
                break;
            case BetaTagKeyNotListErrorDetails value:
                betaTagKeyNotList(value);
                break;
            case BetaInvalidTagValueErrorDetails value:
                betaInvalidTagValue(value);
                break;
            case BetaTagKeyArchivedErrorDetails value:
                betaTagKeyArchived(value);
                break;
            case BetaTooManyListedTagValuesErrorDetails value:
                betaTooManyListedTagValues(value);
                break;
            case BetaTagValueArchivedErrorDetails value:
                betaTagValueArchived(value);
                break;
            case BetaTagValueNotOnListErrorDetails value:
                betaTagValueNotOnList(value);
                break;
            case BetaTooManyUnlistedTagValuesErrorDetails value:
                betaTooManyUnlistedTagValues(value);
                break;
            case BetaUnknownTagKeyErrorDetails value:
                betaUnknownTagKey(value);
                break;
            case BetaRequestBodyTimeoutErrorDetails value:
                betaRequestBodyTimeout(value);
                break;
            case BetaSettingsDocumentLimitExceededErrorDetails value:
                betaSettingsDocumentLimitExceeded(value);
                break;
            case BetaSettingsHistoryLimitExceededErrorDetails value:
                betaSettingsHistoryLimitExceeded(value);
                break;
            case BetaCmekFeatureUnsupportedErrorDetails value:
                betaCmekFeatureUnsupported(value);
                break;
            case BetaRbacGroupManagedSettingsNotFoundErrorDetails value:
                betaRbacGroupManagedSettingsNotFound(value);
                break;
            case BetaRbacGroupOrderLimitExceededErrorDetails value:
                betaRbacGroupOrderLimitExceeded(value);
                break;
            case BetaRbacGroupNotFoundErrorDetails value:
                betaRbacGroupNotFound(value);
                break;
            case BetaSlackChannelSetUpSettingsRefusedErrorDetails value:
                betaSlackChannelSetUpSettingsRefused(value);
                break;
            case BetaApiKeyScopeMissingErrorDetails value:
                betaApiKeyScopeMissing(value);
                break;
            case BetaClaudeTagWritesNotEnabledErrorDetails value:
                betaClaudeTagWritesNotEnabled(value);
                break;
            case BetaComplianceConfigurationRestrictedErrorDetails value:
                betaComplianceConfigurationRestricted(value);
                break;
            case BetaOrganizationLevelScopedApiKeyRequiredErrorDetails value:
                betaOrganizationLevelScopedApiKeyRequired(value);
                break;
            case Environments::BetaEnvironmentNotFoundErrorDetails value:
                betaEnvironmentNotFound(value);
                break;
            case BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails value:
                betaSlackChannelSetUpEnvironmentNotFound(value);
                break;
            case BetaSlackChannelSetUpSettingsConflictErrorDetails value:
                betaSlackChannelSetUpSettingsConflict(value);
                break;
            case BetaBundleLimitExceededErrorDetails value:
                betaBundleLimitExceeded(value);
                break;
            case BetaCmekNotRuledOutErrorDetails value:
                betaCmekNotRuledOut(value);
                break;
            case BetaCmekOperationUnsupportedErrorDetails value:
                betaCmekOperationUnsupported(value);
                break;
            case BetaRemoteSessionsNotEnabledErrorDetails value:
                betaRemoteSessionsNotEnabled(value);
                break;
            case BetaBundleAttachmentNotSupportedErrorDetails value:
                betaBundleAttachmentNotSupported(value);
                break;
            case BetaBundleOnCallErrorDetails value:
                betaBundleOnCall(value);
                break;
            case BetaPluginLimitExceededErrorDetails value:
                betaPluginLimitExceeded(value);
                break;
            case BetaPluginNotAvailableErrorDetails value:
                betaPluginNotAvailable(value);
                break;
            case BetaRepositoryLimitExceededErrorDetails value:
                betaRepositoryLimitExceeded(value);
                break;
            case BetaRepositoryNotAvailableErrorDetails value:
                betaRepositoryNotAvailable(value);
                break;
            case BetaRepositoryReadOnlyErrorDetails value:
                betaRepositoryReadOnly(value);
                break;
            case BetaRepositoryRenamedErrorDetails value:
                betaRepositoryRenamed(value);
                break;
            case BetaRepositoryWritableErrorDetails value:
                betaRepositoryWritable(value);
                break;
            case BetaCredentialAuthRequiredErrorDetails value:
                betaCredentialAuthRequired(value);
                break;
            case BetaCredentialHostNotAllowedErrorDetails value:
                betaCredentialHostNotAllowed(value);
                break;
            case BetaCredentialHostRestrictedErrorDetails value:
                betaCredentialHostRestricted(value);
                break;
            case BetaCredentialLimitExceededErrorDetails value:
                betaCredentialLimitExceeded(value);
                break;
            case BetaCredentialAlreadyExistsErrorDetails value:
                betaCredentialAlreadyExists(value);
                break;
            case BetaCredentialHostInUseErrorDetails value:
                betaCredentialHostInUse(value);
                break;
            case BetaCredentialReadOnlyErrorDetails value:
                betaCredentialReadOnly(value);
                break;
            case BetaClaudeTagCredentialsNotEnabledErrorDetails value:
                betaClaudeTagCredentialsNotEnabled(value);
                break;
            case BetaDomainLimitExceededErrorDetails value:
                betaDomainLimitExceeded(value);
                break;
            case BetaDomainAlreadyExistsErrorDetails value:
                betaDomainAlreadyExists(value);
                break;
            case BetaDomainReadOnlyErrorDetails value:
                betaDomainReadOnly(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of ErrorDetails"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (Messages::AvailableToolsLimitExceededErrorDetails value) =&gt; {...},
    ///     (ClaudeCodeKeyCreatorNotMemberErrorDetails value) =&gt; {...},
    ///     (ClaudeCodeVersionTooOldErrorDetails value) =&gt; {...},
    ///     (CmekKeyDisabledErrorDetails value) =&gt; {...},
    ///     (CmekKeyNetworkBlockedErrorDetails value) =&gt; {...},
    ///     (CmekNotApprovedErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionBlockAmbiguousErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionBlockMisplacedErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionContentMismatchErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionIncompleteTurnErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionNothingToSummarizeErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionSignatureInvalidErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionTooManyToolReferencesErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionToolChangesMismatchErrorDetails value) =&gt; {...},
    ///     (Messages::ImageDimensionsTooLargeErrorDetails value) =&gt; {...},
    ///     (InferenceGeoRequiredErrorDetails value) =&gt; {...},
    ///     (Messages::MediaDownloadFailedErrorDetails value) =&gt; {...},
    ///     (Messages::MediaProcessingFailedErrorDetails value) =&gt; {...},
    ///     (OrganizationOnHoldErrorDetails value) =&gt; {...},
    ///     (OrganizationUrlFetchDisabledErrorDetails value) =&gt; {...},
    ///     (RequestBodyEncodingInvalidErrorDetails value) =&gt; {...},
    ///     (RequestBodyEncodingUnsupportedErrorDetails value) =&gt; {...},
    ///     (RequestJsonValuesLimitExceededErrorDetails value) =&gt; {...},
    ///     (Messages::ThreadAlreadyContinuedErrorDetails value) =&gt; {...},
    ///     (Messages::ThreadContinueInFlightErrorDetails value) =&gt; {...},
    ///     (Messages::ThreadFingerprintMismatchErrorDetails value) =&gt; {...},
    ///     (Messages::ThreadUnsupportedRequestErrorDetails value) =&gt; {...},
    ///     (Messages::ToolNameConflictErrorDetails value) =&gt; {...},
    ///     (Messages::ToolReferenceUnresolvedErrorDetails value) =&gt; {...},
    ///     (UserProfileRequiredErrorDetails value) =&gt; {...},
    ///     (LinkedOrganizationBillingUnavailableErrorDetails value) =&gt; {...},
    ///     (LinkedOrganizationSpendLimitReachedErrorDetails value) =&gt; {...},
    ///     (LinkedBillingRequiredErrorDetails value) =&gt; {...},
    ///     (OrganizationMediaUrlsDisabledErrorDetails value) =&gt; {...},
    ///     (UserProfileBillingNotAuthorizedErrorDetails value) =&gt; {...},
    ///     (UserProfileNotBillableErrorDetails value) =&gt; {...},
    ///     (Messages::ThreadNotFoundErrorDetails value) =&gt; {...},
    ///     (Skills::SkillReadBlockedUndecryptableErrorDetails value) =&gt; {...},
    ///     (RequestBodyTooLargeAfterDecodingErrorDetails value) =&gt; {...},
    ///     (ContractSpendLimitReachedErrorDetails value) =&gt; {...},
    ///     (EnforcedSpendLimitReachedErrorDetails value) =&gt; {...},
    ///     (RampLimitExceededErrorDetails value) =&gt; {...},
    ///     (Messages::SchemaCompilationRateLimitExceededErrorDetails value) =&gt; {...},
    ///     (CmekKeyUnreachableErrorDetails value) =&gt; {...},
    ///     (StorageNotReadyErrorDetails value) =&gt; {...},
    ///     (Messages::CompactionUnavailableErrorDetails value) =&gt; {...},
    ///     (Messages::DocumentTextLimitExceededErrorDetails value) =&gt; {...},
    ///     (WorkspaceHumanReviewDisabledErrorDetails value) =&gt; {...},
    ///     (Files::StorageQuotaExceededErrorDetails value) =&gt; {...},
    ///     (Files::FileNotDownloadableErrorDetails value) =&gt; {...},
    ///     (Files::FileExpiredErrorDetails value) =&gt; {...},
    ///     (CmekContextUnavailableErrorDetails value) =&gt; {...},
    ///     (ApiKeys::OrgApiKeyLimitExceededErrorDetails value) =&gt; {...},
    ///     (ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails value) =&gt; {...},
    ///     (ApiKeyRequesterUnconfirmedErrorDetails value) =&gt; {...},
    ///     (SandboxEgressRestrictedErrorDetails value) =&gt; {...},
    ///     (UserProfileNotFoundErrorDetails value) =&gt; {...},
    ///     (ExternalKeyInWorkspacePolicyErrorDetails value) =&gt; {...},
    ///     (AlreadyMemberErrorDetails value) =&gt; {...},
    ///     (CannotInviteEmailsWithUnverifiedDomainsErrorDetails value) =&gt; {...},
    ///     (EmailDomainNotAllowedErrorDetails value) =&gt; {...},
    ///     (InviteAlreadyExistsErrorDetails value) =&gt; {...},
    ///     (OrgMemberLimitExceededErrorDetails value) =&gt; {...},
    ///     (RbacGroupGrantsOwnerAccessErrorDetails value) =&gt; {...},
    ///     (RbacGroupOwnerAccessUnconfirmedErrorDetails value) =&gt; {...},
    ///     (CannotRemoveLastMemberErrorDetails value) =&gt; {...},
    ///     (ConcurrentMembershipChangeErrorDetails value) =&gt; {...},
    ///     (ExternalKeyValidationFailedErrorDetails value) =&gt; {...},
    ///     (ExternalKeyValidationTimedOutErrorDetails value) =&gt; {...},
    ///     (KeyProfileMismatchErrorDetails value) =&gt; {...},
    ///     (WorkspacePolicyViolationErrorDetails value) =&gt; {...},
    ///     (ExternalKeyChangedErrorDetails value) =&gt; {...},
    ///     (WorkspaceCreatedIncompleteErrorDetails value) =&gt; {...},
    ///     (BaaConfirmationRequiredErrorDetails value) =&gt; {...},
    ///     (StorageProfileMismatchErrorDetails value) =&gt; {...},
    ///     (UserProfileClearedErrorDetails value) =&gt; {...},
    ///     (ChangeOutcomeUnknownErrorDetails value) =&gt; {...},
    ///     (StorageAttachedDuringArchiveErrorDetails value) =&gt; {...},
    ///     (WorkspaceMemberLimitExceededErrorDetails value) =&gt; {...},
    ///     (ComplianceApiInUseErrorDetails value) =&gt; {...},
    ///     (OrganizationTypeNotSupportedErrorDetails value) =&gt; {...},
    ///     (ParentOrganizationRequiredErrorDetails value) =&gt; {...},
    ///     (RbacRoleNotFoundErrorDetails value) =&gt; {...},
    ///     (UnsupportedCharsetErrorDetails value) =&gt; {...},
    ///     (PluginNameTakenErrorDetails value) =&gt; {...},
    ///     (SkillNameTakenErrorDetails value) =&gt; {...},
    ///     (RegistrationPendingErrorDetails value) =&gt; {...},
    ///     (ScanFailedErrorDetails value) =&gt; {...},
    ///     (ScanPendingErrorDetails value) =&gt; {...},
    ///     (BetaMcpServerNameInvalidErrorDetails value) =&gt; {...},
    ///     (BetaMessages::BetaResumptionRequestChangedErrorDetails value) =&gt; {...},
    ///     (BetaMessages::BetaResumptionTokenInvalidErrorDetails value) =&gt; {...},
    ///     (BetaMessages::BetaResumptionTokenRequiredErrorDetails value) =&gt; {...},
    ///     (BetaMessages::BetaResumptionTokenUnusableErrorDetails value) =&gt; {...},
    ///     (BetaOrganizationMcpServersDisabledErrorDetails value) =&gt; {...},
    ///     (BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails value) =&gt; {...},
    ///     (Environments::BetaEnvironmentCreateDisabledErrorDetails value) =&gt; {...},
    ///     (Environments::BetaEnvironmentArchivedErrorDetails value) =&gt; {...},
    ///     (Environments::BetaInvalidConfigTypeChangeErrorDetails value) =&gt; {...},
    ///     (Environments::BetaEnvironmentUpdateDisabledErrorDetails value) =&gt; {...},
    ///     (BetaHeartbeatPreconditionFailedErrorDetails value) =&gt; {...},
    ///     (Environments::BetaInvalidMetadataErrorDetails value) =&gt; {...},
    ///     (BetaAuthorizationCheckUnavailableErrorDetails value) =&gt; {...},
    ///     (BetaEligibilityListNotFoundErrorDetails value) =&gt; {...},
    ///     (BetaEligibilityListFileRetiredErrorDetails value) =&gt; {...},
    ///     (BetaGrantRequiredErrorDetails value) =&gt; {...},
    ///     (BetaOrganizationNotEligibleErrorDetails value) =&gt; {...},
    ///     (BetaProviderNotAllowedErrorDetails value) =&gt; {...},
    ///     (BetaUnsupportedRegionErrorDetails value) =&gt; {...},
    ///     (BetaStorageAlreadyRegisteredErrorDetails value) =&gt; {...},
    ///     (BetaInvalidStorageArnErrorDetails value) =&gt; {...},
    ///     (BetaExternalStorageInUseErrorDetails value) =&gt; {...},
    ///     (BetaExternalStorageInWorkspacePolicyErrorDetails value) =&gt; {...},
    ///     (BetaStorageVerificationFailedErrorDetails value) =&gt; {...},
    ///     (BetaExternalKeyNotFoundErrorDetails value) =&gt; {...},
    ///     (BetaExternalKeyProviderMismatchErrorDetails value) =&gt; {...},
    ///     (BetaGcpProjectNotVerifiedErrorDetails value) =&gt; {...},
    ///     (BetaRegionNotSupportedErrorDetails value) =&gt; {...},
    ///     (BetaStorageNotApprovedErrorDetails value) =&gt; {...},
    ///     (BetaGcpProjectControlledByAnotherOrganizationErrorDetails value) =&gt; {...},
    ///     (BetaStorageInUseErrorDetails value) =&gt; {...},
    ///     (BetaCannotSignOutPrimaryOwnerErrorDetails value) =&gt; {...},
    ///     (BetaCannotSignOutSelfErrorDetails value) =&gt; {...},
    ///     (BetaOrganizationNotEnrolledInBetaErrorDetails value) =&gt; {...},
    ///     (BetaCannotSignOutManagedMemberErrorDetails value) =&gt; {...},
    ///     (BetaCannotSignOutMembershipAdminErrorDetails value) =&gt; {...},
    ///     (BetaCannotSignOutOwnerErrorDetails value) =&gt; {...},
    ///     (BetaCannotSignOutPrivilegedMemberErrorDetails value) =&gt; {...},
    ///     (BetaApprovalRequiredErrorDetails value) =&gt; {...},
    ///     (BetaExternalStorageNotAvailableErrorDetails value) =&gt; {...},
    ///     (BetaHumanReviewNotAvailableErrorDetails value) =&gt; {...},
    ///     (Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails value) =&gt; {...},
    ///     (BetaStorageCapacityReachedErrorDetails value) =&gt; {...},
    ///     (BetaStorageNotAttachableErrorDetails value) =&gt; {...},
    ///     (Workspaces::BetaTranscriptsStorageRequiredErrorDetails value) =&gt; {...},
    ///     (BetaStorageAttachLimitReachedErrorDetails value) =&gt; {...},
    ///     (BetaStorageProfileStillRequiredErrorDetails value) =&gt; {...},
    ///     (BetaStorageChangedConcurrentlyErrorDetails value) =&gt; {...},
    ///     (Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails value) =&gt; {...},
    ///     (BetaIPNotInAllowedRangeErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistCannotRemoveLastRangeErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistDuplicateRangeErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistRangeTooBroadErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistTooManyChangesErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistTooManyRangesErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistWouldLockOutErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistChangesDisabledErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistBusyErrorDetails value) =&gt; {...},
    ///     (BetaIPAllowlistVersionMismatchErrorDetails value) =&gt; {...},
    ///     (BetaReportPageTooLargeErrorDetails value) =&gt; {...},
    ///     (BetaTooManyReportGroupsErrorDetails value) =&gt; {...},
    ///     (BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails value) =&gt; {...},
    ///     (BetaTooManyConnectorsErrorDetails value) =&gt; {...},
    ///     (BetaTooManyConnectorRequestsErrorDetails value) =&gt; {...},
    ///     (BetaConnectorPreviouslyRemovedErrorDetails value) =&gt; {...},
    ///     (BetaConnectorRequestDeniedErrorDetails value) =&gt; {...},
    ///     (BetaConnectorRequiresSetupErrorDetails value) =&gt; {...},
    ///     (BetaConnectorUnavailableErrorDetails value) =&gt; {...},
    ///     (BetaLegalAttestationRequiredErrorDetails value) =&gt; {...},
    ///     (BetaBlockNotRemovedErrorDetails value) =&gt; {...},
    ///     (BetaConnectorRequestApprovedErrorDetails value) =&gt; {...},
    ///     (BetaBlockNotRecordedErrorDetails value) =&gt; {...},
    ///     (BetaTagKeyNotListErrorDetails value) =&gt; {...},
    ///     (BetaInvalidTagValueErrorDetails value) =&gt; {...},
    ///     (BetaTagKeyArchivedErrorDetails value) =&gt; {...},
    ///     (BetaTooManyListedTagValuesErrorDetails value) =&gt; {...},
    ///     (BetaTagValueArchivedErrorDetails value) =&gt; {...},
    ///     (BetaTagValueNotOnListErrorDetails value) =&gt; {...},
    ///     (BetaTooManyUnlistedTagValuesErrorDetails value) =&gt; {...},
    ///     (BetaUnknownTagKeyErrorDetails value) =&gt; {...},
    ///     (BetaRequestBodyTimeoutErrorDetails value) =&gt; {...},
    ///     (BetaSettingsDocumentLimitExceededErrorDetails value) =&gt; {...},
    ///     (BetaSettingsHistoryLimitExceededErrorDetails value) =&gt; {...},
    ///     (BetaCmekFeatureUnsupportedErrorDetails value) =&gt; {...},
    ///     (BetaRbacGroupManagedSettingsNotFoundErrorDetails value) =&gt; {...},
    ///     (BetaRbacGroupOrderLimitExceededErrorDetails value) =&gt; {...},
    ///     (BetaRbacGroupNotFoundErrorDetails value) =&gt; {...},
    ///     (BetaSlackChannelSetUpSettingsRefusedErrorDetails value) =&gt; {...},
    ///     (BetaApiKeyScopeMissingErrorDetails value) =&gt; {...},
    ///     (BetaClaudeTagWritesNotEnabledErrorDetails value) =&gt; {...},
    ///     (BetaComplianceConfigurationRestrictedErrorDetails value) =&gt; {...},
    ///     (BetaOrganizationLevelScopedApiKeyRequiredErrorDetails value) =&gt; {...},
    ///     (Environments::BetaEnvironmentNotFoundErrorDetails value) =&gt; {...},
    ///     (BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails value) =&gt; {...},
    ///     (BetaSlackChannelSetUpSettingsConflictErrorDetails value) =&gt; {...},
    ///     (BetaBundleLimitExceededErrorDetails value) =&gt; {...},
    ///     (BetaCmekNotRuledOutErrorDetails value) =&gt; {...},
    ///     (BetaCmekOperationUnsupportedErrorDetails value) =&gt; {...},
    ///     (BetaRemoteSessionsNotEnabledErrorDetails value) =&gt; {...},
    ///     (BetaBundleAttachmentNotSupportedErrorDetails value) =&gt; {...},
    ///     (BetaBundleOnCallErrorDetails value) =&gt; {...},
    ///     (BetaPluginLimitExceededErrorDetails value) =&gt; {...},
    ///     (BetaPluginNotAvailableErrorDetails value) =&gt; {...},
    ///     (BetaRepositoryLimitExceededErrorDetails value) =&gt; {...},
    ///     (BetaRepositoryNotAvailableErrorDetails value) =&gt; {...},
    ///     (BetaRepositoryReadOnlyErrorDetails value) =&gt; {...},
    ///     (BetaRepositoryRenamedErrorDetails value) =&gt; {...},
    ///     (BetaRepositoryWritableErrorDetails value) =&gt; {...},
    ///     (BetaCredentialAuthRequiredErrorDetails value) =&gt; {...},
    ///     (BetaCredentialHostNotAllowedErrorDetails value) =&gt; {...},
    ///     (BetaCredentialHostRestrictedErrorDetails value) =&gt; {...},
    ///     (BetaCredentialLimitExceededErrorDetails value) =&gt; {...},
    ///     (BetaCredentialAlreadyExistsErrorDetails value) =&gt; {...},
    ///     (BetaCredentialHostInUseErrorDetails value) =&gt; {...},
    ///     (BetaCredentialReadOnlyErrorDetails value) =&gt; {...},
    ///     (BetaClaudeTagCredentialsNotEnabledErrorDetails value) =&gt; {...},
    ///     (BetaDomainLimitExceededErrorDetails value) =&gt; {...},
    ///     (BetaDomainAlreadyExistsErrorDetails value) =&gt; {...},
    ///     (BetaDomainReadOnlyErrorDetails value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<Messages::AvailableToolsLimitExceededErrorDetails, T> availableToolsLimitExceeded,
        Func<ClaudeCodeKeyCreatorNotMemberErrorDetails, T> claudeCodeKeyCreatorNotMember,
        Func<ClaudeCodeVersionTooOldErrorDetails, T> claudeCodeVersionTooOld,
        Func<CmekKeyDisabledErrorDetails, T> cmekKeyDisabled,
        Func<CmekKeyNetworkBlockedErrorDetails, T> cmekKeyNetworkBlocked,
        Func<CmekNotApprovedErrorDetails, T> cmekNotApproved,
        Func<Messages::CompactionBlockAmbiguousErrorDetails, T> compactionBlockAmbiguous,
        Func<Messages::CompactionBlockMisplacedErrorDetails, T> compactionBlockMisplaced,
        Func<Messages::CompactionContentMismatchErrorDetails, T> compactionContentMismatch,
        Func<Messages::CompactionIncompleteTurnErrorDetails, T> compactionIncompleteTurn,
        Func<Messages::CompactionNothingToSummarizeErrorDetails, T> compactionNothingToSummarize,
        Func<Messages::CompactionSignatureInvalidErrorDetails, T> compactionSignatureInvalid,
        Func<
            Messages::CompactionTooManyToolReferencesErrorDetails,
            T
        > compactionTooManyToolReferences,
        Func<Messages::CompactionToolChangesMismatchErrorDetails, T> compactionToolChangesMismatch,
        Func<Messages::ImageDimensionsTooLargeErrorDetails, T> imageDimensionsTooLarge,
        Func<InferenceGeoRequiredErrorDetails, T> inferenceGeoRequired,
        Func<Messages::MediaDownloadFailedErrorDetails, T> mediaDownloadFailed,
        Func<Messages::MediaProcessingFailedErrorDetails, T> mediaProcessingFailed,
        Func<OrganizationOnHoldErrorDetails, T> organizationOnHold,
        Func<OrganizationUrlFetchDisabledErrorDetails, T> organizationUrlFetchDisabled,
        Func<RequestBodyEncodingInvalidErrorDetails, T> requestBodyEncodingInvalid,
        Func<RequestBodyEncodingUnsupportedErrorDetails, T> requestBodyEncodingUnsupported,
        Func<RequestJsonValuesLimitExceededErrorDetails, T> requestJsonValuesLimitExceeded,
        Func<Messages::ThreadAlreadyContinuedErrorDetails, T> threadAlreadyContinued,
        Func<Messages::ThreadContinueInFlightErrorDetails, T> threadContinueInFlight,
        Func<Messages::ThreadFingerprintMismatchErrorDetails, T> threadFingerprintMismatch,
        Func<Messages::ThreadUnsupportedRequestErrorDetails, T> threadUnsupportedRequest,
        Func<Messages::ToolNameConflictErrorDetails, T> toolNameConflict,
        Func<Messages::ToolReferenceUnresolvedErrorDetails, T> toolReferenceUnresolved,
        Func<UserProfileRequiredErrorDetails, T> userProfileRequired,
        Func<
            LinkedOrganizationBillingUnavailableErrorDetails,
            T
        > linkedOrganizationBillingUnavailable,
        Func<
            LinkedOrganizationSpendLimitReachedErrorDetails,
            T
        > linkedOrganizationSpendLimitReached,
        Func<LinkedBillingRequiredErrorDetails, T> linkedBillingRequired,
        Func<OrganizationMediaUrlsDisabledErrorDetails, T> organizationMediaUrlsDisabled,
        Func<UserProfileBillingNotAuthorizedErrorDetails, T> userProfileBillingNotAuthorized,
        Func<UserProfileNotBillableErrorDetails, T> userProfileNotBillable,
        Func<Messages::ThreadNotFoundErrorDetails, T> threadNotFound,
        Func<Skills::SkillReadBlockedUndecryptableErrorDetails, T> skillReadBlockedUndecryptable,
        Func<RequestBodyTooLargeAfterDecodingErrorDetails, T> requestBodyTooLargeAfterDecoding,
        Func<ContractSpendLimitReachedErrorDetails, T> contractSpendLimitReached,
        Func<EnforcedSpendLimitReachedErrorDetails, T> enforcedSpendLimitReached,
        Func<RampLimitExceededErrorDetails, T> rampLimitExceeded,
        Func<
            Messages::SchemaCompilationRateLimitExceededErrorDetails,
            T
        > schemaCompilationRateLimitExceeded,
        Func<CmekKeyUnreachableErrorDetails, T> cmekKeyUnreachable,
        Func<StorageNotReadyErrorDetails, T> storageNotReady,
        Func<Messages::CompactionUnavailableErrorDetails, T> compactionUnavailable,
        Func<Messages::DocumentTextLimitExceededErrorDetails, T> documentTextLimitExceeded,
        Func<WorkspaceHumanReviewDisabledErrorDetails, T> workspaceHumanReviewDisabled,
        Func<Files::StorageQuotaExceededErrorDetails, T> storageQuotaExceeded,
        Func<Files::FileNotDownloadableErrorDetails, T> fileNotDownloadable,
        Func<Files::FileExpiredErrorDetails, T> fileExpired,
        Func<CmekContextUnavailableErrorDetails, T> cmekContextUnavailable,
        Func<ApiKeys::OrgApiKeyLimitExceededErrorDetails, T> orgApiKeyLimitExceeded,
        Func<ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails, T> workspaceApiKeyLimitExceeded,
        Func<ApiKeyRequesterUnconfirmedErrorDetails, T> apiKeyRequesterUnconfirmed,
        Func<SandboxEgressRestrictedErrorDetails, T> sandboxEgressRestricted,
        Func<UserProfileNotFoundErrorDetails, T> userProfileNotFound,
        Func<ExternalKeyInWorkspacePolicyErrorDetails, T> externalKeyInWorkspacePolicy,
        Func<AlreadyMemberErrorDetails, T> alreadyMember,
        Func<
            CannotInviteEmailsWithUnverifiedDomainsErrorDetails,
            T
        > cannotInviteEmailsWithUnverifiedDomains,
        Func<EmailDomainNotAllowedErrorDetails, T> emailDomainNotAllowed,
        Func<InviteAlreadyExistsErrorDetails, T> inviteAlreadyExists,
        Func<OrgMemberLimitExceededErrorDetails, T> orgMemberLimitExceeded,
        Func<RbacGroupGrantsOwnerAccessErrorDetails, T> rbacGroupGrantsOwnerAccess,
        Func<RbacGroupOwnerAccessUnconfirmedErrorDetails, T> rbacGroupOwnerAccessUnconfirmed,
        Func<CannotRemoveLastMemberErrorDetails, T> cannotRemoveLastMember,
        Func<ConcurrentMembershipChangeErrorDetails, T> concurrentMembershipChange,
        Func<ExternalKeyValidationFailedErrorDetails, T> externalKeyValidationFailed,
        Func<ExternalKeyValidationTimedOutErrorDetails, T> externalKeyValidationTimedOut,
        Func<KeyProfileMismatchErrorDetails, T> keyProfileMismatch,
        Func<WorkspacePolicyViolationErrorDetails, T> workspacePolicyViolation,
        Func<ExternalKeyChangedErrorDetails, T> externalKeyChanged,
        Func<WorkspaceCreatedIncompleteErrorDetails, T> workspaceCreatedIncomplete,
        Func<BaaConfirmationRequiredErrorDetails, T> baaConfirmationRequired,
        Func<StorageProfileMismatchErrorDetails, T> storageProfileMismatch,
        Func<UserProfileClearedErrorDetails, T> userProfileCleared,
        Func<ChangeOutcomeUnknownErrorDetails, T> changeOutcomeUnknown,
        Func<StorageAttachedDuringArchiveErrorDetails, T> storageAttachedDuringArchive,
        Func<WorkspaceMemberLimitExceededErrorDetails, T> workspaceMemberLimitExceeded,
        Func<ComplianceApiInUseErrorDetails, T> complianceApiInUse,
        Func<OrganizationTypeNotSupportedErrorDetails, T> organizationTypeNotSupported,
        Func<ParentOrganizationRequiredErrorDetails, T> parentOrganizationRequired,
        Func<RbacRoleNotFoundErrorDetails, T> rbacRoleNotFound,
        Func<UnsupportedCharsetErrorDetails, T> unsupportedCharset,
        Func<PluginNameTakenErrorDetails, T> pluginNameTaken,
        Func<SkillNameTakenErrorDetails, T> skillNameTaken,
        Func<RegistrationPendingErrorDetails, T> registrationPending,
        Func<ScanFailedErrorDetails, T> scanFailed,
        Func<ScanPendingErrorDetails, T> scanPending,
        Func<BetaMcpServerNameInvalidErrorDetails, T> betaMcpServerNameInvalid,
        Func<
            BetaMessages::BetaResumptionRequestChangedErrorDetails,
            T
        > betaResumptionRequestChanged,
        Func<BetaMessages::BetaResumptionTokenInvalidErrorDetails, T> betaResumptionTokenInvalid,
        Func<BetaMessages::BetaResumptionTokenRequiredErrorDetails, T> betaResumptionTokenRequired,
        Func<BetaMessages::BetaResumptionTokenUnusableErrorDetails, T> betaResumptionTokenUnusable,
        Func<BetaOrganizationMcpServersDisabledErrorDetails, T> betaOrganizationMcpServersDisabled,
        Func<
            BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails,
            T
        > betaResumptionTokenCheckUnavailable,
        Func<
            Environments::BetaEnvironmentCreateDisabledErrorDetails,
            T
        > betaEnvironmentCreateDisabled,
        Func<Environments::BetaEnvironmentArchivedErrorDetails, T> betaEnvironmentArchived,
        Func<Environments::BetaInvalidConfigTypeChangeErrorDetails, T> betaInvalidConfigTypeChange,
        Func<
            Environments::BetaEnvironmentUpdateDisabledErrorDetails,
            T
        > betaEnvironmentUpdateDisabled,
        Func<BetaHeartbeatPreconditionFailedErrorDetails, T> betaHeartbeatPreconditionFailed,
        Func<Environments::BetaInvalidMetadataErrorDetails, T> betaInvalidMetadata,
        Func<BetaAuthorizationCheckUnavailableErrorDetails, T> betaAuthorizationCheckUnavailable,
        Func<BetaEligibilityListNotFoundErrorDetails, T> betaEligibilityListNotFound,
        Func<BetaEligibilityListFileRetiredErrorDetails, T> betaEligibilityListFileRetired,
        Func<BetaGrantRequiredErrorDetails, T> betaGrantRequired,
        Func<BetaOrganizationNotEligibleErrorDetails, T> betaOrganizationNotEligible,
        Func<BetaProviderNotAllowedErrorDetails, T> betaProviderNotAllowed,
        Func<BetaUnsupportedRegionErrorDetails, T> betaUnsupportedRegion,
        Func<BetaStorageAlreadyRegisteredErrorDetails, T> betaStorageAlreadyRegistered,
        Func<BetaInvalidStorageArnErrorDetails, T> betaInvalidStorageArn,
        Func<BetaExternalStorageInUseErrorDetails, T> betaExternalStorageInUse,
        Func<
            BetaExternalStorageInWorkspacePolicyErrorDetails,
            T
        > betaExternalStorageInWorkspacePolicy,
        Func<BetaStorageVerificationFailedErrorDetails, T> betaStorageVerificationFailed,
        Func<BetaExternalKeyNotFoundErrorDetails, T> betaExternalKeyNotFound,
        Func<BetaExternalKeyProviderMismatchErrorDetails, T> betaExternalKeyProviderMismatch,
        Func<BetaGcpProjectNotVerifiedErrorDetails, T> betaGcpProjectNotVerified,
        Func<BetaRegionNotSupportedErrorDetails, T> betaRegionNotSupported,
        Func<BetaStorageNotApprovedErrorDetails, T> betaStorageNotApproved,
        Func<
            BetaGcpProjectControlledByAnotherOrganizationErrorDetails,
            T
        > betaGcpProjectControlledByAnotherOrganization,
        Func<BetaStorageInUseErrorDetails, T> betaStorageInUse,
        Func<BetaCannotSignOutPrimaryOwnerErrorDetails, T> betaCannotSignOutPrimaryOwner,
        Func<BetaCannotSignOutSelfErrorDetails, T> betaCannotSignOutSelf,
        Func<BetaOrganizationNotEnrolledInBetaErrorDetails, T> betaOrganizationNotEnrolledInBeta,
        Func<BetaCannotSignOutManagedMemberErrorDetails, T> betaCannotSignOutManagedMember,
        Func<BetaCannotSignOutMembershipAdminErrorDetails, T> betaCannotSignOutMembershipAdmin,
        Func<BetaCannotSignOutOwnerErrorDetails, T> betaCannotSignOutOwner,
        Func<BetaCannotSignOutPrivilegedMemberErrorDetails, T> betaCannotSignOutPrivilegedMember,
        Func<BetaApprovalRequiredErrorDetails, T> betaApprovalRequired,
        Func<BetaExternalStorageNotAvailableErrorDetails, T> betaExternalStorageNotAvailable,
        Func<BetaHumanReviewNotAvailableErrorDetails, T> betaHumanReviewNotAvailable,
        Func<
            Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails,
            T
        > betaHumanReviewOnWithExternalStorage,
        Func<BetaStorageCapacityReachedErrorDetails, T> betaStorageCapacityReached,
        Func<BetaStorageNotAttachableErrorDetails, T> betaStorageNotAttachable,
        Func<
            Workspaces::BetaTranscriptsStorageRequiredErrorDetails,
            T
        > betaTranscriptsStorageRequired,
        Func<BetaStorageAttachLimitReachedErrorDetails, T> betaStorageAttachLimitReached,
        Func<BetaStorageProfileStillRequiredErrorDetails, T> betaStorageProfileStillRequired,
        Func<BetaStorageChangedConcurrentlyErrorDetails, T> betaStorageChangedConcurrently,
        Func<
            Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails,
            T
        > betaWorkspaceChangedConcurrently,
        Func<BetaIPNotInAllowedRangeErrorDetails, T> betaIPNotInAllowedRange,
        Func<
            BetaIPAllowlistCannotRemoveLastRangeErrorDetails,
            T
        > betaIPAllowlistCannotRemoveLastRange,
        Func<BetaIPAllowlistDuplicateRangeErrorDetails, T> betaIPAllowlistDuplicateRange,
        Func<BetaIPAllowlistRangeTooBroadErrorDetails, T> betaIPAllowlistRangeTooBroad,
        Func<BetaIPAllowlistTooManyChangesErrorDetails, T> betaIPAllowlistTooManyChanges,
        Func<BetaIPAllowlistTooManyRangesErrorDetails, T> betaIPAllowlistTooManyRanges,
        Func<BetaIPAllowlistWouldLockOutErrorDetails, T> betaIPAllowlistWouldLockOut,
        Func<BetaIPAllowlistChangesDisabledErrorDetails, T> betaIPAllowlistChangesDisabled,
        Func<BetaIPAllowlistBusyErrorDetails, T> betaIPAllowlistBusy,
        Func<BetaIPAllowlistVersionMismatchErrorDetails, T> betaIPAllowlistVersionMismatch,
        Func<BetaReportPageTooLargeErrorDetails, T> betaReportPageTooLarge,
        Func<BetaTooManyReportGroupsErrorDetails, T> betaTooManyReportGroups,
        Func<
            BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails,
            T
        > betaSpendLimitsAdminApiWritesNotEnabled,
        Func<BetaTooManyConnectorsErrorDetails, T> betaTooManyConnectors,
        Func<BetaTooManyConnectorRequestsErrorDetails, T> betaTooManyConnectorRequests,
        Func<BetaConnectorPreviouslyRemovedErrorDetails, T> betaConnectorPreviouslyRemoved,
        Func<BetaConnectorRequestDeniedErrorDetails, T> betaConnectorRequestDenied,
        Func<BetaConnectorRequiresSetupErrorDetails, T> betaConnectorRequiresSetup,
        Func<BetaConnectorUnavailableErrorDetails, T> betaConnectorUnavailable,
        Func<BetaLegalAttestationRequiredErrorDetails, T> betaLegalAttestationRequired,
        Func<BetaBlockNotRemovedErrorDetails, T> betaBlockNotRemoved,
        Func<BetaConnectorRequestApprovedErrorDetails, T> betaConnectorRequestApproved,
        Func<BetaBlockNotRecordedErrorDetails, T> betaBlockNotRecorded,
        Func<BetaTagKeyNotListErrorDetails, T> betaTagKeyNotList,
        Func<BetaInvalidTagValueErrorDetails, T> betaInvalidTagValue,
        Func<BetaTagKeyArchivedErrorDetails, T> betaTagKeyArchived,
        Func<BetaTooManyListedTagValuesErrorDetails, T> betaTooManyListedTagValues,
        Func<BetaTagValueArchivedErrorDetails, T> betaTagValueArchived,
        Func<BetaTagValueNotOnListErrorDetails, T> betaTagValueNotOnList,
        Func<BetaTooManyUnlistedTagValuesErrorDetails, T> betaTooManyUnlistedTagValues,
        Func<BetaUnknownTagKeyErrorDetails, T> betaUnknownTagKey,
        Func<BetaRequestBodyTimeoutErrorDetails, T> betaRequestBodyTimeout,
        Func<BetaSettingsDocumentLimitExceededErrorDetails, T> betaSettingsDocumentLimitExceeded,
        Func<BetaSettingsHistoryLimitExceededErrorDetails, T> betaSettingsHistoryLimitExceeded,
        Func<BetaCmekFeatureUnsupportedErrorDetails, T> betaCmekFeatureUnsupported,
        Func<
            BetaRbacGroupManagedSettingsNotFoundErrorDetails,
            T
        > betaRbacGroupManagedSettingsNotFound,
        Func<BetaRbacGroupOrderLimitExceededErrorDetails, T> betaRbacGroupOrderLimitExceeded,
        Func<BetaRbacGroupNotFoundErrorDetails, T> betaRbacGroupNotFound,
        Func<
            BetaSlackChannelSetUpSettingsRefusedErrorDetails,
            T
        > betaSlackChannelSetUpSettingsRefused,
        Func<BetaApiKeyScopeMissingErrorDetails, T> betaApiKeyScopeMissing,
        Func<BetaClaudeTagWritesNotEnabledErrorDetails, T> betaClaudeTagWritesNotEnabled,
        Func<
            BetaComplianceConfigurationRestrictedErrorDetails,
            T
        > betaComplianceConfigurationRestricted,
        Func<
            BetaOrganizationLevelScopedApiKeyRequiredErrorDetails,
            T
        > betaOrganizationLevelScopedApiKeyRequired,
        Func<Environments::BetaEnvironmentNotFoundErrorDetails, T> betaEnvironmentNotFound,
        Func<
            BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails,
            T
        > betaSlackChannelSetUpEnvironmentNotFound,
        Func<
            BetaSlackChannelSetUpSettingsConflictErrorDetails,
            T
        > betaSlackChannelSetUpSettingsConflict,
        Func<BetaBundleLimitExceededErrorDetails, T> betaBundleLimitExceeded,
        Func<BetaCmekNotRuledOutErrorDetails, T> betaCmekNotRuledOut,
        Func<BetaCmekOperationUnsupportedErrorDetails, T> betaCmekOperationUnsupported,
        Func<BetaRemoteSessionsNotEnabledErrorDetails, T> betaRemoteSessionsNotEnabled,
        Func<BetaBundleAttachmentNotSupportedErrorDetails, T> betaBundleAttachmentNotSupported,
        Func<BetaBundleOnCallErrorDetails, T> betaBundleOnCall,
        Func<BetaPluginLimitExceededErrorDetails, T> betaPluginLimitExceeded,
        Func<BetaPluginNotAvailableErrorDetails, T> betaPluginNotAvailable,
        Func<BetaRepositoryLimitExceededErrorDetails, T> betaRepositoryLimitExceeded,
        Func<BetaRepositoryNotAvailableErrorDetails, T> betaRepositoryNotAvailable,
        Func<BetaRepositoryReadOnlyErrorDetails, T> betaRepositoryReadOnly,
        Func<BetaRepositoryRenamedErrorDetails, T> betaRepositoryRenamed,
        Func<BetaRepositoryWritableErrorDetails, T> betaRepositoryWritable,
        Func<BetaCredentialAuthRequiredErrorDetails, T> betaCredentialAuthRequired,
        Func<BetaCredentialHostNotAllowedErrorDetails, T> betaCredentialHostNotAllowed,
        Func<BetaCredentialHostRestrictedErrorDetails, T> betaCredentialHostRestricted,
        Func<BetaCredentialLimitExceededErrorDetails, T> betaCredentialLimitExceeded,
        Func<BetaCredentialAlreadyExistsErrorDetails, T> betaCredentialAlreadyExists,
        Func<BetaCredentialHostInUseErrorDetails, T> betaCredentialHostInUse,
        Func<BetaCredentialReadOnlyErrorDetails, T> betaCredentialReadOnly,
        Func<BetaClaudeTagCredentialsNotEnabledErrorDetails, T> betaClaudeTagCredentialsNotEnabled,
        Func<BetaDomainLimitExceededErrorDetails, T> betaDomainLimitExceeded,
        Func<BetaDomainAlreadyExistsErrorDetails, T> betaDomainAlreadyExists,
        Func<BetaDomainReadOnlyErrorDetails, T> betaDomainReadOnly
    )
    {
        return this.Value switch
        {
            Messages::AvailableToolsLimitExceededErrorDetails value => availableToolsLimitExceeded(
                value
            ),
            ClaudeCodeKeyCreatorNotMemberErrorDetails value => claudeCodeKeyCreatorNotMember(value),
            ClaudeCodeVersionTooOldErrorDetails value => claudeCodeVersionTooOld(value),
            CmekKeyDisabledErrorDetails value => cmekKeyDisabled(value),
            CmekKeyNetworkBlockedErrorDetails value => cmekKeyNetworkBlocked(value),
            CmekNotApprovedErrorDetails value => cmekNotApproved(value),
            Messages::CompactionBlockAmbiguousErrorDetails value => compactionBlockAmbiguous(value),
            Messages::CompactionBlockMisplacedErrorDetails value => compactionBlockMisplaced(value),
            Messages::CompactionContentMismatchErrorDetails value => compactionContentMismatch(
                value
            ),
            Messages::CompactionIncompleteTurnErrorDetails value => compactionIncompleteTurn(value),
            Messages::CompactionNothingToSummarizeErrorDetails value =>
                compactionNothingToSummarize(value),
            Messages::CompactionSignatureInvalidErrorDetails value => compactionSignatureInvalid(
                value
            ),
            Messages::CompactionTooManyToolReferencesErrorDetails value =>
                compactionTooManyToolReferences(value),
            Messages::CompactionToolChangesMismatchErrorDetails value =>
                compactionToolChangesMismatch(value),
            Messages::ImageDimensionsTooLargeErrorDetails value => imageDimensionsTooLarge(value),
            InferenceGeoRequiredErrorDetails value => inferenceGeoRequired(value),
            Messages::MediaDownloadFailedErrorDetails value => mediaDownloadFailed(value),
            Messages::MediaProcessingFailedErrorDetails value => mediaProcessingFailed(value),
            OrganizationOnHoldErrorDetails value => organizationOnHold(value),
            OrganizationUrlFetchDisabledErrorDetails value => organizationUrlFetchDisabled(value),
            RequestBodyEncodingInvalidErrorDetails value => requestBodyEncodingInvalid(value),
            RequestBodyEncodingUnsupportedErrorDetails value => requestBodyEncodingUnsupported(
                value
            ),
            RequestJsonValuesLimitExceededErrorDetails value => requestJsonValuesLimitExceeded(
                value
            ),
            Messages::ThreadAlreadyContinuedErrorDetails value => threadAlreadyContinued(value),
            Messages::ThreadContinueInFlightErrorDetails value => threadContinueInFlight(value),
            Messages::ThreadFingerprintMismatchErrorDetails value => threadFingerprintMismatch(
                value
            ),
            Messages::ThreadUnsupportedRequestErrorDetails value => threadUnsupportedRequest(value),
            Messages::ToolNameConflictErrorDetails value => toolNameConflict(value),
            Messages::ToolReferenceUnresolvedErrorDetails value => toolReferenceUnresolved(value),
            UserProfileRequiredErrorDetails value => userProfileRequired(value),
            LinkedOrganizationBillingUnavailableErrorDetails value =>
                linkedOrganizationBillingUnavailable(value),
            LinkedOrganizationSpendLimitReachedErrorDetails value =>
                linkedOrganizationSpendLimitReached(value),
            LinkedBillingRequiredErrorDetails value => linkedBillingRequired(value),
            OrganizationMediaUrlsDisabledErrorDetails value => organizationMediaUrlsDisabled(value),
            UserProfileBillingNotAuthorizedErrorDetails value => userProfileBillingNotAuthorized(
                value
            ),
            UserProfileNotBillableErrorDetails value => userProfileNotBillable(value),
            Messages::ThreadNotFoundErrorDetails value => threadNotFound(value),
            Skills::SkillReadBlockedUndecryptableErrorDetails value =>
                skillReadBlockedUndecryptable(value),
            RequestBodyTooLargeAfterDecodingErrorDetails value => requestBodyTooLargeAfterDecoding(
                value
            ),
            ContractSpendLimitReachedErrorDetails value => contractSpendLimitReached(value),
            EnforcedSpendLimitReachedErrorDetails value => enforcedSpendLimitReached(value),
            RampLimitExceededErrorDetails value => rampLimitExceeded(value),
            Messages::SchemaCompilationRateLimitExceededErrorDetails value =>
                schemaCompilationRateLimitExceeded(value),
            CmekKeyUnreachableErrorDetails value => cmekKeyUnreachable(value),
            StorageNotReadyErrorDetails value => storageNotReady(value),
            Messages::CompactionUnavailableErrorDetails value => compactionUnavailable(value),
            Messages::DocumentTextLimitExceededErrorDetails value => documentTextLimitExceeded(
                value
            ),
            WorkspaceHumanReviewDisabledErrorDetails value => workspaceHumanReviewDisabled(value),
            Files::StorageQuotaExceededErrorDetails value => storageQuotaExceeded(value),
            Files::FileNotDownloadableErrorDetails value => fileNotDownloadable(value),
            Files::FileExpiredErrorDetails value => fileExpired(value),
            CmekContextUnavailableErrorDetails value => cmekContextUnavailable(value),
            ApiKeys::OrgApiKeyLimitExceededErrorDetails value => orgApiKeyLimitExceeded(value),
            ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails value => workspaceApiKeyLimitExceeded(
                value
            ),
            ApiKeyRequesterUnconfirmedErrorDetails value => apiKeyRequesterUnconfirmed(value),
            SandboxEgressRestrictedErrorDetails value => sandboxEgressRestricted(value),
            UserProfileNotFoundErrorDetails value => userProfileNotFound(value),
            ExternalKeyInWorkspacePolicyErrorDetails value => externalKeyInWorkspacePolicy(value),
            AlreadyMemberErrorDetails value => alreadyMember(value),
            CannotInviteEmailsWithUnverifiedDomainsErrorDetails value =>
                cannotInviteEmailsWithUnverifiedDomains(value),
            EmailDomainNotAllowedErrorDetails value => emailDomainNotAllowed(value),
            InviteAlreadyExistsErrorDetails value => inviteAlreadyExists(value),
            OrgMemberLimitExceededErrorDetails value => orgMemberLimitExceeded(value),
            RbacGroupGrantsOwnerAccessErrorDetails value => rbacGroupGrantsOwnerAccess(value),
            RbacGroupOwnerAccessUnconfirmedErrorDetails value => rbacGroupOwnerAccessUnconfirmed(
                value
            ),
            CannotRemoveLastMemberErrorDetails value => cannotRemoveLastMember(value),
            ConcurrentMembershipChangeErrorDetails value => concurrentMembershipChange(value),
            ExternalKeyValidationFailedErrorDetails value => externalKeyValidationFailed(value),
            ExternalKeyValidationTimedOutErrorDetails value => externalKeyValidationTimedOut(value),
            KeyProfileMismatchErrorDetails value => keyProfileMismatch(value),
            WorkspacePolicyViolationErrorDetails value => workspacePolicyViolation(value),
            ExternalKeyChangedErrorDetails value => externalKeyChanged(value),
            WorkspaceCreatedIncompleteErrorDetails value => workspaceCreatedIncomplete(value),
            BaaConfirmationRequiredErrorDetails value => baaConfirmationRequired(value),
            StorageProfileMismatchErrorDetails value => storageProfileMismatch(value),
            UserProfileClearedErrorDetails value => userProfileCleared(value),
            ChangeOutcomeUnknownErrorDetails value => changeOutcomeUnknown(value),
            StorageAttachedDuringArchiveErrorDetails value => storageAttachedDuringArchive(value),
            WorkspaceMemberLimitExceededErrorDetails value => workspaceMemberLimitExceeded(value),
            ComplianceApiInUseErrorDetails value => complianceApiInUse(value),
            OrganizationTypeNotSupportedErrorDetails value => organizationTypeNotSupported(value),
            ParentOrganizationRequiredErrorDetails value => parentOrganizationRequired(value),
            RbacRoleNotFoundErrorDetails value => rbacRoleNotFound(value),
            UnsupportedCharsetErrorDetails value => unsupportedCharset(value),
            PluginNameTakenErrorDetails value => pluginNameTaken(value),
            SkillNameTakenErrorDetails value => skillNameTaken(value),
            RegistrationPendingErrorDetails value => registrationPending(value),
            ScanFailedErrorDetails value => scanFailed(value),
            ScanPendingErrorDetails value => scanPending(value),
            BetaMcpServerNameInvalidErrorDetails value => betaMcpServerNameInvalid(value),
            BetaMessages::BetaResumptionRequestChangedErrorDetails value =>
                betaResumptionRequestChanged(value),
            BetaMessages::BetaResumptionTokenInvalidErrorDetails value =>
                betaResumptionTokenInvalid(value),
            BetaMessages::BetaResumptionTokenRequiredErrorDetails value =>
                betaResumptionTokenRequired(value),
            BetaMessages::BetaResumptionTokenUnusableErrorDetails value =>
                betaResumptionTokenUnusable(value),
            BetaOrganizationMcpServersDisabledErrorDetails value =>
                betaOrganizationMcpServersDisabled(value),
            BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails value =>
                betaResumptionTokenCheckUnavailable(value),
            Environments::BetaEnvironmentCreateDisabledErrorDetails value =>
                betaEnvironmentCreateDisabled(value),
            Environments::BetaEnvironmentArchivedErrorDetails value => betaEnvironmentArchived(
                value
            ),
            Environments::BetaInvalidConfigTypeChangeErrorDetails value =>
                betaInvalidConfigTypeChange(value),
            Environments::BetaEnvironmentUpdateDisabledErrorDetails value =>
                betaEnvironmentUpdateDisabled(value),
            BetaHeartbeatPreconditionFailedErrorDetails value => betaHeartbeatPreconditionFailed(
                value
            ),
            Environments::BetaInvalidMetadataErrorDetails value => betaInvalidMetadata(value),
            BetaAuthorizationCheckUnavailableErrorDetails value =>
                betaAuthorizationCheckUnavailable(value),
            BetaEligibilityListNotFoundErrorDetails value => betaEligibilityListNotFound(value),
            BetaEligibilityListFileRetiredErrorDetails value => betaEligibilityListFileRetired(
                value
            ),
            BetaGrantRequiredErrorDetails value => betaGrantRequired(value),
            BetaOrganizationNotEligibleErrorDetails value => betaOrganizationNotEligible(value),
            BetaProviderNotAllowedErrorDetails value => betaProviderNotAllowed(value),
            BetaUnsupportedRegionErrorDetails value => betaUnsupportedRegion(value),
            BetaStorageAlreadyRegisteredErrorDetails value => betaStorageAlreadyRegistered(value),
            BetaInvalidStorageArnErrorDetails value => betaInvalidStorageArn(value),
            BetaExternalStorageInUseErrorDetails value => betaExternalStorageInUse(value),
            BetaExternalStorageInWorkspacePolicyErrorDetails value =>
                betaExternalStorageInWorkspacePolicy(value),
            BetaStorageVerificationFailedErrorDetails value => betaStorageVerificationFailed(value),
            BetaExternalKeyNotFoundErrorDetails value => betaExternalKeyNotFound(value),
            BetaExternalKeyProviderMismatchErrorDetails value => betaExternalKeyProviderMismatch(
                value
            ),
            BetaGcpProjectNotVerifiedErrorDetails value => betaGcpProjectNotVerified(value),
            BetaRegionNotSupportedErrorDetails value => betaRegionNotSupported(value),
            BetaStorageNotApprovedErrorDetails value => betaStorageNotApproved(value),
            BetaGcpProjectControlledByAnotherOrganizationErrorDetails value =>
                betaGcpProjectControlledByAnotherOrganization(value),
            BetaStorageInUseErrorDetails value => betaStorageInUse(value),
            BetaCannotSignOutPrimaryOwnerErrorDetails value => betaCannotSignOutPrimaryOwner(value),
            BetaCannotSignOutSelfErrorDetails value => betaCannotSignOutSelf(value),
            BetaOrganizationNotEnrolledInBetaErrorDetails value =>
                betaOrganizationNotEnrolledInBeta(value),
            BetaCannotSignOutManagedMemberErrorDetails value => betaCannotSignOutManagedMember(
                value
            ),
            BetaCannotSignOutMembershipAdminErrorDetails value => betaCannotSignOutMembershipAdmin(
                value
            ),
            BetaCannotSignOutOwnerErrorDetails value => betaCannotSignOutOwner(value),
            BetaCannotSignOutPrivilegedMemberErrorDetails value =>
                betaCannotSignOutPrivilegedMember(value),
            BetaApprovalRequiredErrorDetails value => betaApprovalRequired(value),
            BetaExternalStorageNotAvailableErrorDetails value => betaExternalStorageNotAvailable(
                value
            ),
            BetaHumanReviewNotAvailableErrorDetails value => betaHumanReviewNotAvailable(value),
            Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails value =>
                betaHumanReviewOnWithExternalStorage(value),
            BetaStorageCapacityReachedErrorDetails value => betaStorageCapacityReached(value),
            BetaStorageNotAttachableErrorDetails value => betaStorageNotAttachable(value),
            Workspaces::BetaTranscriptsStorageRequiredErrorDetails value =>
                betaTranscriptsStorageRequired(value),
            BetaStorageAttachLimitReachedErrorDetails value => betaStorageAttachLimitReached(value),
            BetaStorageProfileStillRequiredErrorDetails value => betaStorageProfileStillRequired(
                value
            ),
            BetaStorageChangedConcurrentlyErrorDetails value => betaStorageChangedConcurrently(
                value
            ),
            Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails value =>
                betaWorkspaceChangedConcurrently(value),
            BetaIPNotInAllowedRangeErrorDetails value => betaIPNotInAllowedRange(value),
            BetaIPAllowlistCannotRemoveLastRangeErrorDetails value =>
                betaIPAllowlistCannotRemoveLastRange(value),
            BetaIPAllowlistDuplicateRangeErrorDetails value => betaIPAllowlistDuplicateRange(value),
            BetaIPAllowlistRangeTooBroadErrorDetails value => betaIPAllowlistRangeTooBroad(value),
            BetaIPAllowlistTooManyChangesErrorDetails value => betaIPAllowlistTooManyChanges(value),
            BetaIPAllowlistTooManyRangesErrorDetails value => betaIPAllowlistTooManyRanges(value),
            BetaIPAllowlistWouldLockOutErrorDetails value => betaIPAllowlistWouldLockOut(value),
            BetaIPAllowlistChangesDisabledErrorDetails value => betaIPAllowlistChangesDisabled(
                value
            ),
            BetaIPAllowlistBusyErrorDetails value => betaIPAllowlistBusy(value),
            BetaIPAllowlistVersionMismatchErrorDetails value => betaIPAllowlistVersionMismatch(
                value
            ),
            BetaReportPageTooLargeErrorDetails value => betaReportPageTooLarge(value),
            BetaTooManyReportGroupsErrorDetails value => betaTooManyReportGroups(value),
            BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails value =>
                betaSpendLimitsAdminApiWritesNotEnabled(value),
            BetaTooManyConnectorsErrorDetails value => betaTooManyConnectors(value),
            BetaTooManyConnectorRequestsErrorDetails value => betaTooManyConnectorRequests(value),
            BetaConnectorPreviouslyRemovedErrorDetails value => betaConnectorPreviouslyRemoved(
                value
            ),
            BetaConnectorRequestDeniedErrorDetails value => betaConnectorRequestDenied(value),
            BetaConnectorRequiresSetupErrorDetails value => betaConnectorRequiresSetup(value),
            BetaConnectorUnavailableErrorDetails value => betaConnectorUnavailable(value),
            BetaLegalAttestationRequiredErrorDetails value => betaLegalAttestationRequired(value),
            BetaBlockNotRemovedErrorDetails value => betaBlockNotRemoved(value),
            BetaConnectorRequestApprovedErrorDetails value => betaConnectorRequestApproved(value),
            BetaBlockNotRecordedErrorDetails value => betaBlockNotRecorded(value),
            BetaTagKeyNotListErrorDetails value => betaTagKeyNotList(value),
            BetaInvalidTagValueErrorDetails value => betaInvalidTagValue(value),
            BetaTagKeyArchivedErrorDetails value => betaTagKeyArchived(value),
            BetaTooManyListedTagValuesErrorDetails value => betaTooManyListedTagValues(value),
            BetaTagValueArchivedErrorDetails value => betaTagValueArchived(value),
            BetaTagValueNotOnListErrorDetails value => betaTagValueNotOnList(value),
            BetaTooManyUnlistedTagValuesErrorDetails value => betaTooManyUnlistedTagValues(value),
            BetaUnknownTagKeyErrorDetails value => betaUnknownTagKey(value),
            BetaRequestBodyTimeoutErrorDetails value => betaRequestBodyTimeout(value),
            BetaSettingsDocumentLimitExceededErrorDetails value =>
                betaSettingsDocumentLimitExceeded(value),
            BetaSettingsHistoryLimitExceededErrorDetails value => betaSettingsHistoryLimitExceeded(
                value
            ),
            BetaCmekFeatureUnsupportedErrorDetails value => betaCmekFeatureUnsupported(value),
            BetaRbacGroupManagedSettingsNotFoundErrorDetails value =>
                betaRbacGroupManagedSettingsNotFound(value),
            BetaRbacGroupOrderLimitExceededErrorDetails value => betaRbacGroupOrderLimitExceeded(
                value
            ),
            BetaRbacGroupNotFoundErrorDetails value => betaRbacGroupNotFound(value),
            BetaSlackChannelSetUpSettingsRefusedErrorDetails value =>
                betaSlackChannelSetUpSettingsRefused(value),
            BetaApiKeyScopeMissingErrorDetails value => betaApiKeyScopeMissing(value),
            BetaClaudeTagWritesNotEnabledErrorDetails value => betaClaudeTagWritesNotEnabled(value),
            BetaComplianceConfigurationRestrictedErrorDetails value =>
                betaComplianceConfigurationRestricted(value),
            BetaOrganizationLevelScopedApiKeyRequiredErrorDetails value =>
                betaOrganizationLevelScopedApiKeyRequired(value),
            Environments::BetaEnvironmentNotFoundErrorDetails value => betaEnvironmentNotFound(
                value
            ),
            BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails value =>
                betaSlackChannelSetUpEnvironmentNotFound(value),
            BetaSlackChannelSetUpSettingsConflictErrorDetails value =>
                betaSlackChannelSetUpSettingsConflict(value),
            BetaBundleLimitExceededErrorDetails value => betaBundleLimitExceeded(value),
            BetaCmekNotRuledOutErrorDetails value => betaCmekNotRuledOut(value),
            BetaCmekOperationUnsupportedErrorDetails value => betaCmekOperationUnsupported(value),
            BetaRemoteSessionsNotEnabledErrorDetails value => betaRemoteSessionsNotEnabled(value),
            BetaBundleAttachmentNotSupportedErrorDetails value => betaBundleAttachmentNotSupported(
                value
            ),
            BetaBundleOnCallErrorDetails value => betaBundleOnCall(value),
            BetaPluginLimitExceededErrorDetails value => betaPluginLimitExceeded(value),
            BetaPluginNotAvailableErrorDetails value => betaPluginNotAvailable(value),
            BetaRepositoryLimitExceededErrorDetails value => betaRepositoryLimitExceeded(value),
            BetaRepositoryNotAvailableErrorDetails value => betaRepositoryNotAvailable(value),
            BetaRepositoryReadOnlyErrorDetails value => betaRepositoryReadOnly(value),
            BetaRepositoryRenamedErrorDetails value => betaRepositoryRenamed(value),
            BetaRepositoryWritableErrorDetails value => betaRepositoryWritable(value),
            BetaCredentialAuthRequiredErrorDetails value => betaCredentialAuthRequired(value),
            BetaCredentialHostNotAllowedErrorDetails value => betaCredentialHostNotAllowed(value),
            BetaCredentialHostRestrictedErrorDetails value => betaCredentialHostRestricted(value),
            BetaCredentialLimitExceededErrorDetails value => betaCredentialLimitExceeded(value),
            BetaCredentialAlreadyExistsErrorDetails value => betaCredentialAlreadyExists(value),
            BetaCredentialHostInUseErrorDetails value => betaCredentialHostInUse(value),
            BetaCredentialReadOnlyErrorDetails value => betaCredentialReadOnly(value),
            BetaClaudeTagCredentialsNotEnabledErrorDetails value =>
                betaClaudeTagCredentialsNotEnabled(value),
            BetaDomainLimitExceededErrorDetails value => betaDomainLimitExceeded(value),
            BetaDomainAlreadyExistsErrorDetails value => betaDomainAlreadyExists(value),
            BetaDomainReadOnlyErrorDetails value => betaDomainReadOnly(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of ErrorDetails"
            ),
        };
    }

    public static implicit operator ErrorDetails(
        Messages::AvailableToolsLimitExceededErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(ClaudeCodeKeyCreatorNotMemberErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(ClaudeCodeVersionTooOldErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(CmekKeyDisabledErrorDetails value) => new(value);

    public static implicit operator ErrorDetails(CmekKeyNetworkBlockedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(CmekNotApprovedErrorDetails value) => new(value);

    public static implicit operator ErrorDetails(
        Messages::CompactionBlockAmbiguousErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Messages::CompactionBlockMisplacedErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Messages::CompactionContentMismatchErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Messages::CompactionIncompleteTurnErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Messages::CompactionNothingToSummarizeErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Messages::CompactionSignatureInvalidErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Messages::CompactionTooManyToolReferencesErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Messages::CompactionToolChangesMismatchErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Messages::ImageDimensionsTooLargeErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(InferenceGeoRequiredErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(Messages::MediaDownloadFailedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        Messages::MediaProcessingFailedErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(OrganizationOnHoldErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(OrganizationUrlFetchDisabledErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(RequestBodyEncodingInvalidErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        RequestBodyEncodingUnsupportedErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        RequestJsonValuesLimitExceededErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Messages::ThreadAlreadyContinuedErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Messages::ThreadContinueInFlightErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Messages::ThreadFingerprintMismatchErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Messages::ThreadUnsupportedRequestErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(Messages::ToolNameConflictErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        Messages::ToolReferenceUnresolvedErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(UserProfileRequiredErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        LinkedOrganizationBillingUnavailableErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        LinkedOrganizationSpendLimitReachedErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(LinkedBillingRequiredErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(OrganizationMediaUrlsDisabledErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        UserProfileBillingNotAuthorizedErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(UserProfileNotBillableErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(Messages::ThreadNotFoundErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        Skills::SkillReadBlockedUndecryptableErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        RequestBodyTooLargeAfterDecodingErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(ContractSpendLimitReachedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(EnforcedSpendLimitReachedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(RampLimitExceededErrorDetails value) => new(value);

    public static implicit operator ErrorDetails(
        Messages::SchemaCompilationRateLimitExceededErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(CmekKeyUnreachableErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(StorageNotReadyErrorDetails value) => new(value);

    public static implicit operator ErrorDetails(
        Messages::CompactionUnavailableErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Messages::DocumentTextLimitExceededErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(WorkspaceHumanReviewDisabledErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(Files::StorageQuotaExceededErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(Files::FileNotDownloadableErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(Files::FileExpiredErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(CmekContextUnavailableErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        ApiKeys::OrgApiKeyLimitExceededErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(ApiKeyRequesterUnconfirmedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(SandboxEgressRestrictedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(UserProfileNotFoundErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(ExternalKeyInWorkspacePolicyErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(AlreadyMemberErrorDetails value) => new(value);

    public static implicit operator ErrorDetails(
        CannotInviteEmailsWithUnverifiedDomainsErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(EmailDomainNotAllowedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(InviteAlreadyExistsErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(OrgMemberLimitExceededErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(RbacGroupGrantsOwnerAccessErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        RbacGroupOwnerAccessUnconfirmedErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(CannotRemoveLastMemberErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(ConcurrentMembershipChangeErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(ExternalKeyValidationFailedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(ExternalKeyValidationTimedOutErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(KeyProfileMismatchErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(WorkspacePolicyViolationErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(ExternalKeyChangedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(WorkspaceCreatedIncompleteErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BaaConfirmationRequiredErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(StorageProfileMismatchErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(UserProfileClearedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(ChangeOutcomeUnknownErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(StorageAttachedDuringArchiveErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(WorkspaceMemberLimitExceededErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(ComplianceApiInUseErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(OrganizationTypeNotSupportedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(ParentOrganizationRequiredErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(RbacRoleNotFoundErrorDetails value) => new(value);

    public static implicit operator ErrorDetails(UnsupportedCharsetErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(PluginNameTakenErrorDetails value) => new(value);

    public static implicit operator ErrorDetails(SkillNameTakenErrorDetails value) => new(value);

    public static implicit operator ErrorDetails(RegistrationPendingErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(ScanFailedErrorDetails value) => new(value);

    public static implicit operator ErrorDetails(ScanPendingErrorDetails value) => new(value);

    public static implicit operator ErrorDetails(BetaMcpServerNameInvalidErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaMessages::BetaResumptionRequestChangedErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        BetaMessages::BetaResumptionTokenInvalidErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        BetaMessages::BetaResumptionTokenRequiredErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        BetaMessages::BetaResumptionTokenUnusableErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        BetaOrganizationMcpServersDisabledErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Environments::BetaEnvironmentCreateDisabledErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Environments::BetaEnvironmentArchivedErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Environments::BetaInvalidConfigTypeChangeErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Environments::BetaEnvironmentUpdateDisabledErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        BetaHeartbeatPreconditionFailedErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Environments::BetaInvalidMetadataErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        BetaAuthorizationCheckUnavailableErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaEligibilityListNotFoundErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaEligibilityListFileRetiredErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaGrantRequiredErrorDetails value) => new(value);

    public static implicit operator ErrorDetails(BetaOrganizationNotEligibleErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaProviderNotAllowedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaUnsupportedRegionErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaStorageAlreadyRegisteredErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaInvalidStorageArnErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaExternalStorageInUseErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaExternalStorageInWorkspacePolicyErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaStorageVerificationFailedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaExternalKeyNotFoundErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaExternalKeyProviderMismatchErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaGcpProjectNotVerifiedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaRegionNotSupportedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaStorageNotApprovedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaGcpProjectControlledByAnotherOrganizationErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaStorageInUseErrorDetails value) => new(value);

    public static implicit operator ErrorDetails(BetaCannotSignOutPrimaryOwnerErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaCannotSignOutSelfErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaOrganizationNotEnrolledInBetaErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        BetaCannotSignOutManagedMemberErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        BetaCannotSignOutMembershipAdminErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaCannotSignOutOwnerErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaCannotSignOutPrivilegedMemberErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaApprovalRequiredErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaExternalStorageNotAvailableErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaHumanReviewNotAvailableErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaStorageCapacityReachedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaStorageNotAttachableErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        Workspaces::BetaTranscriptsStorageRequiredErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaStorageAttachLimitReachedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaStorageProfileStillRequiredErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        BetaStorageChangedConcurrentlyErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaIPNotInAllowedRangeErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaIPAllowlistCannotRemoveLastRangeErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaIPAllowlistDuplicateRangeErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaIPAllowlistRangeTooBroadErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaIPAllowlistTooManyChangesErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaIPAllowlistTooManyRangesErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaIPAllowlistWouldLockOutErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaIPAllowlistChangesDisabledErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaIPAllowlistBusyErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaIPAllowlistVersionMismatchErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaReportPageTooLargeErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaTooManyReportGroupsErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaTooManyConnectorsErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaTooManyConnectorRequestsErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaConnectorPreviouslyRemovedErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaConnectorRequestDeniedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaConnectorRequiresSetupErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaConnectorUnavailableErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaLegalAttestationRequiredErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaBlockNotRemovedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaConnectorRequestApprovedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaBlockNotRecordedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaTagKeyNotListErrorDetails value) => new(value);

    public static implicit operator ErrorDetails(BetaInvalidTagValueErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaTagKeyArchivedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaTooManyListedTagValuesErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaTagValueArchivedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaTagValueNotOnListErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaTooManyUnlistedTagValuesErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaUnknownTagKeyErrorDetails value) => new(value);

    public static implicit operator ErrorDetails(BetaRequestBodyTimeoutErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaSettingsDocumentLimitExceededErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        BetaSettingsHistoryLimitExceededErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaCmekFeatureUnsupportedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaRbacGroupManagedSettingsNotFoundErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        BetaRbacGroupOrderLimitExceededErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaRbacGroupNotFoundErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaSlackChannelSetUpSettingsRefusedErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaApiKeyScopeMissingErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaClaudeTagWritesNotEnabledErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaComplianceConfigurationRestrictedErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        BetaOrganizationLevelScopedApiKeyRequiredErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        Environments::BetaEnvironmentNotFoundErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(
        BetaSlackChannelSetUpSettingsConflictErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaBundleLimitExceededErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaCmekNotRuledOutErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaCmekOperationUnsupportedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaRemoteSessionsNotEnabledErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaBundleAttachmentNotSupportedErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaBundleOnCallErrorDetails value) => new(value);

    public static implicit operator ErrorDetails(BetaPluginLimitExceededErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaPluginNotAvailableErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaRepositoryLimitExceededErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaRepositoryNotAvailableErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaRepositoryReadOnlyErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaRepositoryRenamedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaRepositoryWritableErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaCredentialAuthRequiredErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaCredentialHostNotAllowedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaCredentialHostRestrictedErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaCredentialLimitExceededErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaCredentialAlreadyExistsErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaCredentialHostInUseErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaCredentialReadOnlyErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(
        BetaClaudeTagCredentialsNotEnabledErrorDetails value
    ) => new(value);

    public static implicit operator ErrorDetails(BetaDomainLimitExceededErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaDomainAlreadyExistsErrorDetails value) =>
        new(value);

    public static implicit operator ErrorDetails(BetaDomainReadOnlyErrorDetails value) =>
        new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new AnthropicInvalidDataException(
                "Data did not match any variant of ErrorDetails"
            );
        }
        this.Switch(
            (availableToolsLimitExceeded) => availableToolsLimitExceeded.Validate(),
            (claudeCodeKeyCreatorNotMember) => claudeCodeKeyCreatorNotMember.Validate(),
            (claudeCodeVersionTooOld) => claudeCodeVersionTooOld.Validate(),
            (cmekKeyDisabled) => cmekKeyDisabled.Validate(),
            (cmekKeyNetworkBlocked) => cmekKeyNetworkBlocked.Validate(),
            (cmekNotApproved) => cmekNotApproved.Validate(),
            (compactionBlockAmbiguous) => compactionBlockAmbiguous.Validate(),
            (compactionBlockMisplaced) => compactionBlockMisplaced.Validate(),
            (compactionContentMismatch) => compactionContentMismatch.Validate(),
            (compactionIncompleteTurn) => compactionIncompleteTurn.Validate(),
            (compactionNothingToSummarize) => compactionNothingToSummarize.Validate(),
            (compactionSignatureInvalid) => compactionSignatureInvalid.Validate(),
            (compactionTooManyToolReferences) => compactionTooManyToolReferences.Validate(),
            (compactionToolChangesMismatch) => compactionToolChangesMismatch.Validate(),
            (imageDimensionsTooLarge) => imageDimensionsTooLarge.Validate(),
            (inferenceGeoRequired) => inferenceGeoRequired.Validate(),
            (mediaDownloadFailed) => mediaDownloadFailed.Validate(),
            (mediaProcessingFailed) => mediaProcessingFailed.Validate(),
            (organizationOnHold) => organizationOnHold.Validate(),
            (organizationUrlFetchDisabled) => organizationUrlFetchDisabled.Validate(),
            (requestBodyEncodingInvalid) => requestBodyEncodingInvalid.Validate(),
            (requestBodyEncodingUnsupported) => requestBodyEncodingUnsupported.Validate(),
            (requestJsonValuesLimitExceeded) => requestJsonValuesLimitExceeded.Validate(),
            (threadAlreadyContinued) => threadAlreadyContinued.Validate(),
            (threadContinueInFlight) => threadContinueInFlight.Validate(),
            (threadFingerprintMismatch) => threadFingerprintMismatch.Validate(),
            (threadUnsupportedRequest) => threadUnsupportedRequest.Validate(),
            (toolNameConflict) => toolNameConflict.Validate(),
            (toolReferenceUnresolved) => toolReferenceUnresolved.Validate(),
            (userProfileRequired) => userProfileRequired.Validate(),
            (linkedOrganizationBillingUnavailable) =>
                linkedOrganizationBillingUnavailable.Validate(),
            (linkedOrganizationSpendLimitReached) => linkedOrganizationSpendLimitReached.Validate(),
            (linkedBillingRequired) => linkedBillingRequired.Validate(),
            (organizationMediaUrlsDisabled) => organizationMediaUrlsDisabled.Validate(),
            (userProfileBillingNotAuthorized) => userProfileBillingNotAuthorized.Validate(),
            (userProfileNotBillable) => userProfileNotBillable.Validate(),
            (threadNotFound) => threadNotFound.Validate(),
            (skillReadBlockedUndecryptable) => skillReadBlockedUndecryptable.Validate(),
            (requestBodyTooLargeAfterDecoding) => requestBodyTooLargeAfterDecoding.Validate(),
            (contractSpendLimitReached) => contractSpendLimitReached.Validate(),
            (enforcedSpendLimitReached) => enforcedSpendLimitReached.Validate(),
            (rampLimitExceeded) => rampLimitExceeded.Validate(),
            (schemaCompilationRateLimitExceeded) => schemaCompilationRateLimitExceeded.Validate(),
            (cmekKeyUnreachable) => cmekKeyUnreachable.Validate(),
            (storageNotReady) => storageNotReady.Validate(),
            (compactionUnavailable) => compactionUnavailable.Validate(),
            (documentTextLimitExceeded) => documentTextLimitExceeded.Validate(),
            (workspaceHumanReviewDisabled) => workspaceHumanReviewDisabled.Validate(),
            (storageQuotaExceeded) => storageQuotaExceeded.Validate(),
            (fileNotDownloadable) => fileNotDownloadable.Validate(),
            (fileExpired) => fileExpired.Validate(),
            (cmekContextUnavailable) => cmekContextUnavailable.Validate(),
            (orgApiKeyLimitExceeded) => orgApiKeyLimitExceeded.Validate(),
            (workspaceApiKeyLimitExceeded) => workspaceApiKeyLimitExceeded.Validate(),
            (apiKeyRequesterUnconfirmed) => apiKeyRequesterUnconfirmed.Validate(),
            (sandboxEgressRestricted) => sandboxEgressRestricted.Validate(),
            (userProfileNotFound) => userProfileNotFound.Validate(),
            (externalKeyInWorkspacePolicy) => externalKeyInWorkspacePolicy.Validate(),
            (alreadyMember) => alreadyMember.Validate(),
            (cannotInviteEmailsWithUnverifiedDomains) =>
                cannotInviteEmailsWithUnverifiedDomains.Validate(),
            (emailDomainNotAllowed) => emailDomainNotAllowed.Validate(),
            (inviteAlreadyExists) => inviteAlreadyExists.Validate(),
            (orgMemberLimitExceeded) => orgMemberLimitExceeded.Validate(),
            (rbacGroupGrantsOwnerAccess) => rbacGroupGrantsOwnerAccess.Validate(),
            (rbacGroupOwnerAccessUnconfirmed) => rbacGroupOwnerAccessUnconfirmed.Validate(),
            (cannotRemoveLastMember) => cannotRemoveLastMember.Validate(),
            (concurrentMembershipChange) => concurrentMembershipChange.Validate(),
            (externalKeyValidationFailed) => externalKeyValidationFailed.Validate(),
            (externalKeyValidationTimedOut) => externalKeyValidationTimedOut.Validate(),
            (keyProfileMismatch) => keyProfileMismatch.Validate(),
            (workspacePolicyViolation) => workspacePolicyViolation.Validate(),
            (externalKeyChanged) => externalKeyChanged.Validate(),
            (workspaceCreatedIncomplete) => workspaceCreatedIncomplete.Validate(),
            (baaConfirmationRequired) => baaConfirmationRequired.Validate(),
            (storageProfileMismatch) => storageProfileMismatch.Validate(),
            (userProfileCleared) => userProfileCleared.Validate(),
            (changeOutcomeUnknown) => changeOutcomeUnknown.Validate(),
            (storageAttachedDuringArchive) => storageAttachedDuringArchive.Validate(),
            (workspaceMemberLimitExceeded) => workspaceMemberLimitExceeded.Validate(),
            (complianceApiInUse) => complianceApiInUse.Validate(),
            (organizationTypeNotSupported) => organizationTypeNotSupported.Validate(),
            (parentOrganizationRequired) => parentOrganizationRequired.Validate(),
            (rbacRoleNotFound) => rbacRoleNotFound.Validate(),
            (unsupportedCharset) => unsupportedCharset.Validate(),
            (pluginNameTaken) => pluginNameTaken.Validate(),
            (skillNameTaken) => skillNameTaken.Validate(),
            (registrationPending) => registrationPending.Validate(),
            (scanFailed) => scanFailed.Validate(),
            (scanPending) => scanPending.Validate(),
            (betaMcpServerNameInvalid) => betaMcpServerNameInvalid.Validate(),
            (betaResumptionRequestChanged) => betaResumptionRequestChanged.Validate(),
            (betaResumptionTokenInvalid) => betaResumptionTokenInvalid.Validate(),
            (betaResumptionTokenRequired) => betaResumptionTokenRequired.Validate(),
            (betaResumptionTokenUnusable) => betaResumptionTokenUnusable.Validate(),
            (betaOrganizationMcpServersDisabled) => betaOrganizationMcpServersDisabled.Validate(),
            (betaResumptionTokenCheckUnavailable) => betaResumptionTokenCheckUnavailable.Validate(),
            (betaEnvironmentCreateDisabled) => betaEnvironmentCreateDisabled.Validate(),
            (betaEnvironmentArchived) => betaEnvironmentArchived.Validate(),
            (betaInvalidConfigTypeChange) => betaInvalidConfigTypeChange.Validate(),
            (betaEnvironmentUpdateDisabled) => betaEnvironmentUpdateDisabled.Validate(),
            (betaHeartbeatPreconditionFailed) => betaHeartbeatPreconditionFailed.Validate(),
            (betaInvalidMetadata) => betaInvalidMetadata.Validate(),
            (betaAuthorizationCheckUnavailable) => betaAuthorizationCheckUnavailable.Validate(),
            (betaEligibilityListNotFound) => betaEligibilityListNotFound.Validate(),
            (betaEligibilityListFileRetired) => betaEligibilityListFileRetired.Validate(),
            (betaGrantRequired) => betaGrantRequired.Validate(),
            (betaOrganizationNotEligible) => betaOrganizationNotEligible.Validate(),
            (betaProviderNotAllowed) => betaProviderNotAllowed.Validate(),
            (betaUnsupportedRegion) => betaUnsupportedRegion.Validate(),
            (betaStorageAlreadyRegistered) => betaStorageAlreadyRegistered.Validate(),
            (betaInvalidStorageArn) => betaInvalidStorageArn.Validate(),
            (betaExternalStorageInUse) => betaExternalStorageInUse.Validate(),
            (betaExternalStorageInWorkspacePolicy) =>
                betaExternalStorageInWorkspacePolicy.Validate(),
            (betaStorageVerificationFailed) => betaStorageVerificationFailed.Validate(),
            (betaExternalKeyNotFound) => betaExternalKeyNotFound.Validate(),
            (betaExternalKeyProviderMismatch) => betaExternalKeyProviderMismatch.Validate(),
            (betaGcpProjectNotVerified) => betaGcpProjectNotVerified.Validate(),
            (betaRegionNotSupported) => betaRegionNotSupported.Validate(),
            (betaStorageNotApproved) => betaStorageNotApproved.Validate(),
            (betaGcpProjectControlledByAnotherOrganization) =>
                betaGcpProjectControlledByAnotherOrganization.Validate(),
            (betaStorageInUse) => betaStorageInUse.Validate(),
            (betaCannotSignOutPrimaryOwner) => betaCannotSignOutPrimaryOwner.Validate(),
            (betaCannotSignOutSelf) => betaCannotSignOutSelf.Validate(),
            (betaOrganizationNotEnrolledInBeta) => betaOrganizationNotEnrolledInBeta.Validate(),
            (betaCannotSignOutManagedMember) => betaCannotSignOutManagedMember.Validate(),
            (betaCannotSignOutMembershipAdmin) => betaCannotSignOutMembershipAdmin.Validate(),
            (betaCannotSignOutOwner) => betaCannotSignOutOwner.Validate(),
            (betaCannotSignOutPrivilegedMember) => betaCannotSignOutPrivilegedMember.Validate(),
            (betaApprovalRequired) => betaApprovalRequired.Validate(),
            (betaExternalStorageNotAvailable) => betaExternalStorageNotAvailable.Validate(),
            (betaHumanReviewNotAvailable) => betaHumanReviewNotAvailable.Validate(),
            (betaHumanReviewOnWithExternalStorage) =>
                betaHumanReviewOnWithExternalStorage.Validate(),
            (betaStorageCapacityReached) => betaStorageCapacityReached.Validate(),
            (betaStorageNotAttachable) => betaStorageNotAttachable.Validate(),
            (betaTranscriptsStorageRequired) => betaTranscriptsStorageRequired.Validate(),
            (betaStorageAttachLimitReached) => betaStorageAttachLimitReached.Validate(),
            (betaStorageProfileStillRequired) => betaStorageProfileStillRequired.Validate(),
            (betaStorageChangedConcurrently) => betaStorageChangedConcurrently.Validate(),
            (betaWorkspaceChangedConcurrently) => betaWorkspaceChangedConcurrently.Validate(),
            (betaIPNotInAllowedRange) => betaIPNotInAllowedRange.Validate(),
            (betaIPAllowlistCannotRemoveLastRange) =>
                betaIPAllowlistCannotRemoveLastRange.Validate(),
            (betaIPAllowlistDuplicateRange) => betaIPAllowlistDuplicateRange.Validate(),
            (betaIPAllowlistRangeTooBroad) => betaIPAllowlistRangeTooBroad.Validate(),
            (betaIPAllowlistTooManyChanges) => betaIPAllowlistTooManyChanges.Validate(),
            (betaIPAllowlistTooManyRanges) => betaIPAllowlistTooManyRanges.Validate(),
            (betaIPAllowlistWouldLockOut) => betaIPAllowlistWouldLockOut.Validate(),
            (betaIPAllowlistChangesDisabled) => betaIPAllowlistChangesDisabled.Validate(),
            (betaIPAllowlistBusy) => betaIPAllowlistBusy.Validate(),
            (betaIPAllowlistVersionMismatch) => betaIPAllowlistVersionMismatch.Validate(),
            (betaReportPageTooLarge) => betaReportPageTooLarge.Validate(),
            (betaTooManyReportGroups) => betaTooManyReportGroups.Validate(),
            (betaSpendLimitsAdminApiWritesNotEnabled) =>
                betaSpendLimitsAdminApiWritesNotEnabled.Validate(),
            (betaTooManyConnectors) => betaTooManyConnectors.Validate(),
            (betaTooManyConnectorRequests) => betaTooManyConnectorRequests.Validate(),
            (betaConnectorPreviouslyRemoved) => betaConnectorPreviouslyRemoved.Validate(),
            (betaConnectorRequestDenied) => betaConnectorRequestDenied.Validate(),
            (betaConnectorRequiresSetup) => betaConnectorRequiresSetup.Validate(),
            (betaConnectorUnavailable) => betaConnectorUnavailable.Validate(),
            (betaLegalAttestationRequired) => betaLegalAttestationRequired.Validate(),
            (betaBlockNotRemoved) => betaBlockNotRemoved.Validate(),
            (betaConnectorRequestApproved) => betaConnectorRequestApproved.Validate(),
            (betaBlockNotRecorded) => betaBlockNotRecorded.Validate(),
            (betaTagKeyNotList) => betaTagKeyNotList.Validate(),
            (betaInvalidTagValue) => betaInvalidTagValue.Validate(),
            (betaTagKeyArchived) => betaTagKeyArchived.Validate(),
            (betaTooManyListedTagValues) => betaTooManyListedTagValues.Validate(),
            (betaTagValueArchived) => betaTagValueArchived.Validate(),
            (betaTagValueNotOnList) => betaTagValueNotOnList.Validate(),
            (betaTooManyUnlistedTagValues) => betaTooManyUnlistedTagValues.Validate(),
            (betaUnknownTagKey) => betaUnknownTagKey.Validate(),
            (betaRequestBodyTimeout) => betaRequestBodyTimeout.Validate(),
            (betaSettingsDocumentLimitExceeded) => betaSettingsDocumentLimitExceeded.Validate(),
            (betaSettingsHistoryLimitExceeded) => betaSettingsHistoryLimitExceeded.Validate(),
            (betaCmekFeatureUnsupported) => betaCmekFeatureUnsupported.Validate(),
            (betaRbacGroupManagedSettingsNotFound) =>
                betaRbacGroupManagedSettingsNotFound.Validate(),
            (betaRbacGroupOrderLimitExceeded) => betaRbacGroupOrderLimitExceeded.Validate(),
            (betaRbacGroupNotFound) => betaRbacGroupNotFound.Validate(),
            (betaSlackChannelSetUpSettingsRefused) =>
                betaSlackChannelSetUpSettingsRefused.Validate(),
            (betaApiKeyScopeMissing) => betaApiKeyScopeMissing.Validate(),
            (betaClaudeTagWritesNotEnabled) => betaClaudeTagWritesNotEnabled.Validate(),
            (betaComplianceConfigurationRestricted) =>
                betaComplianceConfigurationRestricted.Validate(),
            (betaOrganizationLevelScopedApiKeyRequired) =>
                betaOrganizationLevelScopedApiKeyRequired.Validate(),
            (betaEnvironmentNotFound) => betaEnvironmentNotFound.Validate(),
            (betaSlackChannelSetUpEnvironmentNotFound) =>
                betaSlackChannelSetUpEnvironmentNotFound.Validate(),
            (betaSlackChannelSetUpSettingsConflict) =>
                betaSlackChannelSetUpSettingsConflict.Validate(),
            (betaBundleLimitExceeded) => betaBundleLimitExceeded.Validate(),
            (betaCmekNotRuledOut) => betaCmekNotRuledOut.Validate(),
            (betaCmekOperationUnsupported) => betaCmekOperationUnsupported.Validate(),
            (betaRemoteSessionsNotEnabled) => betaRemoteSessionsNotEnabled.Validate(),
            (betaBundleAttachmentNotSupported) => betaBundleAttachmentNotSupported.Validate(),
            (betaBundleOnCall) => betaBundleOnCall.Validate(),
            (betaPluginLimitExceeded) => betaPluginLimitExceeded.Validate(),
            (betaPluginNotAvailable) => betaPluginNotAvailable.Validate(),
            (betaRepositoryLimitExceeded) => betaRepositoryLimitExceeded.Validate(),
            (betaRepositoryNotAvailable) => betaRepositoryNotAvailable.Validate(),
            (betaRepositoryReadOnly) => betaRepositoryReadOnly.Validate(),
            (betaRepositoryRenamed) => betaRepositoryRenamed.Validate(),
            (betaRepositoryWritable) => betaRepositoryWritable.Validate(),
            (betaCredentialAuthRequired) => betaCredentialAuthRequired.Validate(),
            (betaCredentialHostNotAllowed) => betaCredentialHostNotAllowed.Validate(),
            (betaCredentialHostRestricted) => betaCredentialHostRestricted.Validate(),
            (betaCredentialLimitExceeded) => betaCredentialLimitExceeded.Validate(),
            (betaCredentialAlreadyExists) => betaCredentialAlreadyExists.Validate(),
            (betaCredentialHostInUse) => betaCredentialHostInUse.Validate(),
            (betaCredentialReadOnly) => betaCredentialReadOnly.Validate(),
            (betaClaudeTagCredentialsNotEnabled) => betaClaudeTagCredentialsNotEnabled.Validate(),
            (betaDomainLimitExceeded) => betaDomainLimitExceeded.Validate(),
            (betaDomainAlreadyExists) => betaDomainAlreadyExists.Validate(),
            (betaDomainReadOnly) => betaDomainReadOnly.Validate()
        );
    }

    public virtual bool Equals(ErrorDetails? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    internal override bool OwnsJson() => this._element.OwnsJson(this.Value);

    internal void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options) =>
        this._element.WriteTo(this.Value, writer, options);

    int VariantIndex()
    {
        return this.Value switch
        {
            Messages::AvailableToolsLimitExceededErrorDetails _ => 0,
            ClaudeCodeKeyCreatorNotMemberErrorDetails _ => 1,
            ClaudeCodeVersionTooOldErrorDetails _ => 2,
            CmekKeyDisabledErrorDetails _ => 3,
            CmekKeyNetworkBlockedErrorDetails _ => 4,
            CmekNotApprovedErrorDetails _ => 5,
            Messages::CompactionBlockAmbiguousErrorDetails _ => 6,
            Messages::CompactionBlockMisplacedErrorDetails _ => 7,
            Messages::CompactionContentMismatchErrorDetails _ => 8,
            Messages::CompactionIncompleteTurnErrorDetails _ => 9,
            Messages::CompactionNothingToSummarizeErrorDetails _ => 10,
            Messages::CompactionSignatureInvalidErrorDetails _ => 11,
            Messages::CompactionTooManyToolReferencesErrorDetails _ => 12,
            Messages::CompactionToolChangesMismatchErrorDetails _ => 13,
            Messages::ImageDimensionsTooLargeErrorDetails _ => 14,
            InferenceGeoRequiredErrorDetails _ => 15,
            Messages::MediaDownloadFailedErrorDetails _ => 16,
            Messages::MediaProcessingFailedErrorDetails _ => 17,
            OrganizationOnHoldErrorDetails _ => 18,
            OrganizationUrlFetchDisabledErrorDetails _ => 19,
            RequestBodyEncodingInvalidErrorDetails _ => 20,
            RequestBodyEncodingUnsupportedErrorDetails _ => 21,
            RequestJsonValuesLimitExceededErrorDetails _ => 22,
            Messages::ThreadAlreadyContinuedErrorDetails _ => 23,
            Messages::ThreadContinueInFlightErrorDetails _ => 24,
            Messages::ThreadFingerprintMismatchErrorDetails _ => 25,
            Messages::ThreadUnsupportedRequestErrorDetails _ => 26,
            Messages::ToolNameConflictErrorDetails _ => 27,
            Messages::ToolReferenceUnresolvedErrorDetails _ => 28,
            UserProfileRequiredErrorDetails _ => 29,
            LinkedOrganizationBillingUnavailableErrorDetails _ => 30,
            LinkedOrganizationSpendLimitReachedErrorDetails _ => 31,
            LinkedBillingRequiredErrorDetails _ => 32,
            OrganizationMediaUrlsDisabledErrorDetails _ => 33,
            UserProfileBillingNotAuthorizedErrorDetails _ => 34,
            UserProfileNotBillableErrorDetails _ => 35,
            Messages::ThreadNotFoundErrorDetails _ => 36,
            Skills::SkillReadBlockedUndecryptableErrorDetails _ => 37,
            RequestBodyTooLargeAfterDecodingErrorDetails _ => 38,
            ContractSpendLimitReachedErrorDetails _ => 39,
            EnforcedSpendLimitReachedErrorDetails _ => 40,
            RampLimitExceededErrorDetails _ => 41,
            Messages::SchemaCompilationRateLimitExceededErrorDetails _ => 42,
            CmekKeyUnreachableErrorDetails _ => 43,
            StorageNotReadyErrorDetails _ => 44,
            Messages::CompactionUnavailableErrorDetails _ => 45,
            Messages::DocumentTextLimitExceededErrorDetails _ => 46,
            WorkspaceHumanReviewDisabledErrorDetails _ => 47,
            Files::StorageQuotaExceededErrorDetails _ => 48,
            Files::FileNotDownloadableErrorDetails _ => 49,
            Files::FileExpiredErrorDetails _ => 50,
            CmekContextUnavailableErrorDetails _ => 51,
            ApiKeys::OrgApiKeyLimitExceededErrorDetails _ => 52,
            ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails _ => 53,
            ApiKeyRequesterUnconfirmedErrorDetails _ => 54,
            SandboxEgressRestrictedErrorDetails _ => 55,
            UserProfileNotFoundErrorDetails _ => 56,
            ExternalKeyInWorkspacePolicyErrorDetails _ => 57,
            AlreadyMemberErrorDetails _ => 58,
            CannotInviteEmailsWithUnverifiedDomainsErrorDetails _ => 59,
            EmailDomainNotAllowedErrorDetails _ => 60,
            InviteAlreadyExistsErrorDetails _ => 61,
            OrgMemberLimitExceededErrorDetails _ => 62,
            RbacGroupGrantsOwnerAccessErrorDetails _ => 63,
            RbacGroupOwnerAccessUnconfirmedErrorDetails _ => 64,
            CannotRemoveLastMemberErrorDetails _ => 65,
            ConcurrentMembershipChangeErrorDetails _ => 66,
            ExternalKeyValidationFailedErrorDetails _ => 67,
            ExternalKeyValidationTimedOutErrorDetails _ => 68,
            KeyProfileMismatchErrorDetails _ => 69,
            WorkspacePolicyViolationErrorDetails _ => 70,
            ExternalKeyChangedErrorDetails _ => 71,
            WorkspaceCreatedIncompleteErrorDetails _ => 72,
            BaaConfirmationRequiredErrorDetails _ => 73,
            StorageProfileMismatchErrorDetails _ => 74,
            UserProfileClearedErrorDetails _ => 75,
            ChangeOutcomeUnknownErrorDetails _ => 76,
            StorageAttachedDuringArchiveErrorDetails _ => 77,
            WorkspaceMemberLimitExceededErrorDetails _ => 78,
            ComplianceApiInUseErrorDetails _ => 79,
            OrganizationTypeNotSupportedErrorDetails _ => 80,
            ParentOrganizationRequiredErrorDetails _ => 81,
            RbacRoleNotFoundErrorDetails _ => 82,
            UnsupportedCharsetErrorDetails _ => 83,
            PluginNameTakenErrorDetails _ => 84,
            SkillNameTakenErrorDetails _ => 85,
            RegistrationPendingErrorDetails _ => 86,
            ScanFailedErrorDetails _ => 87,
            ScanPendingErrorDetails _ => 88,
            BetaMcpServerNameInvalidErrorDetails _ => 89,
            BetaMessages::BetaResumptionRequestChangedErrorDetails _ => 90,
            BetaMessages::BetaResumptionTokenInvalidErrorDetails _ => 91,
            BetaMessages::BetaResumptionTokenRequiredErrorDetails _ => 92,
            BetaMessages::BetaResumptionTokenUnusableErrorDetails _ => 93,
            BetaOrganizationMcpServersDisabledErrorDetails _ => 94,
            BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails _ => 95,
            Environments::BetaEnvironmentCreateDisabledErrorDetails _ => 96,
            Environments::BetaEnvironmentArchivedErrorDetails _ => 97,
            Environments::BetaInvalidConfigTypeChangeErrorDetails _ => 98,
            Environments::BetaEnvironmentUpdateDisabledErrorDetails _ => 99,
            BetaHeartbeatPreconditionFailedErrorDetails _ => 100,
            Environments::BetaInvalidMetadataErrorDetails _ => 101,
            BetaAuthorizationCheckUnavailableErrorDetails _ => 102,
            BetaEligibilityListNotFoundErrorDetails _ => 103,
            BetaEligibilityListFileRetiredErrorDetails _ => 104,
            BetaGrantRequiredErrorDetails _ => 105,
            BetaOrganizationNotEligibleErrorDetails _ => 106,
            BetaProviderNotAllowedErrorDetails _ => 107,
            BetaUnsupportedRegionErrorDetails _ => 108,
            BetaStorageAlreadyRegisteredErrorDetails _ => 109,
            BetaInvalidStorageArnErrorDetails _ => 110,
            BetaExternalStorageInUseErrorDetails _ => 111,
            BetaExternalStorageInWorkspacePolicyErrorDetails _ => 112,
            BetaStorageVerificationFailedErrorDetails _ => 113,
            BetaExternalKeyNotFoundErrorDetails _ => 114,
            BetaExternalKeyProviderMismatchErrorDetails _ => 115,
            BetaGcpProjectNotVerifiedErrorDetails _ => 116,
            BetaRegionNotSupportedErrorDetails _ => 117,
            BetaStorageNotApprovedErrorDetails _ => 118,
            BetaGcpProjectControlledByAnotherOrganizationErrorDetails _ => 119,
            BetaStorageInUseErrorDetails _ => 120,
            BetaCannotSignOutPrimaryOwnerErrorDetails _ => 121,
            BetaCannotSignOutSelfErrorDetails _ => 122,
            BetaOrganizationNotEnrolledInBetaErrorDetails _ => 123,
            BetaCannotSignOutManagedMemberErrorDetails _ => 124,
            BetaCannotSignOutMembershipAdminErrorDetails _ => 125,
            BetaCannotSignOutOwnerErrorDetails _ => 126,
            BetaCannotSignOutPrivilegedMemberErrorDetails _ => 127,
            BetaApprovalRequiredErrorDetails _ => 128,
            BetaExternalStorageNotAvailableErrorDetails _ => 129,
            BetaHumanReviewNotAvailableErrorDetails _ => 130,
            Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails _ => 131,
            BetaStorageCapacityReachedErrorDetails _ => 132,
            BetaStorageNotAttachableErrorDetails _ => 133,
            Workspaces::BetaTranscriptsStorageRequiredErrorDetails _ => 134,
            BetaStorageAttachLimitReachedErrorDetails _ => 135,
            BetaStorageProfileStillRequiredErrorDetails _ => 136,
            BetaStorageChangedConcurrentlyErrorDetails _ => 137,
            Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails _ => 138,
            BetaIPNotInAllowedRangeErrorDetails _ => 139,
            BetaIPAllowlistCannotRemoveLastRangeErrorDetails _ => 140,
            BetaIPAllowlistDuplicateRangeErrorDetails _ => 141,
            BetaIPAllowlistRangeTooBroadErrorDetails _ => 142,
            BetaIPAllowlistTooManyChangesErrorDetails _ => 143,
            BetaIPAllowlistTooManyRangesErrorDetails _ => 144,
            BetaIPAllowlistWouldLockOutErrorDetails _ => 145,
            BetaIPAllowlistChangesDisabledErrorDetails _ => 146,
            BetaIPAllowlistBusyErrorDetails _ => 147,
            BetaIPAllowlistVersionMismatchErrorDetails _ => 148,
            BetaReportPageTooLargeErrorDetails _ => 149,
            BetaTooManyReportGroupsErrorDetails _ => 150,
            BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails _ => 151,
            BetaTooManyConnectorsErrorDetails _ => 152,
            BetaTooManyConnectorRequestsErrorDetails _ => 153,
            BetaConnectorPreviouslyRemovedErrorDetails _ => 154,
            BetaConnectorRequestDeniedErrorDetails _ => 155,
            BetaConnectorRequiresSetupErrorDetails _ => 156,
            BetaConnectorUnavailableErrorDetails _ => 157,
            BetaLegalAttestationRequiredErrorDetails _ => 158,
            BetaBlockNotRemovedErrorDetails _ => 159,
            BetaConnectorRequestApprovedErrorDetails _ => 160,
            BetaBlockNotRecordedErrorDetails _ => 161,
            BetaTagKeyNotListErrorDetails _ => 162,
            BetaInvalidTagValueErrorDetails _ => 163,
            BetaTagKeyArchivedErrorDetails _ => 164,
            BetaTooManyListedTagValuesErrorDetails _ => 165,
            BetaTagValueArchivedErrorDetails _ => 166,
            BetaTagValueNotOnListErrorDetails _ => 167,
            BetaTooManyUnlistedTagValuesErrorDetails _ => 168,
            BetaUnknownTagKeyErrorDetails _ => 169,
            BetaRequestBodyTimeoutErrorDetails _ => 170,
            BetaSettingsDocumentLimitExceededErrorDetails _ => 171,
            BetaSettingsHistoryLimitExceededErrorDetails _ => 172,
            BetaCmekFeatureUnsupportedErrorDetails _ => 173,
            BetaRbacGroupManagedSettingsNotFoundErrorDetails _ => 174,
            BetaRbacGroupOrderLimitExceededErrorDetails _ => 175,
            BetaRbacGroupNotFoundErrorDetails _ => 176,
            BetaSlackChannelSetUpSettingsRefusedErrorDetails _ => 177,
            BetaApiKeyScopeMissingErrorDetails _ => 178,
            BetaClaudeTagWritesNotEnabledErrorDetails _ => 179,
            BetaComplianceConfigurationRestrictedErrorDetails _ => 180,
            BetaOrganizationLevelScopedApiKeyRequiredErrorDetails _ => 181,
            Environments::BetaEnvironmentNotFoundErrorDetails _ => 182,
            BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails _ => 183,
            BetaSlackChannelSetUpSettingsConflictErrorDetails _ => 184,
            BetaBundleLimitExceededErrorDetails _ => 185,
            BetaCmekNotRuledOutErrorDetails _ => 186,
            BetaCmekOperationUnsupportedErrorDetails _ => 187,
            BetaRemoteSessionsNotEnabledErrorDetails _ => 188,
            BetaBundleAttachmentNotSupportedErrorDetails _ => 189,
            BetaBundleOnCallErrorDetails _ => 190,
            BetaPluginLimitExceededErrorDetails _ => 191,
            BetaPluginNotAvailableErrorDetails _ => 192,
            BetaRepositoryLimitExceededErrorDetails _ => 193,
            BetaRepositoryNotAvailableErrorDetails _ => 194,
            BetaRepositoryReadOnlyErrorDetails _ => 195,
            BetaRepositoryRenamedErrorDetails _ => 196,
            BetaRepositoryWritableErrorDetails _ => 197,
            BetaCredentialAuthRequiredErrorDetails _ => 198,
            BetaCredentialHostNotAllowedErrorDetails _ => 199,
            BetaCredentialHostRestrictedErrorDetails _ => 200,
            BetaCredentialLimitExceededErrorDetails _ => 201,
            BetaCredentialAlreadyExistsErrorDetails _ => 202,
            BetaCredentialHostInUseErrorDetails _ => 203,
            BetaCredentialReadOnlyErrorDetails _ => 204,
            BetaClaudeTagCredentialsNotEnabledErrorDetails _ => 205,
            BetaDomainLimitExceededErrorDetails _ => 206,
            BetaDomainAlreadyExistsErrorDetails _ => 207,
            BetaDomainReadOnlyErrorDetails _ => 208,
            _ => -1,
        };
    }
}

sealed class ErrorDetailsConverter : JsonConverter<ErrorDetails>
{
    public override ErrorDetails? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonElement.ParseValue(ref reader);
        string? errorCode;
        try
        {
            errorCode = element.GetProperty("error_code").GetString();
        }
        catch
        {
            errorCode = null;
        }

        switch (errorCode)
        {
            case "available_tools_limit_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::AvailableToolsLimitExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "claude_code_key_creator_not_member":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<ClaudeCodeKeyCreatorNotMemberErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "claude_code_version_too_old":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<ClaudeCodeVersionTooOldErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "cmek_key_disabled":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CmekKeyDisabledErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "cmek_key_network_blocked":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CmekKeyNetworkBlockedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "cmek_not_approved":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CmekNotApprovedErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "compaction_block_ambiguous":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::CompactionBlockAmbiguousErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "compaction_block_misplaced":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::CompactionBlockMisplacedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "compaction_content_mismatch":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::CompactionContentMismatchErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "compaction_incomplete_turn":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::CompactionIncompleteTurnErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "compaction_nothing_to_summarize":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::CompactionNothingToSummarizeErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "compaction_signature_invalid":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::CompactionSignatureInvalidErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "compaction_too_many_tool_references":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::CompactionTooManyToolReferencesErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "compaction_tool_changes_mismatch":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::CompactionToolChangesMismatchErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "image_dimensions_too_large":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::ImageDimensionsTooLargeErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "inference_geo_required":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<InferenceGeoRequiredErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "media_download_failed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::MediaDownloadFailedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "media_processing_failed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::MediaProcessingFailedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "organization_on_hold":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<OrganizationOnHoldErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "organization_url_fetch_disabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<OrganizationUrlFetchDisabledErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "request_body_encoding_invalid":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<RequestBodyEncodingInvalidErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "request_body_encoding_unsupported":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<RequestBodyEncodingUnsupportedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "request_json_values_limit_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<RequestJsonValuesLimitExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "thread_already_continued":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::ThreadAlreadyContinuedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "thread_continue_in_flight":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::ThreadContinueInFlightErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "thread_fingerprint_mismatch":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::ThreadFingerprintMismatchErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "thread_unsupported_request":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::ThreadUnsupportedRequestErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "tool_name_conflict":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::ToolNameConflictErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "tool_reference_unresolved":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::ToolReferenceUnresolvedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "user_profile_required":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UserProfileRequiredErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "linked_organization_billing_unavailable":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<LinkedOrganizationBillingUnavailableErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "linked_organization_spend_limit_reached":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<LinkedOrganizationSpendLimitReachedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "linked_billing_required":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<LinkedBillingRequiredErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "organization_media_urls_disabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<OrganizationMediaUrlsDisabledErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "user_profile_billing_not_authorized":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<UserProfileBillingNotAuthorizedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "user_profile_not_billable":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<UserProfileNotBillableErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "thread_not_found":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::ThreadNotFoundErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "skill_read_blocked_undecryptable":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Skills::SkillReadBlockedUndecryptableErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "request_body_too_large_after_decoding":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<RequestBodyTooLargeAfterDecodingErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "contract_spend_limit_reached":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<ContractSpendLimitReachedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "enforced_spend_limit_reached":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<EnforcedSpendLimitReachedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "ramp_limit_exceeded":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<RampLimitExceededErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "schema_compilation_rate_limit_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::SchemaCompilationRateLimitExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "cmek_key_unreachable":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CmekKeyUnreachableErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "storage_not_ready":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<StorageNotReadyErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "compaction_unavailable":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::CompactionUnavailableErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "document_text_limit_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Messages::DocumentTextLimitExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "workspace_human_review_disabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<WorkspaceHumanReviewDisabledErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "storage_quota_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Files::StorageQuotaExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "file_not_downloadable":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Files::FileNotDownloadableErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "file_expired":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<Files::FileExpiredErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "cmek_context_unavailable":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CmekContextUnavailableErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "org_api_key_limit_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<ApiKeys::OrgApiKeyLimitExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "workspace_api_key_limit_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<ApiKeys::WorkspaceApiKeyLimitExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "api_key_requester_unconfirmed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<ApiKeyRequesterUnconfirmedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "sandbox_egress_restricted":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<SandboxEgressRestrictedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "user_profile_not_found":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UserProfileNotFoundErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "external_key_in_workspace_policy":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<ExternalKeyInWorkspacePolicyErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "already_member":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<AlreadyMemberErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "cannot_invite_emails_with_unverified_domains":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CannotInviteEmailsWithUnverifiedDomainsErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "email_domain_not_allowed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<EmailDomainNotAllowedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "invite_already_exists":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<InviteAlreadyExistsErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "org_member_limit_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<OrgMemberLimitExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "rbac_group_grants_owner_access":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<RbacGroupGrantsOwnerAccessErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "rbac_group_owner_access_unconfirmed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<RbacGroupOwnerAccessUnconfirmedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "cannot_remove_last_member":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CannotRemoveLastMemberErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "concurrent_membership_change":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<ConcurrentMembershipChangeErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "external_key_validation_failed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<ExternalKeyValidationFailedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "external_key_validation_timed_out":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<ExternalKeyValidationTimedOutErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "key_profile_mismatch":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<KeyProfileMismatchErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "workspace_policy_violation":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<WorkspacePolicyViolationErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "external_key_changed":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ExternalKeyChangedErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "workspace_created_incomplete":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<WorkspaceCreatedIncompleteErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "baa_confirmation_required":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BaaConfirmationRequiredErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "storage_profile_mismatch":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<StorageProfileMismatchErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "user_profile_cleared":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UserProfileClearedErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "change_outcome_unknown":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ChangeOutcomeUnknownErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "storage_attached_during_archive":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<StorageAttachedDuringArchiveErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "workspace_member_limit_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<WorkspaceMemberLimitExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "compliance_api_in_use":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ComplianceApiInUseErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "organization_type_not_supported":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<OrganizationTypeNotSupportedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "parent_organization_required":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<ParentOrganizationRequiredErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "rbac_role_not_found":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<RbacRoleNotFoundErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "unsupported_charset":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UnsupportedCharsetErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "plugin_name_taken":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<PluginNameTakenErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "skill_name_taken":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<SkillNameTakenErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "registration_pending":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<RegistrationPendingErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "scan_failed":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ScanFailedErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "scan_pending":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ScanPendingErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "mcp_server_name_invalid":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaMcpServerNameInvalidErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "resumption_request_changed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaMessages::BetaResumptionRequestChangedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "resumption_token_invalid":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaMessages::BetaResumptionTokenInvalidErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "resumption_token_required":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaMessages::BetaResumptionTokenRequiredErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "resumption_token_unusable":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaMessages::BetaResumptionTokenUnusableErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "organization_mcp_servers_disabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaOrganizationMcpServersDisabledErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "resumption_token_check_unavailable":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaMessages::BetaResumptionTokenCheckUnavailableErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "environment_create_disabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Environments::BetaEnvironmentCreateDisabledErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "environment_archived":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Environments::BetaEnvironmentArchivedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "invalid_config_type_change":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Environments::BetaInvalidConfigTypeChangeErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "environment_update_disabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Environments::BetaEnvironmentUpdateDisabledErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "heartbeat_precondition_failed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaHeartbeatPreconditionFailedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "invalid_metadata":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Environments::BetaInvalidMetadataErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "authorization_check_unavailable":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaAuthorizationCheckUnavailableErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "eligibility_list_not_found":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaEligibilityListNotFoundErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "eligibility_list_file_retired":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaEligibilityListFileRetiredErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "grant_required":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaGrantRequiredErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "organization_not_eligible":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaOrganizationNotEligibleErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "provider_not_allowed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaProviderNotAllowedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "unsupported_region":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaUnsupportedRegionErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "storage_already_registered":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaStorageAlreadyRegisteredErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "invalid_storage_arn":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaInvalidStorageArnErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "external_storage_in_use":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaExternalStorageInUseErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "external_storage_in_workspace_policy":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaExternalStorageInWorkspacePolicyErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "storage_verification_failed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaStorageVerificationFailedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "external_key_not_found":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaExternalKeyNotFoundErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "external_key_provider_mismatch":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaExternalKeyProviderMismatchErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "gcp_project_not_verified":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaGcpProjectNotVerifiedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "region_not_supported":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaRegionNotSupportedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "storage_not_approved":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaStorageNotApprovedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "gcp_project_controlled_by_another_organization":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaGcpProjectControlledByAnotherOrganizationErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "storage_in_use":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaStorageInUseErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "cannot_sign_out_primary_owner":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCannotSignOutPrimaryOwnerErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "cannot_sign_out_self":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCannotSignOutSelfErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "organization_not_enrolled_in_beta":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaOrganizationNotEnrolledInBetaErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "cannot_sign_out_managed_member":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCannotSignOutManagedMemberErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "cannot_sign_out_membership_admin":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCannotSignOutMembershipAdminErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "cannot_sign_out_owner":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCannotSignOutOwnerErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "cannot_sign_out_privileged_member":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCannotSignOutPrivilegedMemberErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "approval_required":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaApprovalRequiredErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "external_storage_not_available":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaExternalStorageNotAvailableErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "human_review_not_available":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaHumanReviewNotAvailableErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "human_review_on_with_external_storage":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Workspaces::BetaHumanReviewOnWithExternalStorageErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "storage_capacity_reached":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaStorageCapacityReachedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "storage_not_attachable":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaStorageNotAttachableErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "transcripts_storage_required":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Workspaces::BetaTranscriptsStorageRequiredErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "storage_attach_limit_reached":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaStorageAttachLimitReachedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "storage_profile_still_required":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaStorageProfileStillRequiredErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "storage_changed_concurrently":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaStorageChangedConcurrentlyErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "workspace_changed_concurrently":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Workspaces::BetaWorkspaceChangedConcurrentlyErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "ip_not_in_allowed_range":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaIPNotInAllowedRangeErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "ip_allowlist_cannot_remove_last_range":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaIPAllowlistCannotRemoveLastRangeErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "ip_allowlist_duplicate_range":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaIPAllowlistDuplicateRangeErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "ip_allowlist_range_too_broad":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaIPAllowlistRangeTooBroadErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "ip_allowlist_too_many_changes":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaIPAllowlistTooManyChangesErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "ip_allowlist_too_many_ranges":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaIPAllowlistTooManyRangesErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "ip_allowlist_would_lock_out":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaIPAllowlistWouldLockOutErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "ip_allowlist_changes_disabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaIPAllowlistChangesDisabledErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "ip_allowlist_busy":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaIPAllowlistBusyErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "ip_allowlist_version_mismatch":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaIPAllowlistVersionMismatchErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "report_page_too_large":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaReportPageTooLargeErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "too_many_report_groups":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaTooManyReportGroupsErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "spend_limits_admin_api_writes_not_enabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaSpendLimitsAdminApiWritesNotEnabledErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "too_many_connectors":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaTooManyConnectorsErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "too_many_connector_requests":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaTooManyConnectorRequestsErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "connector_previously_removed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaConnectorPreviouslyRemovedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "connector_request_denied":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaConnectorRequestDeniedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "connector_requires_setup":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaConnectorRequiresSetupErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "connector_unavailable":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaConnectorUnavailableErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "legal_attestation_required":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaLegalAttestationRequiredErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "block_not_removed":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaBlockNotRemovedErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "connector_request_approved":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaConnectorRequestApprovedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "block_not_recorded":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaBlockNotRecordedErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "tag_key_not_list":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaTagKeyNotListErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "invalid_tag_value":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaInvalidTagValueErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "tag_key_archived":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaTagKeyArchivedErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "too_many_listed_tag_values":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaTooManyListedTagValuesErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "tag_value_archived":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaTagValueArchivedErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "tag_value_not_on_list":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaTagValueNotOnListErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "too_many_unlisted_tag_values":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaTooManyUnlistedTagValuesErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "unknown_tag_key":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaUnknownTagKeyErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "request_body_timeout":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaRequestBodyTimeoutErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "settings_document_limit_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaSettingsDocumentLimitExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "settings_history_limit_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaSettingsHistoryLimitExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "cmek_feature_unsupported":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCmekFeatureUnsupportedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "rbac_group_managed_settings_not_found":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaRbacGroupManagedSettingsNotFoundErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "rbac_group_order_limit_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaRbacGroupOrderLimitExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "rbac_group_not_found":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaRbacGroupNotFoundErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "slack_channel_set_up_settings_refused":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaSlackChannelSetUpSettingsRefusedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "api_key_scope_missing":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaApiKeyScopeMissingErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "claude_tag_writes_not_enabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaClaudeTagWritesNotEnabledErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "compliance_configuration_restricted":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaComplianceConfigurationRestrictedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "organization_level_scoped_api_key_required":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaOrganizationLevelScopedApiKeyRequiredErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "environment_not_found":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<Environments::BetaEnvironmentNotFoundErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "slack_channel_set_up_environment_not_found":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaSlackChannelSetUpEnvironmentNotFoundErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "slack_channel_set_up_settings_conflict":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaSlackChannelSetUpSettingsConflictErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "bundle_limit_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaBundleLimitExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "cmek_not_ruled_out":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaCmekNotRuledOutErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "cmek_operation_unsupported":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCmekOperationUnsupportedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "remote_sessions_not_enabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaRemoteSessionsNotEnabledErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "bundle_attachment_not_supported":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaBundleAttachmentNotSupportedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "bundle_on_call":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaBundleOnCallErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "plugin_limit_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaPluginLimitExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "plugin_not_available":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaPluginNotAvailableErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "repository_limit_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaRepositoryLimitExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "repository_not_available":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaRepositoryNotAvailableErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "repository_read_only":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaRepositoryReadOnlyErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "repository_renamed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaRepositoryRenamedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "repository_writable":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaRepositoryWritableErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credential_auth_required":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCredentialAuthRequiredErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credential_host_not_allowed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCredentialHostNotAllowedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credential_host_restricted":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCredentialHostRestrictedErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credential_limit_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCredentialLimitExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credential_already_exists":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCredentialAlreadyExistsErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credential_host_in_use":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCredentialHostInUseErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credential_read_only":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaCredentialReadOnlyErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "claude_tag_credentials_not_enabled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaClaudeTagCredentialsNotEnabledErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "domain_limit_exceeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaDomainLimitExceededErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "domain_already_exists":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<BetaDomainAlreadyExistsErrorDetails>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "domain_read_only":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaDomainReadOnlyErrorDetails>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new ErrorDetails(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        ErrorDetails value,
        JsonSerializerOptions options
    )
    {
        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(ErrorDetailsErrorCodeConverter))]
public enum ErrorDetailsErrorCode
{
    AvailableToolsLimitExceeded = 0,
    ClaudeCodeKeyCreatorNotMember = 1,
    ClaudeCodeVersionTooOld = 2,
    CmekKeyDisabled = 3,
    CmekKeyNetworkBlocked = 4,
    CmekNotApproved = 1038548484,
    CompactionBlockAmbiguous = 5,
    CompactionBlockMisplaced = 6,
    CompactionContentMismatch = 7,
    CompactionIncompleteTurn = 8,
    CompactionNothingToSummarize = 9,
    CompactionSignatureInvalid = 10,
    CompactionTooManyToolReferences = 11,
    CompactionToolChangesMismatch = 12,
    ImageDimensionsTooLarge = 643211828,
    InferenceGeoRequired = 1184471430,
    MediaDownloadFailed = 1803038722,
    MediaProcessingFailed = 600678351,
    OrganizationOnHold = 13,
    OrganizationUrlFetchDisabled = 1454133132,
    RequestBodyEncodingInvalid = 14,
    RequestBodyEncodingUnsupported = 15,
    RequestJsonValuesLimitExceeded = 1705579921,
    ThreadAlreadyContinued = 16,
    ThreadContinueInFlight = 17,
    ThreadFingerprintMismatch = 18,
    ThreadUnsupportedRequest = 19,
    ToolNameConflict = 20,
    ToolReferenceUnresolved = 21,
    UserProfileRequired = 22,
    LinkedOrganizationBillingUnavailable = 23,
    LinkedOrganizationSpendLimitReached = 24,
    LinkedBillingRequired = 1904427794,
    OrganizationMediaUrlsDisabled = 1075490380,
    UserProfileBillingNotAuthorized = 25,
    UserProfileNotBillable = 26,
    ThreadNotFound = 27,
    SkillReadBlockedUndecryptable = 28,
    RequestBodyTooLargeAfterDecoding = 29,
    ContractSpendLimitReached = 30,
    EnforcedSpendLimitReached = 31,
    RampLimitExceeded = 32,
    SchemaCompilationRateLimitExceeded = 1923338202,
    CmekKeyUnreachable = 33,
    StorageNotReady = 534107173,
    CompactionUnavailable = 34,
    DocumentTextLimitExceeded = 252495999,
    WorkspaceHumanReviewDisabled = 668512369,
    StorageQuotaExceeded = 35,
    FileNotDownloadable = 36,
    FileExpired = 37,
    CmekContextUnavailable = 38,
    OrgApiKeyLimitExceeded = 39,
    WorkspaceApiKeyLimitExceeded = 40,
    ApiKeyRequesterUnconfirmed = 922615582,
    SandboxEgressRestricted = 41,
    UserProfileNotFound = 42,
    ExternalKeyInWorkspacePolicy = 43,
    AlreadyMember = 44,
    CannotInviteEmailsWithUnverifiedDomains = 45,
    EmailDomainNotAllowed = 46,
    InviteAlreadyExists = 47,
    OrgMemberLimitExceeded = 48,
    RbacGroupGrantsOwnerAccess = 49,
    RbacGroupOwnerAccessUnconfirmed = 50,
    CannotRemoveLastMember = 51,
    ConcurrentMembershipChange = 52,
    ExternalKeyValidationFailed = 53,
    ExternalKeyValidationTimedOut = 54,
    KeyProfileMismatch = 55,
    WorkspacePolicyViolation = 56,
    ExternalKeyChanged = 57,
    WorkspaceCreatedIncomplete = 724555190,
    BaaConfirmationRequired = 1927025541,
    StorageProfileMismatch = 679510682,
    UserProfileCleared = 1274031717,
    ChangeOutcomeUnknown = 538157612,
    StorageAttachedDuringArchive = 492893123,
    WorkspaceMemberLimitExceeded = 58,
    ComplianceApiInUse = 319972089,
    OrganizationTypeNotSupported = 59,
    ParentOrganizationRequired = 60,
    RbacRoleNotFound = 61,
    UnsupportedCharset = 76,
    PluginNameTaken = 77,
    SkillNameTaken = 78,
    RegistrationPending = 79,
    ScanFailed = 80,
    ScanPending = 81,
    McpServerNameInvalid = 1186859428,
    ResumptionRequestChanged = 759023239,
    ResumptionTokenInvalid = 277451311,
    ResumptionTokenRequired = 2075776301,
    ResumptionTokenUnusable = 2125359790,
    OrganizationMcpServersDisabled = 2119587580,
    ResumptionTokenCheckUnavailable = 1700468013,
    EnvironmentCreateDisabled = 62,
    EnvironmentArchived = 63,
    InvalidConfigTypeChange = 64,
    EnvironmentUpdateDisabled = 65,
    HeartbeatPreconditionFailed = 66,
    InvalidMetadata = 67,
    AuthorizationCheckUnavailable = 479660100,
    EligibilityListNotFound = 805478569,
    EligibilityListFileRetired = 1167985769,
    GrantRequired = 1832381458,
    OrganizationNotEligible = 473330095,
    ProviderNotAllowed = 1396900855,
    UnsupportedRegion = 2119195443,
    StorageAlreadyRegistered = 1005495766,
    InvalidStorageArn = 2026729190,
    ExternalStorageInUse = 1557296840,
    ExternalStorageInWorkspacePolicy = 1392417940,
    StorageVerificationFailed = 2088159786,
    ExternalKeyNotFound = 1658390889,
    ExternalKeyProviderMismatch = 1506305217,
    GcpProjectNotVerified = 320507479,
    RegionNotSupported = 796967125,
    StorageNotApproved = 954219448,
    GcpProjectControlledByAnotherOrganization = 397868983,
    StorageInUse = 1815481125,
    CannotSignOutPrimaryOwner = 68,
    CannotSignOutSelf = 69,
    OrganizationNotEnrolledInBeta = 70,
    CannotSignOutManagedMember = 71,
    CannotSignOutMembershipAdmin = 72,
    CannotSignOutOwner = 73,
    CannotSignOutPrivilegedMember = 74,
    ApprovalRequired = 311948738,
    ExternalStorageNotAvailable = 1659550957,
    HumanReviewNotAvailable = 42139857,
    HumanReviewOnWithExternalStorage = 1172875179,
    StorageCapacityReached = 2081805101,
    StorageNotAttachable = 681479952,
    TranscriptsStorageRequired = 1311301351,
    StorageAttachLimitReached = 1233466145,
    StorageProfileStillRequired = 488961029,
    StorageChangedConcurrently = 1131762667,
    WorkspaceChangedConcurrently = 1043618038,
    IPNotInAllowedRange = 587095783,
    IPAllowlistCannotRemoveLastRange = 209349061,
    IPAllowlistDuplicateRange = 1433083178,
    IPAllowlistRangeTooBroad = 2003919063,
    IPAllowlistTooManyChanges = 8708497,
    IPAllowlistTooManyRanges = 670695816,
    IPAllowlistWouldLockOut = 1935194151,
    IPAllowlistChangesDisabled = 683837239,
    IPAllowlistBusy = 470067474,
    IPAllowlistVersionMismatch = 1294497933,
    ReportPageTooLarge = 1839073878,
    TooManyReportGroups = 742100333,
    SpendLimitsAdminApiWritesNotEnabled = 75,
    TooManyConnectors = 503410607,
    TooManyConnectorRequests = 1355190543,
    ConnectorPreviouslyRemoved = 356295432,
    ConnectorRequestDenied = 1469493993,
    ConnectorRequiresSetup = 1668827077,
    ConnectorUnavailable = 1736607202,
    LegalAttestationRequired = 2071474109,
    BlockNotRemoved = 1562048944,
    ConnectorRequestApproved = 1768217817,
    BlockNotRecorded = 1404885692,
    TagKeyNotList = 69894102,
    InvalidTagValue = 620051946,
    TagKeyArchived = 199075331,
    TooManyListedTagValues = 596264464,
    TagValueArchived = 1546351146,
    TagValueNotOnList = 1459489503,
    TooManyUnlistedTagValues = 733669282,
    UnknownTagKey = 1412909597,
    RequestBodyTimeout = 82,
    SettingsDocumentLimitExceeded = 83,
    SettingsHistoryLimitExceeded = 84,
    CmekFeatureUnsupported = 85,
    RbacGroupManagedSettingsNotFound = 86,
    RbacGroupOrderLimitExceeded = 87,
    RbacGroupNotFound = 88,
    SlackChannelSetUpSettingsRefused = 89,
    ApiKeyScopeMissing = 90,
    ClaudeTagWritesNotEnabled = 91,
    ComplianceConfigurationRestricted = 92,
    OrganizationLevelScopedApiKeyRequired = 93,
    EnvironmentNotFound = 94,
    SlackChannelSetUpEnvironmentNotFound = 95,
    SlackChannelSetUpSettingsConflict = 96,
    BundleLimitExceeded = 204297133,
    CmekNotRuledOut = 2079387732,
    CmekOperationUnsupported = 621016883,
    RemoteSessionsNotEnabled = 1707623115,
    BundleAttachmentNotSupported = 97,
    BundleOnCall = 98,
    PluginLimitExceeded = 1734397026,
    PluginNotAvailable = 544599364,
    RepositoryLimitExceeded = 1155042771,
    RepositoryNotAvailable = 406078499,
    RepositoryReadOnly = 12211854,
    RepositoryRenamed = 455353979,
    RepositoryWritable = 1564829779,
    CredentialAuthRequired = 1011412296,
    CredentialHostNotAllowed = 1899529415,
    CredentialHostRestricted = 1138061299,
    CredentialLimitExceeded = 467701302,
    CredentialAlreadyExists = 620682391,
    CredentialHostInUse = 1904050639,
    CredentialReadOnly = 2032550300,
    ClaudeTagCredentialsNotEnabled = 37450694,
    DomainLimitExceeded = 1597657822,
    DomainAlreadyExists = 1912518322,
    DomainReadOnly = 1455849651,
}

sealed class ErrorDetailsErrorCodeConverter : JsonConverter<ErrorDetailsErrorCode>
{
    public override ErrorDetailsErrorCode Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "available_tools_limit_exceeded" => ErrorDetailsErrorCode.AvailableToolsLimitExceeded,
            "claude_code_key_creator_not_member" =>
                ErrorDetailsErrorCode.ClaudeCodeKeyCreatorNotMember,
            "claude_code_version_too_old" => ErrorDetailsErrorCode.ClaudeCodeVersionTooOld,
            "cmek_key_disabled" => ErrorDetailsErrorCode.CmekKeyDisabled,
            "cmek_key_network_blocked" => ErrorDetailsErrorCode.CmekKeyNetworkBlocked,
            "cmek_not_approved" => ErrorDetailsErrorCode.CmekNotApproved,
            "compaction_block_ambiguous" => ErrorDetailsErrorCode.CompactionBlockAmbiguous,
            "compaction_block_misplaced" => ErrorDetailsErrorCode.CompactionBlockMisplaced,
            "compaction_content_mismatch" => ErrorDetailsErrorCode.CompactionContentMismatch,
            "compaction_incomplete_turn" => ErrorDetailsErrorCode.CompactionIncompleteTurn,
            "compaction_nothing_to_summarize" => ErrorDetailsErrorCode.CompactionNothingToSummarize,
            "compaction_signature_invalid" => ErrorDetailsErrorCode.CompactionSignatureInvalid,
            "compaction_too_many_tool_references" =>
                ErrorDetailsErrorCode.CompactionTooManyToolReferences,
            "compaction_tool_changes_mismatch" =>
                ErrorDetailsErrorCode.CompactionToolChangesMismatch,
            "image_dimensions_too_large" => ErrorDetailsErrorCode.ImageDimensionsTooLarge,
            "inference_geo_required" => ErrorDetailsErrorCode.InferenceGeoRequired,
            "media_download_failed" => ErrorDetailsErrorCode.MediaDownloadFailed,
            "media_processing_failed" => ErrorDetailsErrorCode.MediaProcessingFailed,
            "organization_on_hold" => ErrorDetailsErrorCode.OrganizationOnHold,
            "organization_url_fetch_disabled" => ErrorDetailsErrorCode.OrganizationUrlFetchDisabled,
            "request_body_encoding_invalid" => ErrorDetailsErrorCode.RequestBodyEncodingInvalid,
            "request_body_encoding_unsupported" =>
                ErrorDetailsErrorCode.RequestBodyEncodingUnsupported,
            "request_json_values_limit_exceeded" =>
                ErrorDetailsErrorCode.RequestJsonValuesLimitExceeded,
            "thread_already_continued" => ErrorDetailsErrorCode.ThreadAlreadyContinued,
            "thread_continue_in_flight" => ErrorDetailsErrorCode.ThreadContinueInFlight,
            "thread_fingerprint_mismatch" => ErrorDetailsErrorCode.ThreadFingerprintMismatch,
            "thread_unsupported_request" => ErrorDetailsErrorCode.ThreadUnsupportedRequest,
            "tool_name_conflict" => ErrorDetailsErrorCode.ToolNameConflict,
            "tool_reference_unresolved" => ErrorDetailsErrorCode.ToolReferenceUnresolved,
            "user_profile_required" => ErrorDetailsErrorCode.UserProfileRequired,
            "linked_organization_billing_unavailable" =>
                ErrorDetailsErrorCode.LinkedOrganizationBillingUnavailable,
            "linked_organization_spend_limit_reached" =>
                ErrorDetailsErrorCode.LinkedOrganizationSpendLimitReached,
            "linked_billing_required" => ErrorDetailsErrorCode.LinkedBillingRequired,
            "organization_media_urls_disabled" =>
                ErrorDetailsErrorCode.OrganizationMediaUrlsDisabled,
            "user_profile_billing_not_authorized" =>
                ErrorDetailsErrorCode.UserProfileBillingNotAuthorized,
            "user_profile_not_billable" => ErrorDetailsErrorCode.UserProfileNotBillable,
            "thread_not_found" => ErrorDetailsErrorCode.ThreadNotFound,
            "skill_read_blocked_undecryptable" =>
                ErrorDetailsErrorCode.SkillReadBlockedUndecryptable,
            "request_body_too_large_after_decoding" =>
                ErrorDetailsErrorCode.RequestBodyTooLargeAfterDecoding,
            "contract_spend_limit_reached" => ErrorDetailsErrorCode.ContractSpendLimitReached,
            "enforced_spend_limit_reached" => ErrorDetailsErrorCode.EnforcedSpendLimitReached,
            "ramp_limit_exceeded" => ErrorDetailsErrorCode.RampLimitExceeded,
            "schema_compilation_rate_limit_exceeded" =>
                ErrorDetailsErrorCode.SchemaCompilationRateLimitExceeded,
            "cmek_key_unreachable" => ErrorDetailsErrorCode.CmekKeyUnreachable,
            "storage_not_ready" => ErrorDetailsErrorCode.StorageNotReady,
            "compaction_unavailable" => ErrorDetailsErrorCode.CompactionUnavailable,
            "document_text_limit_exceeded" => ErrorDetailsErrorCode.DocumentTextLimitExceeded,
            "workspace_human_review_disabled" => ErrorDetailsErrorCode.WorkspaceHumanReviewDisabled,
            "storage_quota_exceeded" => ErrorDetailsErrorCode.StorageQuotaExceeded,
            "file_not_downloadable" => ErrorDetailsErrorCode.FileNotDownloadable,
            "file_expired" => ErrorDetailsErrorCode.FileExpired,
            "cmek_context_unavailable" => ErrorDetailsErrorCode.CmekContextUnavailable,
            "org_api_key_limit_exceeded" => ErrorDetailsErrorCode.OrgApiKeyLimitExceeded,
            "workspace_api_key_limit_exceeded" =>
                ErrorDetailsErrorCode.WorkspaceApiKeyLimitExceeded,
            "api_key_requester_unconfirmed" => ErrorDetailsErrorCode.ApiKeyRequesterUnconfirmed,
            "sandbox_egress_restricted" => ErrorDetailsErrorCode.SandboxEgressRestricted,
            "user_profile_not_found" => ErrorDetailsErrorCode.UserProfileNotFound,
            "external_key_in_workspace_policy" =>
                ErrorDetailsErrorCode.ExternalKeyInWorkspacePolicy,
            "already_member" => ErrorDetailsErrorCode.AlreadyMember,
            "cannot_invite_emails_with_unverified_domains" =>
                ErrorDetailsErrorCode.CannotInviteEmailsWithUnverifiedDomains,
            "email_domain_not_allowed" => ErrorDetailsErrorCode.EmailDomainNotAllowed,
            "invite_already_exists" => ErrorDetailsErrorCode.InviteAlreadyExists,
            "org_member_limit_exceeded" => ErrorDetailsErrorCode.OrgMemberLimitExceeded,
            "rbac_group_grants_owner_access" => ErrorDetailsErrorCode.RbacGroupGrantsOwnerAccess,
            "rbac_group_owner_access_unconfirmed" =>
                ErrorDetailsErrorCode.RbacGroupOwnerAccessUnconfirmed,
            "cannot_remove_last_member" => ErrorDetailsErrorCode.CannotRemoveLastMember,
            "concurrent_membership_change" => ErrorDetailsErrorCode.ConcurrentMembershipChange,
            "external_key_validation_failed" => ErrorDetailsErrorCode.ExternalKeyValidationFailed,
            "external_key_validation_timed_out" =>
                ErrorDetailsErrorCode.ExternalKeyValidationTimedOut,
            "key_profile_mismatch" => ErrorDetailsErrorCode.KeyProfileMismatch,
            "workspace_policy_violation" => ErrorDetailsErrorCode.WorkspacePolicyViolation,
            "external_key_changed" => ErrorDetailsErrorCode.ExternalKeyChanged,
            "workspace_created_incomplete" => ErrorDetailsErrorCode.WorkspaceCreatedIncomplete,
            "baa_confirmation_required" => ErrorDetailsErrorCode.BaaConfirmationRequired,
            "storage_profile_mismatch" => ErrorDetailsErrorCode.StorageProfileMismatch,
            "user_profile_cleared" => ErrorDetailsErrorCode.UserProfileCleared,
            "change_outcome_unknown" => ErrorDetailsErrorCode.ChangeOutcomeUnknown,
            "storage_attached_during_archive" => ErrorDetailsErrorCode.StorageAttachedDuringArchive,
            "workspace_member_limit_exceeded" => ErrorDetailsErrorCode.WorkspaceMemberLimitExceeded,
            "compliance_api_in_use" => ErrorDetailsErrorCode.ComplianceApiInUse,
            "organization_type_not_supported" => ErrorDetailsErrorCode.OrganizationTypeNotSupported,
            "parent_organization_required" => ErrorDetailsErrorCode.ParentOrganizationRequired,
            "rbac_role_not_found" => ErrorDetailsErrorCode.RbacRoleNotFound,
            "unsupported_charset" => ErrorDetailsErrorCode.UnsupportedCharset,
            "plugin_name_taken" => ErrorDetailsErrorCode.PluginNameTaken,
            "skill_name_taken" => ErrorDetailsErrorCode.SkillNameTaken,
            "registration_pending" => ErrorDetailsErrorCode.RegistrationPending,
            "scan_failed" => ErrorDetailsErrorCode.ScanFailed,
            "scan_pending" => ErrorDetailsErrorCode.ScanPending,
            "mcp_server_name_invalid" => ErrorDetailsErrorCode.McpServerNameInvalid,
            "resumption_request_changed" => ErrorDetailsErrorCode.ResumptionRequestChanged,
            "resumption_token_invalid" => ErrorDetailsErrorCode.ResumptionTokenInvalid,
            "resumption_token_required" => ErrorDetailsErrorCode.ResumptionTokenRequired,
            "resumption_token_unusable" => ErrorDetailsErrorCode.ResumptionTokenUnusable,
            "organization_mcp_servers_disabled" =>
                ErrorDetailsErrorCode.OrganizationMcpServersDisabled,
            "resumption_token_check_unavailable" =>
                ErrorDetailsErrorCode.ResumptionTokenCheckUnavailable,
            "environment_create_disabled" => ErrorDetailsErrorCode.EnvironmentCreateDisabled,
            "environment_archived" => ErrorDetailsErrorCode.EnvironmentArchived,
            "invalid_config_type_change" => ErrorDetailsErrorCode.InvalidConfigTypeChange,
            "environment_update_disabled" => ErrorDetailsErrorCode.EnvironmentUpdateDisabled,
            "heartbeat_precondition_failed" => ErrorDetailsErrorCode.HeartbeatPreconditionFailed,
            "invalid_metadata" => ErrorDetailsErrorCode.InvalidMetadata,
            "authorization_check_unavailable" =>
                ErrorDetailsErrorCode.AuthorizationCheckUnavailable,
            "eligibility_list_not_found" => ErrorDetailsErrorCode.EligibilityListNotFound,
            "eligibility_list_file_retired" => ErrorDetailsErrorCode.EligibilityListFileRetired,
            "grant_required" => ErrorDetailsErrorCode.GrantRequired,
            "organization_not_eligible" => ErrorDetailsErrorCode.OrganizationNotEligible,
            "provider_not_allowed" => ErrorDetailsErrorCode.ProviderNotAllowed,
            "unsupported_region" => ErrorDetailsErrorCode.UnsupportedRegion,
            "storage_already_registered" => ErrorDetailsErrorCode.StorageAlreadyRegistered,
            "invalid_storage_arn" => ErrorDetailsErrorCode.InvalidStorageArn,
            "external_storage_in_use" => ErrorDetailsErrorCode.ExternalStorageInUse,
            "external_storage_in_workspace_policy" =>
                ErrorDetailsErrorCode.ExternalStorageInWorkspacePolicy,
            "storage_verification_failed" => ErrorDetailsErrorCode.StorageVerificationFailed,
            "external_key_not_found" => ErrorDetailsErrorCode.ExternalKeyNotFound,
            "external_key_provider_mismatch" => ErrorDetailsErrorCode.ExternalKeyProviderMismatch,
            "gcp_project_not_verified" => ErrorDetailsErrorCode.GcpProjectNotVerified,
            "region_not_supported" => ErrorDetailsErrorCode.RegionNotSupported,
            "storage_not_approved" => ErrorDetailsErrorCode.StorageNotApproved,
            "gcp_project_controlled_by_another_organization" =>
                ErrorDetailsErrorCode.GcpProjectControlledByAnotherOrganization,
            "storage_in_use" => ErrorDetailsErrorCode.StorageInUse,
            "cannot_sign_out_primary_owner" => ErrorDetailsErrorCode.CannotSignOutPrimaryOwner,
            "cannot_sign_out_self" => ErrorDetailsErrorCode.CannotSignOutSelf,
            "organization_not_enrolled_in_beta" =>
                ErrorDetailsErrorCode.OrganizationNotEnrolledInBeta,
            "cannot_sign_out_managed_member" => ErrorDetailsErrorCode.CannotSignOutManagedMember,
            "cannot_sign_out_membership_admin" =>
                ErrorDetailsErrorCode.CannotSignOutMembershipAdmin,
            "cannot_sign_out_owner" => ErrorDetailsErrorCode.CannotSignOutOwner,
            "cannot_sign_out_privileged_member" =>
                ErrorDetailsErrorCode.CannotSignOutPrivilegedMember,
            "approval_required" => ErrorDetailsErrorCode.ApprovalRequired,
            "external_storage_not_available" => ErrorDetailsErrorCode.ExternalStorageNotAvailable,
            "human_review_not_available" => ErrorDetailsErrorCode.HumanReviewNotAvailable,
            "human_review_on_with_external_storage" =>
                ErrorDetailsErrorCode.HumanReviewOnWithExternalStorage,
            "storage_capacity_reached" => ErrorDetailsErrorCode.StorageCapacityReached,
            "storage_not_attachable" => ErrorDetailsErrorCode.StorageNotAttachable,
            "transcripts_storage_required" => ErrorDetailsErrorCode.TranscriptsStorageRequired,
            "storage_attach_limit_reached" => ErrorDetailsErrorCode.StorageAttachLimitReached,
            "storage_profile_still_required" => ErrorDetailsErrorCode.StorageProfileStillRequired,
            "storage_changed_concurrently" => ErrorDetailsErrorCode.StorageChangedConcurrently,
            "workspace_changed_concurrently" => ErrorDetailsErrorCode.WorkspaceChangedConcurrently,
            "ip_not_in_allowed_range" => ErrorDetailsErrorCode.IPNotInAllowedRange,
            "ip_allowlist_cannot_remove_last_range" =>
                ErrorDetailsErrorCode.IPAllowlistCannotRemoveLastRange,
            "ip_allowlist_duplicate_range" => ErrorDetailsErrorCode.IPAllowlistDuplicateRange,
            "ip_allowlist_range_too_broad" => ErrorDetailsErrorCode.IPAllowlistRangeTooBroad,
            "ip_allowlist_too_many_changes" => ErrorDetailsErrorCode.IPAllowlistTooManyChanges,
            "ip_allowlist_too_many_ranges" => ErrorDetailsErrorCode.IPAllowlistTooManyRanges,
            "ip_allowlist_would_lock_out" => ErrorDetailsErrorCode.IPAllowlistWouldLockOut,
            "ip_allowlist_changes_disabled" => ErrorDetailsErrorCode.IPAllowlistChangesDisabled,
            "ip_allowlist_busy" => ErrorDetailsErrorCode.IPAllowlistBusy,
            "ip_allowlist_version_mismatch" => ErrorDetailsErrorCode.IPAllowlistVersionMismatch,
            "report_page_too_large" => ErrorDetailsErrorCode.ReportPageTooLarge,
            "too_many_report_groups" => ErrorDetailsErrorCode.TooManyReportGroups,
            "spend_limits_admin_api_writes_not_enabled" =>
                ErrorDetailsErrorCode.SpendLimitsAdminApiWritesNotEnabled,
            "too_many_connectors" => ErrorDetailsErrorCode.TooManyConnectors,
            "too_many_connector_requests" => ErrorDetailsErrorCode.TooManyConnectorRequests,
            "connector_previously_removed" => ErrorDetailsErrorCode.ConnectorPreviouslyRemoved,
            "connector_request_denied" => ErrorDetailsErrorCode.ConnectorRequestDenied,
            "connector_requires_setup" => ErrorDetailsErrorCode.ConnectorRequiresSetup,
            "connector_unavailable" => ErrorDetailsErrorCode.ConnectorUnavailable,
            "legal_attestation_required" => ErrorDetailsErrorCode.LegalAttestationRequired,
            "block_not_removed" => ErrorDetailsErrorCode.BlockNotRemoved,
            "connector_request_approved" => ErrorDetailsErrorCode.ConnectorRequestApproved,
            "block_not_recorded" => ErrorDetailsErrorCode.BlockNotRecorded,
            "tag_key_not_list" => ErrorDetailsErrorCode.TagKeyNotList,
            "invalid_tag_value" => ErrorDetailsErrorCode.InvalidTagValue,
            "tag_key_archived" => ErrorDetailsErrorCode.TagKeyArchived,
            "too_many_listed_tag_values" => ErrorDetailsErrorCode.TooManyListedTagValues,
            "tag_value_archived" => ErrorDetailsErrorCode.TagValueArchived,
            "tag_value_not_on_list" => ErrorDetailsErrorCode.TagValueNotOnList,
            "too_many_unlisted_tag_values" => ErrorDetailsErrorCode.TooManyUnlistedTagValues,
            "unknown_tag_key" => ErrorDetailsErrorCode.UnknownTagKey,
            "request_body_timeout" => ErrorDetailsErrorCode.RequestBodyTimeout,
            "settings_document_limit_exceeded" =>
                ErrorDetailsErrorCode.SettingsDocumentLimitExceeded,
            "settings_history_limit_exceeded" => ErrorDetailsErrorCode.SettingsHistoryLimitExceeded,
            "cmek_feature_unsupported" => ErrorDetailsErrorCode.CmekFeatureUnsupported,
            "rbac_group_managed_settings_not_found" =>
                ErrorDetailsErrorCode.RbacGroupManagedSettingsNotFound,
            "rbac_group_order_limit_exceeded" => ErrorDetailsErrorCode.RbacGroupOrderLimitExceeded,
            "rbac_group_not_found" => ErrorDetailsErrorCode.RbacGroupNotFound,
            "slack_channel_set_up_settings_refused" =>
                ErrorDetailsErrorCode.SlackChannelSetUpSettingsRefused,
            "api_key_scope_missing" => ErrorDetailsErrorCode.ApiKeyScopeMissing,
            "claude_tag_writes_not_enabled" => ErrorDetailsErrorCode.ClaudeTagWritesNotEnabled,
            "compliance_configuration_restricted" =>
                ErrorDetailsErrorCode.ComplianceConfigurationRestricted,
            "organization_level_scoped_api_key_required" =>
                ErrorDetailsErrorCode.OrganizationLevelScopedApiKeyRequired,
            "environment_not_found" => ErrorDetailsErrorCode.EnvironmentNotFound,
            "slack_channel_set_up_environment_not_found" =>
                ErrorDetailsErrorCode.SlackChannelSetUpEnvironmentNotFound,
            "slack_channel_set_up_settings_conflict" =>
                ErrorDetailsErrorCode.SlackChannelSetUpSettingsConflict,
            "bundle_limit_exceeded" => ErrorDetailsErrorCode.BundleLimitExceeded,
            "cmek_not_ruled_out" => ErrorDetailsErrorCode.CmekNotRuledOut,
            "cmek_operation_unsupported" => ErrorDetailsErrorCode.CmekOperationUnsupported,
            "remote_sessions_not_enabled" => ErrorDetailsErrorCode.RemoteSessionsNotEnabled,
            "bundle_attachment_not_supported" => ErrorDetailsErrorCode.BundleAttachmentNotSupported,
            "bundle_on_call" => ErrorDetailsErrorCode.BundleOnCall,
            "plugin_limit_exceeded" => ErrorDetailsErrorCode.PluginLimitExceeded,
            "plugin_not_available" => ErrorDetailsErrorCode.PluginNotAvailable,
            "repository_limit_exceeded" => ErrorDetailsErrorCode.RepositoryLimitExceeded,
            "repository_not_available" => ErrorDetailsErrorCode.RepositoryNotAvailable,
            "repository_read_only" => ErrorDetailsErrorCode.RepositoryReadOnly,
            "repository_renamed" => ErrorDetailsErrorCode.RepositoryRenamed,
            "repository_writable" => ErrorDetailsErrorCode.RepositoryWritable,
            "credential_auth_required" => ErrorDetailsErrorCode.CredentialAuthRequired,
            "credential_host_not_allowed" => ErrorDetailsErrorCode.CredentialHostNotAllowed,
            "credential_host_restricted" => ErrorDetailsErrorCode.CredentialHostRestricted,
            "credential_limit_exceeded" => ErrorDetailsErrorCode.CredentialLimitExceeded,
            "credential_already_exists" => ErrorDetailsErrorCode.CredentialAlreadyExists,
            "credential_host_in_use" => ErrorDetailsErrorCode.CredentialHostInUse,
            "credential_read_only" => ErrorDetailsErrorCode.CredentialReadOnly,
            "claude_tag_credentials_not_enabled" =>
                ErrorDetailsErrorCode.ClaudeTagCredentialsNotEnabled,
            "domain_limit_exceeded" => ErrorDetailsErrorCode.DomainLimitExceeded,
            "domain_already_exists" => ErrorDetailsErrorCode.DomainAlreadyExists,
            "domain_read_only" => ErrorDetailsErrorCode.DomainReadOnly,
            _ => (ErrorDetailsErrorCode)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ErrorDetailsErrorCode value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ErrorDetailsErrorCode.AvailableToolsLimitExceeded =>
                    "available_tools_limit_exceeded",
                ErrorDetailsErrorCode.ClaudeCodeKeyCreatorNotMember =>
                    "claude_code_key_creator_not_member",
                ErrorDetailsErrorCode.ClaudeCodeVersionTooOld => "claude_code_version_too_old",
                ErrorDetailsErrorCode.CmekKeyDisabled => "cmek_key_disabled",
                ErrorDetailsErrorCode.CmekKeyNetworkBlocked => "cmek_key_network_blocked",
                ErrorDetailsErrorCode.CmekNotApproved => "cmek_not_approved",
                ErrorDetailsErrorCode.CompactionBlockAmbiguous => "compaction_block_ambiguous",
                ErrorDetailsErrorCode.CompactionBlockMisplaced => "compaction_block_misplaced",
                ErrorDetailsErrorCode.CompactionContentMismatch => "compaction_content_mismatch",
                ErrorDetailsErrorCode.CompactionIncompleteTurn => "compaction_incomplete_turn",
                ErrorDetailsErrorCode.CompactionNothingToSummarize =>
                    "compaction_nothing_to_summarize",
                ErrorDetailsErrorCode.CompactionSignatureInvalid => "compaction_signature_invalid",
                ErrorDetailsErrorCode.CompactionTooManyToolReferences =>
                    "compaction_too_many_tool_references",
                ErrorDetailsErrorCode.CompactionToolChangesMismatch =>
                    "compaction_tool_changes_mismatch",
                ErrorDetailsErrorCode.ImageDimensionsTooLarge => "image_dimensions_too_large",
                ErrorDetailsErrorCode.InferenceGeoRequired => "inference_geo_required",
                ErrorDetailsErrorCode.MediaDownloadFailed => "media_download_failed",
                ErrorDetailsErrorCode.MediaProcessingFailed => "media_processing_failed",
                ErrorDetailsErrorCode.OrganizationOnHold => "organization_on_hold",
                ErrorDetailsErrorCode.OrganizationUrlFetchDisabled =>
                    "organization_url_fetch_disabled",
                ErrorDetailsErrorCode.RequestBodyEncodingInvalid => "request_body_encoding_invalid",
                ErrorDetailsErrorCode.RequestBodyEncodingUnsupported =>
                    "request_body_encoding_unsupported",
                ErrorDetailsErrorCode.RequestJsonValuesLimitExceeded =>
                    "request_json_values_limit_exceeded",
                ErrorDetailsErrorCode.ThreadAlreadyContinued => "thread_already_continued",
                ErrorDetailsErrorCode.ThreadContinueInFlight => "thread_continue_in_flight",
                ErrorDetailsErrorCode.ThreadFingerprintMismatch => "thread_fingerprint_mismatch",
                ErrorDetailsErrorCode.ThreadUnsupportedRequest => "thread_unsupported_request",
                ErrorDetailsErrorCode.ToolNameConflict => "tool_name_conflict",
                ErrorDetailsErrorCode.ToolReferenceUnresolved => "tool_reference_unresolved",
                ErrorDetailsErrorCode.UserProfileRequired => "user_profile_required",
                ErrorDetailsErrorCode.LinkedOrganizationBillingUnavailable =>
                    "linked_organization_billing_unavailable",
                ErrorDetailsErrorCode.LinkedOrganizationSpendLimitReached =>
                    "linked_organization_spend_limit_reached",
                ErrorDetailsErrorCode.LinkedBillingRequired => "linked_billing_required",
                ErrorDetailsErrorCode.OrganizationMediaUrlsDisabled =>
                    "organization_media_urls_disabled",
                ErrorDetailsErrorCode.UserProfileBillingNotAuthorized =>
                    "user_profile_billing_not_authorized",
                ErrorDetailsErrorCode.UserProfileNotBillable => "user_profile_not_billable",
                ErrorDetailsErrorCode.ThreadNotFound => "thread_not_found",
                ErrorDetailsErrorCode.SkillReadBlockedUndecryptable =>
                    "skill_read_blocked_undecryptable",
                ErrorDetailsErrorCode.RequestBodyTooLargeAfterDecoding =>
                    "request_body_too_large_after_decoding",
                ErrorDetailsErrorCode.ContractSpendLimitReached => "contract_spend_limit_reached",
                ErrorDetailsErrorCode.EnforcedSpendLimitReached => "enforced_spend_limit_reached",
                ErrorDetailsErrorCode.RampLimitExceeded => "ramp_limit_exceeded",
                ErrorDetailsErrorCode.SchemaCompilationRateLimitExceeded =>
                    "schema_compilation_rate_limit_exceeded",
                ErrorDetailsErrorCode.CmekKeyUnreachable => "cmek_key_unreachable",
                ErrorDetailsErrorCode.StorageNotReady => "storage_not_ready",
                ErrorDetailsErrorCode.CompactionUnavailable => "compaction_unavailable",
                ErrorDetailsErrorCode.DocumentTextLimitExceeded => "document_text_limit_exceeded",
                ErrorDetailsErrorCode.WorkspaceHumanReviewDisabled =>
                    "workspace_human_review_disabled",
                ErrorDetailsErrorCode.StorageQuotaExceeded => "storage_quota_exceeded",
                ErrorDetailsErrorCode.FileNotDownloadable => "file_not_downloadable",
                ErrorDetailsErrorCode.FileExpired => "file_expired",
                ErrorDetailsErrorCode.CmekContextUnavailable => "cmek_context_unavailable",
                ErrorDetailsErrorCode.OrgApiKeyLimitExceeded => "org_api_key_limit_exceeded",
                ErrorDetailsErrorCode.WorkspaceApiKeyLimitExceeded =>
                    "workspace_api_key_limit_exceeded",
                ErrorDetailsErrorCode.ApiKeyRequesterUnconfirmed => "api_key_requester_unconfirmed",
                ErrorDetailsErrorCode.SandboxEgressRestricted => "sandbox_egress_restricted",
                ErrorDetailsErrorCode.UserProfileNotFound => "user_profile_not_found",
                ErrorDetailsErrorCode.ExternalKeyInWorkspacePolicy =>
                    "external_key_in_workspace_policy",
                ErrorDetailsErrorCode.AlreadyMember => "already_member",
                ErrorDetailsErrorCode.CannotInviteEmailsWithUnverifiedDomains =>
                    "cannot_invite_emails_with_unverified_domains",
                ErrorDetailsErrorCode.EmailDomainNotAllowed => "email_domain_not_allowed",
                ErrorDetailsErrorCode.InviteAlreadyExists => "invite_already_exists",
                ErrorDetailsErrorCode.OrgMemberLimitExceeded => "org_member_limit_exceeded",
                ErrorDetailsErrorCode.RbacGroupGrantsOwnerAccess =>
                    "rbac_group_grants_owner_access",
                ErrorDetailsErrorCode.RbacGroupOwnerAccessUnconfirmed =>
                    "rbac_group_owner_access_unconfirmed",
                ErrorDetailsErrorCode.CannotRemoveLastMember => "cannot_remove_last_member",
                ErrorDetailsErrorCode.ConcurrentMembershipChange => "concurrent_membership_change",
                ErrorDetailsErrorCode.ExternalKeyValidationFailed =>
                    "external_key_validation_failed",
                ErrorDetailsErrorCode.ExternalKeyValidationTimedOut =>
                    "external_key_validation_timed_out",
                ErrorDetailsErrorCode.KeyProfileMismatch => "key_profile_mismatch",
                ErrorDetailsErrorCode.WorkspacePolicyViolation => "workspace_policy_violation",
                ErrorDetailsErrorCode.ExternalKeyChanged => "external_key_changed",
                ErrorDetailsErrorCode.WorkspaceCreatedIncomplete => "workspace_created_incomplete",
                ErrorDetailsErrorCode.BaaConfirmationRequired => "baa_confirmation_required",
                ErrorDetailsErrorCode.StorageProfileMismatch => "storage_profile_mismatch",
                ErrorDetailsErrorCode.UserProfileCleared => "user_profile_cleared",
                ErrorDetailsErrorCode.ChangeOutcomeUnknown => "change_outcome_unknown",
                ErrorDetailsErrorCode.StorageAttachedDuringArchive =>
                    "storage_attached_during_archive",
                ErrorDetailsErrorCode.WorkspaceMemberLimitExceeded =>
                    "workspace_member_limit_exceeded",
                ErrorDetailsErrorCode.ComplianceApiInUse => "compliance_api_in_use",
                ErrorDetailsErrorCode.OrganizationTypeNotSupported =>
                    "organization_type_not_supported",
                ErrorDetailsErrorCode.ParentOrganizationRequired => "parent_organization_required",
                ErrorDetailsErrorCode.RbacRoleNotFound => "rbac_role_not_found",
                ErrorDetailsErrorCode.UnsupportedCharset => "unsupported_charset",
                ErrorDetailsErrorCode.PluginNameTaken => "plugin_name_taken",
                ErrorDetailsErrorCode.SkillNameTaken => "skill_name_taken",
                ErrorDetailsErrorCode.RegistrationPending => "registration_pending",
                ErrorDetailsErrorCode.ScanFailed => "scan_failed",
                ErrorDetailsErrorCode.ScanPending => "scan_pending",
                ErrorDetailsErrorCode.McpServerNameInvalid => "mcp_server_name_invalid",
                ErrorDetailsErrorCode.ResumptionRequestChanged => "resumption_request_changed",
                ErrorDetailsErrorCode.ResumptionTokenInvalid => "resumption_token_invalid",
                ErrorDetailsErrorCode.ResumptionTokenRequired => "resumption_token_required",
                ErrorDetailsErrorCode.ResumptionTokenUnusable => "resumption_token_unusable",
                ErrorDetailsErrorCode.OrganizationMcpServersDisabled =>
                    "organization_mcp_servers_disabled",
                ErrorDetailsErrorCode.ResumptionTokenCheckUnavailable =>
                    "resumption_token_check_unavailable",
                ErrorDetailsErrorCode.EnvironmentCreateDisabled => "environment_create_disabled",
                ErrorDetailsErrorCode.EnvironmentArchived => "environment_archived",
                ErrorDetailsErrorCode.InvalidConfigTypeChange => "invalid_config_type_change",
                ErrorDetailsErrorCode.EnvironmentUpdateDisabled => "environment_update_disabled",
                ErrorDetailsErrorCode.HeartbeatPreconditionFailed =>
                    "heartbeat_precondition_failed",
                ErrorDetailsErrorCode.InvalidMetadata => "invalid_metadata",
                ErrorDetailsErrorCode.AuthorizationCheckUnavailable =>
                    "authorization_check_unavailable",
                ErrorDetailsErrorCode.EligibilityListNotFound => "eligibility_list_not_found",
                ErrorDetailsErrorCode.EligibilityListFileRetired => "eligibility_list_file_retired",
                ErrorDetailsErrorCode.GrantRequired => "grant_required",
                ErrorDetailsErrorCode.OrganizationNotEligible => "organization_not_eligible",
                ErrorDetailsErrorCode.ProviderNotAllowed => "provider_not_allowed",
                ErrorDetailsErrorCode.UnsupportedRegion => "unsupported_region",
                ErrorDetailsErrorCode.StorageAlreadyRegistered => "storage_already_registered",
                ErrorDetailsErrorCode.InvalidStorageArn => "invalid_storage_arn",
                ErrorDetailsErrorCode.ExternalStorageInUse => "external_storage_in_use",
                ErrorDetailsErrorCode.ExternalStorageInWorkspacePolicy =>
                    "external_storage_in_workspace_policy",
                ErrorDetailsErrorCode.StorageVerificationFailed => "storage_verification_failed",
                ErrorDetailsErrorCode.ExternalKeyNotFound => "external_key_not_found",
                ErrorDetailsErrorCode.ExternalKeyProviderMismatch =>
                    "external_key_provider_mismatch",
                ErrorDetailsErrorCode.GcpProjectNotVerified => "gcp_project_not_verified",
                ErrorDetailsErrorCode.RegionNotSupported => "region_not_supported",
                ErrorDetailsErrorCode.StorageNotApproved => "storage_not_approved",
                ErrorDetailsErrorCode.GcpProjectControlledByAnotherOrganization =>
                    "gcp_project_controlled_by_another_organization",
                ErrorDetailsErrorCode.StorageInUse => "storage_in_use",
                ErrorDetailsErrorCode.CannotSignOutPrimaryOwner => "cannot_sign_out_primary_owner",
                ErrorDetailsErrorCode.CannotSignOutSelf => "cannot_sign_out_self",
                ErrorDetailsErrorCode.OrganizationNotEnrolledInBeta =>
                    "organization_not_enrolled_in_beta",
                ErrorDetailsErrorCode.CannotSignOutManagedMember =>
                    "cannot_sign_out_managed_member",
                ErrorDetailsErrorCode.CannotSignOutMembershipAdmin =>
                    "cannot_sign_out_membership_admin",
                ErrorDetailsErrorCode.CannotSignOutOwner => "cannot_sign_out_owner",
                ErrorDetailsErrorCode.CannotSignOutPrivilegedMember =>
                    "cannot_sign_out_privileged_member",
                ErrorDetailsErrorCode.ApprovalRequired => "approval_required",
                ErrorDetailsErrorCode.ExternalStorageNotAvailable =>
                    "external_storage_not_available",
                ErrorDetailsErrorCode.HumanReviewNotAvailable => "human_review_not_available",
                ErrorDetailsErrorCode.HumanReviewOnWithExternalStorage =>
                    "human_review_on_with_external_storage",
                ErrorDetailsErrorCode.StorageCapacityReached => "storage_capacity_reached",
                ErrorDetailsErrorCode.StorageNotAttachable => "storage_not_attachable",
                ErrorDetailsErrorCode.TranscriptsStorageRequired => "transcripts_storage_required",
                ErrorDetailsErrorCode.StorageAttachLimitReached => "storage_attach_limit_reached",
                ErrorDetailsErrorCode.StorageProfileStillRequired =>
                    "storage_profile_still_required",
                ErrorDetailsErrorCode.StorageChangedConcurrently => "storage_changed_concurrently",
                ErrorDetailsErrorCode.WorkspaceChangedConcurrently =>
                    "workspace_changed_concurrently",
                ErrorDetailsErrorCode.IPNotInAllowedRange => "ip_not_in_allowed_range",
                ErrorDetailsErrorCode.IPAllowlistCannotRemoveLastRange =>
                    "ip_allowlist_cannot_remove_last_range",
                ErrorDetailsErrorCode.IPAllowlistDuplicateRange => "ip_allowlist_duplicate_range",
                ErrorDetailsErrorCode.IPAllowlistRangeTooBroad => "ip_allowlist_range_too_broad",
                ErrorDetailsErrorCode.IPAllowlistTooManyChanges => "ip_allowlist_too_many_changes",
                ErrorDetailsErrorCode.IPAllowlistTooManyRanges => "ip_allowlist_too_many_ranges",
                ErrorDetailsErrorCode.IPAllowlistWouldLockOut => "ip_allowlist_would_lock_out",
                ErrorDetailsErrorCode.IPAllowlistChangesDisabled => "ip_allowlist_changes_disabled",
                ErrorDetailsErrorCode.IPAllowlistBusy => "ip_allowlist_busy",
                ErrorDetailsErrorCode.IPAllowlistVersionMismatch => "ip_allowlist_version_mismatch",
                ErrorDetailsErrorCode.ReportPageTooLarge => "report_page_too_large",
                ErrorDetailsErrorCode.TooManyReportGroups => "too_many_report_groups",
                ErrorDetailsErrorCode.SpendLimitsAdminApiWritesNotEnabled =>
                    "spend_limits_admin_api_writes_not_enabled",
                ErrorDetailsErrorCode.TooManyConnectors => "too_many_connectors",
                ErrorDetailsErrorCode.TooManyConnectorRequests => "too_many_connector_requests",
                ErrorDetailsErrorCode.ConnectorPreviouslyRemoved => "connector_previously_removed",
                ErrorDetailsErrorCode.ConnectorRequestDenied => "connector_request_denied",
                ErrorDetailsErrorCode.ConnectorRequiresSetup => "connector_requires_setup",
                ErrorDetailsErrorCode.ConnectorUnavailable => "connector_unavailable",
                ErrorDetailsErrorCode.LegalAttestationRequired => "legal_attestation_required",
                ErrorDetailsErrorCode.BlockNotRemoved => "block_not_removed",
                ErrorDetailsErrorCode.ConnectorRequestApproved => "connector_request_approved",
                ErrorDetailsErrorCode.BlockNotRecorded => "block_not_recorded",
                ErrorDetailsErrorCode.TagKeyNotList => "tag_key_not_list",
                ErrorDetailsErrorCode.InvalidTagValue => "invalid_tag_value",
                ErrorDetailsErrorCode.TagKeyArchived => "tag_key_archived",
                ErrorDetailsErrorCode.TooManyListedTagValues => "too_many_listed_tag_values",
                ErrorDetailsErrorCode.TagValueArchived => "tag_value_archived",
                ErrorDetailsErrorCode.TagValueNotOnList => "tag_value_not_on_list",
                ErrorDetailsErrorCode.TooManyUnlistedTagValues => "too_many_unlisted_tag_values",
                ErrorDetailsErrorCode.UnknownTagKey => "unknown_tag_key",
                ErrorDetailsErrorCode.RequestBodyTimeout => "request_body_timeout",
                ErrorDetailsErrorCode.SettingsDocumentLimitExceeded =>
                    "settings_document_limit_exceeded",
                ErrorDetailsErrorCode.SettingsHistoryLimitExceeded =>
                    "settings_history_limit_exceeded",
                ErrorDetailsErrorCode.CmekFeatureUnsupported => "cmek_feature_unsupported",
                ErrorDetailsErrorCode.RbacGroupManagedSettingsNotFound =>
                    "rbac_group_managed_settings_not_found",
                ErrorDetailsErrorCode.RbacGroupOrderLimitExceeded =>
                    "rbac_group_order_limit_exceeded",
                ErrorDetailsErrorCode.RbacGroupNotFound => "rbac_group_not_found",
                ErrorDetailsErrorCode.SlackChannelSetUpSettingsRefused =>
                    "slack_channel_set_up_settings_refused",
                ErrorDetailsErrorCode.ApiKeyScopeMissing => "api_key_scope_missing",
                ErrorDetailsErrorCode.ClaudeTagWritesNotEnabled => "claude_tag_writes_not_enabled",
                ErrorDetailsErrorCode.ComplianceConfigurationRestricted =>
                    "compliance_configuration_restricted",
                ErrorDetailsErrorCode.OrganizationLevelScopedApiKeyRequired =>
                    "organization_level_scoped_api_key_required",
                ErrorDetailsErrorCode.EnvironmentNotFound => "environment_not_found",
                ErrorDetailsErrorCode.SlackChannelSetUpEnvironmentNotFound =>
                    "slack_channel_set_up_environment_not_found",
                ErrorDetailsErrorCode.SlackChannelSetUpSettingsConflict =>
                    "slack_channel_set_up_settings_conflict",
                ErrorDetailsErrorCode.BundleLimitExceeded => "bundle_limit_exceeded",
                ErrorDetailsErrorCode.CmekNotRuledOut => "cmek_not_ruled_out",
                ErrorDetailsErrorCode.CmekOperationUnsupported => "cmek_operation_unsupported",
                ErrorDetailsErrorCode.RemoteSessionsNotEnabled => "remote_sessions_not_enabled",
                ErrorDetailsErrorCode.BundleAttachmentNotSupported =>
                    "bundle_attachment_not_supported",
                ErrorDetailsErrorCode.BundleOnCall => "bundle_on_call",
                ErrorDetailsErrorCode.PluginLimitExceeded => "plugin_limit_exceeded",
                ErrorDetailsErrorCode.PluginNotAvailable => "plugin_not_available",
                ErrorDetailsErrorCode.RepositoryLimitExceeded => "repository_limit_exceeded",
                ErrorDetailsErrorCode.RepositoryNotAvailable => "repository_not_available",
                ErrorDetailsErrorCode.RepositoryReadOnly => "repository_read_only",
                ErrorDetailsErrorCode.RepositoryRenamed => "repository_renamed",
                ErrorDetailsErrorCode.RepositoryWritable => "repository_writable",
                ErrorDetailsErrorCode.CredentialAuthRequired => "credential_auth_required",
                ErrorDetailsErrorCode.CredentialHostNotAllowed => "credential_host_not_allowed",
                ErrorDetailsErrorCode.CredentialHostRestricted => "credential_host_restricted",
                ErrorDetailsErrorCode.CredentialLimitExceeded => "credential_limit_exceeded",
                ErrorDetailsErrorCode.CredentialAlreadyExists => "credential_already_exists",
                ErrorDetailsErrorCode.CredentialHostInUse => "credential_host_in_use",
                ErrorDetailsErrorCode.CredentialReadOnly => "credential_read_only",
                ErrorDetailsErrorCode.ClaudeTagCredentialsNotEnabled =>
                    "claude_tag_credentials_not_enabled",
                ErrorDetailsErrorCode.DomainLimitExceeded => "domain_limit_exceeded",
                ErrorDetailsErrorCode.DomainAlreadyExists => "domain_already_exists",
                ErrorDetailsErrorCode.DomainReadOnly => "domain_read_only",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
