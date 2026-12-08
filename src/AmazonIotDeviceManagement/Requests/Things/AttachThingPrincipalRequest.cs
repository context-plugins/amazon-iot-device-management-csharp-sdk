using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Things;

/// <summary>
/// The inputs of the AttachThingPrincipal operation.
/// </summary>
public sealed record AttachThingPrincipalRequest
{
    /// <summary>
    /// The name of the thing.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public required string ThingName { get; init; }

    /// <summary>
    /// The principal, which can be a certificate ARN (as returned from the CreateCertificate operation) or an Amazon Cognito ID.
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
