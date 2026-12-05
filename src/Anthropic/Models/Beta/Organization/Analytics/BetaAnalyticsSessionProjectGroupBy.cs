using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.Analytics;

/// <summary>
/// A dimension to group project activity by.
/// </summary>
[JsonConverter(typeof(BetaAnalyticsSessionProjectGroupByConverter))]
public enum BetaAnalyticsSessionProjectGroupBy
{
    RbacGroupID = 1290312457,
    UserID = 1815789608,
}

sealed class BetaAnalyticsSessionProjectGroupByConverter
    : JsonConverter<BetaAnalyticsSessionProjectGroupBy>
{
    public override BetaAnalyticsSessionProjectGroupBy Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "rbac_group_id" => BetaAnalyticsSessionProjectGroupBy.RbacGroupID,
            "user_id" => BetaAnalyticsSessionProjectGroupBy.UserID,
            _ => (BetaAnalyticsSessionProjectGroupBy)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaAnalyticsSessionProjectGroupBy value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaAnalyticsSessionProjectGroupBy.RbacGroupID => "rbac_group_id",
                BetaAnalyticsSessionProjectGroupBy.UserID => "user_id",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
