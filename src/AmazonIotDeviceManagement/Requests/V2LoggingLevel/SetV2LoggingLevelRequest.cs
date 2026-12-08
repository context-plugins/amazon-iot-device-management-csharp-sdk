using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.V2LoggingLevel;

/// <summary>
/// The inputs of the SetV2LoggingLevel operation.
/// </summary>
public sealed record SetV2LoggingLevelRequest
{
    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required V2LoggingLevelRequest Body { get; init; }
}
