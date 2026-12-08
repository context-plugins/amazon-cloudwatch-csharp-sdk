using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type of dependency. Valid value is LambdaLayer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum LambdaLayer = new("LambdaLayer");

    public TResult Match<TResult>(Func<TResult> onLambdaLayer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LambdaLayer => onLambdaLayer(),
            _ => otherwise(Value)
        };

    public void Match(Action onLambdaLayer, Action<string> otherwise)
    {
        if (this == LambdaLayer) onLambdaLayer();
        else otherwise(Value);
    }
}
