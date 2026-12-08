using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The output of the CreateKeysAndCertificate operation.
/// </summary>
public record CreateKeysAndCertificateResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateArn")]
    public string? CertificateArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateId")]
    [StringLength(64, MinimumLength = 64)]
    [RegularExpression("(0x)?[a-fA-F0-9]+")]
    public string? CertificateId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificatePem")]
    [StringLength(65536, MinimumLength = 1)]
    [RegularExpression("[\\s\\S]*")]
    public string? CertificatePem { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("keyPair")]
    public KeyPairCreateKeysAndCertificateResponse? KeyPair { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
