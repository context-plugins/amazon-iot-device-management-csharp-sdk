using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Policies;

/// <summary>
/// The inputs of the DeletePolicy operation.
/// </summary>
public sealed record DeletePolicyRequest
{
    /// <summary>
    /// The name of the policy to delete.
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
}
