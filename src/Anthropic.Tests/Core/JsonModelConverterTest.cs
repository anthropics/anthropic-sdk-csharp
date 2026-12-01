using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Anthropic.Core;

namespace Anthropic.Tests.Core;

public class JsonModelConverterTest : TestBase
{
    sealed record class Model : JsonModel
    {
        public override void Validate() { }
    }

    sealed class ModelFromRaw : IFromRawJson<Model>
    {
        public Model FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) => new();
    }

    [Fact]
    public void Read_OfArray_ThrowsOnFirstToken()
    {
        var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes("[]"));
        reader.Read();

        try
        {
            new JsonModelConverter<Model, ModelFromRaw>().Read(
                ref reader,
                typeof(Model),
                ModelBase.SerializerOptions
            );
            Assert.Fail("Read did not throw");
        }
        catch (JsonException) { }

        Assert.Equal(JsonTokenType.StartArray, reader.TokenType);
    }
}
