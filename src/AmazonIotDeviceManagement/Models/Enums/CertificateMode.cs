using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CertificateMode>))]
public sealed class CertificateMode : OpenStringEnum<CertificateMode>
{
    private CertificateMode(string value) : base(value)
    {
    }

    public static readonly CertificateMode Default = new("DEFAULT");

    public static readonly CertificateMode SniOnly = new("SNI_ONLY");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<TResult> onSniOnly, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == SniOnly => onSniOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onSniOnly, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == SniOnly) onSniOnly();
        else otherwise(Value);
    }
}
