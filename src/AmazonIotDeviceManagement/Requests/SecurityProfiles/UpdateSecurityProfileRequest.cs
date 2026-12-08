using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.SecurityProfiles;

/// <summary>
/// The inputs of the UpdateSecurityProfile operation.
/// </summary>
public sealed record UpdateSecurityProfileRequest
{
    /// <summary>
    /// The name of the security profile you want to update.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public required string SecurityProfileName { get; init; }

    /// <summary>
    /// The expected version of the security profile. A new version is generated whenever the security profile is updated. If you specify a value that is different from the actual version, a &lt;code&gt;VersionConflictException&lt;/code&gt; is thrown.
    /// </summary>
    public int? ExpectedVersion { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required SecurityProfilesRequestUpdateSecurityProfile Body { get; init; }
}
