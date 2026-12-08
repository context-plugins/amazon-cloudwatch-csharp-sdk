using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The replication state of the replica. Valid values are InProgress, InSync, and Inconsistent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateReplicationStatus>))]
public sealed class StateReplicationStatus : OpenStringEnum<StateReplicationStatus>
{
    private StateReplicationStatus(string value) : base(value)
    {
    }

    public static readonly StateReplicationStatus InProgress = new("InProgress");

    public static readonly StateReplicationStatus InSync = new("InSync");

    public static readonly StateReplicationStatus Inconsistent = new("Inconsistent");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onInSync,
        Func<TResult> onInconsistent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == InSync => onInSync(),
            _ when this == Inconsistent => onInconsistent(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onInSync, Action onInconsistent, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == InSync) onInSync();
        else if (this == Inconsistent) onInconsistent();
        else otherwise(Value);
    }
}
