using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.DefaultAuthorizer;

/// <summary>
/// The inputs of the SetDefaultAuthorizer operation.
/// </summary>
public sealed record SetDefaultAuthorizerRequest
{
    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required DefaultAuthorizerRequest Body { get; init; }
}
