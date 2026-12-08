using System;
using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Requests.Detect;

/// <summary>
/// The inputs of the ListDetectMitigationActionsExecutions operation.
/// </summary>
public sealed record ListDetectMitigationActionsExecutionsRequest
{
    /// <summary>
    /// The unique identifier of the task.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? TaskId { get; init; }

    /// <summary>
    /// The unique identifier of the violation.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9\\-]+")]
    public string? ViolationId { get; init; }

    /// <summary>
    /// The name of the thing whose mitigation actions are listed.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    public string? ThingName { get; init; }

    /// <summary>
    /// A filter to limit results to those found after the specified time. You must specify either the startTime and endTime or the taskId, but not both.
    /// </summary>
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The end of the time period for which ML Detect mitigation actions executions are returned.
    /// </summary>
    public DateTimeOffset? EndTime { get; init; }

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
