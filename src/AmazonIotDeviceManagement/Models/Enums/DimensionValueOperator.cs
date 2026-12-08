using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DimensionValueOperator>))]
public sealed class DimensionValueOperator : OpenStringEnum<DimensionValueOperator>
{
    private DimensionValueOperator(string value) : base(value)
    {
    }

    public static readonly DimensionValueOperator In = new("IN");

    public static readonly DimensionValueOperator NotIn = new("NOT_IN");

    public TResult Match<TResult>(Func<TResult> onIn, Func<TResult> onNotIn, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == In => onIn(),
            _ when this == NotIn => onNotIn(),
            _ => otherwise(Value)
        };

    public void Match(Action onIn, Action onNotIn, Action<string> otherwise)
    {
        if (this == In) onIn();
        else if (this == NotIn) onNotIn();
        else otherwise(Value);
    }
}
