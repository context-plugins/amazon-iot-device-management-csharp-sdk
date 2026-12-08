using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Requests.PolicyTargets;

/// <summary>
/// The inputs of the ListTargetsForPolicy operation.
/// </summary>
public sealed record ListTargetsForPolicyRequest
{
    /// <summary>
    /// The policy name.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[\\w+=,.@-]+")]
    public required string PolicyName { get; init; }

    /// <summary>
    /// A marker used to get the next set of results.
    /// </summary>
    [MaxLength(1024)]
    [RegularExpression("[A-Za-z0-9+/]+={0,2}")]
    public string? Marker { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    [Minimum(1)]
    [Maximum(250)]
    public int? PageSize { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
