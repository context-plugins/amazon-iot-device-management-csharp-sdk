using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Things;

/// <summary>
/// The inputs of the DetachThingPrincipal operation.
/// </summary>
public sealed record DetachThingPrincipalRequest
{
    /// <summary>
    /// The name of the thing.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public required string ThingName { get; init; }

    /// <summary>
    /// If the principal is a certificate, this value must be ARN of the certificate. If the principal is an Amazon Cognito identity, this value must be the ID of the Amazon Cognito identity.
    /// </summary>
    public required string XAmznPrincipal { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
