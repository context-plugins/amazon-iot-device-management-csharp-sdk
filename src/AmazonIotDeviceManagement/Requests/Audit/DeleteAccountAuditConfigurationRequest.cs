namespace AmazonIotDeviceManagement.Requests.Audit;

/// <summary>
/// The inputs of the DeleteAccountAuditConfiguration operation.
/// </summary>
public sealed record DeleteAccountAuditConfigurationRequest
{
    /// <summary>
    /// If true, all scheduled audits are deleted.
    /// </summary>
    public bool? DeleteScheduledAudits { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
