using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Certificates;

/// <summary>
/// The inputs of the DeleteCertificate operation.
/// </summary>
public sealed record DeleteCertificateRequest
{
    /// <summary>
    /// The ID of the certificate. (The last part of the certificate ARN contains the certificate ID.)
    /// </summary>
    [StringLength(64, MinimumLength = 64)]
    [RegularExpression("(0x)?[a-fA-F0-9]+")]
    public required string CertificateId { get; init; }

    /// <summary>
    /// Forces the deletion of a certificate if it is inactive and is not attached to an IoT thing.
    /// </summary>
    public bool? ForceDelete { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
