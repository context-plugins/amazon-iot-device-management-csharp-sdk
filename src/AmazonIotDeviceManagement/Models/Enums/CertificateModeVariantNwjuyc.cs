using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// &lt;p&gt;The mode of the CA. &lt;/p&gt; &lt;p&gt;All the device certificates that are registered using this CA will be registered in the same mode as the CA. For more information about certificate mode for device certificates, see &lt;a href="https://docs.aws.amazon.com/iot/latest/apireference/API_CertificateDescription.html#iot-Type-CertificateDescription-certificateMode"&gt;certificate mode&lt;/a&gt;.&lt;/p&gt;
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CertificateModeVariantNwjuyc>))]
public sealed class CertificateModeVariantNwjuyc : OpenStringEnum<CertificateModeVariantNwjuyc>
{
    private CertificateModeVariantNwjuyc(string value) : base(value)
    {
    }

    public static readonly CertificateModeVariantNwjuyc Default = new("DEFAULT");

    public static readonly CertificateModeVariantNwjuyc SniOnly = new("SNI_ONLY");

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
