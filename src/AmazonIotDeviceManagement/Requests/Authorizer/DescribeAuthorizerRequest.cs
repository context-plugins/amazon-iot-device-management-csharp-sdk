using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Authorizer;

/// <summary>
/// The inputs of the DescribeAuthorizer operation.
/// </summary>
public sealed record DescribeAuthorizerRequest
{
    /// <summary>
    /// The name of the authorizer to describe.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[\\w=,@-]+")]
    public required string AuthorizerName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
