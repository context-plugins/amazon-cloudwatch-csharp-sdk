using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The browser type associated with this browser configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BrowserType>))]
public sealed class BrowserType : OpenStringEnum<BrowserType>
{
    private BrowserType(string value) : base(value)
    {
    }

    public static readonly BrowserType Chrome = new("CHROME");

    public static readonly BrowserType Firefox = new("FIREFOX");

    public TResult Match<TResult>(Func<TResult> onChrome, Func<TResult> onFirefox, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Chrome => onChrome(),
            _ when this == Firefox => onFirefox(),
            _ => otherwise(Value)
        };

    public void Match(Action onChrome, Action onFirefox, Action<string> otherwise)
    {
        if (this == Chrome) onChrome();
        else if (this == Firefox) onFirefox();
        else otherwise(Value);
    }
}
