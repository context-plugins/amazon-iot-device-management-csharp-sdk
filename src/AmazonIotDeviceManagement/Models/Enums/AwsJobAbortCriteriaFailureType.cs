using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AwsJobAbortCriteriaFailureType>))]
public sealed class AwsJobAbortCriteriaFailureType : OpenStringEnum<AwsJobAbortCriteriaFailureType>
{
    private AwsJobAbortCriteriaFailureType(string value) : base(value)
    {
    }

    public static readonly AwsJobAbortCriteriaFailureType Failed = new("FAILED");

    public static readonly AwsJobAbortCriteriaFailureType Rejected = new("REJECTED");

    public static readonly AwsJobAbortCriteriaFailureType TimedOut = new("TIMED_OUT");

    public static readonly AwsJobAbortCriteriaFailureType All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onFailed,
        Func<TResult> onRejected,
        Func<TResult> onTimedOut,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Rejected => onRejected(),
            _ when this == TimedOut => onTimedOut(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed, Action onRejected, Action onTimedOut, Action onAll, Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Rejected) onRejected();
        else if (this == TimedOut) onTimedOut();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
