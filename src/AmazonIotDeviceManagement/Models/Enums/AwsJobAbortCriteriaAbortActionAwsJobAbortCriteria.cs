using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The type of job action to take to initiate the job abort.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AwsJobAbortCriteriaAbortActionAwsJobAbortCriteria>))]
public sealed class AwsJobAbortCriteriaAbortActionAwsJobAbortCriteria : OpenStringEnum<AwsJobAbortCriteriaAbortActionAwsJobAbortCriteria>
{
    private AwsJobAbortCriteriaAbortActionAwsJobAbortCriteria(string value) : base(value)
    {
    }

    public static readonly AwsJobAbortCriteriaAbortActionAwsJobAbortCriteria Cancel = new("CANCEL");

    public TResult Match<TResult>(Func<TResult> onCancel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cancel => onCancel(),
            _ => otherwise(Value)
        };

    public void Match(Action onCancel, Action<string> otherwise)
    {
        if (this == Cancel) onCancel();
        else otherwise(Value);
    }
}
