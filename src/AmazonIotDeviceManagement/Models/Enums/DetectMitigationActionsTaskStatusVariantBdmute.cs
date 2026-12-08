using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The status of the task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DetectMitigationActionsTaskStatusVariantBdmute>))]
public sealed class DetectMitigationActionsTaskStatusVariantBdmute : OpenStringEnum<DetectMitigationActionsTaskStatusVariantBdmute>
{
    private DetectMitigationActionsTaskStatusVariantBdmute(string value) : base(value)
    {
    }

    public static readonly DetectMitigationActionsTaskStatusVariantBdmute InProgress = new("IN_PROGRESS");

    public static readonly DetectMitigationActionsTaskStatusVariantBdmute Successful = new("SUCCESSFUL");

    public static readonly DetectMitigationActionsTaskStatusVariantBdmute Failed = new("FAILED");

    public static readonly DetectMitigationActionsTaskStatusVariantBdmute Canceled = new("CANCELED");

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
