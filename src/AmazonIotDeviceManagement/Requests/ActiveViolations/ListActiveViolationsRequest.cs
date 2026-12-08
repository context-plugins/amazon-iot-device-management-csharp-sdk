using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Core.Validation.Attributes;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Requests.ActiveViolations;

/// <summary>
/// The inputs of the ListActiveViolations operation.
/// </summary>
public sealed record ListActiveViolationsRequest
{
    /// <summary>
    /// The name of the thing whose active violations are listed.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    public string? ThingName { get; init; }

    /// <summary>
    /// The name of the Device Defender security profile for which violations are listed.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public string? SecurityProfileName { get; init; }

    /// <summary>
    /// The criteria for a behavior.
    /// </summary>
    public BehaviorCriteriaType? BehaviorCriteriaType { get; init; }

    /// <summary>
    /// A list of all suppressed alerts.
    /// </summary>
    public bool? ListSuppressedAlerts { get; init; }

    /// <summary>
    /// The verification state of the violation (detect alarm).
    /// </summary>
    public VerificationState? VerificationState { get; init; }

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

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
