using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specifies how to group the log groups in the summary.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GroupBy>))]
public sealed class GroupBy : OpenStringEnum<GroupBy>
{
    private GroupBy(string value) : base(value)
    {
    }

    public static readonly GroupBy DataSourceNameTypeAndFormat = new("DATA_SOURCE_NAME_TYPE_AND_FORMAT");

    public static readonly GroupBy DataSourceNameAndType = new("DATA_SOURCE_NAME_AND_TYPE");

    public TResult Match<TResult>(Func<TResult> onDataSourceNameTypeAndFormat,
        Func<TResult> onDataSourceNameAndType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataSourceNameTypeAndFormat => onDataSourceNameTypeAndFormat(),
            _ when this == DataSourceNameAndType => onDataSourceNameAndType(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataSourceNameTypeAndFormat, Action onDataSourceNameAndType, Action<string> otherwise)
    {
        if (this == DataSourceNameTypeAndFormat) onDataSourceNameTypeAndFormat();
        else if (this == DataSourceNameAndType) onDataSourceNameAndType();
        else otherwise(Value);
    }
}
