using System.Net.Http;
using AdobeCampaign.Api;
using AdobeCampaign.Core;
using AdobeCampaign.Core.Configuration;
using AdobeCampaign.Core.Logging;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign;

/// <summary>
/// REST API for Adobe Campaign Standard enabling integration with marketing campaigns, profiles, workflows, and messaging services. Provides CRUD operations for profiles and services, workflow control, transactional messaging triggers, GDPR/CCPA privacy requests, marketing history access, and custom resource management.
/// </summary>
public sealed class AdobeCampaignClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AdobeCampaignClient(HttpClient httpClient, AdobeCampaignClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var httpStatusPolicy = new HttpStatusPolicy([]);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AdobeCampaignClient/1.0.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "1.0.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var resiliencePipelineFactory = new ResiliencePipelineFactory(options.Retry, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("ADOBE_CAMPAIGN_LOG"),
            "AdobeCampaignClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                httpStatusPolicy,
                headersFactory,
                resiliencePipelineFactory,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    /// <summary>
    /// Access custom resources defined in Campaign Standard, both profile-linked and standalone.
    /// </summary>
    public CustomResources CustomResources => field ??= new CustomResources(_rawClient, _server, _auth);

    /// <summary>
    /// Write, update, and delete data records using the xtk:session#Write method. Supports insert, insertOrUpdate, update, and delete operations via the _operation attribute.
    /// </summary>
    public DataManagement DataManagement => field ??= new DataManagement(_rawClient, _server, _auth);

    /// <summary>
    /// Prepare and submit message deliveries including email, SMS, and push notifications.
    /// </summary>
    public Delivery Delivery => field ??= new Delivery(_rawClient, _server, _auth);

    /// <summary>
    /// Retrieve marketing event history for profiles including delivery logs and mirror page links.
    /// </summary>
    public MarketingHistoryApi MarketingHistoryApi => field ??= new MarketingHistoryApi(_rawClient, _server, _auth);

    /// <summary>
    /// Discover resource schemas, fields, filters, and data policies for Campaign Standard resources.
    /// </summary>
    public Metadata Metadata => field ??= new Metadata(_rawClient, _server, _auth);

    /// <summary>
    /// Retrieve organizational unit structures used for access control and data partitioning.
    /// </summary>
    public OrganizationalUnits OrganizationalUnits => field ??= new OrganizationalUnits(_rawClient, _server, _auth);

    /// <summary>
    /// Create GDPR and CCPA privacy access and deletion requests for data subject compliance.
    /// </summary>
    public Privacy Privacy => field ??= new Privacy(_rawClient, _server, _auth);

    public ProfileAndServices ProfileAndServices => field ??= new ProfileAndServices(_rawClient, _server, _auth);

    /// <summary>
    /// Manage recipient profiles including creation, retrieval, update, and deletion of contact records.
    /// </summary>
    public Profiles Profiles => field ??= new Profiles(_rawClient, _server, _auth);

    /// <summary>
    /// Execute queries against Campaign schemas using the xtk:queryDef interface. Supports get, getIfExists, select, and count operations with XPath field expressions, WHERE conditions, and pagination.
    /// </summary>
    public QueryDefinitionApi QueryDefinitionApi => field ??= new QueryDefinitionApi(_rawClient, _server, _auth);

    /// <summary>
    /// Push real-time transactional events for immediate or batched processing by the Message Center execution instances.
    /// </summary>
    public RealTimeEvents RealTimeEvents => field ??= new RealTimeEvents(_rawClient, _server, _auth);

    /// <summary>
    /// Authenticate and manage server sessions. Logon returns session and security tokens required for all subsequent API calls.
    /// </summary>
    public SessionManagement SessionManagement => field ??= new SessionManagement(_rawClient, _server, _auth);

    /// <summary>
    /// Subscribe and unsubscribe recipients to and from information services.
    /// </summary>
    public Subscription Subscription => field ??= new Subscription(_rawClient, _server, _auth);

    /// <summary>
    /// Subscribe and unsubscribe profiles to and from services.
    /// </summary>
    public SubscriptionsApi SubscriptionsApi => field ??= new SubscriptionsApi(_rawClient, _server, _auth);

    /// <summary>
    /// Trigger and monitor transactional messages across email, SMS, and push notification channels.
    /// </summary>
    public TransactionalMessages TransactionalMessages =>
        field ??= new TransactionalMessages(_rawClient, _server, _auth);

    /// <summary>
    /// Start, stop, and signal workflows. PostEvent sends asynchronous signals to trigger workflow transitions.
    /// </summary>
    public Workflow Workflow => field ??= new Workflow(_rawClient, _server, _auth);

    /// <summary>
    /// Control workflow execution including starting, pausing, resuming, and stopping marketing workflows.
    /// </summary>
    public Workflows Workflows => field ??= new Workflows(_rawClient, _server, _auth);
}
