using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The storage tier to set for the account. Use INTELLIGENT_TIERING to automatically optimize storage costs by moving log data to the appropriate tier based on access frequency.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageTierPutStorageTierPolicyRequest>))]
public sealed class StorageTierPutStorageTierPolicyRequest : OpenStringEnum<StorageTierPutStorageTierPolicyRequest>
{
    private StorageTierPutStorageTierPolicyRequest(string value) : base(value)
    {
    }

    public static readonly StorageTierPutStorageTierPolicyRequest Standard = new("STANDARD");

    public static readonly StorageTierPutStorageTierPolicyRequest IntelligentTiering = new("INTELLIGENT_TIERING");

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
