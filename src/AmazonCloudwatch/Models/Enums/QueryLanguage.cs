using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The query language used for this query. For more information about the query languages that CloudWatch Logs supports, see Supported query languages.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QueryLanguage>))]
public sealed class QueryLanguage : OpenStringEnum<QueryLanguage>
{
    private QueryLanguage(string value) : base(value)
    {
    }

    public static readonly QueryLanguage Cwli = new("CWLI");

    public static readonly QueryLanguage Sql = new("SQL");

    public static readonly QueryLanguage Ppl = new("PPL");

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
