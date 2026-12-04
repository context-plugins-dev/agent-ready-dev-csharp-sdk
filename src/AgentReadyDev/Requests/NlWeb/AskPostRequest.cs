using AgentReadyDev.Models;

namespace AgentReadyDev.Requests.NlWeb;

/// <summary>
/// The inputs of the AskPost operation.
/// </summary>
public sealed record AskPostRequest
{
    public required AskRequest Body { get; init; }
}
