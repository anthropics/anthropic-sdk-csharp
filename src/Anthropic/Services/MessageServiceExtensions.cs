using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core;
using Anthropic.Helpers;
using Anthropic.Models.Messages;

namespace Anthropic.Services;

/// <summary>
/// Extension methods for IMessageService that provide structured output support.
/// </summary>
public static class MessageServiceExtensions
{
    /// <summary>
    /// Creates a message with a structured output schema pre-wired, returning a
    /// <see cref="StructuredMessage{T}"/> whose <see cref="StructuredMessage{T}.Content"/>
    /// entries expose strongly-typed <see cref="StructuredContentBlock{T}.Parsed"/> on each
    /// text block.
    /// </summary>
    /// <typeparam name="T">The type to parse the response into. Must have a parameterless constructor.</typeparam>
    /// <param name="service">The message service.</param>
    /// <param name="parameters">The message creation parameters. OutputConfig.Format is set automatically; other OutputConfig settings are kept.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A <see cref="StructuredMessage{T}"/> wrapping the response.</returns>
    public static async Task<StructuredMessage<T>> Create<T>(
        this IMessageService service,
        MessageCreateParams parameters,
        CancellationToken cancellationToken = default
    )
        where T : class, new()
    {
        var format = StructuredOutput.CreateJsonFormat<T>();
        parameters = SetOutputConfig(parameters, format);
        var message = await service.Create(parameters, cancellationToken).ConfigureAwait(false);
        return new StructuredMessage<T>(message);
    }

    static MessageCreateParams SetOutputConfig(
        MessageCreateParams parameters,
        JsonOutputFormat format
    )
    {
        var callerConfig = parameters.OutputConfig ?? new OutputConfig();
        var outputConfig = callerConfig with { Format = format };

        var rawBodyData = parameters.RawBodyData.ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        rawBodyData["output_config"] = JsonSerializer.SerializeToElement(
            outputConfig,
            ModelBase.SerializerOptions
        );

        return MessageCreateParams.FromRawUnchecked(
            parameters.RawHeaderData,
            parameters.RawQueryData,
            rawBodyData
        );
    }
}
