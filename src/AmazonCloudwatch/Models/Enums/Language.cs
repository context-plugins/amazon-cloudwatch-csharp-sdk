using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The programming language for this instrumentation point, such as Java, Python, or JavaScript.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Language>))]
public sealed class Language : OpenStringEnum<Language>
{
    private Language(string value) : base(value)
    {
    }

    public static readonly Language Java = new("Java");

    public static readonly Language Python = new("Python");

    public static readonly Language Javascript = new("Javascript");

    public TResult Match<TResult>(Func<TResult> onJava,
        Func<TResult> onPython,
        Func<TResult> onJavascript,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Java => onJava(),
            _ when this == Python => onPython(),
            _ when this == Javascript => onJavascript(),
            _ => otherwise(Value)
        };

    public void Match(Action onJava, Action onPython, Action onJavascript, Action<string> otherwise)
    {
        if (this == Java) onJava();
        else if (this == Python) onPython();
        else if (this == Javascript) onJavascript();
        else otherwise(Value);
    }
}
