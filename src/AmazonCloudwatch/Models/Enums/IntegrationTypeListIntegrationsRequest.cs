using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// To limit the results to integrations of a certain type, specify that type here.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IntegrationTypeListIntegrationsRequest>))]
public sealed class IntegrationTypeListIntegrationsRequest : OpenStringEnum<IntegrationTypeListIntegrationsRequest>
{
    private IntegrationTypeListIntegrationsRequest(string value) : base(value)
    {
    }

    public static readonly IntegrationTypeListIntegrationsRequest Opensearch = new("OPENSEARCH");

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
