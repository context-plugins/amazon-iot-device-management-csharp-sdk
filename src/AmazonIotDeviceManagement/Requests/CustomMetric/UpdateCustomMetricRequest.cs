using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.CustomMetric;

/// <summary>
/// The inputs of the UpdateCustomMetric operation.
/// </summary>
public sealed record UpdateCustomMetricRequest
{
    /// <summary>
    /// The name of the custom metric. Cannot be updated.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public required string MetricName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required CustomMetricRequestUpdateCustomMetric Body { get; init; }
}
