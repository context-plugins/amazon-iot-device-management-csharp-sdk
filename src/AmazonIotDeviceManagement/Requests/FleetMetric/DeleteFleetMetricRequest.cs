using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.FleetMetric;

/// <summary>
/// The inputs of the DeleteFleetMetric operation.
/// </summary>
public sealed record DeleteFleetMetricRequest
{
    /// <summary>
    /// The name of the fleet metric to delete.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_\\-\\.]+")]
    public required string MetricName { get; init; }

    /// <summary>
    /// The expected version of the fleet metric to delete.
    /// </summary>
    public int? ExpectedVersion { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
