using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Indicates whether this canary is the Primary or a Replica in the multi-location configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LocationType>))]
public sealed class LocationType : OpenStringEnum<LocationType>
{
    private LocationType(string value) : base(value)
    {
    }

    public static readonly LocationType Primary = new("Primary");

    public static readonly LocationType Replica = new("Replica");

    public TResult Match<TResult>(Func<TResult> onPrimary, Func<TResult> onReplica, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Primary => onPrimary(),
            _ when this == Replica => onReplica(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrimary, Action onReplica, Action<string> otherwise)
    {
        if (this == Primary) onPrimary();
        else if (this == Replica) onReplica();
        else otherwise(Value);
    }
}
