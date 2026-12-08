using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The current status of the task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuditMitigationActionsTaskStatusDescribeAuditMitigationActionsTaskResponse>))]
public sealed class AuditMitigationActionsTaskStatusDescribeAuditMitigationActionsTaskResponse : OpenStringEnum<AuditMitigationActionsTaskStatusDescribeAuditMitigationActionsTaskResponse>
{
    private AuditMitigationActionsTaskStatusDescribeAuditMitigationActionsTaskResponse(string value) : base(value)
    {
    }

    public static readonly AuditMitigationActionsTaskStatusDescribeAuditMitigationActionsTaskResponse InProgress = new(
        "IN_PROGRESS");

    public static readonly AuditMitigationActionsTaskStatusDescribeAuditMitigationActionsTaskResponse Completed = new(
        "COMPLETED");

    public static readonly AuditMitigationActionsTaskStatusDescribeAuditMitigationActionsTaskResponse Failed = new(
        "FAILED");

    public static readonly AuditMitigationActionsTaskStatusDescribeAuditMitigationActionsTaskResponse Canceled = new(
        "CANCELED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
