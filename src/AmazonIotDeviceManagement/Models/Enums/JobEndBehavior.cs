using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<JobEndBehavior>))]
public sealed class JobEndBehavior : OpenStringEnum<JobEndBehavior>
{
    private JobEndBehavior(string value) : base(value)
    {
    }

    public static readonly JobEndBehavior StopRollout = new("STOP_ROLLOUT");

    public static readonly JobEndBehavior Cancel = new("CANCEL");

    public static readonly JobEndBehavior ForceCancel = new("FORCE_CANCEL");

    public TResult Match<TResult>(Func<TResult> onStopRollout,
        Func<TResult> onCancel,
        Func<TResult> onForceCancel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StopRollout => onStopRollout(),
            _ when this == Cancel => onCancel(),
            _ when this == ForceCancel => onForceCancel(),
            _ => otherwise(Value)
        };

    public void Match(Action onStopRollout, Action onCancel, Action onForceCancel, Action<string> otherwise)
    {
        if (this == StopRollout) onStopRollout();
        else if (this == Cancel) onCancel();
        else if (this == ForceCancel) onForceCancel();
        else otherwise(Value);
    }
}
