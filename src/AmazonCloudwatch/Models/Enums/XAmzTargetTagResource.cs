using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource GraniteServiceVersion20100801TagResource = new(
        "GraniteServiceVersion20100801.TagResource");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801TagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GraniteServiceVersion20100801TagResource => onGraniteServiceVersion20100801TagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801TagResource, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801TagResource) onGraniteServiceVersion20100801TagResource();
        else otherwise(Value);
    }
}
