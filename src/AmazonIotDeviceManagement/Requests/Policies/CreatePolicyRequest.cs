using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Policies;

/// <summary>
/// The inputs of the CreatePolicy operation.
/// </summary>
public sealed record CreatePolicyRequest
{
    /// <summary>
    /// The policy name.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[\\w+=,.@-]+")]
    public required string PolicyName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required PoliciesRequest Body { get; init; }
}
