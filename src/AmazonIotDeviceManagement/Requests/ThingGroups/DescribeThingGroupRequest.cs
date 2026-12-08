using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.ThingGroups;

/// <summary>
/// The inputs of the DescribeThingGroup operation.
/// </summary>
public sealed record DescribeThingGroupRequest
{
    /// <summary>
    /// The name of the thing group.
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
}
