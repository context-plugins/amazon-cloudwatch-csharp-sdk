using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Currently the only valid value for this parameter is ALL, which specifies that the data protection policy applies to all log groups in the account. If you omit this parameter, the default of ALL is used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScopePutAccountPolicyRequest>))]
public sealed class ScopePutAccountPolicyRequest : OpenStringEnum<ScopePutAccountPolicyRequest>
{
    private ScopePutAccountPolicyRequest(string value) : base(value)
    {
    }

    public static readonly ScopePutAccountPolicyRequest All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onAll, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action<string> otherwise)
    {
        if (this == All) onAll();
        else otherwise(Value);
    }
}
