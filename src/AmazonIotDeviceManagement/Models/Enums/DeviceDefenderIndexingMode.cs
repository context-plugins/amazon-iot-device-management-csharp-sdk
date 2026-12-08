using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DeviceDefenderIndexingMode>))]
public sealed class DeviceDefenderIndexingMode : OpenStringEnum<DeviceDefenderIndexingMode>
{
    private DeviceDefenderIndexingMode(string value) : base(value)
    {
    }

    public static readonly DeviceDefenderIndexingMode Off = new("OFF");

    public static readonly DeviceDefenderIndexingMode Violations = new("VIOLATIONS");

    public TResult Match<TResult>(Func<TResult> onOff, Func<TResult> onViolations, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Violations => onViolations(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onViolations, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Violations) onViolations();
        else otherwise(Value);
    }
}
