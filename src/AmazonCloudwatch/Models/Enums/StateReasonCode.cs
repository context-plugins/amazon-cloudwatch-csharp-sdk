using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// If the canary creation or update failed, this field displays the reason code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateReasonCode>))]
public sealed class StateReasonCode : OpenStringEnum<StateReasonCode>
{
    private StateReasonCode(string value) : base(value)
    {
    }

    public static readonly StateReasonCode InvalidPermissions = new("INVALID_PERMISSIONS");

    public static readonly StateReasonCode CreatePending = new("CREATE_PENDING");

    public static readonly StateReasonCode CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly StateReasonCode CreateFailed = new("CREATE_FAILED");

    public static readonly StateReasonCode UpdatePending = new("UPDATE_PENDING");

    public static readonly StateReasonCode UpdateInProgress = new("UPDATE_IN_PROGRESS");

    public static readonly StateReasonCode UpdateComplete = new("UPDATE_COMPLETE");

    public static readonly StateReasonCode RollbackComplete = new("ROLLBACK_COMPLETE");

    public static readonly StateReasonCode RollbackFailed = new("ROLLBACK_FAILED");

    public static readonly StateReasonCode DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly StateReasonCode DeleteFailed = new("DELETE_FAILED");

    public static readonly StateReasonCode SyncDeleteInProgress = new("SYNC_DELETE_IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onInvalidPermissions,
        Func<TResult> onCreatePending,
        Func<TResult> onCreateInProgress,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdatePending,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onUpdateComplete,
        Func<TResult> onRollbackComplete,
        Func<TResult> onRollbackFailed,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteFailed,
        Func<TResult> onSyncDeleteInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidPermissions => onInvalidPermissions(),
            _ when this == CreatePending => onCreatePending(),
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == UpdatePending => onUpdatePending(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == UpdateComplete => onUpdateComplete(),
            _ when this == RollbackComplete => onRollbackComplete(),
            _ when this == RollbackFailed => onRollbackFailed(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ when this == SyncDeleteInProgress => onSyncDeleteInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidPermissions,
        Action onCreatePending,
        Action onCreateInProgress,
        Action onCreateFailed,
        Action onUpdatePending,
        Action onUpdateInProgress,
        Action onUpdateComplete,
        Action onRollbackComplete,
        Action onRollbackFailed,
        Action onDeleteInProgress,
        Action onDeleteFailed,
        Action onSyncDeleteInProgress,
        Action<string> otherwise)
    {
        if (this == InvalidPermissions) onInvalidPermissions();
        else if (this == CreatePending) onCreatePending();
        else if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == UpdatePending) onUpdatePending();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == UpdateComplete) onUpdateComplete();
        else if (this == RollbackComplete) onRollbackComplete();
        else if (this == RollbackFailed) onRollbackFailed();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == SyncDeleteInProgress) onSyncDeleteInProgress();
        else otherwise(Value);
    }
}
