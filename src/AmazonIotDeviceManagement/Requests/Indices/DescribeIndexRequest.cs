using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Indices;

/// <summary>
/// The inputs of the DescribeIndex operation.
/// </summary>
public sealed record DescribeIndexRequest
{
    /// <summary>
    /// The index name.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public required string IndexName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
