using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.CertificateApi;

/// <summary>
/// The inputs of the RegisterCertificateWithoutCa operation.
/// </summary>
public sealed record RegisterCertificateWithoutCaRequest
{
    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required CertificateRegisterNoCaRequest Body { get; init; }
}
