using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Core.Validation.Attributes;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Requests.Audit;

/// <summary>
/// The inputs of the ListAuditMitigationActionsExecutions operation.
/// </summary>
public sealed record ListAuditMitigationActionsExecutionsRequest
{
    /// <summary>
    /// Specify this filter to limit results to actions for a specific audit mitigation actions task.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public required string TaskId { get; init; }

    /// <summary>
    /// Specify this filter to limit results to those that were applied to a specific audit finding.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public required string FindingId { get; init; }

    /// <summary>
    /// Specify this filter to limit results to those with a specific status.
    /// </summary>
    public AuditMitigationActionsExecutionStatus? ActionStatus { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time. The default is 25.
    /// </summary>
    [Minimum(1)]
    [Maximum(250)]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
