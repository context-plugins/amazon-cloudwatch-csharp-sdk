using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The status of this SLO, as it relates to the error budget for the entire time interval. OK means that the SLO had remaining budget above the warning threshold, as of the time that you specified in TimeStamp. WARNING means that the SLO's remaining budget was below the warning threshold, as of the time that you specified in TimeStamp. BREACHED means that the SLO's budget was exhausted, as of the time that you specified in TimeStamp. INSUFFICIENT_DATA means that the specified start and end times were before the SLO was created, or that attainment data is missing.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BudgetStatus>))]
public sealed class BudgetStatus : OpenStringEnum<BudgetStatus>
{
    private BudgetStatus(string value) : base(value)
    {
    }

    public static readonly BudgetStatus Ok = new("OK");

    public static readonly BudgetStatus Warning = new("WARNING");

    public static readonly BudgetStatus Breached = new("BREACHED");

    public static readonly BudgetStatus InsufficientData = new("INSUFFICIENT_DATA");

    public TResult Match<TResult>(Func<TResult> onOk,
        Func<TResult> onWarning,
        Func<TResult> onBreached,
        Func<TResult> onInsufficientData,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ok => onOk(),
            _ when this == Warning => onWarning(),
            _ when this == Breached => onBreached(),
            _ when this == InsufficientData => onInsufficientData(),
            _ => otherwise(Value)
        };

    public void Match(Action onOk,
        Action onWarning,
        Action onBreached,
        Action onInsufficientData,
        Action<string> otherwise)
    {
        if (this == Ok) onOk();
        else if (this == Warning) onWarning();
        else if (this == Breached) onBreached();
        else if (this == InsufficientData) onInsufficientData();
        else otherwise(Value);
    }
}
