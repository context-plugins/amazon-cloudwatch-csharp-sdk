using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The configuration of the workload tier.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TierAmazonCloudWatchWorkloadApi>))]
public sealed class TierAmazonCloudWatchWorkloadApi : OpenStringEnum<TierAmazonCloudWatchWorkloadApi>
{
    private TierAmazonCloudWatchWorkloadApi(string value) : base(value)
    {
    }

    public static readonly TierAmazonCloudWatchWorkloadApi Custom = new("CUSTOM");

    public static readonly TierAmazonCloudWatchWorkloadApi Default = new("DEFAULT");

    public static readonly TierAmazonCloudWatchWorkloadApi DotNetCore = new("DOT_NET_CORE");

    public static readonly TierAmazonCloudWatchWorkloadApi DotNetWorker = new("DOT_NET_WORKER");

    public static readonly TierAmazonCloudWatchWorkloadApi DotNetWebTier = new("DOT_NET_WEB_TIER");

    public static readonly TierAmazonCloudWatchWorkloadApi DotNetWeb = new("DOT_NET_WEB");

    public static readonly TierAmazonCloudWatchWorkloadApi SqlServer = new("SQL_SERVER");

    public static readonly TierAmazonCloudWatchWorkloadApi SqlServerAlwaysonAvailabilityGroup = new(
        "SQL_SERVER_ALWAYSON_AVAILABILITY_GROUP");

    public static readonly TierAmazonCloudWatchWorkloadApi Mysql = new("MYSQL");

    public static readonly TierAmazonCloudWatchWorkloadApi Postgresql = new("POSTGRESQL");

    public static readonly TierAmazonCloudWatchWorkloadApi JavaJmx = new("JAVA_JMX");

    public static readonly TierAmazonCloudWatchWorkloadApi Oracle = new("ORACLE");

    public static readonly TierAmazonCloudWatchWorkloadApi SapHanaMultiNode = new("SAP_HANA_MULTI_NODE");

    public static readonly TierAmazonCloudWatchWorkloadApi SapHanaSingleNode = new("SAP_HANA_SINGLE_NODE");

    public static readonly TierAmazonCloudWatchWorkloadApi SapHanaHighAvailability = new("SAP_HANA_HIGH_AVAILABILITY");

    public static readonly TierAmazonCloudWatchWorkloadApi SapAseSingleNode = new("SAP_ASE_SINGLE_NODE");

    public static readonly TierAmazonCloudWatchWorkloadApi SapAseHighAvailability = new("SAP_ASE_HIGH_AVAILABILITY");

    public static readonly TierAmazonCloudWatchWorkloadApi SqlServerFailoverClusterInstance = new(
        "SQL_SERVER_FAILOVER_CLUSTER_INSTANCE");

    public static readonly TierAmazonCloudWatchWorkloadApi Sharepoint = new("SHAREPOINT");

    public static readonly TierAmazonCloudWatchWorkloadApi ActiveDirectory = new("ACTIVE_DIRECTORY");

    public static readonly TierAmazonCloudWatchWorkloadApi SapNetweaverStandard = new("SAP_NETWEAVER_STANDARD");

    public static readonly TierAmazonCloudWatchWorkloadApi SapNetweaverDistributed = new("SAP_NETWEAVER_DISTRIBUTED");

    public static readonly TierAmazonCloudWatchWorkloadApi SapNetweaverHighAvailability = new(
        "SAP_NETWEAVER_HIGH_AVAILABILITY");

    public TResult Match<TResult>(Func<TResult> onCustom,
        Func<TResult> onDefault,
        Func<TResult> onDotNetCore,
        Func<TResult> onDotNetWorker,
        Func<TResult> onDotNetWebTier,
        Func<TResult> onDotNetWeb,
        Func<TResult> onSqlServer,
        Func<TResult> onSqlServerAlwaysonAvailabilityGroup,
        Func<TResult> onMysql,
        Func<TResult> onPostgresql,
        Func<TResult> onJavaJmx,
        Func<TResult> onOracle,
        Func<TResult> onSapHanaMultiNode,
        Func<TResult> onSapHanaSingleNode,
        Func<TResult> onSapHanaHighAvailability,
        Func<TResult> onSapAseSingleNode,
        Func<TResult> onSapAseHighAvailability,
        Func<TResult> onSqlServerFailoverClusterInstance,
        Func<TResult> onSharepoint,
        Func<TResult> onActiveDirectory,
        Func<TResult> onSapNetweaverStandard,
        Func<TResult> onSapNetweaverDistributed,
        Func<TResult> onSapNetweaverHighAvailability,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Custom => onCustom(),
            _ when this == Default => onDefault(),
            _ when this == DotNetCore => onDotNetCore(),
            _ when this == DotNetWorker => onDotNetWorker(),
            _ when this == DotNetWebTier => onDotNetWebTier(),
            _ when this == DotNetWeb => onDotNetWeb(),
            _ when this == SqlServer => onSqlServer(),
            _ when this == SqlServerAlwaysonAvailabilityGroup => onSqlServerAlwaysonAvailabilityGroup(),
            _ when this == Mysql => onMysql(),
            _ when this == Postgresql => onPostgresql(),
            _ when this == JavaJmx => onJavaJmx(),
            _ when this == Oracle => onOracle(),
            _ when this == SapHanaMultiNode => onSapHanaMultiNode(),
            _ when this == SapHanaSingleNode => onSapHanaSingleNode(),
            _ when this == SapHanaHighAvailability => onSapHanaHighAvailability(),
            _ when this == SapAseSingleNode => onSapAseSingleNode(),
            _ when this == SapAseHighAvailability => onSapAseHighAvailability(),
            _ when this == SqlServerFailoverClusterInstance => onSqlServerFailoverClusterInstance(),
            _ when this == Sharepoint => onSharepoint(),
            _ when this == ActiveDirectory => onActiveDirectory(),
            _ when this == SapNetweaverStandard => onSapNetweaverStandard(),
            _ when this == SapNetweaverDistributed => onSapNetweaverDistributed(),
            _ when this == SapNetweaverHighAvailability => onSapNetweaverHighAvailability(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustom,
        Action onDefault,
        Action onDotNetCore,
        Action onDotNetWorker,
        Action onDotNetWebTier,
        Action onDotNetWeb,
        Action onSqlServer,
        Action onSqlServerAlwaysonAvailabilityGroup,
        Action onMysql,
        Action onPostgresql,
        Action onJavaJmx,
        Action onOracle,
        Action onSapHanaMultiNode,
        Action onSapHanaSingleNode,
        Action onSapHanaHighAvailability,
        Action onSapAseSingleNode,
        Action onSapAseHighAvailability,
        Action onSqlServerFailoverClusterInstance,
        Action onSharepoint,
        Action onActiveDirectory,
        Action onSapNetweaverStandard,
        Action onSapNetweaverDistributed,
        Action onSapNetweaverHighAvailability,
        Action<string> otherwise)
    {
        if (this == Custom) onCustom();
        else if (this == Default) onDefault();
        else if (this == DotNetCore) onDotNetCore();
        else if (this == DotNetWorker) onDotNetWorker();
        else if (this == DotNetWebTier) onDotNetWebTier();
        else if (this == DotNetWeb) onDotNetWeb();
        else if (this == SqlServer) onSqlServer();
        else if (this == SqlServerAlwaysonAvailabilityGroup) onSqlServerAlwaysonAvailabilityGroup();
        else if (this == Mysql) onMysql();
        else if (this == Postgresql) onPostgresql();
        else if (this == JavaJmx) onJavaJmx();
        else if (this == Oracle) onOracle();
        else if (this == SapHanaMultiNode) onSapHanaMultiNode();
        else if (this == SapHanaSingleNode) onSapHanaSingleNode();
        else if (this == SapHanaHighAvailability) onSapHanaHighAvailability();
        else if (this == SapAseSingleNode) onSapAseSingleNode();
        else if (this == SapAseHighAvailability) onSapAseHighAvailability();
        else if (this == SqlServerFailoverClusterInstance) onSqlServerFailoverClusterInstance();
        else if (this == Sharepoint) onSharepoint();
        else if (this == ActiveDirectory) onActiveDirectory();
        else if (this == SapNetweaverStandard) onSapNetweaverStandard();
        else if (this == SapNetweaverDistributed) onSapNetweaverDistributed();
        else if (this == SapNetweaverHighAvailability) onSapNetweaverHighAvailability();
        else otherwise(Value);
    }
}
