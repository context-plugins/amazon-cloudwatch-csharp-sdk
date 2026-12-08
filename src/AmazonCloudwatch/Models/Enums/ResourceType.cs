using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ResourceType>))]
public sealed class ResourceType : OpenStringEnum<ResourceType>
{
    private ResourceType(string value) : base(value)
    {
    }

    public static readonly ResourceType AwsCloudWatchMetric = new("AWS::CloudWatch::Metric");

    public static readonly ResourceType AwsLogsLogGroup = new("AWS::Logs::LogGroup");

    public static readonly ResourceType AwsXRayTrace = new("AWS::XRay::Trace");

    public static readonly ResourceType AwsApplicationInsightsApplication = new(
        "AWS::ApplicationInsights::Application");

    public static readonly ResourceType AwsInternetMonitorMonitor = new("AWS::InternetMonitor::Monitor");

    public static readonly ResourceType AwsApplicationSignalsService = new("AWS::ApplicationSignals::Service");

    public static readonly ResourceType AwsApplicationSignalsServiceLevelObjective = new(
        "AWS::ApplicationSignals::ServiceLevelObjective");

    public TResult Match<TResult>(Func<TResult> onAwsCloudWatchMetric,
        Func<TResult> onAwsLogsLogGroup,
        Func<TResult> onAwsXRayTrace,
        Func<TResult> onAwsApplicationInsightsApplication,
        Func<TResult> onAwsInternetMonitorMonitor,
        Func<TResult> onAwsApplicationSignalsService,
        Func<TResult> onAwsApplicationSignalsServiceLevelObjective,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCloudWatchMetric => onAwsCloudWatchMetric(),
            _ when this == AwsLogsLogGroup => onAwsLogsLogGroup(),
            _ when this == AwsXRayTrace => onAwsXRayTrace(),
            _ when this == AwsApplicationInsightsApplication => onAwsApplicationInsightsApplication(),
            _ when this == AwsInternetMonitorMonitor => onAwsInternetMonitorMonitor(),
            _ when this == AwsApplicationSignalsService => onAwsApplicationSignalsService(),
            _ when this == AwsApplicationSignalsServiceLevelObjective => onAwsApplicationSignalsServiceLevelObjective(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloudWatchMetric,
        Action onAwsLogsLogGroup,
        Action onAwsXRayTrace,
        Action onAwsApplicationInsightsApplication,
        Action onAwsInternetMonitorMonitor,
        Action onAwsApplicationSignalsService,
        Action onAwsApplicationSignalsServiceLevelObjective,
        Action<string> otherwise)
    {
        if (this == AwsCloudWatchMetric) onAwsCloudWatchMetric();
        else if (this == AwsLogsLogGroup) onAwsLogsLogGroup();
        else if (this == AwsXRayTrace) onAwsXRayTrace();
        else if (this == AwsApplicationInsightsApplication) onAwsApplicationInsightsApplication();
        else if (this == AwsInternetMonitorMonitor) onAwsInternetMonitorMonitor();
        else if (this == AwsApplicationSignalsService) onAwsApplicationSignalsService();
        else if (this == AwsApplicationSignalsServiceLevelObjective) onAwsApplicationSignalsServiceLevelObjective();
        else otherwise(Value);
    }
}
