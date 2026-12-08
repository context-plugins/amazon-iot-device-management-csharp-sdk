using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// Thing group indexing mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ThingGroupIndexingModeThingGroupIndexingConfiguration>))]
public sealed class ThingGroupIndexingModeThingGroupIndexingConfiguration : OpenStringEnum<ThingGroupIndexingModeThingGroupIndexingConfiguration>
{
    private ThingGroupIndexingModeThingGroupIndexingConfiguration(string value) : base(value)
    {
    }

    public static readonly ThingGroupIndexingModeThingGroupIndexingConfiguration Off = new("OFF");

    public static readonly ThingGroupIndexingModeThingGroupIndexingConfiguration On = new("ON");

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
