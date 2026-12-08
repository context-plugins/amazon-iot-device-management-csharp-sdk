using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record CertificateRegisterRequest
{
    /// <summary>
    /// The PEM of a certificate.
    /// </summary>
    [JsonPropertyName("certificatePem")]
    [StringLength(65536, MinimumLength = 1)]
    [RegularExpression("[\\s\\S]*")]
    public required string CertificatePem
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The PEM of a certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("caCertificatePem")]
    [StringLength(65536, MinimumLength = 1)]
    [RegularExpression("[\\s\\S]*")]
    public string? CaCertificatePem { get; init; }

    /// <summary>
    /// The status of the register certificate request. Valid values that you can use include &lt;code&gt;ACTIVE&lt;/code&gt;, &lt;code&gt;INACTIVE&lt;/code&gt;, and &lt;code&gt;REVOKED&lt;/code&gt;.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAwsIoTCertificateApi? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
