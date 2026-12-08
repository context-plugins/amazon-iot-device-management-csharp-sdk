using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The action that you want to apply to the CA certificate. The only supported value is &lt;code&gt;DEACTIVATE&lt;/code&gt;.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CaCertificateUpdateActionUpdateCaCertificateParams>))]
public sealed class CaCertificateUpdateActionUpdateCaCertificateParams : OpenStringEnum<CaCertificateUpdateActionUpdateCaCertificateParams>
{
    private CaCertificateUpdateActionUpdateCaCertificateParams(string value) : base(value)
    {
    }

    public static readonly CaCertificateUpdateActionUpdateCaCertificateParams Deactivate = new("DEACTIVATE");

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
