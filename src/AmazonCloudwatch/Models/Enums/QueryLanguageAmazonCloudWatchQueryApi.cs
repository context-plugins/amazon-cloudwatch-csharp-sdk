using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Limits the returned queries to only the queries that use the specified query language.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QueryLanguageAmazonCloudWatchQueryApi>))]
public sealed class QueryLanguageAmazonCloudWatchQueryApi : OpenStringEnum<QueryLanguageAmazonCloudWatchQueryApi>
{
    private QueryLanguageAmazonCloudWatchQueryApi(string value) : base(value)
    {
    }

    public static readonly QueryLanguageAmazonCloudWatchQueryApi Cwli = new("CWLI");

    public static readonly QueryLanguageAmazonCloudWatchQueryApi Sql = new("SQL");

    public static readonly QueryLanguageAmazonCloudWatchQueryApi Ppl = new("PPL");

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
