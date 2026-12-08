using System.Net.Http;
using AmazonCloudwatch.Api;
using AmazonCloudwatch.Core;
using AmazonCloudwatch.Core.Configuration;
using AmazonCloudwatch.Core.Logging;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon CloudWatch. 3 operation(s).
/// </summary>
public sealed class AmazonCloudwatchClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonCloudwatchClient(HttpClient httpClient, AmazonCloudwatchClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonCloudwatchClient/2010-08-01 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2010-08-01"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_CLOUDWATCH_LOG"),
            "AmazonCloudwatchClient",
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

    public AccountPolicyApi AccountPolicyApi => field ??= new AccountPolicyApi(_rawClient, _server, _auth);

    public AlarmMuteRule AlarmMuteRule => field ??= new AlarmMuteRule(_rawClient, _server, _auth);

    public Alarms Alarms => field ??= new Alarms(_rawClient, _server, _auth);

    public AmazonCloudwatchApi AmazonCloudwatchApi => field ??= new AmazonCloudwatchApi(_rawClient, _server, _auth);

    public AnomalyDetectorApi AnomalyDetectorApi => field ??= new AnomalyDetectorApi(_rawClient, _server, _auth);

    public Application Application => field ??= new Application(_rawClient, _server, _auth);

    public AppmonitorApi AppmonitorApi => field ??= new AppmonitorApi(_rawClient, _server, _auth);

    public CanaryApi CanaryApi => field ??= new CanaryApi(_rawClient, _server, _auth);

    public Component Component => field ??= new Component(_rawClient, _server, _auth);

    public Dashboards Dashboards => field ??= new Dashboards(_rawClient, _server, _auth);

    public DataProtectionPolicy DataProtectionPolicy => field ??= new DataProtectionPolicy(_rawClient, _server, _auth);

    public DeliveryApi DeliveryApi => field ??= new DeliveryApi(_rawClient, _server, _auth);

    public DeliveryDestinationApi DeliveryDestinationApi =>
        field ??= new DeliveryDestinationApi(_rawClient, _server, _auth);

    public DeliveryDestinationPolicy DeliveryDestinationPolicy =>
        field ??= new DeliveryDestinationPolicy(_rawClient, _server, _auth);

    public DeliverySourceApi DeliverySourceApi => field ??= new DeliverySourceApi(_rawClient, _server, _auth);

    public DestinationApi DestinationApi => field ??= new DestinationApi(_rawClient, _server, _auth);

    public ExportTaskApi ExportTaskApi => field ??= new ExportTaskApi(_rawClient, _server, _auth);

    public GroupApi GroupApi => field ??= new GroupApi(_rawClient, _server, _auth);

    public ImportTask ImportTask => field ??= new ImportTask(_rawClient, _server, _auth);

    public IndexPolicyApi IndexPolicyApi => field ??= new IndexPolicyApi(_rawClient, _server, _auth);

    public InsightRuleApi InsightRuleApi => field ??= new InsightRuleApi(_rawClient, _server, _auth);

    public Integration Integration => field ??= new Integration(_rawClient, _server, _auth);

    public LogAnomalyDetector LogAnomalyDetector => field ??= new LogAnomalyDetector(_rawClient, _server, _auth);

    public LogGroupApi LogGroupApi => field ??= new LogGroupApi(_rawClient, _server, _auth);

    public LogPatternApi LogPatternApi => field ??= new LogPatternApi(_rawClient, _server, _auth);

    public LogStreamApi LogStreamApi => field ??= new LogStreamApi(_rawClient, _server, _auth);

    public LookupTableApi LookupTableApi => field ??= new LookupTableApi(_rawClient, _server, _auth);

    public MetricFilterApi MetricFilterApi => field ??= new MetricFilterApi(_rawClient, _server, _auth);

    public MetricStream MetricStream => field ??= new MetricStream(_rawClient, _server, _auth);

    public Metrics Metrics => field ??= new Metrics(_rawClient, _server, _auth);

    public Metricsdestination Metricsdestination => field ??= new Metricsdestination(_rawClient, _server, _auth);

    public Monitors Monitors => field ??= new Monitors(_rawClient, _server, _auth);

    public OTelEnrichment OTelEnrichment => field ??= new OTelEnrichment(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public PolicyApi PolicyApi => field ??= new PolicyApi(_rawClient, _server, _auth);

    public ProblemApi ProblemApi => field ??= new ProblemApi(_rawClient, _server, _auth);

    public Query Query => field ??= new Query(_rawClient, _server, _auth);

    public QueryDefinitionApi QueryDefinitionApi => field ??= new QueryDefinitionApi(_rawClient, _server, _auth);

    public ResourceMetricsConfigurationApi ResourceMetricsConfigurationApi =>
        field ??= new ResourceMetricsConfigurationApi(_rawClient, _server, _auth);

    public ResourcePolicyApi ResourcePolicyApi => field ??= new ResourcePolicyApi(_rawClient, _server, _auth);

    public ScheduledQuery ScheduledQuery => field ??= new ScheduledQuery(_rawClient, _server, _auth);

    public Slo Slo => field ??= new Slo(_rawClient, _server, _auth);

    public SourceApi SourceApi => field ??= new SourceApi(_rawClient, _server, _auth);

    public SubscriptionFilterApi SubscriptionFilterApi =>
        field ??= new SubscriptionFilterApi(_rawClient, _server, _auth);

    public SyslogConfigurationApi SyslogConfigurationApi =>
        field ??= new SyslogConfigurationApi(_rawClient, _server, _auth);

    public Transformer Transformer => field ??= new Transformer(_rawClient, _server, _auth);

    public WorkloadApi WorkloadApi => field ??= new WorkloadApi(_rawClient, _server, _auth);
}
