using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Policies;

/// <summary>
/// The inputs of the DeletePolicyVersion operation.
/// </summary>
public sealed record DeletePolicyVersionRequest
{
    /// <summary>
    /// The name of the policy.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[\\w+=,.@-]+")]
    public required string PolicyName { get; init; }

    /// <summary>
    /// The policy version ID.
    /// </summary>
    [RegularExpression("[0-9]+")]
    public required string PolicyVersionId { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
