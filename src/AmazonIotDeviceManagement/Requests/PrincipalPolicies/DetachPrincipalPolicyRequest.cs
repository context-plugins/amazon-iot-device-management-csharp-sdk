using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.PrincipalPolicies;

/// <summary>
/// The inputs of the DetachPrincipalPolicy operation.
/// </summary>
public sealed record DetachPrincipalPolicyRequest
{
    /// <summary>
    /// The name of the policy to detach.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[\\w+=,.@-]+")]
    public required string PolicyName { get; init; }

    /// <summary>
    /// &lt;p&gt;The principal.&lt;/p&gt; &lt;p&gt;Valid principals are CertificateArn (arn:aws:iot:&lt;i&gt;region&lt;/i&gt;:&lt;i&gt;accountId&lt;/i&gt;:cert/&lt;i&gt;certificateId&lt;/i&gt;), thingGroupArn (arn:aws:iot:&lt;i&gt;region&lt;/i&gt;:&lt;i&gt;accountId&lt;/i&gt;:thinggroup/&lt;i&gt;groupName&lt;/i&gt;) and CognitoId (&lt;i&gt;region&lt;/i&gt;:&lt;i&gt;id&lt;/i&gt;).&lt;/p&gt;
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
