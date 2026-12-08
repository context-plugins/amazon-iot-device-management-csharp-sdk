using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.SecurityProfiles;

/// <summary>
/// The inputs of the DescribeSecurityProfile operation.
/// </summary>
public sealed record DescribeSecurityProfileRequest
{
    /// <summary>
    /// The name of the security profile whose information you want to get.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public required string SecurityProfileName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
