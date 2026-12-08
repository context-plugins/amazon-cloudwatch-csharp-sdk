using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MetricSourceTypeSlosRequest>))]
public sealed class MetricSourceTypeSlosRequest : OpenStringEnum<MetricSourceTypeSlosRequest>
{
    private MetricSourceTypeSlosRequest(string value) : base(value)
    {
    }

    public static readonly MetricSourceTypeSlosRequest ServiceOperation = new("ServiceOperation");

    public static readonly MetricSourceTypeSlosRequest CloudWatchMetric = new("CloudWatchMetric");

    public static readonly MetricSourceTypeSlosRequest ServiceDependency = new("ServiceDependency");

    public static readonly MetricSourceTypeSlosRequest AppMonitor = new("AppMonitor");

    public static readonly MetricSourceTypeSlosRequest Canary = new("Canary");

    public static readonly MetricSourceTypeSlosRequest Service = new("Service");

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
