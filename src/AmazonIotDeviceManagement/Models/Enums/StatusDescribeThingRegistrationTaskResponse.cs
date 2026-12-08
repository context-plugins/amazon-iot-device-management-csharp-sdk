using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The status of the bulk thing provisioning task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDescribeThingRegistrationTaskResponse>))]
public sealed class StatusDescribeThingRegistrationTaskResponse : OpenStringEnum<StatusDescribeThingRegistrationTaskResponse>
{
    private StatusDescribeThingRegistrationTaskResponse(string value) : base(value)
    {
    }

    public static readonly StatusDescribeThingRegistrationTaskResponse InProgress = new("InProgress");

    public static readonly StatusDescribeThingRegistrationTaskResponse Completed = new("Completed");

    public static readonly StatusDescribeThingRegistrationTaskResponse Failed = new("Failed");

    public static readonly StatusDescribeThingRegistrationTaskResponse Cancelled = new("Cancelled");

    public static readonly StatusDescribeThingRegistrationTaskResponse Cancelling = new("Cancelling");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<TResult> onCancelling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Cancelling => onCancelling(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action onCancelled,
        Action onCancelling,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else if (this == Cancelling) onCancelling();
        else otherwise(Value);
    }
}
