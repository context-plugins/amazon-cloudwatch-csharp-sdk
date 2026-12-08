using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDataset>))]
public sealed class XAmzTargetGetDataset : OpenStringEnum<XAmzTargetGetDataset>
{
    private XAmzTargetGetDataset(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDataset GraniteServiceVersion20100801GetDataset = new(
        "GraniteServiceVersion20100801.GetDataset");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801GetDataset,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GraniteServiceVersion20100801GetDataset => onGraniteServiceVersion20100801GetDataset(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801GetDataset, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801GetDataset) onGraniteServiceVersion20100801GetDataset();
        else otherwise(Value);
    }
}
