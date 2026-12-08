using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type of browser to use for the canary run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BrowserTypeCanariesLastRunRequest>))]
public sealed class BrowserTypeCanariesLastRunRequest : OpenStringEnum<BrowserTypeCanariesLastRunRequest>
{
    private BrowserTypeCanariesLastRunRequest(string value) : base(value)
    {
    }

    public static readonly BrowserTypeCanariesLastRunRequest Chrome = new("CHROME");

    public static readonly BrowserTypeCanariesLastRunRequest Firefox = new("FIREFOX");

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
