using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Jobs;

/// <summary>
/// The inputs of the CreateJob operation.
/// </summary>
public sealed record CreateJobRequest
{
    /// <summary>
    /// A job identifier which must be unique for your Amazon Web Services account. We recommend using a UUID. Alpha-numeric characters, "-" and "_" are valid for use here.
    /// </summary>
    [StringLength(64, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public required string JobId { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required JobsRequest Body { get; init; }
}
