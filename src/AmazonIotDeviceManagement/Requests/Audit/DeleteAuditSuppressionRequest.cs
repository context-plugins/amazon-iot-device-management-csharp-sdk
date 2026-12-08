using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Audit;

/// <summary>
/// The inputs of the DeleteAuditSuppression operation.
/// </summary>
public sealed record DeleteAuditSuppressionRequest
{
    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required AuditSuppressionsDeleteRequest Body { get; init; }
}
