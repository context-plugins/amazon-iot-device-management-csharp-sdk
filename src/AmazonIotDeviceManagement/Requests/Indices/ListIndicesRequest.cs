using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Requests.Indices;

/// <summary>
/// The inputs of the ListIndices operation.
/// </summary>
public sealed record ListIndicesRequest
{
    /// <summary>
    /// The token used to get the next set of results, or &lt;code&gt;null&lt;/code&gt; if there are no additional results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    [Minimum(1)]
    [Maximum(500)]
    public int? MaxResults { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
