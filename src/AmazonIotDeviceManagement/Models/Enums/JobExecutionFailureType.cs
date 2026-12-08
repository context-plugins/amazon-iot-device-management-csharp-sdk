using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<JobExecutionFailureType>))]
public sealed class JobExecutionFailureType : OpenStringEnum<JobExecutionFailureType>
{
    private JobExecutionFailureType(string value) : base(value)
    {
    }

    public static readonly JobExecutionFailureType Failed = new("FAILED");

    public static readonly JobExecutionFailureType Rejected = new("REJECTED");

    public static readonly JobExecutionFailureType TimedOut = new("TIMED_OUT");

    public static readonly JobExecutionFailureType All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onFailed,
        Func<TResult> onRejected,
        Func<TResult> onTimedOut,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Rejected => onRejected(),
            _ when this == TimedOut => onTimedOut(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed, Action onRejected, Action onTimedOut, Action onAll, Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Rejected) onRejected();
        else if (this == TimedOut) onTimedOut();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
