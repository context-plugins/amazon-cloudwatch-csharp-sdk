using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The operating system of the component.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OsType>))]
public sealed class OsType : OpenStringEnum<OsType>
{
    private OsType(string value) : base(value)
    {
    }

    public static readonly OsType Windows = new("WINDOWS");

    public static readonly OsType Linux = new("LINUX");

    public TResult Match<TResult>(Func<TResult> onWindows, Func<TResult> onLinux, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Windows => onWindows(),
            _ when this == Linux => onLinux(),
            _ => otherwise(Value)
        };

    public void Match(Action onWindows, Action onLinux, Action<string> otherwise)
    {
        if (this == Windows) onWindows();
        else if (this == Linux) onLinux();
        else otherwise(Value);
    }
}
