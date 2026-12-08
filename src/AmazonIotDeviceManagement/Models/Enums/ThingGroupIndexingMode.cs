using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ThingGroupIndexingMode>))]
public sealed class ThingGroupIndexingMode : OpenStringEnum<ThingGroupIndexingMode>
{
    private ThingGroupIndexingMode(string value) : base(value)
    {
    }

    public static readonly ThingGroupIndexingMode Off = new("OFF");

    public static readonly ThingGroupIndexingMode On = new("ON");

    public TResult Match<TResult>(Func<TResult> onOff, Func<TResult> onOn, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == On => onOn(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onOn, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == On) onOn();
        else otherwise(Value);
    }
}
