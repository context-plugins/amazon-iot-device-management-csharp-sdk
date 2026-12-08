using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Mitigationactions;

/// <summary>
/// The inputs of the DescribeMitigationAction operation.
/// </summary>
public sealed record DescribeMitigationActionRequest
{
    /// <summary>
    /// The friendly name that uniquely identifies the mitigation action.
    /// </summary>
    [MaxLength(128)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public required string ActionName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
