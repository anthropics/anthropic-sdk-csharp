using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;

namespace Anthropic.Tests.Core;

public class JsonModelConverterTest : TestBase
{
    [JsonConverter(typeof(JsonModelConverter<Model, ModelFromRaw>))]
    sealed record class Model : JsonModel
    {
        public Model(IReadOnlyDictionary<string, JsonElement> rawData) =>
            this._rawData = new(rawData);

        public override void Validate() { }
    }

    sealed class ModelFromRaw : IFromRawJson<Model>
    {
        public Model FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
            new(rawData);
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

    [Fact]
    public void Read_OfRepeatedKey_KeepsLastValue()
    {
        var model = JsonSerializer.Deserialize<Model>(
            "{\"a\":1,\"b\":2,\"c\":3,\"d\":4,\"e\":5,\"f\":6,\"g\":7,\"h\":8,\"a\":9}",
            ModelBase.SerializerOptions
        );

        Assert.NotNull(model);
        Assert.Equal(8, model.RawData.Count);
        Assert.Equal(9, model.RawData["a"].GetInt32());
    }
}
