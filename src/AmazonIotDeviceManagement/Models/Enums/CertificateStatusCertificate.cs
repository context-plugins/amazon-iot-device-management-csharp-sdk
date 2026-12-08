using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// &lt;p&gt;The status of the certificate.&lt;/p&gt; &lt;p&gt;The status value REGISTER_INACTIVE is deprecated and should not be used.&lt;/p&gt;
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CertificateStatusCertificate>))]
public sealed class CertificateStatusCertificate : OpenStringEnum<CertificateStatusCertificate>
{
    private CertificateStatusCertificate(string value) : base(value)
    {
    }

    public static readonly CertificateStatusCertificate Active = new("ACTIVE");

    public static readonly CertificateStatusCertificate Inactive = new("INACTIVE");

    public static readonly CertificateStatusCertificate Revoked = new("REVOKED");

    public static readonly CertificateStatusCertificate PendingTransfer = new("PENDING_TRANSFER");

    public static readonly CertificateStatusCertificate RegisterInactive = new("REGISTER_INACTIVE");

    public static readonly CertificateStatusCertificate PendingActivation = new("PENDING_ACTIVATION");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onRevoked,
        Func<TResult> onPendingTransfer,
        Func<TResult> onRegisterInactive,
        Func<TResult> onPendingActivation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == Revoked => onRevoked(),
            _ when this == PendingTransfer => onPendingTransfer(),
            _ when this == RegisterInactive => onRegisterInactive(),
            _ when this == PendingActivation => onPendingActivation(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onInactive,
        Action onRevoked,
        Action onPendingTransfer,
        Action onRegisterInactive,
        Action onPendingActivation,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == Revoked) onRevoked();
        else if (this == PendingTransfer) onPendingTransfer();
        else if (this == RegisterInactive) onRegisterInactive();
        else if (this == PendingActivation) onPendingActivation();
        else otherwise(Value);
    }
}
