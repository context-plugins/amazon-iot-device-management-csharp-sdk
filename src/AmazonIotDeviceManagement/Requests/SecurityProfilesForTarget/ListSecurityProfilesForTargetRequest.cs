using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Requests.SecurityProfilesForTarget;

/// <summary>
/// The inputs of the ListSecurityProfilesForTarget operation.
/// </summary>
public sealed record ListSecurityProfilesForTargetRequest
{
    /// <summary>
    /// The ARN of the target (thing group) whose attached security profiles you want to get.
    /// </summary>
    public required string SecurityProfileTargetArn { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    [Minimum(1)]
    [Maximum(250)]
    public int? MaxResults { get; init; }

    /// <summary>
    /// If true, return child groups too.
    /// </summary>
    public bool? Recursive { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
