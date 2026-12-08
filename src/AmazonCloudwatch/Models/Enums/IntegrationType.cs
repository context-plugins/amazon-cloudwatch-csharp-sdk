using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type of integration. Integrations with OpenSearch Service have the type OPENSEARCH.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IntegrationType>))]
public sealed class IntegrationType : OpenStringEnum<IntegrationType>
{
    private IntegrationType(string value) : base(value)
    {
    }

    public static readonly IntegrationType Opensearch = new("OPENSEARCH");

    public TResult Match<TResult>(Func<TResult> onOpensearch, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Opensearch => onOpensearch(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpensearch, Action<string> otherwise)
    {
        if (this == Opensearch) onOpensearch();
        else otherwise(Value);
    }
}
