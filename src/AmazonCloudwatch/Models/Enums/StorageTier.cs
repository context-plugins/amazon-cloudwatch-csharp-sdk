using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The current storage tier for the account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageTier>))]
public sealed class StorageTier : OpenStringEnum<StorageTier>
{
    private StorageTier(string value) : base(value)
    {
    }

    public static readonly StorageTier Standard = new("STANDARD");

    public static readonly StorageTier IntelligentTiering = new("INTELLIGENT_TIERING");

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
