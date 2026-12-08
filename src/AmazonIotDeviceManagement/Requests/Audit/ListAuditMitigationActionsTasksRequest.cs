using System;
using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Core.Validation.Attributes;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Requests.Audit;

/// <summary>
/// The inputs of the ListAuditMitigationActionsTasks operation.
/// </summary>
public sealed record ListAuditMitigationActionsTasksRequest
{
    /// <summary>
    /// Specify this filter to limit results to tasks that began on or after a specific date and time.
    /// </summary>
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// Specify this filter to limit results to tasks that were completed or canceled on or before a specific date and time.
    /// </summary>
    public required DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// Specify this filter to limit results to tasks that were applied to results for a specific audit.
    /// </summary>
    [StringLength(40, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9\\-]+")]
    public string? AuditTaskId { get; init; }

    /// <summary>
    /// Specify this filter to limit results to tasks that were applied to a specific audit finding.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? FindingId { get; init; }

    /// <summary>
    /// Specify this filter to limit results to tasks that are in a specific state.
    /// </summary>
    public AuditMitigationActionsTaskStatus? TaskStatus { get; init; }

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
