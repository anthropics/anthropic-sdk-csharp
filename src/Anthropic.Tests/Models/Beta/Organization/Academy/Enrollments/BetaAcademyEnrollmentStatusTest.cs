using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Organization.Academy.Enrollments;

namespace Anthropic.Tests.Models.Beta.Organization.Academy.Enrollments;

public class BetaAcademyEnrollmentStatusTest : TestBase
{
    [Fact]
    public void EnrolledValidationWorks()
    {
        BetaAcademyEnrollmentStatus value = new BetaAcademyEnrollmentEnrolledStatus();
        value.Validate();
    }

    [Fact]
    public void InProgressValidationWorks()
    {
        BetaAcademyEnrollmentStatus value = new BetaAcademyEnrollmentInProgressStatus();
        value.Validate();
    }

    [Fact]
    public void CompletedValidationWorks()
    {
        BetaAcademyEnrollmentStatus value = new BetaAcademyEnrollmentCompletedStatus(
            DateTimeOffset.Parse("2026-12-08T18:04:00Z")
        );
        value.Validate();
    }

    [Fact]
    public void WithdrawnValidationWorks()
    {
        BetaAcademyEnrollmentStatus value = new BetaAcademyEnrollmentWithdrawnStatus();
        value.Validate();
    }

    [Fact]
    public void EnrolledSerializationRoundtripWorks()
    {
        BetaAcademyEnrollmentStatus value = new BetaAcademyEnrollmentEnrolledStatus();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaAcademyEnrollmentStatus>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InProgressSerializationRoundtripWorks()
    {
        BetaAcademyEnrollmentStatus value = new BetaAcademyEnrollmentInProgressStatus();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaAcademyEnrollmentStatus>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CompletedSerializationRoundtripWorks()
    {
        BetaAcademyEnrollmentStatus value = new BetaAcademyEnrollmentCompletedStatus(
            DateTimeOffset.Parse("2026-12-08T18:04:00Z")
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaAcademyEnrollmentStatus>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void WithdrawnSerializationRoundtripWorks()
    {
        BetaAcademyEnrollmentStatus value = new BetaAcademyEnrollmentWithdrawnStatus();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BetaAcademyEnrollmentStatus>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EnrolledTypeWorks()
    {
        BetaAcademyEnrollmentStatus value = new BetaAcademyEnrollmentEnrolledStatus();
        Assert.Equal(BetaAcademyEnrollmentStatusType.Enrolled, value.Type.Value());
    }

    [Fact]
    public void InProgressTypeWorks()
    {
        BetaAcademyEnrollmentStatus value = new BetaAcademyEnrollmentInProgressStatus();
        Assert.Equal(BetaAcademyEnrollmentStatusType.InProgress, value.Type.Value());
    }

    [Fact]
    public void CompletedTypeWorks()
    {
        BetaAcademyEnrollmentStatus value = new BetaAcademyEnrollmentCompletedStatus(
            DateTimeOffset.Parse("2026-12-08T18:04:00Z")
        );
        Assert.Equal(BetaAcademyEnrollmentStatusType.Completed, value.Type.Value());
    }

    [Fact]
    public void WithdrawnTypeWorks()
    {
        BetaAcademyEnrollmentStatus value = new BetaAcademyEnrollmentWithdrawnStatus();
        Assert.Equal(BetaAcademyEnrollmentStatusType.Withdrawn, value.Type.Value());
    }

    [Fact]
    public void UnknownVariantCommonProperties_Works()
    {
        BetaAcademyEnrollmentStatus value = new(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "enrolled"
                }
                """
            )
        );
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());

        ApiEnum<string, BetaAcademyEnrollmentStatusType> expectedType =
            BetaAcademyEnrollmentStatusType.Enrolled;

        Assert.Equal(expectedType, value.Type);

        BetaAcademyEnrollmentStatus emptyValue = new(JsonSerializer.Deserialize<JsonElement>("{}"));

        Assert.Throws<AnthropicInvalidDataException>(() => emptyValue.Type);
    }
}

public class BetaAcademyEnrollmentStatusTypeTest : TestBase
{
    [Theory]
    [InlineData(BetaAcademyEnrollmentStatusType.Enrolled)]
    [InlineData(BetaAcademyEnrollmentStatusType.InProgress)]
    [InlineData(BetaAcademyEnrollmentStatusType.Completed)]
    [InlineData(BetaAcademyEnrollmentStatusType.Withdrawn)]
    public void Validation_Works(BetaAcademyEnrollmentStatusType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaAcademyEnrollmentStatusType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaAcademyEnrollmentStatusType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaAcademyEnrollmentStatusType.Enrolled, 156804940, "enrolled")]
    [InlineData(BetaAcademyEnrollmentStatusType.InProgress, 1863705547, "in_progress")]
    [InlineData(BetaAcademyEnrollmentStatusType.Completed, 944373460, "completed")]
    [InlineData(BetaAcademyEnrollmentStatusType.Withdrawn, 1245119872, "withdrawn")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaAcademyEnrollmentStatusType rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaAcademyEnrollmentStatusType> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaAcademyEnrollmentStatusType>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaAcademyEnrollmentStatusType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaAcademyEnrollmentStatusType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
