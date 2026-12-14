using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Organization.PluginMarketplaces;

[JsonConverter(typeof(BetaPluginMarketplaceSourceConverter))]
public enum BetaPluginMarketplaceSource
{
    Directory = 0,
    GitHub = 1,
    GitLab = 2,
    Manual = 3,
    PublicGit = 4,
}

sealed class BetaPluginMarketplaceSourceConverter : JsonConverter<BetaPluginMarketplaceSource>
{
    public override BetaPluginMarketplaceSource Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "directory" => BetaPluginMarketplaceSource.Directory,
            "github" => BetaPluginMarketplaceSource.GitHub,
            "gitlab" => BetaPluginMarketplaceSource.GitLab,
            "manual" => BetaPluginMarketplaceSource.Manual,
            "public_git" => BetaPluginMarketplaceSource.PublicGit,
            _ => (BetaPluginMarketplaceSource)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaPluginMarketplaceSource value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaPluginMarketplaceSource.Directory => "directory",
                BetaPluginMarketplaceSource.GitHub => "github",
                BetaPluginMarketplaceSource.GitLab => "gitlab",
                BetaPluginMarketplaceSource.Manual => "manual",
                BetaPluginMarketplaceSource.PublicGit => "public_git",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
