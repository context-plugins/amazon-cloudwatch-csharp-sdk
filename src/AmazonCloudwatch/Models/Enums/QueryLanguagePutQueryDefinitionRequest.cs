using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specify the query language to use for this query. The options are Logs Insights QL, OpenSearch PPL, and OpenSearch SQL. For more information about the query languages that CloudWatch Logs supports, see Supported query languages.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QueryLanguagePutQueryDefinitionRequest>))]
public sealed class QueryLanguagePutQueryDefinitionRequest : OpenStringEnum<QueryLanguagePutQueryDefinitionRequest>
{
    private QueryLanguagePutQueryDefinitionRequest(string value) : base(value)
    {
    }

    public static readonly QueryLanguagePutQueryDefinitionRequest Cwli = new("CWLI");

    public static readonly QueryLanguagePutQueryDefinitionRequest Sql = new("SQL");

    public static readonly QueryLanguagePutQueryDefinitionRequest Ppl = new("PPL");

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
