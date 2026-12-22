using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.ClaudeTag.Bundles.Domains;

/// <summary>
/// An HTTP method.
/// </summary>
[JsonConverter(typeof(BetaClaudeTagBundleDomainMethodConverter))]
public enum BetaClaudeTagBundleDomainMethod
{
    Get = 41522495,
    Head = 1869772933,
    Post = 1916181876,
    Put = 1200652073,
    Patch = 1904865287,
    Delete = 1387442019,
    Options = 2069558025,
}

sealed class BetaClaudeTagBundleDomainMethodConverter
    : JsonConverter<BetaClaudeTagBundleDomainMethod>
{
    public override BetaClaudeTagBundleDomainMethod Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "GET" => BetaClaudeTagBundleDomainMethod.Get,
            "HEAD" => BetaClaudeTagBundleDomainMethod.Head,
            "POST" => BetaClaudeTagBundleDomainMethod.Post,
            "PUT" => BetaClaudeTagBundleDomainMethod.Put,
            "PATCH" => BetaClaudeTagBundleDomainMethod.Patch,
            "DELETE" => BetaClaudeTagBundleDomainMethod.Delete,
            "OPTIONS" => BetaClaudeTagBundleDomainMethod.Options,
            _ => (BetaClaudeTagBundleDomainMethod)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaClaudeTagBundleDomainMethod value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaClaudeTagBundleDomainMethod.Get => "GET",
                BetaClaudeTagBundleDomainMethod.Head => "HEAD",
                BetaClaudeTagBundleDomainMethod.Post => "POST",
                BetaClaudeTagBundleDomainMethod.Put => "PUT",
                BetaClaudeTagBundleDomainMethod.Patch => "PATCH",
                BetaClaudeTagBundleDomainMethod.Delete => "DELETE",
                BetaClaudeTagBundleDomainMethod.Options => "OPTIONS",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
