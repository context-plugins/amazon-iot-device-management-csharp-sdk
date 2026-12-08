using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Policies;

/// <summary>
/// The inputs of the CreatePolicyVersion operation.
/// </summary>
public sealed record CreatePolicyVersionRequest
{
    /// <summary>
    /// The policy name.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[\\w+=,.@-]+")]
    public required string PolicyName { get; init; }

    /// <summary>
    /// Specifies whether the policy version is set as the default. When this parameter is true, the new policy version becomes the operative version (that is, the version that is in effect for the certificates to which the policy is attached).
    /// </summary>
    public bool? SetAsDefault { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required PoliciesVersionRequest Body { get; init; }
}
