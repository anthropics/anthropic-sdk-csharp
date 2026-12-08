using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ConnectorRequests;

[JsonConverter(typeof(BetaConnectorRequestStatusConverter))]
public enum BetaConnectorRequestStatus
{
    Approved = 945136630,
    Denied = 1923715980,
    Pending = 156685866,
}

sealed class BetaConnectorRequestStatusConverter : JsonConverter<BetaConnectorRequestStatus>
{
    public override BetaConnectorRequestStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "approved" => BetaConnectorRequestStatus.Approved,
            "denied" => BetaConnectorRequestStatus.Denied,
            "pending" => BetaConnectorRequestStatus.Pending,
            _ => (BetaConnectorRequestStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaConnectorRequestStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaConnectorRequestStatus.Approved => "approved",
                BetaConnectorRequestStatus.Denied => "denied",
                BetaConnectorRequestStatus.Pending => "pending",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
