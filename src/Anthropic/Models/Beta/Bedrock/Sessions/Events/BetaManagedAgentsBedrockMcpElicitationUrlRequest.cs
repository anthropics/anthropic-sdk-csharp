using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Sessions.Events;

/// <summary>
/// A link that the MCP server asks the person to open. The MCP server writes both
/// the link and the message, and the service checks the form of the link and its
/// host, not the page that it leads to. Every AWS account shares that host, so the
/// host does not show who made the link or where it leads. Treat the link and the
/// message as untrusted content from the MCP server. Show the person the whole link
/// and which MCP server asks (`mcp_server_name` on the `agent.mcp_elicitation` event).
/// Do not fetch or open the link until the person chooses to. Open it in a browser
/// view that neither your application nor a model can read.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsBedrockMcpElicitationUrlRequest,
        BetaManagedAgentsBedrockMcpElicitationUrlRequestFromRaw
    >)
)]
public sealed record class BetaManagedAgentsBedrockMcpElicitationUrlRequest : JsonModel
{
    /// <summary>
    /// Plain text from the MCP server, at most 10,000 characters. Empty when the
    /// MCP server gave none. The service takes the link out of this text: a word
    /// that holds the link's host reads `[link removed]`, and the whole text reads
    /// `[link removed]` when another word holds a part of the link that can be secret.
    /// Show it as plain text. Do not turn any address in it into a clickable link.
    /// </summary>
    public required string Message
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("message");
        }
        init { this._rawData.Set("message", value); }
    }

    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The link, an `https` address of at most 8,192 bytes on the host `bedrock-agentcore.{region}.amazonaws.com`,
    /// where `{region}` is the AWS Region in the gateway's `gateway_arn`, with no
    /// port, user name or password. Only the person who created the session can read
    /// it. Every other caller gets null: to get the link, your application must read
    /// this event while signed in as that person.
    /// </summary>
    public required string? Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("url");
        }
        init { this._rawData.Set("url", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Message;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("url")))
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Url;
    }

    public BetaManagedAgentsBedrockMcpElicitationUrlRequest()
    {
        this.Type = JsonSerializer.SerializeToElement("url");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsBedrockMcpElicitationUrlRequest(
        BetaManagedAgentsBedrockMcpElicitationUrlRequest betaManagedAgentsBedrockMcpElicitationUrlRequest
    )
        : base(betaManagedAgentsBedrockMcpElicitationUrlRequest) { }
#pragma warning restore CS8618

    public BetaManagedAgentsBedrockMcpElicitationUrlRequest(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("url");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsBedrockMcpElicitationUrlRequest(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsBedrockMcpElicitationUrlRequestFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsBedrockMcpElicitationUrlRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BetaManagedAgentsBedrockMcpElicitationUrlRequestFromRaw
    : IFromRawJson<BetaManagedAgentsBedrockMcpElicitationUrlRequest>
{
    /// <inheritdoc/>
    public BetaManagedAgentsBedrockMcpElicitationUrlRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsBedrockMcpElicitationUrlRequest.FromRawUnchecked(rawData);
}
