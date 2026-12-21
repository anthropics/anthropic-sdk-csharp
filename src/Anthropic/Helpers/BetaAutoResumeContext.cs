using System.Collections.Generic;
using Anthropic.Core;
using Anthropic.Models.Beta.Messages;

namespace Anthropic.Helpers;

/// <summary>
/// Describes a turn that stopped early, for the <c>shouldResume</c> of
/// <see cref="BetaAutoResumeHandler"/> to decide whether to resume it.
/// </summary>
public sealed class BetaAutoResumeContext
{
    /// <summary>The turn so far, with its <c>StopReason</c> and <c>Usage</c>.</summary>
    public required BetaMessage Message { get; init; }

    /// <summary>The parameters of the request that started the turn.</summary>
    public required MessageCreateParams Request { get; init; }

    /// <summary>The <c>request-id</c> of the last response.</summary>
    public required string? RequestId { get; init; }

    /// <summary>
    /// How many times the turn was resumed after each stop reason. The current stop reason always
    /// has a key.
    /// </summary>
    public required IReadOnlyDictionary<
        ApiEnum<string, BetaStopReason>,
        int
    > ResumesTaken { get; init; }
}
