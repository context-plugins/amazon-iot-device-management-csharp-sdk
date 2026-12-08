using System;
using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Requests.Detect;

/// <summary>
/// The inputs of the ListDetectMitigationActionsTasks operation.
/// </summary>
public sealed record ListDetectMitigationActionsTasksRequest
{
    /// <summary>
    /// A filter to limit results to those found after the specified time. You must specify either the startTime and endTime or the taskId, but not both.
    /// </summary>
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// The end of the time period for which ML Detect mitigation actions tasks are returned.
    /// </summary>
    public required DateTimeOffset EndTime { get; init; }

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
