using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.TelemetryDestinations.Workspaces;

/// <summary>
/// Confirmation that a workspace was removed from a destination's list.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        DeletedTelemetryDestinationWorkspace,
        DeletedTelemetryDestinationWorkspaceFromRaw
    >)
)]
public sealed record class DeletedTelemetryDestinationWorkspace : JsonModel
{
    /// <summary>
    /// ID of the telemetry destination (`tdst_...`).
    /// </summary>
    public required string TelemetryDestinationID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("telemetry_destination_id");
        }
        init { this._rawData.Set("telemetry_destination_id", value); }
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

    /// <summary>
    /// ID of the workspace that was removed (`wrkspc_...`).
    /// </summary>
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
        _ = this.TelemetryDestinationID;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("telemetry_destination_workspace_deleted")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.WorkspaceID;
    }

    public DeletedTelemetryDestinationWorkspace()
    {
        this.Type = JsonSerializer.SerializeToElement("telemetry_destination_workspace_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DeletedTelemetryDestinationWorkspace(
        DeletedTelemetryDestinationWorkspace deletedTelemetryDestinationWorkspace
    )
        : base(deletedTelemetryDestinationWorkspace) { }
#pragma warning restore CS8618

    public DeletedTelemetryDestinationWorkspace(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("telemetry_destination_workspace_deleted");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DeletedTelemetryDestinationWorkspace(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DeletedTelemetryDestinationWorkspaceFromRaw.FromRawUnchecked"/>
    public static DeletedTelemetryDestinationWorkspace FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DeletedTelemetryDestinationWorkspaceFromRaw
    : IFromRawJson<DeletedTelemetryDestinationWorkspace>
{
    /// <inheritdoc/>
    public DeletedTelemetryDestinationWorkspace FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => DeletedTelemetryDestinationWorkspace.FromRawUnchecked(rawData);
}
