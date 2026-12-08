using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.ThingGroups;

/// <summary>
/// The inputs of the UpdateThingGroup operation.
/// </summary>
public sealed record UpdateThingGroupRequest
{
    /// <summary>
    /// The thing group to update.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public required string ThingGroupName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required ThingGroupsRequestUpdateThingGroup Body { get; init; }
}
