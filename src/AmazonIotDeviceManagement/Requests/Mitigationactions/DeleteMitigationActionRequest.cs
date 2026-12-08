using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Mitigationactions;

/// <summary>
/// The inputs of the DeleteMitigationAction operation.
/// </summary>
public sealed record DeleteMitigationActionRequest
{
    /// <summary>
    /// The name of the mitigation action that you want to delete.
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
