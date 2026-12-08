using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.V2LoggingOptions;

/// <summary>
/// The inputs of the SetV2LoggingOptions operation.
/// </summary>
public sealed record SetV2LoggingOptionsRequest
{
    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required V2LoggingOptionsRequest Body { get; init; }
}
