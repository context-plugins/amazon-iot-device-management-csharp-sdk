using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The data type of the field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FieldTypeField>))]
public sealed class FieldTypeField : OpenStringEnum<FieldTypeField>
{
    private FieldTypeField(string value) : base(value)
    {
    }

    public static readonly FieldTypeField Number = new("Number");

    public static readonly FieldTypeField String = new("String");

    public static readonly FieldTypeField Boolean = new("Boolean");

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
