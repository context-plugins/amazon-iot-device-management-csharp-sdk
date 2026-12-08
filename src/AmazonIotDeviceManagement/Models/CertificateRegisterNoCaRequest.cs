using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record CertificateRegisterNoCaRequest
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
    /// The status of the register certificate request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusCertificateRegisterNoCaRequest? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
