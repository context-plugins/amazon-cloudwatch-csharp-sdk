using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specify the service or process that produces the log events that will be converted with this processor.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventSource>))]
public sealed class EventSource : OpenStringEnum<EventSource>
{
    private EventSource(string value) : base(value)
    {
    }

    public static readonly EventSource CloudTrail = new("CloudTrail");

    public static readonly EventSource Route53Resolver = new("Route53Resolver");

    public static readonly EventSource VpcFlow = new("VPCFlow");

    public static readonly EventSource EksAudit = new("EKSAudit");

    public static readonly EventSource Awswaf = new("AWSWAF");

    public TResult Match<TResult>(Func<TResult> onCloudTrail,
        Func<TResult> onRoute53Resolver,
        Func<TResult> onVpcFlow,
        Func<TResult> onEksAudit,
        Func<TResult> onAwswaf,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail => onCloudTrail(),
            _ when this == Route53Resolver => onRoute53Resolver(),
            _ when this == VpcFlow => onVpcFlow(),
            _ when this == EksAudit => onEksAudit(),
            _ when this == Awswaf => onAwswaf(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail,
        Action onRoute53Resolver,
        Action onVpcFlow,
        Action onEksAudit,
        Action onAwswaf,
        Action<string> otherwise)
    {
        if (this == CloudTrail) onCloudTrail();
        else if (this == Route53Resolver) onRoute53Resolver();
        else if (this == VpcFlow) onVpcFlow();
        else if (this == EksAudit) onEksAudit();
        else if (this == Awswaf) onAwswaf();
        else otherwise(Value);
    }
}
