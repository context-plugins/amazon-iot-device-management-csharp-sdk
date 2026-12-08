using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.ThingGroups;

/// <summary>
/// The inputs of the UpdateThingGroupsForThing operation.
/// </summary>
public sealed record UpdateThingGroupsForThingRequest
{
    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required ThingGroupsUpdateThingGroupsForThingRequest Body { get; init; }
}
