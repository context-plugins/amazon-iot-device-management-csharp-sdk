using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// Whether the CA certificate configured for auto registration of device certificates. Valid values are "ENABLE" and "DISABLE"
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoRegistrationStatusVariantIobaia>))]
public sealed class AutoRegistrationStatusVariantIobaia : OpenStringEnum<AutoRegistrationStatusVariantIobaia>
{
    private AutoRegistrationStatusVariantIobaia(string value) : base(value)
    {
    }

    public static readonly AutoRegistrationStatusVariantIobaia Enable = new("ENABLE");

    public static readonly AutoRegistrationStatusVariantIobaia Disable = new("DISABLE");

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
