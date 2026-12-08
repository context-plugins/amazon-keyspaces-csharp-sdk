using System.Net.Http;
using AmazonKeyspaces.Api;
using AmazonKeyspaces.Core;
using AmazonKeyspaces.Core.Configuration;
using AmazonKeyspaces.Core.Logging;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Keyspaces. 5 operation(s).
/// </summary>
public sealed class AmazonKeyspacesClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonKeyspacesClient(HttpClient httpClient, AmazonKeyspacesClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonKeyspacesClient/2022-02-10 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2022-02-10"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_KEYSPACES_LOG"),
            "AmazonKeyspacesClient",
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

    public Keyspaces Keyspaces => field ??= new Keyspaces(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Tables Tables => field ??= new Tables(_rawClient, _server, _auth);

    public TypeApi TypeApi => field ??= new TypeApi(_rawClient, _server, _auth);
}
