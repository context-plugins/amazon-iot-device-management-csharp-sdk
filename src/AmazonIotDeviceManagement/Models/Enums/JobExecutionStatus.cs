using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<JobExecutionStatus>))]
public sealed class JobExecutionStatus : OpenStringEnum<JobExecutionStatus>
{
    private JobExecutionStatus(string value) : base(value)
    {
    }

    public static readonly JobExecutionStatus Queued = new("QUEUED");

    public static readonly JobExecutionStatus InProgress = new("IN_PROGRESS");

    public static readonly JobExecutionStatus Succeeded = new("SUCCEEDED");

    public static readonly JobExecutionStatus Failed = new("FAILED");

    public static readonly JobExecutionStatus TimedOut = new("TIMED_OUT");

    public static readonly JobExecutionStatus Rejected = new("REJECTED");

    public static readonly JobExecutionStatus Removed = new("REMOVED");

    public static readonly JobExecutionStatus Canceled = new("CANCELED");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onInProgress,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onTimedOut,
        Func<TResult> onRejected,
        Func<TResult> onRemoved,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == InProgress => onInProgress(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == TimedOut => onTimedOut(),
            _ when this == Rejected => onRejected(),
            _ when this == Removed => onRemoved(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued,
        Action onInProgress,
        Action onSucceeded,
        Action onFailed,
        Action onTimedOut,
        Action onRejected,
        Action onRemoved,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == InProgress) onInProgress();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == TimedOut) onTimedOut();
        else if (this == Rejected) onRejected();
        else if (this == Removed) onRemoved();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
