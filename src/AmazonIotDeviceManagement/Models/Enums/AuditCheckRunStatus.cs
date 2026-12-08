using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AuditCheckRunStatus>))]
public sealed class AuditCheckRunStatus : OpenStringEnum<AuditCheckRunStatus>
{
    private AuditCheckRunStatus(string value) : base(value)
    {
    }

    public static readonly AuditCheckRunStatus InProgress = new("IN_PROGRESS");

    public static readonly AuditCheckRunStatus WaitingForDataCollection = new("WAITING_FOR_DATA_COLLECTION");

    public static readonly AuditCheckRunStatus Canceled = new("CANCELED");

    public static readonly AuditCheckRunStatus CompletedCompliant = new("COMPLETED_COMPLIANT");

    public static readonly AuditCheckRunStatus CompletedNonCompliant = new("COMPLETED_NON_COMPLIANT");

    public static readonly AuditCheckRunStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onWaitingForDataCollection,
        Func<TResult> onCanceled,
        Func<TResult> onCompletedCompliant,
        Func<TResult> onCompletedNonCompliant,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == WaitingForDataCollection => onWaitingForDataCollection(),
            _ when this == Canceled => onCanceled(),
            _ when this == CompletedCompliant => onCompletedCompliant(),
            _ when this == CompletedNonCompliant => onCompletedNonCompliant(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onWaitingForDataCollection,
        Action onCanceled,
        Action onCompletedCompliant,
        Action onCompletedNonCompliant,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == WaitingForDataCollection) onWaitingForDataCollection();
        else if (this == Canceled) onCanceled();
        else if (this == CompletedCompliant) onCompletedCompliant();
        else if (this == CompletedNonCompliant) onCompletedNonCompliant();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
