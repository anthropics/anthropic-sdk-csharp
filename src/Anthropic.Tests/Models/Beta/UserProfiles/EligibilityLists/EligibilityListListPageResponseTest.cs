using System;
using System.Collections.Generic;
using System.Text.Json;
using Anthropic.Core;
using Anthropic.Models.Beta.UserProfiles.EligibilityLists;

namespace Anthropic.Tests.Models.Beta.UserProfiles.EligibilityLists;

public class EligibilityListListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new EligibilityListListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "elst_011CZkZEw1jJdr7oATSiWoB2",
                    CreatedAt = DateTimeOffset.Parse("2026-11-20T17:00:00Z"),
                    File = new()
                    {
                        Sha256 = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
                        SizeBytes = 5641440,
                    },
                    Policy = "efs_edc_20261119",
                },
            ],
            NextPage = "next_page",
        };

        List<BetaEligibilityList> expectedData =
        [
            new()
            {
                ID = "elst_011CZkZEw1jJdr7oATSiWoB2",
                CreatedAt = DateTimeOffset.Parse("2026-11-20T17:00:00Z"),
                File = new()
                {
                    Sha256 = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
                    SizeBytes = 5641440,
                },
                Policy = "efs_edc_20261119",
            },
        ];
        string expectedNextPage = "next_page";

        Assert.Equal(expectedData.Count, model.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], model.Data[i]);
        }
        Assert.Equal(expectedNextPage, model.NextPage);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new EligibilityListListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "elst_011CZkZEw1jJdr7oATSiWoB2",
                    CreatedAt = DateTimeOffset.Parse("2026-11-20T17:00:00Z"),
                    File = new()
                    {
                        Sha256 = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
                        SizeBytes = 5641440,
                    },
                    Policy = "efs_edc_20261119",
                },
            ],
            NextPage = "next_page",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EligibilityListListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new EligibilityListListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "elst_011CZkZEw1jJdr7oATSiWoB2",
                    CreatedAt = DateTimeOffset.Parse("2026-11-20T17:00:00Z"),
                    File = new()
                    {
                        Sha256 = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
                        SizeBytes = 5641440,
                    },
                    Policy = "efs_edc_20261119",
                },
            ],
            NextPage = "next_page",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EligibilityListListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BetaEligibilityList> expectedData =
        [
            new()
            {
                ID = "elst_011CZkZEw1jJdr7oATSiWoB2",
                CreatedAt = DateTimeOffset.Parse("2026-11-20T17:00:00Z"),
                File = new()
                {
                    Sha256 = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
                    SizeBytes = 5641440,
                },
                Policy = "efs_edc_20261119",
            },
        ];
        string expectedNextPage = "next_page";

        Assert.Equal(expectedData.Count, deserialized.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], deserialized.Data[i]);
        }
        Assert.Equal(expectedNextPage, deserialized.NextPage);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new EligibilityListListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "elst_011CZkZEw1jJdr7oATSiWoB2",
                    CreatedAt = DateTimeOffset.Parse("2026-11-20T17:00:00Z"),
                    File = new()
                    {
                        Sha256 = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
                        SizeBytes = 5641440,
                    },
                    Policy = "efs_edc_20261119",
                },
            ],
            NextPage = "next_page",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new EligibilityListListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "elst_011CZkZEw1jJdr7oATSiWoB2",
                    CreatedAt = DateTimeOffset.Parse("2026-11-20T17:00:00Z"),
                    File = new()
                    {
                        Sha256 = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
                        SizeBytes = 5641440,
                    },
                    Policy = "efs_edc_20261119",
                },
            ],
            NextPage = "next_page",
        };

        EligibilityListListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
