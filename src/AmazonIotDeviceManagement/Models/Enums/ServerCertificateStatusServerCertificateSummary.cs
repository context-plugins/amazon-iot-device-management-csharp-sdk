using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The status of the server certificate.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServerCertificateStatusServerCertificateSummary>))]
public sealed class ServerCertificateStatusServerCertificateSummary : OpenStringEnum<ServerCertificateStatusServerCertificateSummary>
{
    private ServerCertificateStatusServerCertificateSummary(string value) : base(value)
    {
    }

    public static readonly ServerCertificateStatusServerCertificateSummary Invalid = new("INVALID");

    public static readonly ServerCertificateStatusServerCertificateSummary Valid = new("VALID");

    public TResult Match<TResult>(Func<TResult> onInvalid, Func<TResult> onValid, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Invalid => onInvalid(),
            _ when this == Valid => onValid(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalid, Action onValid, Action<string> otherwise)
    {
        if (this == Invalid) onInvalid();
        else if (this == Valid) onValid();
        else otherwise(Value);
    }
}
