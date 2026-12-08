using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type of alarm histories to retrieve.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HistoryItemTypeDescribeAlarmHistoryInput>))]
public sealed class HistoryItemTypeDescribeAlarmHistoryInput : OpenStringEnum<HistoryItemTypeDescribeAlarmHistoryInput>
{
    private HistoryItemTypeDescribeAlarmHistoryInput(string value) : base(value)
    {
    }

    public static readonly HistoryItemTypeDescribeAlarmHistoryInput ConfigurationUpdate = new("ConfigurationUpdate");

    public static readonly HistoryItemTypeDescribeAlarmHistoryInput StateUpdate = new("StateUpdate");

    public static readonly HistoryItemTypeDescribeAlarmHistoryInput Action = new("Action");

    public static readonly HistoryItemTypeDescribeAlarmHistoryInput AlarmContributorStateUpdate = new(
        "AlarmContributorStateUpdate");

    public static readonly HistoryItemTypeDescribeAlarmHistoryInput AlarmContributorAction = new(
        "AlarmContributorAction");

    public TResult Match<TResult>(Func<TResult> onConfigurationUpdate,
        Func<TResult> onStateUpdate,
        Func<TResult> onAction,
        Func<TResult> onAlarmContributorStateUpdate,
        Func<TResult> onAlarmContributorAction,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConfigurationUpdate => onConfigurationUpdate(),
            _ when this == StateUpdate => onStateUpdate(),
            _ when this == Action => onAction(),
            _ when this == AlarmContributorStateUpdate => onAlarmContributorStateUpdate(),
            _ when this == AlarmContributorAction => onAlarmContributorAction(),
            _ => otherwise(Value)
        };

    public void Match(Action onConfigurationUpdate,
        Action onStateUpdate,
        Action onAction,
        Action onAlarmContributorStateUpdate,
        Action onAlarmContributorAction,
        Action<string> otherwise)
    {
        if (this == ConfigurationUpdate) onConfigurationUpdate();
        else if (this == StateUpdate) onStateUpdate();
        else if (this == Action) onAction();
        else if (this == AlarmContributorStateUpdate) onAlarmContributorStateUpdate();
        else if (this == AlarmContributorAction) onAlarmContributorAction();
        else otherwise(Value);
    }
}
