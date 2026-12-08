using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AuditMitigationActionsExecutionStatus>))]
public sealed class AuditMitigationActionsExecutionStatus : OpenStringEnum<AuditMitigationActionsExecutionStatus>
{
    private AuditMitigationActionsExecutionStatus(string value) : base(value)
    {
    }

    public static readonly AuditMitigationActionsExecutionStatus InProgress = new("IN_PROGRESS");

    public static readonly AuditMitigationActionsExecutionStatus Completed = new("COMPLETED");

    public static readonly AuditMitigationActionsExecutionStatus Failed = new("FAILED");

    public static readonly AuditMitigationActionsExecutionStatus Canceled = new("CANCELED");

    public static readonly AuditMitigationActionsExecutionStatus Skipped = new("SKIPPED");

    public static readonly AuditMitigationActionsExecutionStatus Pending = new("PENDING");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onCanceled,
        Func<TResult> onSkipped,
        Func<TResult> onPending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Canceled => onCanceled(),
            _ when this == Skipped => onSkipped(),
            _ when this == Pending => onPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action onCanceled,
        Action onSkipped,
        Action onPending,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Canceled) onCanceled();
        else if (this == Skipped) onSkipped();
        else if (this == Pending) onPending();
        else otherwise(Value);
    }
}
