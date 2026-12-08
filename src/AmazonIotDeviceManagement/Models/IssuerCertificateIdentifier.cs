using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The certificate issuer indentifier.
/// </summary>
public record IssuerCertificateIdentifier
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuerCertificateSubject")]
    [MaxLength(1000)]
    [RegularExpression("[\\p{Graph}\\x20]*")]
    public string? IssuerCertificateSubject { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuerId")]
    [MaxLength(64)]
    [RegularExpression("(0x)?[a-fA-F0-9]+")]
    public string? IssuerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuerCertificateSerialNumber")]
    [MaxLength(20)]
    [RegularExpression("[a-fA-F0-9:]+")]
    public string? IssuerCertificateSerialNumber { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
