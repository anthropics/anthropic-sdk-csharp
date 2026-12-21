using System;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Exceptions;
using Anthropic.Models.Organization.Academy.Enrollments;

namespace Anthropic.Tests.Models.Organization.Academy.Enrollments;

public class EnrollmentListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new EnrollmentListParams
        {
            Limit = 1,
            Order = AcademyEnrollmentListOrder.Asc,
            OrderBy = AcademyEnrollmentListOrderBy.CreatedAt,
            Page = "x",
            UpdatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        long expectedLimit = 1;
        ApiEnum<string, AcademyEnrollmentListOrder> expectedOrder = AcademyEnrollmentListOrder.Asc;
        ApiEnum<string, AcademyEnrollmentListOrderBy> expectedOrderBy =
            AcademyEnrollmentListOrderBy.CreatedAt;
        string expectedPage = "x";
        DateTimeOffset expectedUpdatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedUpdatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedUpdatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedUpdatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedOrder, parameters.Order);
        Assert.Equal(expectedOrderBy, parameters.OrderBy);
        Assert.Equal(expectedPage, parameters.Page);
        Assert.Equal(expectedUpdatedAtGt, parameters.UpdatedAtGt);
        Assert.Equal(expectedUpdatedAtGte, parameters.UpdatedAtGte);
        Assert.Equal(expectedUpdatedAtLt, parameters.UpdatedAtLt);
        Assert.Equal(expectedUpdatedAtLte, parameters.UpdatedAtLte);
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
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Order);
        Assert.False(parameters.RawQueryData.ContainsKey("order"));
        Assert.Null(parameters.OrderBy);
        Assert.False(parameters.RawQueryData.ContainsKey("order_by"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullInWithAreUnset_Works()
    {
        var parameters = new EnrollmentListParams
        {
            Limit = 1,
            Order = AcademyEnrollmentListOrder.Asc,
            OrderBy = AcademyEnrollmentListOrderBy.CreatedAt,
            Page = "x",
            UpdatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        } with
        {
            // Null should be interpreted as omitted for these properties
            Limit = null,
            Order = null,
            OrderBy = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Order);
        Assert.False(parameters.RawQueryData.ContainsKey("order"));
        Assert.Null(parameters.OrderBy);
        Assert.False(parameters.RawQueryData.ContainsKey("order_by"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new EnrollmentListParams
        {
            Limit = 1,
            Order = AcademyEnrollmentListOrder.Asc,
            OrderBy = AcademyEnrollmentListOrderBy.CreatedAt,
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
            Order = AcademyEnrollmentListOrder.Asc,
            OrderBy = AcademyEnrollmentListOrderBy.CreatedAt,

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
            Order = AcademyEnrollmentListOrder.Asc,
            OrderBy = AcademyEnrollmentListOrderBy.CreatedAt,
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
    public void CopyConstructor_Works()
    {
        var parameters = new EnrollmentListParams
        {
            Limit = 1,
            Order = AcademyEnrollmentListOrder.Asc,
            OrderBy = AcademyEnrollmentListOrderBy.CreatedAt,
            Page = "x",
            UpdatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UpdatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        EnrollmentListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class AcademyEnrollmentListOrderTest : TestBase
{
    [Theory]
    [InlineData(AcademyEnrollmentListOrder.Asc)]
    [InlineData(AcademyEnrollmentListOrder.Desc)]
    public void Validation_Works(AcademyEnrollmentListOrder rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AcademyEnrollmentListOrder> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AcademyEnrollmentListOrder>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(AcademyEnrollmentListOrder.Asc, 755640198, "asc")]
    [InlineData(AcademyEnrollmentListOrder.Desc, 1005339449, "desc")]
    public void EnumMemberSerializationRoundtrip_Works(
        AcademyEnrollmentListOrder rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AcademyEnrollmentListOrder> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AcademyEnrollmentListOrder>>(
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
        var value = JsonSerializer.Deserialize<ApiEnum<string, AcademyEnrollmentListOrder>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AcademyEnrollmentListOrder>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class AcademyEnrollmentListOrderByTest : TestBase
{
    [Theory]
    [InlineData(AcademyEnrollmentListOrderBy.CreatedAt)]
    [InlineData(AcademyEnrollmentListOrderBy.UpdatedAt)]
    public void Validation_Works(AcademyEnrollmentListOrderBy rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AcademyEnrollmentListOrderBy> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AcademyEnrollmentListOrderBy>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<AnthropicInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(AcademyEnrollmentListOrderBy.CreatedAt, 1607052486, "created_at")]
    [InlineData(AcademyEnrollmentListOrderBy.UpdatedAt, 1777428345, "updated_at")]
    public void EnumMemberSerializationRoundtrip_Works(
        AcademyEnrollmentListOrderBy rawValue,
        int number,
        string apiValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AcademyEnrollmentListOrderBy> value = rawValue;
        string apiJson = JsonSerializer.Serialize(apiValue, ModelBase.SerializerOptions);

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, AcademyEnrollmentListOrderBy>
        >(apiJson, ModelBase.SerializerOptions);

        Assert.Equal(number, (int)rawValue);
        Assert.Equal(apiJson, json);
        Assert.NotNull(deserialized);
        Assert.Equal(rawValue, deserialized.Value());
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AcademyEnrollmentListOrderBy>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, AcademyEnrollmentListOrderBy>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
