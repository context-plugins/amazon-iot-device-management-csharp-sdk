using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// Specifies the end behavior for all job executions after a job reaches the selected &lt;code&gt;endTime&lt;/code&gt;. If &lt;code&gt;endTime&lt;/code&gt; is not selected when creating the job, then &lt;code&gt;endBehavior&lt;/code&gt; does not apply.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobEndBehaviorSchedulingConfig>))]
public sealed class JobEndBehaviorSchedulingConfig : OpenStringEnum<JobEndBehaviorSchedulingConfig>
{
    private JobEndBehaviorSchedulingConfig(string value) : base(value)
    {
    }

    public static readonly JobEndBehaviorSchedulingConfig StopRollout = new("STOP_ROLLOUT");

    public static readonly JobEndBehaviorSchedulingConfig Cancel = new("CANCEL");

    public static readonly JobEndBehaviorSchedulingConfig ForceCancel = new("FORCE_CANCEL");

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
