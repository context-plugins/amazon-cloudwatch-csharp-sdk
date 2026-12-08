using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The source type for the syslog configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceType>))]
public sealed class SourceType : OpenStringEnum<SourceType>
{
    private SourceType(string value) : base(value)
    {
    }

    public static readonly SourceType Vpce = new("VPCE");

    public TResult Match<TResult>(Func<TResult> onVpce, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vpce => onVpce(),
            _ => otherwise(Value)
        };

    public void Match(Action onVpce, Action<string> otherwise)
    {
        if (this == Vpce) onVpce();
        else otherwise(Value);
    }
}
