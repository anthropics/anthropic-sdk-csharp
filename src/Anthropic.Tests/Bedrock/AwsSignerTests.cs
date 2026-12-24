using System;
using System.Collections.Generic;
using System.Globalization;
using Anthropic.Bedrock;

namespace Anthropic.Tests.Bedrock;

public class AwsSignerTests
{
    // Requests and signatures of the Signature Version 4 test suite that AWS publishes.
    [Theory]
    [InlineData("/", "5fa00fa31553b73ebf1942676e86291e8372ff2a2260956d9b8aae1d763fbf31")]
    [InlineData(
        "/?Param2=value2&Param1=value1",
        "b97d918cfa904a5beff61c982a1b6f458b799221646efd99d3219ec94cdf2500"
    )]
    public void GetAuthorizationHeader_SignsTheQuery(string pathAndQuery, string signature)
    {
        var authorization = AWSSigner.GetAuthorizationHeader(
            "service",
            "us-east-1",
            "GET",
            new Uri("https://example.amazonaws.com" + pathAndQuery),
            new DateTime(2015, 8, 30, 12, 36, 0, DateTimeKind.Utc),
            "AKIDEXAMPLE",
            "wJalrXUtnFEMI/K7MDENG+bPxRfiCYEXAMPLEKEY"
        );

        Assert.EndsWith("Signature=" + signature, authorization, StringComparison.Ordinal);
    }

    [Theory]
    // The signatures botocore's SigV4Auth gives these requests, whose canonical paths have "%252F" and "%3B".
    [InlineData(
        "arn:aws:bedrock:us-east-1:123456789012:inference-profile%2Fus.anthropic.claude-sonnet-4-20250514-v1:0",
        "52a7a22cb711b8ec82fef488b957e001c2a15e3d598440db2eead4faaae45eba"
    )]
    [InlineData("a;b", "9df3b41e39eb7e2792990c5eb56fad083ce845f45eaa88c3d600ed424d9b6b78")]
    public void GetAuthorizationHeader_ModelSegment_IsSignedEncodedAgain(
        string modelSegment,
        string expectedSignature
    )
    {
        var uri = new Uri(
            $"https://bedrock-runtime.us-east-1.amazonaws.com/model/{modelSegment}/invoke"
        );

        var authorization = AWSSigner.GetAuthorizationHeader(
            "bedrock",
            "us-east-1",
            "POST",
            uri,
            new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc),
            new Dictionary<string, string>(),
            AWSSigner.CalculateHash("{}"),
            "AKIAIOSFODNN7EXAMPLE",
            "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY"
        );

        Assert.Equal(
            $"AWS4-HMAC-SHA256 Credential=AKIAIOSFODNN7EXAMPLE/20260102/us-east-1/bedrock/aws4_request, SignedHeaders=host;x-amz-date, Signature={expectedSignature}",
            authorization
        );
    }

    [Fact]
    public void GetAuthorizationHeader_NonGregorianCulture_SignsGregorianDate()
    {
        var originalCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("th-TH");
        try
        {
            var headers = new Dictionary<string, string>();

            var authorization = AWSSigner.GetAuthorizationHeader(
                "bedrock",
                "us-east-1",
                "POST",
                new Uri("https://bedrock-runtime.us-east-1.amazonaws.com/model/m/invoke"),
                new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc),
                headers,
                AWSSigner.CalculateHash("{}"),
                "AKIAIOSFODNN7EXAMPLE",
                "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY"
            );

            Assert.Equal("20260102T030405Z", headers["x-amz-date"]);
            Assert.Contains("Credential=AKIAIOSFODNN7EXAMPLE/20260102/us-east-1/", authorization);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void GetAuthorizationHeader_TurkishCulture_SignsLowercaseHeaderNames()
    {
        var originalCulture = CultureInfo.CurrentCulture;
        // tr-TR lowercases "I" to a dotless i (U+0131).
        CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
        try
        {
            var authorization = AWSSigner.GetAuthorizationHeader(
                "bedrock",
                "us-east-1",
                "POST",
                new Uri("https://bedrock-runtime.us-east-1.amazonaws.com/model/m/invoke"),
                new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc),
                new Dictionary<string, string> { ["X-Request-Id"] = "req_1" },
                AWSSigner.CalculateHash("{}"),
                "AKIAIOSFODNN7EXAMPLE",
                "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY"
            );

            Assert.Contains("SignedHeaders=host;x-amz-date;x-request-id,", authorization);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }
}
