using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.ThingRegistrationTasks;

/// <summary>
/// The inputs of the StopThingRegistrationTask operation.
/// </summary>
public sealed record StopThingRegistrationTaskRequest
{
    /// <summary>
    /// The bulk thing provisioning task ID.
    /// </summary>
    [MaxLength(40)]
    public required string TaskId { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
