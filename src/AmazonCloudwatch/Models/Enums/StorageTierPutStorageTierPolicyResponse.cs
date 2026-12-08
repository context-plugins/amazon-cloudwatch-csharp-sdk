using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The storage tier for the account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageTierPutStorageTierPolicyResponse>))]
public sealed class StorageTierPutStorageTierPolicyResponse : OpenStringEnum<StorageTierPutStorageTierPolicyResponse>
{
    private StorageTierPutStorageTierPolicyResponse(string value) : base(value)
    {
    }

    public static readonly StorageTierPutStorageTierPolicyResponse Standard = new("STANDARD");

    public static readonly StorageTierPutStorageTierPolicyResponse IntelligentTiering = new("INTELLIGENT_TIERING");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onIntelligentTiering,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == IntelligentTiering => onIntelligentTiering(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onIntelligentTiering, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == IntelligentTiering) onIntelligentTiering();
        else otherwise(Value);
    }
}
