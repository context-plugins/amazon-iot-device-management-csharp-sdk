using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record CacertificateRequestRegisterCaCertificate
{
    /// <summary>
    /// The PEM of a certificate.
    /// </summary>
    [JsonPropertyName("caCertificate")]
    [StringLength(65536, MinimumLength = 1)]
    [RegularExpression("[\\s\\S]*")]
    public required string CaCertificate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The PEM of a certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verificationCertificate")]
    [StringLength(65536, MinimumLength = 1)]
    [RegularExpression("[\\s\\S]*")]
    public string? VerificationCertificate { get; init; }

    /// <summary>
    /// The registration configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registrationConfig")]
    public RegistrationConfig? RegistrationConfig { get; init; }

    /// <summary>
    /// &lt;p&gt;Metadata which can be used to manage the CA certificate.&lt;/p&gt; &lt;note&gt; &lt;p&gt;For URI Request parameters use format: ...key1=value1&amp;amp;key2=value2...&lt;/p&gt; &lt;p&gt;For the CLI command-line parameter use format: &amp;amp;&amp;amp;tags "key1=value1&amp;amp;key2=value2..."&lt;/p&gt; &lt;p&gt;For the cli-input-json file use format: "tags": "key1=value1&amp;amp;key2=value2..."&lt;/p&gt; &lt;/note&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Describes the certificate mode in which the Certificate Authority (CA) will be registered. If the &lt;code&gt;verificationCertificate&lt;/code&gt; field is not provided, set &lt;code&gt;certificateMode&lt;/code&gt; to be &lt;code&gt;SNI_ONLY&lt;/code&gt;. If the &lt;code&gt;verificationCertificate&lt;/code&gt; field is provided, set &lt;code&gt;certificateMode&lt;/code&gt; to be &lt;code&gt;DEFAULT&lt;/code&gt;. When &lt;code&gt;certificateMode&lt;/code&gt; is not provided, it defaults to &lt;code&gt;DEFAULT&lt;/code&gt;. All the device certificates that are registered using this CA will be registered in the same certificate mode as the CA. For more information about certificate mode for device certificates, see &lt;a href="https://docs.aws.amazon.com/iot/latest/apireference/API_CertificateDescription.html#iot-Type-CertificateDescription-certificateMode"&gt; certificate mode&lt;/a&gt;.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateMode")]
    public CertificateModeCacertificateRequest? CertificateMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CacertificateRequestRegisterCaCertificate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CaCertificate.ValueEquals(other.CaCertificate)
            && VerificationCertificate.ValueEquals(other.VerificationCertificate)
            && RegistrationConfig.ValueEquals(other.RegistrationConfig)
            && Tags.ValueEquals(other.Tags)
            && CertificateMode.ValueEquals(other.CertificateMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CaCertificate);
        hash.AddValue(VerificationCertificate);
        hash.AddValue(RegistrationConfig);
        hash.AddValue(Tags);
        hash.AddValue(CertificateMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
