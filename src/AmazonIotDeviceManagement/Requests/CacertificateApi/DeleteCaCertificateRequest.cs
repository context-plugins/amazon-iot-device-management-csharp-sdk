using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.CacertificateApi;

/// <summary>
/// The inputs of the DeleteCaCertificate operation.
/// </summary>
public sealed record DeleteCaCertificateRequest
{
    /// <summary>
    /// The ID of the certificate to delete. (The last part of the certificate ARN contains the certificate ID.)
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
