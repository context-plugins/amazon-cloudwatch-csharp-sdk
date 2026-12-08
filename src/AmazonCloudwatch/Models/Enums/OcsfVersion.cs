using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specify which version of the OCSF schema to use for the transformed log events.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OcsfVersion>))]
public sealed class OcsfVersion : OpenStringEnum<OcsfVersion>
{
    private OcsfVersion(string value) : base(value)
    {
    }

    public static readonly OcsfVersion V11 = new("V1.1");

    public static readonly OcsfVersion V15 = new("V1.5");

    public TResult Match<TResult>(Func<TResult> onV11, Func<TResult> onV15, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == V11 => onV11(),
            _ when this == V15 => onV15(),
            _ => otherwise(Value)
        };

    public void Match(Action onV11, Action onV15, Action<string> otherwise)
    {
        if (this == V11) onV11();
        else if (this == V15) onV15();
        else otherwise(Value);
    }
}
