using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FieldType>))]
public sealed class FieldType : OpenStringEnum<FieldType>
{
    private FieldType(string value) : base(value)
    {
    }

    public static readonly FieldType Number = new("Number");

    public static readonly FieldType String = new("String");

    public static readonly FieldType Boolean = new("Boolean");

    public TResult Match<TResult>(Func<TResult> onNumber,
        Func<TResult> onString,
        Func<TResult> onBoolean,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Number => onNumber(),
            _ when this == String => onString(),
            _ when this == Boolean => onBoolean(),
            _ => otherwise(Value)
        };

    public void Match(Action onNumber, Action onString, Action onBoolean, Action<string> otherwise)
    {
        if (this == Number) onNumber();
        else if (this == String) onString();
        else if (this == Boolean) onBoolean();
        else otherwise(Value);
    }
}
