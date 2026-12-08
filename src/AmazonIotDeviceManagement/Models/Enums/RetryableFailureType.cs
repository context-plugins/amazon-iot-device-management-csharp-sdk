using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RetryableFailureType>))]
public sealed class RetryableFailureType : OpenStringEnum<RetryableFailureType>
{
    private RetryableFailureType(string value) : base(value)
    {
    }

    public static readonly RetryableFailureType Failed = new("FAILED");

    public static readonly RetryableFailureType TimedOut = new("TIMED_OUT");

    public static readonly RetryableFailureType All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onFailed,
        Func<TResult> onTimedOut,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == TimedOut => onTimedOut(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed, Action onTimedOut, Action onAll, Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == TimedOut) onTimedOut();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
