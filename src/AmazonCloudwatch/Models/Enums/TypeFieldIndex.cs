using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type of index. Specify FACET for facet-based indexing or FIELD_INDEX for field-based indexing. This determines how the field is indexed and can be queried.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFieldIndex>))]
public sealed class TypeFieldIndex : OpenStringEnum<TypeFieldIndex>
{
    private TypeFieldIndex(string value) : base(value)
    {
    }

    public static readonly TypeFieldIndex Facet = new("FACET");

    public static readonly TypeFieldIndex FieldIndex = new("FIELD_INDEX");

    public TResult Match<TResult>(Func<TResult> onFacet, Func<TResult> onFieldIndex, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Facet => onFacet(),
            _ when this == FieldIndex => onFieldIndex(),
            _ => otherwise(Value)
        };

    public void Match(Action onFacet, Action onFieldIndex, Action<string> otherwise)
    {
        if (this == Facet) onFacet();
        else if (this == FieldIndex) onFieldIndex();
        else otherwise(Value);
    }
}
