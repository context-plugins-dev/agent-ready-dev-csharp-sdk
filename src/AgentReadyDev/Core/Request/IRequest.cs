using System.Net.Http;

namespace AgentReadyDev.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
