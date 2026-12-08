using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// Describes the certificate mode in which the Certificate Authority (CA) will be registered. If the &lt;code&gt;verificationCertificate&lt;/code&gt; field is not provided, set &lt;code&gt;certificateMode&lt;/code&gt; to be &lt;code&gt;SNI_ONLY&lt;/code&gt;. If the &lt;code&gt;verificationCertificate&lt;/code&gt; field is provided, set &lt;code&gt;certificateMode&lt;/code&gt; to be &lt;code&gt;DEFAULT&lt;/code&gt;. When &lt;code&gt;certificateMode&lt;/code&gt; is not provided, it defaults to &lt;code&gt;DEFAULT&lt;/code&gt;. All the device certificates that are registered using this CA will be registered in the same certificate mode as the CA. For more information about certificate mode for device certificates, see &lt;a href="https://docs.aws.amazon.com/iot/latest/apireference/API_CertificateDescription.html#iot-Type-CertificateDescription-certificateMode"&gt; certificate mode&lt;/a&gt;.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CertificateModeCacertificateRequest>))]
public sealed class CertificateModeCacertificateRequest : OpenStringEnum<CertificateModeCacertificateRequest>
{
    private CertificateModeCacertificateRequest(string value) : base(value)
    {
    }

    public static readonly CertificateModeCacertificateRequest Default = new("DEFAULT");

    public static readonly CertificateModeCacertificateRequest SniOnly = new("SNI_ONLY");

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
