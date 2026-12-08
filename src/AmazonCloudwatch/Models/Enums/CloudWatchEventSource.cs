using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The source of the CloudWatch Event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CloudWatchEventSource>))]
public sealed class CloudWatchEventSource : OpenStringEnum<CloudWatchEventSource>
{
    private CloudWatchEventSource(string value) : base(value)
    {
    }

    public static readonly CloudWatchEventSource Ec2 = new("EC2");

    public static readonly CloudWatchEventSource CodeDeploy = new("CODE_DEPLOY");

    public static readonly CloudWatchEventSource Health = new("HEALTH");

    public static readonly CloudWatchEventSource Rds = new("RDS");

    public TResult Match<TResult>(Func<TResult> onEc2,
        Func<TResult> onCodeDeploy,
        Func<TResult> onHealth,
        Func<TResult> onRds,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2 => onEc2(),
            _ when this == CodeDeploy => onCodeDeploy(),
            _ when this == Health => onHealth(),
            _ when this == Rds => onRds(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2, Action onCodeDeploy, Action onHealth, Action onRds, Action<string> otherwise)
    {
        if (this == Ec2) onEc2();
        else if (this == CodeDeploy) onCodeDeploy();
        else if (this == Health) onHealth();
        else if (this == Rds) onRds();
        else otherwise(Value);
    }
}
