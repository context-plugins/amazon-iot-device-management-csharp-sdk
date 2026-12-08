using System;
using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Core.Validation.Attributes;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Requests.MetricValues;

/// <summary>
/// The inputs of the ListMetricValues operation.
/// </summary>
public sealed record ListMetricValuesRequest
{
    /// <summary>
    /// The name of the thing for which security profile metric values are returned.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    public required string ThingName { get; init; }

    /// <summary>
    /// The name of the security profile metric for which values are returned.
    /// </summary>
    public required string MetricName { get; init; }

    /// <summary>
    /// The start of the time period for which metric values are returned.
    /// </summary>
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// The end of the time period for which metric values are returned.
    /// </summary>
    public required DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// The dimension name.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public string? DimensionName { get; init; }

    /// <summary>
    /// The dimension value operator.
    /// </summary>
    public DimensionValueOperator? DimensionValueOperator { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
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
