using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DetectMitigationActionsTaskStatus>))]
public sealed class DetectMitigationActionsTaskStatus : OpenStringEnum<DetectMitigationActionsTaskStatus>
{
    private DetectMitigationActionsTaskStatus(string value) : base(value)
    {
    }

    public static readonly DetectMitigationActionsTaskStatus InProgress = new("IN_PROGRESS");

    public static readonly DetectMitigationActionsTaskStatus Successful = new("SUCCESSFUL");

    public static readonly DetectMitigationActionsTaskStatus Failed = new("FAILED");

    public static readonly DetectMitigationActionsTaskStatus Canceled = new("CANCELED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onSuccessful,
        Func<TResult> onFailed,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Successful => onSuccessful(),
            _ when this == Failed => onFailed(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onSuccessful,
        Action onFailed,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Successful) onSuccessful();
        else if (this == Failed) onFailed();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
