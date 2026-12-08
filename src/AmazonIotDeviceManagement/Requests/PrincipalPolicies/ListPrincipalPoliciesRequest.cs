using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Requests.PrincipalPolicies;

/// <summary>
/// The inputs of the ListPrincipalPolicies operation.
/// </summary>
public sealed record ListPrincipalPoliciesRequest
{
    /// <summary>
    /// The marker for the next set of results.
    /// </summary>
    [MaxLength(1024)]
    [RegularExpression("[A-Za-z0-9+/]+={0,2}")]
    public string? Marker { get; init; }

    /// <summary>
    /// The result page size.
    /// </summary>
    [Minimum(1)]
    [Maximum(250)]
    public int? PageSize { get; init; }

    /// <summary>
    /// Specifies the order for results. If true, results are returned in ascending creation order.
    /// </summary>
    public bool? IsAscendingOrder { get; init; }

    /// <summary>
    /// The principal. Valid principals are CertificateArn (arn:aws:iot:&lt;i&gt;region&lt;/i&gt;:&lt;i&gt;accountId&lt;/i&gt;:cert/&lt;i&gt;certificateId&lt;/i&gt;), thingGroupArn (arn:aws:iot:&lt;i&gt;region&lt;/i&gt;:&lt;i&gt;accountId&lt;/i&gt;:thinggroup/&lt;i&gt;groupName&lt;/i&gt;) and CognitoId (&lt;i&gt;region&lt;/i&gt;:&lt;i&gt;id&lt;/i&gt;).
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
