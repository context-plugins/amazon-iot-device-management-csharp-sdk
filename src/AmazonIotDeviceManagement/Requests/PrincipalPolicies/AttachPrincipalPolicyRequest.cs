using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.PrincipalPolicies;

/// <summary>
/// The inputs of the AttachPrincipalPolicy operation.
/// </summary>
public sealed record AttachPrincipalPolicyRequest
{
    /// <summary>
    /// The policy name.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[\\w+=,.@-]+")]
    public required string PolicyName { get; init; }

    /// <summary>
    /// The principal, which can be a certificate ARN (as returned from the CreateCertificate operation) or an Amazon Cognito ID.
    /// </summary>
    public required string XAmznIotPrincipal { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
