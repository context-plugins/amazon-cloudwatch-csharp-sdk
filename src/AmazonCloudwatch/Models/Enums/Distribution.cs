using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Distribution>))]
public sealed class Distribution : OpenStringEnum<Distribution>
{
    private Distribution(string value) : base(value)
    {
    }

    public static readonly Distribution Random = new("Random");

    public static readonly Distribution ByLogStream = new("ByLogStream");

    public TResult Match<TResult>(Func<TResult> onRandom,
        Func<TResult> onByLogStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Random => onRandom(),
            _ when this == ByLogStream => onByLogStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onRandom, Action onByLogStream, Action<string> otherwise)
    {
        if (this == Random) onRandom();
        else if (this == ByLogStream) onByLogStream();
        else otherwise(Value);
    }
}
