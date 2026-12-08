using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type of connection between the nodes, indicating the nature of the relationship.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectionType>))]
public sealed class ConnectionType : OpenStringEnum<ConnectionType>
{
    private ConnectionType(string value) : base(value)
    {
    }

    public static readonly ConnectionType Indirect = new("INDIRECT");

    public static readonly ConnectionType Direct = new("DIRECT");

    public TResult Match<TResult>(Func<TResult> onIndirect, Func<TResult> onDirect, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Indirect => onIndirect(),
            _ when this == Direct => onDirect(),
            _ => otherwise(Value)
        };

    public void Match(Action onIndirect, Action onDirect, Action<string> otherwise)
    {
        if (this == Indirect) onIndirect();
        else if (this == Direct) onDirect();
        else otherwise(Value);
    }
}
