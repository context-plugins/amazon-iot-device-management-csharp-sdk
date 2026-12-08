using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AwsJobAbortCriteriaAbortAction>))]
public sealed class AwsJobAbortCriteriaAbortAction : OpenStringEnum<AwsJobAbortCriteriaAbortAction>
{
    private AwsJobAbortCriteriaAbortAction(string value) : base(value)
    {
    }

    public static readonly AwsJobAbortCriteriaAbortAction Cancel = new("CANCEL");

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
