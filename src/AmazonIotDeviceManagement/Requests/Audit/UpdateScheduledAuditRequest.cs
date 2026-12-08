using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Audit;

/// <summary>
/// The inputs of the UpdateScheduledAudit operation.
/// </summary>
public sealed record UpdateScheduledAuditRequest
{
    /// <summary>
    /// The name of the scheduled audit. (Max. 128 chars)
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

    public required AuditScheduledauditsRequestUpdateScheduledAudit Body { get; init; }
}
