using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource GraniteServiceVersion20100801ListTagsForResource = new(
        "GraniteServiceVersion20100801.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801ListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801ListTagsForResource => onGraniteServiceVersion20100801ListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801ListTagsForResource, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801ListTagsForResource) onGraniteServiceVersion20100801ListTagsForResource();
        else otherwise(Value);
    }
}
