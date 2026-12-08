using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The method used to distribute log data to the destination. By default, log data is grouped by log stream, but the grouping can be set to random for a more even distribution. This property is only applicable when the destination is an Amazon Kinesis data stream.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DistributionPutSubscriptionFilterRequest>))]
public sealed class DistributionPutSubscriptionFilterRequest : OpenStringEnum<DistributionPutSubscriptionFilterRequest>
{
    private DistributionPutSubscriptionFilterRequest(string value) : base(value)
    {
    }

    public static readonly DistributionPutSubscriptionFilterRequest Random = new("Random");

    public static readonly DistributionPutSubscriptionFilterRequest ByLogStream = new("ByLogStream");

    public TResult Match<TResult>(Func<TResult> onRandom,
        Func<TResult> onByLogStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Random => onRandom(),
            _ when this == ByLogStream => onByLogStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onRandom, Action onByLogStream, Action<string> otherwise)
    {
        if (this == Random) onRandom();
        else if (this == ByLogStream) onByLogStream();
        else otherwise(Value);
    }
}
