using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Bedrock.Agents;

/// <summary>
/// Memory tool identifier. `memory_list`, `memory_read` and `memory_search` read.
/// `memory_write`, `memory_str_replace`, `memory_append` and `memory_delete` write.
/// </summary>
[JsonConverter(typeof(BetaManagedAgentsMemoryToolNameConverter))]
public enum BetaManagedAgentsMemoryToolName
{
    MemoryList = 1284921969,
    MemoryRead = 1034190691,
    MemorySearch = 1047696447,
    MemoryWrite = 1883955186,
    MemoryStrReplace = 878308373,
    MemoryAppend = 1494417517,
    MemoryDelete = 422605400,
}

sealed class BetaManagedAgentsMemoryToolNameConverter
    : JsonConverter<BetaManagedAgentsMemoryToolName>
{
    public override BetaManagedAgentsMemoryToolName Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "memory_list" => BetaManagedAgentsMemoryToolName.MemoryList,
            "memory_read" => BetaManagedAgentsMemoryToolName.MemoryRead,
            "memory_search" => BetaManagedAgentsMemoryToolName.MemorySearch,
            "memory_write" => BetaManagedAgentsMemoryToolName.MemoryWrite,
            "memory_str_replace" => BetaManagedAgentsMemoryToolName.MemoryStrReplace,
            "memory_append" => BetaManagedAgentsMemoryToolName.MemoryAppend,
            "memory_delete" => BetaManagedAgentsMemoryToolName.MemoryDelete,
            _ => (BetaManagedAgentsMemoryToolName)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BetaManagedAgentsMemoryToolName value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BetaManagedAgentsMemoryToolName.MemoryList => "memory_list",
                BetaManagedAgentsMemoryToolName.MemoryRead => "memory_read",
                BetaManagedAgentsMemoryToolName.MemorySearch => "memory_search",
                BetaManagedAgentsMemoryToolName.MemoryWrite => "memory_write",
                BetaManagedAgentsMemoryToolName.MemoryStrReplace => "memory_str_replace",
                BetaManagedAgentsMemoryToolName.MemoryAppend => "memory_append",
                BetaManagedAgentsMemoryToolName.MemoryDelete => "memory_delete",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
