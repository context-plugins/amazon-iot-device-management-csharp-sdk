using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.TestAuthorization;

/// <summary>
/// The inputs of the TestAuthorizationInvoke operation.
/// </summary>
public sealed record TestAuthorizationOperationRequest
{
    /// <summary>
    /// The MQTT client ID.
    /// </summary>
    public string? ClientId { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required TestAuthorizationRequest Body { get; init; }
}
