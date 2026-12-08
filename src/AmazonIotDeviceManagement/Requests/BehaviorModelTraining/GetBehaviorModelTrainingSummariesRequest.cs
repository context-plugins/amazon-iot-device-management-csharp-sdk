using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Requests.BehaviorModelTraining;

/// <summary>
/// The inputs of the GetBehaviorModelTrainingSummaries operation.
/// </summary>
public sealed record GetBehaviorModelTrainingSummariesRequest
{
    /// <summary>
    /// The name of the security profile.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public string? SecurityProfileName { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time. The default is 10.
    /// </summary>
    [Minimum(1)]
    [Maximum(10)]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
