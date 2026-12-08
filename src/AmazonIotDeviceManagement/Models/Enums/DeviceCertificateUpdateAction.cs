using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DeviceCertificateUpdateAction>))]
public sealed class DeviceCertificateUpdateAction : OpenStringEnum<DeviceCertificateUpdateAction>
{
    private DeviceCertificateUpdateAction(string value) : base(value)
    {
    }

    public static readonly DeviceCertificateUpdateAction Deactivate = new("DEACTIVATE");

    public TResult Match<TResult>(Func<TResult> onDeactivate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Deactivate => onDeactivate(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeactivate, Action<string> otherwise)
    {
        if (this == Deactivate) onDeactivate();
        else otherwise(Value);
    }
}
