using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AbortAction>))]
public sealed class AbortAction : OpenStringEnum<AbortAction>
{
    private AbortAction(string value) : base(value)
    {
    }

    public static readonly AbortAction Cancel = new("CANCEL");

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
