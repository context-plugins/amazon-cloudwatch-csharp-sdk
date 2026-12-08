using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutBearerTokenAuthentication>))]
public sealed class XAmzTargetPutBearerTokenAuthentication : OpenStringEnum<XAmzTargetPutBearerTokenAuthentication>
{
    private XAmzTargetPutBearerTokenAuthentication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutBearerTokenAuthentication Logs20140328PutBearerTokenAuthentication = new(
        "Logs_20140328.PutBearerTokenAuthentication");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutBearerTokenAuthentication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutBearerTokenAuthentication => onLogs20140328PutBearerTokenAuthentication(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutBearerTokenAuthentication, Action<string> otherwise)
    {
        if (this == Logs20140328PutBearerTokenAuthentication) onLogs20140328PutBearerTokenAuthentication();
        else otherwise(Value);
    }
}
