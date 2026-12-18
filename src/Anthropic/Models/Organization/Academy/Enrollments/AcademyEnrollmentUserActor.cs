using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.Academy.Enrollments;

/// <summary>
/// The member whose enrollment this is.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<AcademyEnrollmentUserActor, AcademyEnrollmentUserActorFromRaw>)
)]
public sealed record class AcademyEnrollmentUserActor : JsonModel
{
    /// <summary>
    /// The member's email address; null if they have no verified one.
    /// </summary>
    public required string? EmailAddress
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("email_address");
        }
        init { this._rawData.Set("email_address", value); }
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
    /// Tagged ID of the user (`user_` prefix).
    /// </summary>
    public required string UserID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("user_id");
        }
        init { this._rawData.Set("user_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.EmailAddress;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("user_actor")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.UserID;
    }

    public AcademyEnrollmentUserActor()
    {
        this.Type = JsonSerializer.SerializeToElement("user_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AcademyEnrollmentUserActor(AcademyEnrollmentUserActor academyEnrollmentUserActor)
        : base(academyEnrollmentUserActor) { }
#pragma warning restore CS8618

    public AcademyEnrollmentUserActor(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("user_actor");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AcademyEnrollmentUserActor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AcademyEnrollmentUserActorFromRaw.FromRawUnchecked"/>
    public static AcademyEnrollmentUserActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AcademyEnrollmentUserActorFromRaw : IFromRawJson<AcademyEnrollmentUserActor>
{
    /// <inheritdoc/>
    public AcademyEnrollmentUserActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => AcademyEnrollmentUserActor.FromRawUnchecked(rawData);
}
