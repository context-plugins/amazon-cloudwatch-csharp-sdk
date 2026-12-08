using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// This field indicates whether this is an account-level index policy or an index policy that applies only to a single log group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Source>))]
public sealed class Source : OpenStringEnum<Source>
{
    private Source(string value) : base(value)
    {
    }

    public static readonly Source Account = new("ACCOUNT");

    public static readonly Source LogGroup = new("LOG_GROUP");

    public TResult Match<TResult>(Func<TResult> onAccount, Func<TResult> onLogGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Account => onAccount(),
            _ when this == LogGroup => onLogGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccount, Action onLogGroup, Action<string> otherwise)
    {
        if (this == Account) onAccount();
        else if (this == LogGroup) onLogGroup();
        else otherwise(Value);
    }
}
