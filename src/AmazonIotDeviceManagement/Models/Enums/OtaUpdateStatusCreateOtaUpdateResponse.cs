using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The OTA update status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OtaUpdateStatusCreateOtaUpdateResponse>))]
public sealed class OtaUpdateStatusCreateOtaUpdateResponse : OpenStringEnum<OtaUpdateStatusCreateOtaUpdateResponse>
{
    private OtaUpdateStatusCreateOtaUpdateResponse(string value) : base(value)
    {
    }

    public static readonly OtaUpdateStatusCreateOtaUpdateResponse CreatePending = new("CREATE_PENDING");

    public static readonly OtaUpdateStatusCreateOtaUpdateResponse CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly OtaUpdateStatusCreateOtaUpdateResponse CreateComplete = new("CREATE_COMPLETE");

    public static readonly OtaUpdateStatusCreateOtaUpdateResponse CreateFailed = new("CREATE_FAILED");

    public static readonly OtaUpdateStatusCreateOtaUpdateResponse DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly OtaUpdateStatusCreateOtaUpdateResponse DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreatePending,
        Func<TResult> onCreateInProgress,
        Func<TResult> onCreateComplete,
        Func<TResult> onCreateFailed,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreatePending => onCreatePending(),
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateComplete => onCreateComplete(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreatePending,
        Action onCreateInProgress,
        Action onCreateComplete,
        Action onCreateFailed,
        Action onDeleteInProgress,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == CreatePending) onCreatePending();
        else if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateComplete) onCreateComplete();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
