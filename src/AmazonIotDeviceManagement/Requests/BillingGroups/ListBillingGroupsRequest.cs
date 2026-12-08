using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Requests.BillingGroups;

/// <summary>
/// The inputs of the ListBillingGroups operation.
/// </summary>
public sealed record ListBillingGroupsRequest
{
    /// <summary>
    /// To retrieve the next set of results, the &lt;code&gt;nextToken&lt;/code&gt; value from a previous response; otherwise &lt;b&gt;null&lt;/b&gt; to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per request.
    /// </summary>
    [Minimum(1)]
    [Maximum(250)]
    public int? MaxResults { get; init; }

    /// <summary>
    /// Limit the results to billing groups whose names have the given prefix.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public string? NamePrefixFilter { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
