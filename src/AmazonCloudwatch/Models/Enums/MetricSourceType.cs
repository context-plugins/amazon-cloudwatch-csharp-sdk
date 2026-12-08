using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Displays the SLI metric source type for this SLO. Supported types are: Service operation Service dependency Service CloudWatch metric AppMonitor Canary
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MetricSourceType>))]
public sealed class MetricSourceType : OpenStringEnum<MetricSourceType>
{
    private MetricSourceType(string value) : base(value)
    {
    }

    public static readonly MetricSourceType ServiceOperation = new("ServiceOperation");

    public static readonly MetricSourceType CloudWatchMetric = new("CloudWatchMetric");

    public static readonly MetricSourceType ServiceDependency = new("ServiceDependency");

    public static readonly MetricSourceType AppMonitor = new("AppMonitor");

    public static readonly MetricSourceType Canary = new("Canary");

    public static readonly MetricSourceType Service = new("Service");

    public TResult Match<TResult>(Func<TResult> onServiceOperation,
        Func<TResult> onCloudWatchMetric,
        Func<TResult> onServiceDependency,
        Func<TResult> onAppMonitor,
        Func<TResult> onCanary,
        Func<TResult> onService,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ServiceOperation => onServiceOperation(),
            _ when this == CloudWatchMetric => onCloudWatchMetric(),
            _ when this == ServiceDependency => onServiceDependency(),
            _ when this == AppMonitor => onAppMonitor(),
            _ when this == Canary => onCanary(),
            _ when this == Service => onService(),
            _ => otherwise(Value)
        };

    public void Match(Action onServiceOperation,
        Action onCloudWatchMetric,
        Action onServiceDependency,
        Action onAppMonitor,
        Action onCanary,
        Action onService,
        Action<string> otherwise)
    {
        if (this == ServiceOperation) onServiceOperation();
        else if (this == CloudWatchMetric) onCloudWatchMetric();
        else if (this == ServiceDependency) onServiceDependency();
        else if (this == AppMonitor) onAppMonitor();
        else if (this == Canary) onCanary();
        else if (this == Service) onService();
        else otherwise(Value);
    }
}
