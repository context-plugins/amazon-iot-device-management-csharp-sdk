using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The status of the certificate.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CertificateStatusCertificateDescription>))]
public sealed class CertificateStatusCertificateDescription : OpenStringEnum<CertificateStatusCertificateDescription>
{
    private CertificateStatusCertificateDescription(string value) : base(value)
    {
    }

    public static readonly CertificateStatusCertificateDescription Active = new("ACTIVE");

    public static readonly CertificateStatusCertificateDescription Inactive = new("INACTIVE");

    public static readonly CertificateStatusCertificateDescription Revoked = new("REVOKED");

    public static readonly CertificateStatusCertificateDescription PendingTransfer = new("PENDING_TRANSFER");

    public static readonly CertificateStatusCertificateDescription RegisterInactive = new("REGISTER_INACTIVE");

    public static readonly CertificateStatusCertificateDescription PendingActivation = new("PENDING_ACTIVATION");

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
