using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The status of the job execution (IN_PROGRESS, QUEUED, FAILED, SUCCEEDED, TIMED_OUT, CANCELED, or REJECTED).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobExecutionStatusVariantPxadki>))]
public sealed class JobExecutionStatusVariantPxadki : OpenStringEnum<JobExecutionStatusVariantPxadki>
{
    private JobExecutionStatusVariantPxadki(string value) : base(value)
    {
    }

    public static readonly JobExecutionStatusVariantPxadki Queued = new("QUEUED");

    public static readonly JobExecutionStatusVariantPxadki InProgress = new("IN_PROGRESS");

    public static readonly JobExecutionStatusVariantPxadki Succeeded = new("SUCCEEDED");

    public static readonly JobExecutionStatusVariantPxadki Failed = new("FAILED");

    public static readonly JobExecutionStatusVariantPxadki TimedOut = new("TIMED_OUT");

    public static readonly JobExecutionStatusVariantPxadki Rejected = new("REJECTED");

    public static readonly JobExecutionStatusVariantPxadki Removed = new("REMOVED");

    public static readonly JobExecutionStatusVariantPxadki Canceled = new("CANCELED");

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
