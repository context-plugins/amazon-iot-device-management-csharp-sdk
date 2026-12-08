using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.BillingGroups;

/// <summary>
/// The inputs of the UpdateBillingGroup operation.
/// </summary>
public sealed record UpdateBillingGroupRequest
{
    /// <summary>
    /// The name of the billing group.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public required string BillingGroupName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required BillingGroupsRequestUpdateBillingGroup Body { get; init; }
}
