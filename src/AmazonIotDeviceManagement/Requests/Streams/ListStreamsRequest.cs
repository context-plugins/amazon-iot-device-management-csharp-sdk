using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Requests.Streams;

/// <summary>
/// The inputs of the ListStreams operation.
/// </summary>
public sealed record ListStreamsRequest
{
    /// <summary>
    /// The maximum number of results to return at a time.
    /// </summary>
    [Minimum(1)]
    [Maximum(250)]
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token used to get the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Set to true to return the list of streams in ascending order.
    /// </summary>
    public bool? IsAscendingOrder { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
