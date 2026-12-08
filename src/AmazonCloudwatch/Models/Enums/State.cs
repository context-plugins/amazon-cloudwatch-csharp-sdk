using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The current state of the canary.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State Creating = new("CREATING");

    public static readonly State Ready = new("READY");

    public static readonly State Starting = new("STARTING");

    public static readonly State Running = new("RUNNING");

    public static readonly State Updating = new("UPDATING");

    public static readonly State Stopping = new("STOPPING");

    public static readonly State Stopped = new("STOPPED");

    public static readonly State Error = new("ERROR");

    public static readonly State Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onReady,
        Func<TResult> onStarting,
        Func<TResult> onRunning,
        Func<TResult> onUpdating,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<TResult> onError,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Ready => onReady(),
            _ when this == Starting => onStarting(),
            _ when this == Running => onRunning(),
            _ when this == Updating => onUpdating(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ when this == Error => onError(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onReady,
        Action onStarting,
        Action onRunning,
        Action onUpdating,
        Action onStopping,
        Action onStopped,
        Action onError,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Ready) onReady();
        else if (this == Starting) onStarting();
        else if (this == Running) onRunning();
        else if (this == Updating) onUpdating();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else if (this == Error) onError();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
