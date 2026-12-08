using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Authorizer;

/// <summary>
/// The inputs of the TestInvokeAuthorizer operation.
/// </summary>
public sealed record TestInvokeAuthorizerRequest
{
    /// <summary>
    /// The custom authorizer name.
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

    public required AuthorizerTestRequest Body { get; init; }
}
