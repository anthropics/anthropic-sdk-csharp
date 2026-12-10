using System;
using Anthropic.Core;

namespace Anthropic.Tests.Core;

public class ApiEnumTest : TestBase
{
    enum Color
    {
        Red,
    }

    [Fact]
    public void ImplicitRawConversion_OfNull_ReturnsNull()
    {
        ApiEnum<string, Color>? value = null;

        string? raw = value;

        Assert.Null(raw);
    }

    [Fact]
    public void ImplicitRawConversion_OfValue_ReturnsRaw()
    {
        ApiEnum<string, Color> value = "red";

        string raw = value;

        Assert.Equal("red", raw);
    }

    [Fact]
    public void ImplicitRawConversion_OfNullWithNumberRaw_Throws()
    {
        ApiEnum<double, Color>? value = null;

        Assert.Throws<ArgumentNullException>(() =>
        {
            double raw = value;
        });
    }

    [Fact]
    public void ImplicitRawConversion_OfNumberValue_ReturnsRaw()
    {
        ApiEnum<double, Color> value = 1.5;

        double raw = value;

        Assert.Equal(1.5, raw);
    }

    [Fact]
    public void ImplicitNullableEnumConversion_OfNull_ReturnsNull()
    {
        ApiEnum<string, Color>? value = null;

        Color? member = value;

        Assert.Null(member);
    }

    [Fact]
    public void ImplicitNullableEnumConversion_OfValue_ReturnsMember()
    {
        ApiEnum<string, Color> value = Color.Red;

        Color? member = value;

        Assert.Equal(Color.Red, member);
    }

    [Fact]
    public void ImplicitEnumConversion_OfValue_ReturnsMember()
    {
        ApiEnum<string, Color> value = Color.Red;

        Color member = value;

        Assert.Equal(Color.Red, member);
    }

    [Fact]
    public void ImplicitEnumConversion_OfNull_Throws()
    {
        ApiEnum<string, Color>? value = null;

        Assert.Throws<ArgumentNullException>(() =>
        {
            Color member = value!;
        });
    }
}
