using AgentReadyDev.Core;
using AgentReadyDev.Core.Authentication;
using AgentReadyDev.Core.Authentication.Bearer;

namespace AgentReadyDev;

internal sealed class AuthSchemes
{
    public IAuthScheme ApiKey { get; }

    public AuthSchemes(AgentReadyDevClientOptions options)
    {
        ApiKey =
            BearerAuthScheme.Create(
                "ApiKey",
                options.ApiKeyProvider,
                options.ApiKey ?? EnvironmentVariables.Get("AGENT_READY_DEV_API_KEY"));
    }
}
