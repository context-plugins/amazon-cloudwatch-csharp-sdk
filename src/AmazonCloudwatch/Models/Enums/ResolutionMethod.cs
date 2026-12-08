using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specifies how the problem was resolved. If the value is AUTOMATIC, the system resolved the problem. If the value is MANUAL, the user resolved the problem. If the value is UNRESOLVED, then the problem is not resolved.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResolutionMethod>))]
public sealed class ResolutionMethod : OpenStringEnum<ResolutionMethod>
{
    private ResolutionMethod(string value) : base(value)
    {
    }

    public static readonly ResolutionMethod Manual = new("MANUAL");

    public static readonly ResolutionMethod Automatic = new("AUTOMATIC");

    public static readonly ResolutionMethod Unresolved = new("UNRESOLVED");

    public TResult Match<TResult>(Func<TResult> onManual,
        Func<TResult> onAutomatic,
        Func<TResult> onUnresolved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Manual => onManual(),
            _ when this == Automatic => onAutomatic(),
            _ when this == Unresolved => onUnresolved(),
            _ => otherwise(Value)
        };

    public void Match(Action onManual, Action onAutomatic, Action onUnresolved, Action<string> otherwise)
    {
        if (this == Manual) onManual();
        else if (this == Automatic) onAutomatic();
        else if (this == Unresolved) onUnresolved();
        else otherwise(Value);
    }
}
