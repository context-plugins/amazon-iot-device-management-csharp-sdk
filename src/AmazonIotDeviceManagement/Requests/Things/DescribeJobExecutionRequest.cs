using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Things;

/// <summary>
/// The inputs of the DescribeJobExecution operation.
/// </summary>
public sealed record DescribeJobExecutionRequest
{
    /// <summary>
    /// The unique identifier you assigned to this job when it was created.
    /// </summary>
    [StringLength(64, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public required string JobId { get; init; }

    /// <summary>
    /// The name of the thing on which the job execution is running.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public required string ThingName { get; init; }

    /// <summary>
    /// A string (consisting of the digits "0" through "9" which is used to specify a particular job execution on a particular device.
    /// </summary>
    public int? ExecutionNumber { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
