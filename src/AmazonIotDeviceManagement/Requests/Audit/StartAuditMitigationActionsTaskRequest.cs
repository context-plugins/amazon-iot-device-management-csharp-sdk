using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Audit;

/// <summary>
/// The inputs of the StartAuditMitigationActionsTask operation.
/// </summary>
public sealed record StartAuditMitigationActionsTaskRequest
{
    /// <summary>
    /// A unique identifier for the task. You can use this identifier to check the status of the task or to cancel it.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public required string TaskId { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required AuditMitigationactionsTasksRequest Body { get; init; }
}
