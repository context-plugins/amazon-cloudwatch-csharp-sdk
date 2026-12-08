using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The visibility of a problem. When you pass a value of IGNORED, the problem is removed from the default view, and all notifications for the problem are suspended. When VISIBLE is passed, the IGNORED action is reversed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VisibilityUpdateProblemRequest>))]
public sealed class VisibilityUpdateProblemRequest : OpenStringEnum<VisibilityUpdateProblemRequest>
{
    private VisibilityUpdateProblemRequest(string value) : base(value)
    {
    }

    public static readonly VisibilityUpdateProblemRequest Ignored = new("IGNORED");

    public static readonly VisibilityUpdateProblemRequest Visible = new("VISIBLE");

    public TResult Match<TResult>(Func<TResult> onIgnored, Func<TResult> onVisible, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ignored => onIgnored(),
            _ when this == Visible => onVisible(),
            _ => otherwise(Value)
        };

    public void Match(Action onIgnored, Action onVisible, Action<string> otherwise)
    {
        if (this == Ignored) onIgnored();
        else if (this == Visible) onVisible();
        else otherwise(Value);
    }
}
