using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.SecurityProfiles;

/// <summary>
/// The inputs of the CreateSecurityProfile operation.
/// </summary>
public sealed record CreateSecurityProfileRequest
{
    /// <summary>
    /// The name you are giving to the security profile.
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

    public required SecurityProfilesRequest Body { get; init; }
}
