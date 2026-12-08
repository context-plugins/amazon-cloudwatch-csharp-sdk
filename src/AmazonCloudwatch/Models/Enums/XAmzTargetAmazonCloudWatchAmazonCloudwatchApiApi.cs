using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchAmazonCloudwatchApiApi>))]
public sealed class XAmzTargetAmazonCloudWatchAmazonCloudwatchApiApi : OpenStringEnum<XAmzTargetAmazonCloudWatchAmazonCloudwatchApiApi>
{
    private XAmzTargetAmazonCloudWatchAmazonCloudwatchApiApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchAmazonCloudwatchApiApi GraniteServiceVersion20100801AssociateDatasetKmsKey = new(
        "GraniteServiceVersion20100801.AssociateDatasetKmsKey");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801AssociateDatasetKmsKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801AssociateDatasetKmsKey => onGraniteServiceVersion20100801AssociateDatasetKmsKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801AssociateDatasetKmsKey, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801AssociateDatasetKmsKey) onGraniteServiceVersion20100801AssociateDatasetKmsKey();
        else otherwise(Value);
    }
}
