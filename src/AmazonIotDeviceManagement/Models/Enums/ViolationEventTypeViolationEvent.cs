using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The type of violation event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ViolationEventTypeViolationEvent>))]
public sealed class ViolationEventTypeViolationEvent : OpenStringEnum<ViolationEventTypeViolationEvent>
{
    private ViolationEventTypeViolationEvent(string value) : base(value)
    {
    }

    public static readonly ViolationEventTypeViolationEvent InAlarm = new("in-alarm");

    public static readonly ViolationEventTypeViolationEvent AlarmCleared = new("alarm-cleared");

    public static readonly ViolationEventTypeViolationEvent AlarmInvalidated = new("alarm-invalidated");

    public TResult Match<TResult>(Func<TResult> onInAlarm,
        Func<TResult> onAlarmCleared,
        Func<TResult> onAlarmInvalidated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InAlarm => onInAlarm(),
            _ when this == AlarmCleared => onAlarmCleared(),
            _ when this == AlarmInvalidated => onAlarmInvalidated(),
            _ => otherwise(Value)
        };

    public void Match(Action onInAlarm, Action onAlarmCleared, Action onAlarmInvalidated, Action<string> otherwise)
    {
        if (this == InAlarm) onInAlarm();
        else if (this == AlarmCleared) onAlarmCleared();
        else if (this == AlarmInvalidated) onAlarmInvalidated();
        else otherwise(Value);
    }
}
