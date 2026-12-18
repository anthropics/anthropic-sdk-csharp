using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.Academy.Enrollments;

namespace Anthropic.Tests.Models.Organization.Academy.Enrollments;

public class AcademyEnrollmentStatusTest : TestBase
{
    [Fact]
    public void EnrolledValidationWorks()
    {
        AcademyEnrollmentStatus value = new AcademyEnrollmentEnrolledStatus();
        value.Validate();
    }

    [Fact]
    public void InProgressValidationWorks()
    {
        AcademyEnrollmentStatus value = new AcademyEnrollmentInProgressStatus();
        value.Validate();
    }

    [Fact]
    public void CompletedValidationWorks()
    {
        AcademyEnrollmentStatus value = new AcademyEnrollmentCompletedStatus(
            DateTimeOffset.Parse("2026-12-08T18:04:00Z")
        );
        value.Validate();
    }

    [Fact]
    public void WithdrawnValidationWorks()
    {
        AcademyEnrollmentStatus value = new AcademyEnrollmentWithdrawnStatus();
        value.Validate();
    }

    [Fact]
    public void EnrolledSerializationRoundtripWorks()
    {
        AcademyEnrollmentStatus value = new AcademyEnrollmentEnrolledStatus();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AcademyEnrollmentStatus>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InProgressSerializationRoundtripWorks()
    {
        AcademyEnrollmentStatus value = new AcademyEnrollmentInProgressStatus();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AcademyEnrollmentStatus>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CompletedSerializationRoundtripWorks()
    {
        AcademyEnrollmentStatus value = new AcademyEnrollmentCompletedStatus(
            DateTimeOffset.Parse("2026-12-08T18:04:00Z")
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AcademyEnrollmentStatus>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WithdrawnSerializationRoundtripWorks()
    {
        AcademyEnrollmentStatus value = new AcademyEnrollmentWithdrawnStatus();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AcademyEnrollmentStatus>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EnrolledTypeWorks()
    {
        AcademyEnrollmentStatus value = new AcademyEnrollmentEnrolledStatus();
        Assert.Equal(AcademyEnrollmentStatusType.Enrolled, value.Type.Value());
    }

    [Fact]
    public void InProgressTypeWorks()
    {
        AcademyEnrollmentStatus value = new AcademyEnrollmentInProgressStatus();
        Assert.Equal(AcademyEnrollmentStatusType.InProgress, value.Type.Value());
    }

    [Fact]
    public void CompletedTypeWorks()
    {
        AcademyEnrollmentStatus value = new AcademyEnrollmentCompletedStatus(
            DateTimeOffset.Parse("2026-12-08T18:04:00Z")
        );
        Assert.Equal(AcademyEnrollmentStatusType.Completed, value.Type.Value());
    }

    [Fact]
    public void WithdrawnTypeWorks()
    {
        AcademyEnrollmentStatus value = new AcademyEnrollmentWithdrawnStatus();
        Assert.Equal(AcademyEnrollmentStatusType.Withdrawn, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        AcademyEnrollmentStatus value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "enrolled"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, AcademyEnrollmentStatusType> expectedType =
            AcademyEnrollmentStatusType.Enrolled;

        Assert.Equal(expectedType, value.Type);

        AcademyEnrollmentStatus emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class AcademyEnrollmentStatusTypeTest : TestBase
{
    [Theory]
    [InlineData(AcademyEnrollmentStatusType.Enrolled)]
    [InlineData(AcademyEnrollmentStatusType.InProgress)]
    [InlineData(AcademyEnrollmentStatusType.Completed)]
    [InlineData(AcademyEnrollmentStatusType.Withdrawn)]
    public void Validation_Works(AcademyEnrollmentStatusType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AcademyEnrollmentStatusType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AcademyEnrollmentStatusType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(AcademyEnrollmentStatusType.Enrolled, 156804940, "enrolled")]
    [InlineData(AcademyEnrollmentStatusType.InProgress, 1863705547, "in_progress")]
    [InlineData(AcademyEnrollmentStatusType.Completed, 944373460, "completed")]
    [InlineData(AcademyEnrollmentStatusType.Withdrawn, 1245119872, "withdrawn")]
    public void EnumMemberSerializationRoundtrip_Works(
        AcademyEnrollmentStatusType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AcademyEnrollmentStatusType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AcademyEnrollmentStatusType>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, AcademyEnrollmentStatusType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AcademyEnrollmentStatusType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
