using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AgentReadyDev.Core.Exceptions;
using AgentReadyDev.Core.Models;

namespace AgentReadyDev.Core.Authentication;

internal sealed class UnconfiguredAuthScheme(string name) : IAuthScheme
{
    public string Name { get; } = name;

    public ValueTask<AuthOutcome> Apply(HttpRequestMessage request, CancellationToken cancellationToken) =>
        throw AuthSchemeException.Unconfigured(CallContext.For(request), MissingSchemes.Of([[Name]]));
}
