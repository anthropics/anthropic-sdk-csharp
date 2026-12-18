using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.Academy.Enrollments;

namespace Anthropic.Tests.Models.Organization.Academy.Enrollments;

public class AcademyEnrollmentInProgressStatusTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AcademyEnrollmentInProgressStatus { };

        JsonElement expectedType = JsonSerializer.SerializeToElement("in_progress");

        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AcademyEnrollmentInProgressStatus { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AcademyEnrollmentInProgressStatus>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AcademyEnrollmentInProgressStatus { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AcademyEnrollmentInProgressStatus>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedType = JsonSerializer.SerializeToElement("in_progress");

        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AcademyEnrollmentInProgressStatus { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AcademyEnrollmentInProgressStatus { };

        AcademyEnrollmentInProgressStatus copied = new(model);

        Assert.Equal(model, copied);
    }
}
