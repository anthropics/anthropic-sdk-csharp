using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Webhooks;

[JsonConverter(
    typeof(JsonModelConverter<
        BetaWebhookDeploymentRunStartedEventData,
        BetaWebhookDeploymentRunStartedEventDataFromRaw
    >)
)]
public sealed record class BetaWebhookDeploymentRunStartedEventData : JsonModel
{
    /// <summary>
    /// ID of the resource named by the prefix of `type`.
    /// </summary>
    [Obsolete(
        "Use the field named for the event's resource instead, such as `session_id` on a session event."
    )]
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// ID of the deployment run that triggered the event.
    /// </summary>
    public required string DeploymentRunID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("deployment_run_id");
        }
        init { this._rawData.Set("deployment_run_id", value); }
    }

    public required string OrganizationID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("organization_id");
        }
        init { this._rawData.Set("organization_id", value); }
    }

    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    public required string WorkspaceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("workspace_id");
        }
        init { this._rawData.Set("workspace_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.DeploymentRunID;
        _ = this.OrganizationID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("deployment_run.started")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.WorkspaceID;
    }

    [Obsolete("Required properties are deprecated: id")]
    public BetaWebhookDeploymentRunStartedEventData()
    {
        this.Type = JsonSerializer.SerializeToElement("deployment_run.started");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    [Obsolete("Required properties are deprecated: id")]
    public BetaWebhookDeploymentRunStartedEventData(
        BetaWebhookDeploymentRunStartedEventData betaWebhookDeploymentRunStartedEventData
    )
        : base(betaWebhookDeploymentRunStartedEventData) { }
#pragma warning restore CS8618

    [Obsolete("Required properties are deprecated: id")]
    public BetaWebhookDeploymentRunStartedEventData(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("deployment_run.started");
    }

#pragma warning disable CS8618
    [Obsolete("Required properties are deprecated: id")]
    [SetsRequiredMembers]
    BetaWebhookDeploymentRunStartedEventData(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaWebhookDeploymentRunStartedEventDataFromRaw.FromRawUnchecked"/>
    public static BetaWebhookDeploymentRunStartedEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaWebhookDeploymentRunStartedEventDataFromRaw
    : IFromRawJson<BetaWebhookDeploymentRunStartedEventData>
{
    /// <inheritdoc/>
    public BetaWebhookDeploymentRunStartedEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaWebhookDeploymentRunStartedEventData.FromRawUnchecked(rawData);
}
