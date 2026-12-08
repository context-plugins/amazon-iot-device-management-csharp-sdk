using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Certificates;

/// <summary>
/// The inputs of the CreateCertificateFromCsr operation.
/// </summary>
public sealed record CreateCertificateFromCsrRequest
{
    /// <summary>
    /// Specifies whether the certificate is active.
    /// </summary>
    public bool? SetAsActive { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required CertificatesRequest Body { get; init; }
}
