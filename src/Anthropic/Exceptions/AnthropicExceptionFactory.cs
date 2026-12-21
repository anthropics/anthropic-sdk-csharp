using System;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using Anthropic.Core;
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
using Anthropic.Models.Beta.Organization.ExternalStorage;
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

namespace Anthropic.Exceptions;

public class AnthropicExceptionFactory
{
    static readonly Dictionary<
        (int, string?),
        Func<HttpStatusCode, string, HttpResponse?, AnthropicApiException>
    > ErrorCodeExceptions = new()
    {
        [(400, "already_member")] = (statusCode, responseBody, response) =>
            new AnthropicAlreadyMemberException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "approval_required")] = (statusCode, responseBody, response) =>
            new AnthropicBetaApprovalRequiredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "available_tools_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicAvailableToolsLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "baa_confirmation_required")] = (statusCode, responseBody, response) =>
            new AnthropicBaaConfirmationRequiredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "bundle_attachment_not_supported")] = (statusCode, responseBody, response) =>
            new AnthropicBetaBundleAttachmentNotSupportedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "bundle_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicBetaBundleLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "bundle_on_call")] = (statusCode, responseBody, response) =>
            new AnthropicBetaBundleOnCallException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "cannot_invite_emails_with_unverified_domains")] = (
            statusCode,
            responseBody,
            response
        ) =>
            new AnthropicCannotInviteEmailsWithUnverifiedDomainsException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "cannot_remove_last_member")] = (statusCode, responseBody, response) =>
            new AnthropicCannotRemoveLastMemberException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "cannot_sign_out_primary_owner")] = (statusCode, responseBody, response) =>
            new AnthropicBetaCannotSignOutPrimaryOwnerException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "cannot_sign_out_self")] = (statusCode, responseBody, response) =>
            new AnthropicBetaCannotSignOutSelfException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "claude_code_key_creator_not_member")] = (statusCode, responseBody, response) =>
            new AnthropicClaudeCodeKeyCreatorNotMemberException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "claude_code_version_too_old")] = (statusCode, responseBody, response) =>
            new AnthropicClaudeCodeVersionTooOldException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "cmek_feature_unsupported")] = (statusCode, responseBody, response) =>
            new AnthropicBetaCmekFeatureUnsupportedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "cmek_key_disabled")] = (statusCode, responseBody, response) =>
            new AnthropicCmekKeyDisabledException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "cmek_key_network_blocked")] = (statusCode, responseBody, response) =>
            new AnthropicCmekKeyNetworkBlockedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "cmek_not_approved")] = (statusCode, responseBody, response) =>
            new AnthropicCmekNotApprovedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "cmek_not_ruled_out")] = (statusCode, responseBody, response) =>
            new AnthropicBetaCmekNotRuledOutException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "cmek_operation_unsupported")] = (statusCode, responseBody, response) =>
            new AnthropicBetaCmekOperationUnsupportedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "compaction_block_ambiguous")] = (statusCode, responseBody, response) =>
            new AnthropicCompactionBlockAmbiguousException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "compaction_block_misplaced")] = (statusCode, responseBody, response) =>
            new AnthropicCompactionBlockMisplacedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "compaction_content_mismatch")] = (statusCode, responseBody, response) =>
            new AnthropicCompactionContentMismatchException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "compaction_incomplete_turn")] = (statusCode, responseBody, response) =>
            new AnthropicCompactionIncompleteTurnException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "compaction_nothing_to_summarize")] = (statusCode, responseBody, response) =>
            new AnthropicCompactionNothingToSummarizeException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "compaction_signature_invalid")] = (statusCode, responseBody, response) =>
            new AnthropicCompactionSignatureInvalidException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "compaction_too_many_tool_references")] = (statusCode, responseBody, response) =>
            new AnthropicCompactionTooManyToolReferencesException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "compaction_tool_changes_mismatch")] = (statusCode, responseBody, response) =>
            new AnthropicCompactionToolChangesMismatchException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "compliance_api_in_use")] = (statusCode, responseBody, response) =>
            new AnthropicComplianceApiInUseException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "connector_previously_removed")] = (statusCode, responseBody, response) =>
            new AnthropicBetaConnectorPreviouslyRemovedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "connector_request_approved")] = (statusCode, responseBody, response) =>
            new AnthropicBetaConnectorRequestApprovedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "connector_request_denied")] = (statusCode, responseBody, response) =>
            new AnthropicBetaConnectorRequestDeniedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "connector_requires_setup")] = (statusCode, responseBody, response) =>
            new AnthropicBetaConnectorRequiresSetupException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "connector_unavailable")] = (statusCode, responseBody, response) =>
            new AnthropicBetaConnectorUnavailableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "credential_auth_required")] = (statusCode, responseBody, response) =>
            new AnthropicBetaCredentialAuthRequiredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "credential_host_not_allowed")] = (statusCode, responseBody, response) =>
            new AnthropicBetaCredentialHostNotAllowedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "credential_host_restricted")] = (statusCode, responseBody, response) =>
            new AnthropicBetaCredentialHostRestrictedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "credential_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicBetaCredentialLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "credential_read_only")] = (statusCode, responseBody, response) =>
            new AnthropicBetaCredentialReadOnlyException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "document_text_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicDocumentTextLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "domain_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicBetaDomainLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "domain_read_only")] = (statusCode, responseBody, response) =>
            new AnthropicBetaDomainReadOnlyException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "email_domain_not_allowed")] = (statusCode, responseBody, response) =>
            new AnthropicEmailDomainNotAllowedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "environment_archived")] = (statusCode, responseBody, response) =>
            new AnthropicBetaEnvironmentArchivedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "external_key_in_workspace_policy")] = (statusCode, responseBody, response) =>
            new AnthropicExternalKeyInWorkspacePolicyException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "external_key_not_found")] = (statusCode, responseBody, response) =>
            new AnthropicBetaExternalKeyNotFoundException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "external_key_provider_mismatch")] = (statusCode, responseBody, response) =>
            new AnthropicBetaExternalKeyProviderMismatchException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "external_key_validation_failed")] = (statusCode, responseBody, response) =>
            new AnthropicExternalKeyValidationFailedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "external_key_validation_timed_out")] = (statusCode, responseBody, response) =>
            new AnthropicExternalKeyValidationTimedOutException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "external_storage_in_use")] = (statusCode, responseBody, response) =>
            new AnthropicBetaExternalStorageInUseException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "external_storage_in_workspace_policy")] = (statusCode, responseBody, response) =>
            new AnthropicBetaExternalStorageInWorkspacePolicyException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "external_storage_not_available")] = (statusCode, responseBody, response) =>
            new AnthropicBetaExternalStorageNotAvailableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "file_not_downloadable")] = (statusCode, responseBody, response) =>
            new AnthropicFileNotDownloadableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "gcp_project_not_verified")] = (statusCode, responseBody, response) =>
            new AnthropicBetaGcpProjectNotVerifiedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "grant_required")] = (statusCode, responseBody, response) =>
            new AnthropicBetaGrantRequiredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "human_review_not_available")] = (statusCode, responseBody, response) =>
            new AnthropicBetaHumanReviewNotAvailableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "human_review_on_with_external_storage")] = (statusCode, responseBody, response) =>
            new AnthropicBetaHumanReviewOnWithExternalStorageException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "image_dimensions_too_large")] = (statusCode, responseBody, response) =>
            new AnthropicImageDimensionsTooLargeException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "inference_geo_required")] = (statusCode, responseBody, response) =>
            new AnthropicInferenceGeoRequiredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "invalid_config_type_change")] = (statusCode, responseBody, response) =>
            new AnthropicBetaInvalidConfigTypeChangeException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "invalid_metadata")] = (statusCode, responseBody, response) =>
            new AnthropicBetaInvalidMetadataException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "invalid_storage_arn")] = (statusCode, responseBody, response) =>
            new AnthropicBetaInvalidStorageArnException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "invalid_tag_value")] = (statusCode, responseBody, response) =>
            new AnthropicBetaInvalidTagValueException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "invite_already_exists")] = (statusCode, responseBody, response) =>
            new AnthropicInviteAlreadyExistsException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "ip_allowlist_cannot_remove_last_range")] = (statusCode, responseBody, response) =>
            new AnthropicBetaIPAllowlistCannotRemoveLastRangeException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "ip_allowlist_duplicate_range")] = (statusCode, responseBody, response) =>
            new AnthropicBetaIPAllowlistDuplicateRangeException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "ip_allowlist_range_too_broad")] = (statusCode, responseBody, response) =>
            new AnthropicBetaIPAllowlistRangeTooBroadException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "ip_allowlist_too_many_changes")] = (statusCode, responseBody, response) =>
            new AnthropicBetaIPAllowlistTooManyChangesException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "ip_allowlist_too_many_ranges")] = (statusCode, responseBody, response) =>
            new AnthropicBetaIPAllowlistTooManyRangesException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "ip_allowlist_would_lock_out")] = (statusCode, responseBody, response) =>
            new AnthropicBetaIPAllowlistWouldLockOutException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "key_profile_mismatch")] = (statusCode, responseBody, response) =>
            new AnthropicKeyProfileMismatchException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "legal_attestation_required")] = (statusCode, responseBody, response) =>
            new AnthropicBetaLegalAttestationRequiredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "mcp_server_name_invalid")] = (statusCode, responseBody, response) =>
            new AnthropicBetaMcpServerNameInvalidException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "media_download_failed")] = (statusCode, responseBody, response) =>
            new AnthropicMediaDownloadFailedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "media_processing_failed")] = (statusCode, responseBody, response) =>
            new AnthropicMediaProcessingFailedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "org_api_key_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicOrgApiKeyLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "org_member_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicOrgMemberLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "organization_not_eligible")] = (statusCode, responseBody, response) =>
            new AnthropicBetaOrganizationNotEligibleException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "organization_not_enrolled_in_beta")] = (statusCode, responseBody, response) =>
            new AnthropicBetaOrganizationNotEnrolledInBetaException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "organization_on_hold")] = (statusCode, responseBody, response) =>
            new AnthropicOrganizationOnHoldException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "organization_type_not_supported")] = (statusCode, responseBody, response) =>
            new AnthropicOrganizationTypeNotSupportedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "organization_url_fetch_disabled")] = (statusCode, responseBody, response) =>
            new AnthropicOrganizationUrlFetchDisabledException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "parent_organization_required")] = (statusCode, responseBody, response) =>
            new AnthropicParentOrganizationRequiredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "plugin_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicBetaPluginLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "plugin_not_available")] = (statusCode, responseBody, response) =>
            new AnthropicBetaPluginNotAvailableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "provider_not_allowed")] = (statusCode, responseBody, response) =>
            new AnthropicBetaProviderNotAllowedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "rbac_group_grants_owner_access")] = (statusCode, responseBody, response) =>
            new AnthropicRbacGroupGrantsOwnerAccessException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "rbac_group_order_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicBetaRbacGroupOrderLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "rbac_group_owner_access_unconfirmed")] = (statusCode, responseBody, response) =>
            new AnthropicRbacGroupOwnerAccessUnconfirmedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "region_not_supported")] = (statusCode, responseBody, response) =>
            new AnthropicBetaRegionNotSupportedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "report_page_too_large")] = (statusCode, responseBody, response) =>
            new AnthropicBetaReportPageTooLargeException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "repository_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicBetaRepositoryLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "repository_not_available")] = (statusCode, responseBody, response) =>
            new AnthropicBetaRepositoryNotAvailableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "repository_read_only")] = (statusCode, responseBody, response) =>
            new AnthropicBetaRepositoryReadOnlyException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "repository_renamed")] = (statusCode, responseBody, response) =>
            new AnthropicBetaRepositoryRenamedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "repository_writable")] = (statusCode, responseBody, response) =>
            new AnthropicBetaRepositoryWritableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "request_body_encoding_invalid")] = (statusCode, responseBody, response) =>
            new AnthropicRequestBodyEncodingInvalidException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "request_body_encoding_unsupported")] = (statusCode, responseBody, response) =>
            new AnthropicRequestBodyEncodingUnsupportedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "request_body_timeout")] = (statusCode, responseBody, response) =>
            new AnthropicBetaRequestBodyTimeoutException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "request_json_values_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicRequestJsonValuesLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "resumption_request_changed")] = (statusCode, responseBody, response) =>
            new AnthropicBetaResumptionRequestChangedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "resumption_token_invalid")] = (statusCode, responseBody, response) =>
            new AnthropicBetaResumptionTokenInvalidException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "resumption_token_required")] = (statusCode, responseBody, response) =>
            new AnthropicBetaResumptionTokenRequiredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "resumption_token_unusable")] = (statusCode, responseBody, response) =>
            new AnthropicBetaResumptionTokenUnusableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "scan_failed")] = (statusCode, responseBody, response) =>
            new AnthropicScanFailedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "settings_document_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicBetaSettingsDocumentLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "settings_history_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicBetaSettingsHistoryLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "slack_channel_set_up_settings_refused")] = (statusCode, responseBody, response) =>
            new AnthropicBetaSlackChannelSetUpSettingsRefusedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "storage_attach_limit_reached")] = (statusCode, responseBody, response) =>
            new AnthropicBetaStorageAttachLimitReachedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "storage_capacity_reached")] = (statusCode, responseBody, response) =>
            new AnthropicBetaStorageCapacityReachedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "storage_not_approved")] = (statusCode, responseBody, response) =>
            new AnthropicBetaStorageNotApprovedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "storage_not_attachable")] = (statusCode, responseBody, response) =>
            new AnthropicBetaStorageNotAttachableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "storage_profile_mismatch")] = (statusCode, responseBody, response) =>
            new AnthropicStorageProfileMismatchException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "storage_profile_still_required")] = (statusCode, responseBody, response) =>
            new AnthropicBetaStorageProfileStillRequiredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "storage_quota_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicStorageQuotaExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "storage_verification_failed")] = (statusCode, responseBody, response) =>
            new AnthropicBetaStorageVerificationFailedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "tag_key_archived")] = (statusCode, responseBody, response) =>
            new AnthropicBetaTagKeyArchivedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "tag_key_not_list")] = (statusCode, responseBody, response) =>
            new AnthropicBetaTagKeyNotListException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "tag_value_archived")] = (statusCode, responseBody, response) =>
            new AnthropicBetaTagValueArchivedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "tag_value_not_on_list")] = (statusCode, responseBody, response) =>
            new AnthropicBetaTagValueNotOnListException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "thread_already_continued")] = (statusCode, responseBody, response) =>
            new AnthropicThreadAlreadyContinuedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "thread_continue_in_flight")] = (statusCode, responseBody, response) =>
            new AnthropicThreadContinueInFlightException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "thread_fingerprint_mismatch")] = (statusCode, responseBody, response) =>
            new AnthropicThreadFingerprintMismatchException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "thread_unsupported_request")] = (statusCode, responseBody, response) =>
            new AnthropicThreadUnsupportedRequestException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "too_many_connector_requests")] = (statusCode, responseBody, response) =>
            new AnthropicBetaTooManyConnectorRequestsException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "too_many_connectors")] = (statusCode, responseBody, response) =>
            new AnthropicBetaTooManyConnectorsException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "too_many_listed_tag_values")] = (statusCode, responseBody, response) =>
            new AnthropicBetaTooManyListedTagValuesException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "too_many_report_groups")] = (statusCode, responseBody, response) =>
            new AnthropicBetaTooManyReportGroupsException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "too_many_unlisted_tag_values")] = (statusCode, responseBody, response) =>
            new AnthropicBetaTooManyUnlistedTagValuesException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "tool_name_conflict")] = (statusCode, responseBody, response) =>
            new AnthropicToolNameConflictException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "tool_reference_unresolved")] = (statusCode, responseBody, response) =>
            new AnthropicToolReferenceUnresolvedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "transcripts_storage_required")] = (statusCode, responseBody, response) =>
            new AnthropicBetaTranscriptsStorageRequiredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "unknown_tag_key")] = (statusCode, responseBody, response) =>
            new AnthropicBetaUnknownTagKeyException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "unsupported_charset")] = (statusCode, responseBody, response) =>
            new AnthropicUnsupportedCharsetException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "unsupported_region")] = (statusCode, responseBody, response) =>
            new AnthropicBetaUnsupportedRegionException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "user_profile_cleared")] = (statusCode, responseBody, response) =>
            new AnthropicUserProfileClearedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "user_profile_not_found")] = (statusCode, responseBody, response) =>
            new AnthropicUserProfileNotFoundException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "user_profile_required")] = (statusCode, responseBody, response) =>
            new AnthropicUserProfileRequiredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "workspace_api_key_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicWorkspaceApiKeyLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "workspace_human_review_disabled")] = (statusCode, responseBody, response) =>
            new AnthropicWorkspaceHumanReviewDisabledException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "workspace_member_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicWorkspaceMemberLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(400, "workspace_policy_violation")] = (statusCode, responseBody, response) =>
            new AnthropicWorkspacePolicyViolationException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(402, "linked_organization_billing_unavailable")] = (statusCode, responseBody, response) =>
            new AnthropicLinkedOrganizationBillingUnavailableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(402, "linked_organization_spend_limit_reached")] = (statusCode, responseBody, response) =>
            new AnthropicLinkedOrganizationSpendLimitReachedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "api_key_requester_unconfirmed")] = (statusCode, responseBody, response) =>
            new AnthropicApiKeyRequesterUnconfirmedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "api_key_scope_missing")] = (statusCode, responseBody, response) =>
            new AnthropicBetaApiKeyScopeMissingException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "cannot_sign_out_managed_member")] = (statusCode, responseBody, response) =>
            new AnthropicBetaCannotSignOutManagedMemberException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "cannot_sign_out_membership_admin")] = (statusCode, responseBody, response) =>
            new AnthropicBetaCannotSignOutMembershipAdminException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "cannot_sign_out_owner")] = (statusCode, responseBody, response) =>
            new AnthropicBetaCannotSignOutOwnerException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "cannot_sign_out_privileged_member")] = (statusCode, responseBody, response) =>
            new AnthropicBetaCannotSignOutPrivilegedMemberException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "claude_tag_credentials_not_enabled")] = (statusCode, responseBody, response) =>
            new AnthropicBetaClaudeTagCredentialsNotEnabledException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "claude_tag_writes_not_enabled")] = (statusCode, responseBody, response) =>
            new AnthropicBetaClaudeTagWritesNotEnabledException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "compliance_configuration_restricted")] = (statusCode, responseBody, response) =>
            new AnthropicBetaComplianceConfigurationRestrictedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "environment_create_disabled")] = (statusCode, responseBody, response) =>
            new AnthropicBetaEnvironmentCreateDisabledException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "environment_update_disabled")] = (statusCode, responseBody, response) =>
            new AnthropicBetaEnvironmentUpdateDisabledException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "ip_allowlist_changes_disabled")] = (statusCode, responseBody, response) =>
            new AnthropicBetaIPAllowlistChangesDisabledException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "ip_not_in_allowed_range")] = (statusCode, responseBody, response) =>
            new AnthropicBetaIPNotInAllowedRangeException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "linked_billing_required")] = (statusCode, responseBody, response) =>
            new AnthropicLinkedBillingRequiredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "organization_level_scoped_api_key_required")] = (
            statusCode,
            responseBody,
            response
        ) =>
            new AnthropicBetaOrganizationLevelScopedApiKeyRequiredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "organization_mcp_servers_disabled")] = (statusCode, responseBody, response) =>
            new AnthropicBetaOrganizationMcpServersDisabledException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "organization_media_urls_disabled")] = (statusCode, responseBody, response) =>
            new AnthropicOrganizationMediaUrlsDisabledException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "remote_sessions_not_enabled")] = (statusCode, responseBody, response) =>
            new AnthropicBetaRemoteSessionsNotEnabledException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "sandbox_egress_restricted")] = (statusCode, responseBody, response) =>
            new AnthropicSandboxEgressRestrictedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "spend_limits_admin_api_writes_not_enabled")] = (
            statusCode,
            responseBody,
            response
        ) =>
            new AnthropicBetaSpendLimitsAdminApiWritesNotEnabledException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "user_profile_billing_not_authorized")] = (statusCode, responseBody, response) =>
            new AnthropicUserProfileBillingNotAuthorizedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(403, "user_profile_not_billable")] = (statusCode, responseBody, response) =>
            new AnthropicUserProfileNotBillableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(404, "eligibility_list_file_retired")] = (statusCode, responseBody, response) =>
            new AnthropicBetaEligibilityListFileRetiredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(404, "eligibility_list_not_found")] = (statusCode, responseBody, response) =>
            new AnthropicBetaEligibilityListNotFoundException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(404, "environment_not_found")] = (statusCode, responseBody, response) =>
            new AnthropicBetaEnvironmentNotFoundException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(404, "file_expired")] = (statusCode, responseBody, response) =>
            new AnthropicFileExpiredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(404, "rbac_group_managed_settings_not_found")] = (statusCode, responseBody, response) =>
            new AnthropicBetaRbacGroupManagedSettingsNotFoundException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(404, "rbac_group_not_found")] = (statusCode, responseBody, response) =>
            new AnthropicBetaRbacGroupNotFoundException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(404, "rbac_role_not_found")] = (statusCode, responseBody, response) =>
            new AnthropicRbacRoleNotFoundException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(404, "slack_channel_set_up_environment_not_found")] = (
            statusCode,
            responseBody,
            response
        ) =>
            new AnthropicBetaSlackChannelSetUpEnvironmentNotFoundException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(404, "thread_not_found")] = (statusCode, responseBody, response) =>
            new AnthropicThreadNotFoundException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "concurrent_membership_change")] = (statusCode, responseBody, response) =>
            new AnthropicConcurrentMembershipChangeException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "credential_already_exists")] = (statusCode, responseBody, response) =>
            new AnthropicBetaCredentialAlreadyExistsException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "credential_host_in_use")] = (statusCode, responseBody, response) =>
            new AnthropicBetaCredentialHostInUseException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "domain_already_exists")] = (statusCode, responseBody, response) =>
            new AnthropicBetaDomainAlreadyExistsException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "external_key_changed")] = (statusCode, responseBody, response) =>
            new AnthropicExternalKeyChangedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "gcp_project_controlled_by_another_organization")] = (
            statusCode,
            responseBody,
            response
        ) =>
            new AnthropicBetaGcpProjectControlledByAnotherOrganizationException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "ip_allowlist_busy")] = (statusCode, responseBody, response) =>
            new AnthropicBetaIPAllowlistBusyException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "ip_allowlist_version_mismatch")] = (statusCode, responseBody, response) =>
            new AnthropicBetaIPAllowlistVersionMismatchException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "plugin_name_taken")] = (statusCode, responseBody, response) =>
            new AnthropicPluginNameTakenException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "scan_pending")] = (statusCode, responseBody, response) =>
            new AnthropicScanPendingException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "skill_name_taken")] = (statusCode, responseBody, response) =>
            new AnthropicSkillNameTakenException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "skill_read_blocked_undecryptable")] = (statusCode, responseBody, response) =>
            new AnthropicSkillReadBlockedUndecryptableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "slack_channel_set_up_settings_conflict")] = (statusCode, responseBody, response) =>
            new AnthropicBetaSlackChannelSetUpSettingsConflictException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "storage_already_registered")] = (statusCode, responseBody, response) =>
            new AnthropicBetaStorageAlreadyRegisteredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "storage_attached_during_archive")] = (statusCode, responseBody, response) =>
            new AnthropicStorageAttachedDuringArchiveException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "storage_changed_concurrently")] = (statusCode, responseBody, response) =>
            new AnthropicBetaStorageChangedConcurrentlyException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "storage_in_use")] = (statusCode, responseBody, response) =>
            new AnthropicBetaStorageInUseException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(409, "workspace_changed_concurrently")] = (statusCode, responseBody, response) =>
            new AnthropicBetaWorkspaceChangedConcurrentlyException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(412, "heartbeat_precondition_failed")] = (statusCode, responseBody, response) =>
            new AnthropicBetaHeartbeatPreconditionFailedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(413, "request_body_too_large_after_decoding")] = (statusCode, responseBody, response) =>
            new AnthropicRequestBodyTooLargeAfterDecodingException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(429, "contract_spend_limit_reached")] = (statusCode, responseBody, response) =>
            new AnthropicContractSpendLimitReachedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(429, "enforced_spend_limit_reached")] = (statusCode, responseBody, response) =>
            new AnthropicEnforcedSpendLimitReachedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(429, "ramp_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicRampLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(429, "schema_compilation_rate_limit_exceeded")] = (statusCode, responseBody, response) =>
            new AnthropicSchemaCompilationRateLimitExceededException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(503, "authorization_check_unavailable")] = (statusCode, responseBody, response) =>
            new AnthropicBetaAuthorizationCheckUnavailableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(503, "block_not_recorded")] = (statusCode, responseBody, response) =>
            new AnthropicBetaBlockNotRecordedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(503, "block_not_removed")] = (statusCode, responseBody, response) =>
            new AnthropicBetaBlockNotRemovedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(503, "change_outcome_unknown")] = (statusCode, responseBody, response) =>
            new AnthropicChangeOutcomeUnknownException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(503, "cmek_context_unavailable")] = (statusCode, responseBody, response) =>
            new AnthropicCmekContextUnavailableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(503, "cmek_key_unreachable")] = (statusCode, responseBody, response) =>
            new AnthropicCmekKeyUnreachableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(503, "registration_pending")] = (statusCode, responseBody, response) =>
            new AnthropicRegistrationPendingException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(503, "storage_not_ready")] = (statusCode, responseBody, response) =>
            new AnthropicStorageNotReadyException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(503, "workspace_created_incomplete")] = (statusCode, responseBody, response) =>
            new AnthropicWorkspaceCreatedIncompleteException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(529, "compaction_unavailable")] = (statusCode, responseBody, response) =>
            new AnthropicCompactionUnavailableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        [(529, "resumption_token_check_unavailable")] = (statusCode, responseBody, response) =>
            new AnthropicBetaResumptionTokenCheckUnavailableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
    };

    public static AnthropicApiException CreateApiException(
        HttpStatusCode statusCode,
        string responseBody
    ) => CreateApiException(statusCode, responseBody, null);

    internal static AnthropicApiException CreateApiException(
        HttpStatusCode statusCode,
        string responseBody,
        HttpResponse? response
    )
    {
        var errorCode = WrappedJsonSerializer.GetNullableClassProperty<string>(
            WrappedJsonSerializer.GetNullableStructProperty<JsonElement>(
                WrappedJsonSerializer.GetNullableStructProperty<JsonElement>(
                    WrappedJsonSerializer.ParseOrDefault(responseBody),
                    "error"
                ) ?? default,
                "details"
            ) ?? default,
            "error_code"
        );
        if (ErrorCodeExceptions.TryGetValue(((int)statusCode, errorCode), out var create))
        {
            return create(statusCode, responseBody, response);
        }

        return (int)statusCode switch
        {
            400 => new AnthropicBadRequestException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            401 => new AnthropicUnauthorizedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            402 => new AnthropicPaymentRequiredException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            403 => new AnthropicForbiddenException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            404 => new AnthropicNotFoundException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            408 => new AnthropicRequestTimeoutException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            409 => new AnthropicConflictException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            412 => new AnthropicPreconditionFailedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            413 => new AnthropicContentTooLargeException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            422 => new AnthropicUnprocessableEntityException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            429 => new AnthropicRateLimitException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            431 => new AnthropicRequestHeaderFieldsTooLargeException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            499 => new AnthropicClientClosedRequestException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            501 => new AnthropicNotImplementedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            503 => new AnthropicServiceUnavailableException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            504 => new AnthropicGatewayTimeoutException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            529 => new AnthropicOverloadedException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            >= 400 and <= 499 => new Anthropic4xxException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            >= 500 and <= 599 => new Anthropic5xxException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
            _ => new AnthropicUnexpectedStatusCodeException()
            {
                StatusCode = statusCode,
                ResponseBody = responseBody,
                RequestID = response?.RequestID,
                WorkspaceID = response?.WorkspaceID,
                RequestPath = response?.RawMessage.RequestMessage?.RequestUri?.AbsolutePath,
            },
        };
    }

    internal static ErrorType? ExtractErrorType(string jsonBody)
    {
        try
        {
            using var doc = JsonDocument.Parse(jsonBody);
            if (
                doc.RootElement.ValueKind == JsonValueKind.Object
                && doc.RootElement.TryGetProperty("error", out var errorElement)
                && errorElement.ValueKind == JsonValueKind.Object
                && errorElement.TryGetProperty("type", out var typeElement)
                && typeElement.ValueKind == JsonValueKind.String
            )
            {
                var result = typeElement.Deserialize<ErrorType>();
                return Enum.IsDefined(typeof(ErrorType), result) ? result : null;
            }
        }
        catch (JsonException)
        {
            // Response body isn't valid JSON — leave ErrorType as null
        }
        return null;
    }
}
