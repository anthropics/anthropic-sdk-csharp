using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Organization.Academy.Enrollments;

namespace Anthropic.Tests.Models.Beta.Organization.Academy.Enrollments;

public class EnrollmentListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new EnrollmentListParams
        {
            Limit = 1,
            Order = BetaAcademyEnrollmentListOrder.Asc,
            OrderBy = BetaAcademyEnrollmentListOrderBy.CreatedAt,
            Page = "x",
            UpdatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        long expectedLimit = 1;
        ApiEnum<string, BetaAcademyEnrollmentListOrder> expectedOrder =
            BetaAcademyEnrollmentListOrder.Asc;
        ApiEnum<string, BetaAcademyEnrollmentListOrderBy> expectedOrderBy =
            BetaAcademyEnrollmentListOrderBy.CreatedAt;
        string expectedPage = "x";
        DateTimeOffset expectedUpdatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedUpdatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedUpdatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedUpdatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<ApiEnum<string, AnthropicBeta>> expectedBetas = [AnthropicBeta.ComputerUse2024_10_22];

        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedOrder, parameters.Order);
        Assert.Equal(expectedOrderBy, parameters.OrderBy);
        Assert.Equal(expectedPage, parameters.Page);
        Assert.Equal(expectedUpdatedAtGt, parameters.UpdatedAtGt);
        Assert.Equal(expectedUpdatedAtGte, parameters.UpdatedAtGte);
        Assert.Equal(expectedUpdatedAtLt, parameters.UpdatedAtLt);
        Assert.Equal(expectedUpdatedAtLte, parameters.UpdatedAtLte);
        Assert.NotNull(parameters.Betas);
        Assert.Equal(expectedBetas.Count, parameters.Betas.Count);
        for (int i = 0; i < expectedBetas.Count; i++)
        {
            Assert.Equal(expectedBetas[i], parameters.Betas[i]);
        }
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new EnrollmentListParams
        {
            Page = "x",
            UpdatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Order);
        Assert.False(parameters.RawQueryData.ContainsKey("order"));
        Assert.Null(parameters.OrderBy);
        Assert.False(parameters.RawQueryData.ContainsKey("order_by"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new EnrollmentListParams
        {
            Page = "x",
            UpdatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            Limit = null,
            Order = null,
            OrderBy = null,
            Betas = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Order);
        Assert.False(parameters.RawQueryData.ContainsKey("order"));
        Assert.Null(parameters.OrderBy);
        Assert.False(parameters.RawQueryData.ContainsKey("order_by"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new EnrollmentListParams
        {
            Limit = 1,
            Order = BetaAcademyEnrollmentListOrder.Asc,
            OrderBy = BetaAcademyEnrollmentListOrderBy.CreatedAt,
            Page = "x",
            UpdatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        } with
        {
            // Null should be interpreted as omitted for these properties
            Limit = null,
            Order = null,
            OrderBy = null,
            Betas = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Order);
        Assert.False(parameters.RawQueryData.ContainsKey("order"));
        Assert.Null(parameters.OrderBy);
        Assert.False(parameters.RawQueryData.ContainsKey("order_by"));
        Assert.Null(parameters.Betas);
        Assert.False(parameters.RawHeaderData.ContainsKey("anthropic-beta"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new EnrollmentListParams
        {
            Limit = 1,
            Order = BetaAcademyEnrollmentListOrder.Asc,
            OrderBy = BetaAcademyEnrollmentListOrderBy.CreatedAt,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.UpdatedAtGt);
        Assert.False(parameters.RawQueryData.ContainsKey("updated_at[gt]"));
        Assert.Null(parameters.UpdatedAtGte);
        Assert.False(parameters.RawQueryData.ContainsKey("updated_at[gte]"));
        Assert.Null(parameters.UpdatedAtLt);
        Assert.False(parameters.RawQueryData.ContainsKey("updated_at[lt]"));
        Assert.Null(parameters.UpdatedAtLte);
        Assert.False(parameters.RawQueryData.ContainsKey("updated_at[lte]"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new EnrollmentListParams
        {
            Limit = 1,
            Order = BetaAcademyEnrollmentListOrder.Asc,
            OrderBy = BetaAcademyEnrollmentListOrderBy.CreatedAt,
            Betas = [AnthropicBeta.ComputerUse2024_10_22],

            Page = null,
            UpdatedAtGt = null,
            UpdatedAtGte = null,
            UpdatedAtLt = null,
            UpdatedAtLte = null,
        };

        Assert.Null(parameters.Page);
        Assert.True(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.UpdatedAtGt);
        Assert.True(parameters.RawQueryData.ContainsKey("updated_at[gt]"));
        Assert.Null(parameters.UpdatedAtGte);
        Assert.True(parameters.RawQueryData.ContainsKey("updated_at[gte]"));
        Assert.Null(parameters.UpdatedAtLt);
        Assert.True(parameters.RawQueryData.ContainsKey("updated_at[lt]"));
        Assert.Null(parameters.UpdatedAtLte);
        Assert.True(parameters.RawQueryData.ContainsKey("updated_at[lte]"));
    }

    [Fact]
    public void Url_Works()
    {
        EnrollmentListParams parameters = new()
        {
            Limit = 1,
            Order = BetaAcademyEnrollmentListOrder.Asc,
            OrderBy = BetaAcademyEnrollmentListOrderBy.CreatedAt,
            Page = "x",
            UpdatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            UpdatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            UpdatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            UpdatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
        };

        var url = parameters.Url(new() { ApiKey = "my-anthropic-api-key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.anthropic.com/v1/organizations/academy/enrollments?limit=1&order=asc&order_by=created_at&page=x&updated_at%5Bgt%5D=2019-12-27T18%3A11%3A19.117%2B00%3A00&updated_at%5Bgte%5D=2019-12-27T18%3A11%3A19.117%2B00%3A00&updated_at%5Blt%5D=2019-12-27T18%3A11%3A19.117%2B00%3A00&updated_at%5Blte%5D=2019-12-27T18%3A11%3A19.117%2B00%3A00"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        EnrollmentListParams parameters = new() { Betas = [AnthropicBeta.ComputerUse2024_10_22] };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "my-anthropic-api-key" });

        Assert.Equal(
            ["computer-use-2024-10-22"],
            requestMessage.Headers.GetValues("anthropic-beta")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new EnrollmentListParams
        {
            Limit = 1,
            Order = BetaAcademyEnrollmentListOrder.Asc,
            OrderBy = BetaAcademyEnrollmentListOrderBy.CreatedAt,
            Page = "x",
            UpdatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Betas = [AnthropicBeta.ComputerUse2024_10_22],
        };

        EnrollmentListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class BetaAcademyEnrollmentListOrderTest : TestBase
{
    [Theory]
    [InlineData(BetaAcademyEnrollmentListOrder.Asc)]
    [InlineData(BetaAcademyEnrollmentListOrder.Desc)]
    public void Validation_Works(BetaAcademyEnrollmentListOrder rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaAcademyEnrollmentListOrder> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaAcademyEnrollmentListOrder>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaAcademyEnrollmentListOrder.Asc, 755640198, "asc")]
    [InlineData(BetaAcademyEnrollmentListOrder.Desc, 1005339449, "desc")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaAcademyEnrollmentListOrder rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaAcademyEnrollmentListOrder> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaAcademyEnrollmentListOrder>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaAcademyEnrollmentListOrder>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaAcademyEnrollmentListOrder>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class BetaAcademyEnrollmentListOrderByTest : TestBase
{
    [Theory]
    [InlineData(BetaAcademyEnrollmentListOrderBy.CreatedAt)]
    [InlineData(BetaAcademyEnrollmentListOrderBy.UpdatedAt)]
    public void Validation_Works(BetaAcademyEnrollmentListOrderBy rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaAcademyEnrollmentListOrderBy> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaAcademyEnrollmentListOrderBy>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BetaAcademyEnrollmentListOrderBy.CreatedAt, 1607052486, "created_at")]
    [InlineData(BetaAcademyEnrollmentListOrderBy.UpdatedAt, 1777428345, "updated_at")]
    public void EnumMemberSerializationRoundtrip_Works(
        BetaAcademyEnrollmentListOrderBy rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BetaAcademyEnrollmentListOrderBy> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaAcademyEnrollmentListOrderBy>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BetaAcademyEnrollmentListOrderBy>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BetaAcademyEnrollmentListOrderBy>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
