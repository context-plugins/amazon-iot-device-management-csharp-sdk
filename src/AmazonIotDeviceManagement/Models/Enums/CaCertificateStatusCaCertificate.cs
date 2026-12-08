using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// &lt;p&gt;The status of the CA certificate.&lt;/p&gt; &lt;p&gt;The status value REGISTER_INACTIVE is deprecated and should not be used.&lt;/p&gt;
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CaCertificateStatusCaCertificate>))]
public sealed class CaCertificateStatusCaCertificate : OpenStringEnum<CaCertificateStatusCaCertificate>
{
    private CaCertificateStatusCaCertificate(string value) : base(value)
    {
    }

    public static readonly CaCertificateStatusCaCertificate Active = new("ACTIVE");

    public static readonly CaCertificateStatusCaCertificate Inactive = new("INACTIVE");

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
