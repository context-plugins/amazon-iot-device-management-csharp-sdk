using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.RoleAliases;

/// <summary>
/// The inputs of the CreateRoleAlias operation.
/// </summary>
public sealed record CreateRoleAliasRequest
{
    /// <summary>
    /// The role alias that points to a role ARN. This allows you to change the role without having to update the device.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[\\w=,@-]+")]
    public required string RoleAlias { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required RoleAliasesRequest Body { get; init; }
}
