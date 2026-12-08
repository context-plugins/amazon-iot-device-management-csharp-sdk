using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.OtaUpdates;

/// <summary>
/// The inputs of the GetOtaUpdate operation.
/// </summary>
public sealed record GetOtaUpdateRequest
{
    /// <summary>
    /// The OTA update ID.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public required string OtaUpdateId { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
