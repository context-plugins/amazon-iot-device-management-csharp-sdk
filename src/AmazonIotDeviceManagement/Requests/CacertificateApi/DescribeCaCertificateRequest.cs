using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.CacertificateApi;

/// <summary>
/// The inputs of the DescribeCaCertificate operation.
/// </summary>
public sealed record DescribeCaCertificateRequest
{
    /// <summary>
    /// The CA certificate identifier.
    /// </summary>
    [StringLength(64, MinimumLength = 64)]
    [RegularExpression("(0x)?[a-fA-F0-9]+")]
    public required string CaCertificateId { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
