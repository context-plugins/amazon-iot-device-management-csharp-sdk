using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Audit;

/// <summary>
/// The inputs of the DescribeAuditFinding operation.
/// </summary>
public sealed record DescribeAuditFindingRequest
{
    /// <summary>
    /// A unique identifier for a single audit finding. You can use this identifier to apply mitigation actions to the finding.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public required string FindingId { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
