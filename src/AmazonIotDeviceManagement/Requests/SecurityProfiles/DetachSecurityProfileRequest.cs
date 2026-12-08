using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.SecurityProfiles;

/// <summary>
/// The inputs of the DetachSecurityProfile operation.
/// </summary>
public sealed record DetachSecurityProfileRequest
{
    /// <summary>
    /// The security profile that is detached.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public required string SecurityProfileName { get; init; }

    /// <summary>
    /// The ARN of the thing group from which the security profile is detached.
    /// </summary>
    public required string SecurityProfileTargetArn { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
