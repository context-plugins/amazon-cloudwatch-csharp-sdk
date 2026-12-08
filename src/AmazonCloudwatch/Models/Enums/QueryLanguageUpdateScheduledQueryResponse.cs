using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The query language of the updated scheduled query.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QueryLanguageUpdateScheduledQueryResponse>))]
public sealed class QueryLanguageUpdateScheduledQueryResponse : OpenStringEnum<QueryLanguageUpdateScheduledQueryResponse>
{
    private QueryLanguageUpdateScheduledQueryResponse(string value) : base(value)
    {
    }

    public static readonly QueryLanguageUpdateScheduledQueryResponse Cwli = new("CWLI");

    public static readonly QueryLanguageUpdateScheduledQueryResponse Sql = new("SQL");

    public static readonly QueryLanguageUpdateScheduledQueryResponse Ppl = new("PPL");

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
