using System.Net.Http;
using AgentReadyDev.Api;
using AgentReadyDev.Core;
using AgentReadyDev.Core.Configuration;
using AgentReadyDev.Core.Logging;
using AgentReadyDev.Core.Models;

namespace AgentReadyDev;

/// <summary>
/// Programmatic access to agent-ready.dev scans.
/// </summary>
public sealed class AgentReadyDevClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AgentReadyDevClient(HttpClient httpClient, AgentReadyDevClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AgentReadyDevClient/1.0.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "1.0.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AGENT_READY_DEV_LOG"),
            "AgentReadyDevClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Mcp Mcp => field ??= new Mcp(_rawClient, _server);

    public NlWeb NlWeb => field ??= new NlWeb(_rawClient, _server);

    public Scans Scans => field ??= new Scans(_rawClient, _server, _auth);
}
