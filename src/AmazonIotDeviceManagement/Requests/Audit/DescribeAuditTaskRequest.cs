using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Audit;

/// <summary>
/// The inputs of the DescribeAuditTask operation.
/// </summary>
public sealed record DescribeAuditTaskRequest
{
    /// <summary>
    /// The ID of the audit whose information you want to get.
    /// </summary>
    [StringLength(40, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9\\-]+")]
    public required string TaskId { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
