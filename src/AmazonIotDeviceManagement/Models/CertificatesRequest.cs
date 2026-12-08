using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record CertificatesRequest
{
    /// <summary>
    /// The certificate signing request (CSR).
    /// </summary>
    [JsonPropertyName("certificateSigningRequest")]
    [StringLength(4096, MinimumLength = 1)]
    [RegularExpression("[\\s\\S]*")]
    public required string CertificateSigningRequest
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
