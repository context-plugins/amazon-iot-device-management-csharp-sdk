using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.DynamicThingGroups;

/// <summary>
/// The inputs of the UpdateDynamicThingGroup operation.
/// </summary>
public sealed record UpdateDynamicThingGroupRequest
{
    /// <summary>
    /// The name of the dynamic thing group to update.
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

    public required DynamicThingGroupsRequestUpdateDynamicThingGroup Body { get; init; }
}
