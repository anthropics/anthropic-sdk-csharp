using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Organization.PluginMarketplaces;

[JsonConverter(typeof(PluginMarketplaceSourceConverter))]
public enum PluginMarketplaceSource
{
    Directory = 619648324,
    GitHub = 1465133067,
    GitLab = 1134035564,
    Manual = 971768543,
    PublicGit = 1091417892,
}

sealed class PluginMarketplaceSourceConverter : JsonConverter<PluginMarketplaceSource>
{
    public override PluginMarketplaceSource Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "directory" => PluginMarketplaceSource.Directory,
            "github" => PluginMarketplaceSource.GitHub,
            "gitlab" => PluginMarketplaceSource.GitLab,
            "manual" => PluginMarketplaceSource.Manual,
            "public_git" => PluginMarketplaceSource.PublicGit,
            _ => (PluginMarketplaceSource)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PluginMarketplaceSource value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PluginMarketplaceSource.Directory => "directory",
                PluginMarketplaceSource.GitHub => "github",
                PluginMarketplaceSource.GitLab => "gitlab",
                PluginMarketplaceSource.Manual => "manual",
                PluginMarketplaceSource.PublicGit => "public_git",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
