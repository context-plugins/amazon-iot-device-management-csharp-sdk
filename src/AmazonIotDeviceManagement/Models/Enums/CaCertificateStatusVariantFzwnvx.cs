using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The status of a CA certificate.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CaCertificateStatusVariantFzwnvx>))]
public sealed class CaCertificateStatusVariantFzwnvx : OpenStringEnum<CaCertificateStatusVariantFzwnvx>
{
    private CaCertificateStatusVariantFzwnvx(string value) : base(value)
    {
    }

    public static readonly CaCertificateStatusVariantFzwnvx Active = new("ACTIVE");

    public static readonly CaCertificateStatusVariantFzwnvx Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
