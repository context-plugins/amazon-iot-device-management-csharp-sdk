namespace AmazonIotDeviceManagement.Requests.KeysAndCertificate;

/// <summary>
/// The inputs of the CreateKeysAndCertificate operation.
/// </summary>
public sealed record CreateKeysAndCertificateRequest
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
}
