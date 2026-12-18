using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.Academy.Enrollments;

namespace Anthropic.Tests.Models.Organization.Academy.Enrollments;

public class AcademyEnrollmentCompletedStatusTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AcademyEnrollmentCompletedStatus
        {
            CompletedAt = DateTimeOffset.Parse("2026-12-08T18:04:00Z"),
        };

        DateTimeOffset expectedCompletedAt = DateTimeOffset.Parse("2026-12-08T18:04:00Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("completed");

        Assert.Equal(expectedCompletedAt, model.CompletedAt);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AcademyEnrollmentCompletedStatus
        {
            CompletedAt = DateTimeOffset.Parse("2026-12-08T18:04:00Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AcademyEnrollmentCompletedStatus>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AcademyEnrollmentCompletedStatus
        {
            CompletedAt = DateTimeOffset.Parse("2026-12-08T18:04:00Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AcademyEnrollmentCompletedStatus>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedCompletedAt = DateTimeOffset.Parse("2026-12-08T18:04:00Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("completed");

        Assert.Equal(expectedCompletedAt, deserialized.CompletedAt);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AcademyEnrollmentCompletedStatus
        {
            CompletedAt = DateTimeOffset.Parse("2026-12-08T18:04:00Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AcademyEnrollmentCompletedStatus
        {
            CompletedAt = DateTimeOffset.Parse("2026-12-08T18:04:00Z"),
        };

        AcademyEnrollmentCompletedStatus copied = new(model);

        Assert.Equal(model, copied);
    }
}
