using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Audit;

/// <summary>
/// The inputs of the DescribeScheduledAudit operation.
/// </summary>
public sealed record DescribeScheduledAuditRequest
{
    /// <summary>
    /// The name of the scheduled audit whose information you want to get.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public required string ScheduledAuditName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
