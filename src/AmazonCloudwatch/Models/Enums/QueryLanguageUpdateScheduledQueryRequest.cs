using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The updated query language for the scheduled query.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QueryLanguageUpdateScheduledQueryRequest>))]
public sealed class QueryLanguageUpdateScheduledQueryRequest : OpenStringEnum<QueryLanguageUpdateScheduledQueryRequest>
{
    private QueryLanguageUpdateScheduledQueryRequest(string value) : base(value)
    {
    }

    public static readonly QueryLanguageUpdateScheduledQueryRequest Cwli = new("CWLI");

    public static readonly QueryLanguageUpdateScheduledQueryRequest Sql = new("SQL");

    public static readonly QueryLanguageUpdateScheduledQueryRequest Ppl = new("PPL");

    public TResult Match<TResult>(Func<TResult> onCwli,
        Func<TResult> onSql,
        Func<TResult> onPpl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cwli => onCwli(),
            _ when this == Sql => onSql(),
            _ when this == Ppl => onPpl(),
            _ => otherwise(Value)
        };

    public void Match(Action onCwli, Action onSql, Action onPpl, Action<string> otherwise)
    {
        if (this == Cwli) onCwli();
        else if (this == Sql) onSql();
        else if (this == Ppl) onPpl();
        else otherwise(Value);
    }
}
