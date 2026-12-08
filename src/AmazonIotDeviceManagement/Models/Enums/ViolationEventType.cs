using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ViolationEventType>))]
public sealed class ViolationEventType : OpenStringEnum<ViolationEventType>
{
    private ViolationEventType(string value) : base(value)
    {
    }

    public static readonly ViolationEventType InAlarm = new("in-alarm");

    public static readonly ViolationEventType AlarmCleared = new("alarm-cleared");

    public static readonly ViolationEventType AlarmInvalidated = new("alarm-invalidated");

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
