using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource GraniteServiceVersion20100801UntagResource = new(
        "GraniteServiceVersion20100801.UntagResource");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801UntagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GraniteServiceVersion20100801UntagResource => onGraniteServiceVersion20100801UntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801UntagResource, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801UntagResource) onGraniteServiceVersion20100801UntagResource();
        else otherwise(Value);
    }
}
