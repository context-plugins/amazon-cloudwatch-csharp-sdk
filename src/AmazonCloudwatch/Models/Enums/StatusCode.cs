using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The status of the returned data. Complete indicates that all data points in the requested time range were returned. PartialData means that an incomplete set of data points were returned. You can use the NextToken value that was returned and repeat your request to get more data points. NextToken is not returned if you are performing a math expression. InternalError indicates that an error occurred. Retry your request using NextToken, if present.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCode>))]
public sealed class StatusCode : OpenStringEnum<StatusCode>
{
    private StatusCode(string value) : base(value)
    {
    }

    public static readonly StatusCode Complete = new("Complete");

    public static readonly StatusCode InternalError = new("InternalError");

    public static readonly StatusCode PartialData = new("PartialData");

    public static readonly StatusCode Forbidden = new("Forbidden");

    public TResult Match<TResult>(Func<TResult> onComplete,
        Func<TResult> onInternalError,
        Func<TResult> onPartialData,
        Func<TResult> onForbidden,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Complete => onComplete(),
            _ when this == InternalError => onInternalError(),
            _ when this == PartialData => onPartialData(),
            _ when this == Forbidden => onForbidden(),
            _ => otherwise(Value)
        };

    public void Match(Action onComplete,
        Action onInternalError,
        Action onPartialData,
        Action onForbidden,
        Action<string> otherwise)
    {
        if (this == Complete) onComplete();
        else if (this == InternalError) onInternalError();
        else if (this == PartialData) onPartialData();
        else if (this == Forbidden) onForbidden();
        else otherwise(Value);
    }
}
