using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.BillingGroups;

/// <summary>
/// The inputs of the DeleteBillingGroup operation.
/// </summary>
public sealed record DeleteBillingGroupRequest
{
    /// <summary>
    /// The name of the billing group.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public required string BillingGroupName { get; init; }

    /// <summary>
    /// The expected version of the billing group. If the version of the billing group does not match the expected version specified in the request, the &lt;code&gt;DeleteBillingGroup&lt;/code&gt; request is rejected with a &lt;code&gt;VersionConflictException&lt;/code&gt;.
    /// </summary>
    public int? ExpectedVersion { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
