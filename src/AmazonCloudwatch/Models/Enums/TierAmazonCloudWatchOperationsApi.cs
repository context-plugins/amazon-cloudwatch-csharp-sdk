using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The tier of the application component.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TierAmazonCloudWatchOperationsApi>))]
public sealed class TierAmazonCloudWatchOperationsApi : OpenStringEnum<TierAmazonCloudWatchOperationsApi>
{
    private TierAmazonCloudWatchOperationsApi(string value) : base(value)
    {
    }

    public static readonly TierAmazonCloudWatchOperationsApi Custom = new("CUSTOM");

    public static readonly TierAmazonCloudWatchOperationsApi Default = new("DEFAULT");

    public static readonly TierAmazonCloudWatchOperationsApi DotNetCore = new("DOT_NET_CORE");

    public static readonly TierAmazonCloudWatchOperationsApi DotNetWorker = new("DOT_NET_WORKER");

    public static readonly TierAmazonCloudWatchOperationsApi DotNetWebTier = new("DOT_NET_WEB_TIER");

    public static readonly TierAmazonCloudWatchOperationsApi DotNetWeb = new("DOT_NET_WEB");

    public static readonly TierAmazonCloudWatchOperationsApi SqlServer = new("SQL_SERVER");

    public static readonly TierAmazonCloudWatchOperationsApi SqlServerAlwaysonAvailabilityGroup = new(
        "SQL_SERVER_ALWAYSON_AVAILABILITY_GROUP");

    public static readonly TierAmazonCloudWatchOperationsApi Mysql = new("MYSQL");

    public static readonly TierAmazonCloudWatchOperationsApi Postgresql = new("POSTGRESQL");

    public static readonly TierAmazonCloudWatchOperationsApi JavaJmx = new("JAVA_JMX");

    public static readonly TierAmazonCloudWatchOperationsApi Oracle = new("ORACLE");

    public static readonly TierAmazonCloudWatchOperationsApi SapHanaMultiNode = new("SAP_HANA_MULTI_NODE");

    public static readonly TierAmazonCloudWatchOperationsApi SapHanaSingleNode = new("SAP_HANA_SINGLE_NODE");

    public static readonly TierAmazonCloudWatchOperationsApi SapHanaHighAvailability = new(
        "SAP_HANA_HIGH_AVAILABILITY");

    public static readonly TierAmazonCloudWatchOperationsApi SapAseSingleNode = new("SAP_ASE_SINGLE_NODE");

    public static readonly TierAmazonCloudWatchOperationsApi SapAseHighAvailability = new("SAP_ASE_HIGH_AVAILABILITY");

    public static readonly TierAmazonCloudWatchOperationsApi SqlServerFailoverClusterInstance = new(
        "SQL_SERVER_FAILOVER_CLUSTER_INSTANCE");

    public static readonly TierAmazonCloudWatchOperationsApi Sharepoint = new("SHAREPOINT");

    public static readonly TierAmazonCloudWatchOperationsApi ActiveDirectory = new("ACTIVE_DIRECTORY");

    public static readonly TierAmazonCloudWatchOperationsApi SapNetweaverStandard = new("SAP_NETWEAVER_STANDARD");

    public static readonly TierAmazonCloudWatchOperationsApi SapNetweaverDistributed = new("SAP_NETWEAVER_DISTRIBUTED");

    public static readonly TierAmazonCloudWatchOperationsApi SapNetweaverHighAvailability = new(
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
