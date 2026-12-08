using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type of dependency. Valid value is LambdaLayer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeDependency>))]
public sealed class TypeDependency : OpenStringEnum<TypeDependency>
{
    private TypeDependency(string value) : base(value)
    {
    }

    public static readonly TypeDependency LambdaLayer = new("LambdaLayer");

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
