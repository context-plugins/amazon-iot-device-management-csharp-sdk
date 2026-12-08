using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.CustomMetric;

/// <summary>
/// The inputs of the CreateCustomMetric operation.
/// </summary>
public sealed record CreateCustomMetricRequest
{
    /// <summary>
    /// The name of the custom metric. This will be used in the metric report submitted from the device/thing. The name can't begin with &lt;code&gt;aws:&lt;/code&gt;. You can't change the name after you define it.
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

    public required CustomMetricRequest Body { get; init; }
}
