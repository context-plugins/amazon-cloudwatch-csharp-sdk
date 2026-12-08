using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisassociateDatasetKmsKey>))]
public sealed class XAmzTargetDisassociateDatasetKmsKey : OpenStringEnum<XAmzTargetDisassociateDatasetKmsKey>
{
    private XAmzTargetDisassociateDatasetKmsKey(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisassociateDatasetKmsKey GraniteServiceVersion20100801DisassociateDatasetKmsKey = new(
        "GraniteServiceVersion20100801.DisassociateDatasetKmsKey");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801DisassociateDatasetKmsKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801DisassociateDatasetKmsKey => onGraniteServiceVersion20100801DisassociateDatasetKmsKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801DisassociateDatasetKmsKey, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801DisassociateDatasetKmsKey) onGraniteServiceVersion20100801DisassociateDatasetKmsKey();
        else otherwise(Value);
    }
}
