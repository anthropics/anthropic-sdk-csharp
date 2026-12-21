using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Organization.Academy.Enrollments;

namespace Anthropic.Tests.Models.Organization.Academy.Enrollments;

public class AcademyEnrollmentWithdrawnStatusTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AcademyEnrollmentWithdrawnStatus { };

        JsonElement expectedType = JsonSerializer.SerializeToElement("withdrawn");

        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AcademyEnrollmentWithdrawnStatus { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AcademyEnrollmentWithdrawnStatus>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AcademyEnrollmentWithdrawnStatus { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AcademyEnrollmentWithdrawnStatus>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedType = JsonSerializer.SerializeToElement("withdrawn");

        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AcademyEnrollmentWithdrawnStatus { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AcademyEnrollmentWithdrawnStatus { };

        AcademyEnrollmentWithdrawnStatus copied = new(model);

        Assert.Equal(model, copied);
    }
}
