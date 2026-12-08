using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AutoRegistrationStatus>))]
public sealed class AutoRegistrationStatus : OpenStringEnum<AutoRegistrationStatus>
{
    private AutoRegistrationStatus(string value) : base(value)
    {
    }

    public static readonly AutoRegistrationStatus Enable = new("ENABLE");

    public static readonly AutoRegistrationStatus Disable = new("DISABLE");

    public TResult Match<TResult>(Func<TResult> onEnable, Func<TResult> onDisable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enable => onEnable(),
            _ when this == Disable => onDisable(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnable, Action onDisable, Action<string> otherwise)
    {
        if (this == Enable) onEnable();
        else if (this == Disable) onDisable();
        else otherwise(Value);
    }
}
