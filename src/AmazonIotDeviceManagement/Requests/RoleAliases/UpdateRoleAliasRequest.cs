using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.RoleAliases;

/// <summary>
/// The inputs of the UpdateRoleAlias operation.
/// </summary>
public sealed record UpdateRoleAliasRequest
{
    /// <summary>
    /// The role alias to update.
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

    public required RoleAliasesRequestUpdateRoleAlias Body { get; init; }
}
