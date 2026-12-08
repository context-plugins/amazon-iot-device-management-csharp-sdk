using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.RoleAliases;

/// <summary>
/// The inputs of the DescribeRoleAlias operation.
/// </summary>
public sealed record DescribeRoleAliasRequest
{
    /// <summary>
    /// The role alias to describe.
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
}
