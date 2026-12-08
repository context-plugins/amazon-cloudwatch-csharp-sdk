using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ResourcesToReplicateTag>))]
public sealed class ResourcesToReplicateTag : OpenStringEnum<ResourcesToReplicateTag>
{
    private ResourcesToReplicateTag(string value) : base(value)
    {
    }

    public static readonly ResourcesToReplicateTag LambdaFunction = new("lambda-function");

    public TResult Match<TResult>(Func<TResult> onLambdaFunction, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LambdaFunction => onLambdaFunction(),
            _ => otherwise(Value)
        };

    public void Match(Action onLambdaFunction, Action<string> otherwise)
    {
        if (this == LambdaFunction) onLambdaFunction();
        else otherwise(Value);
    }
}
