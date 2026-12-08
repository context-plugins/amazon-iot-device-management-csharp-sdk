using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Core.Validation.Attributes;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Requests.Authorizers;

/// <summary>
/// The inputs of the ListAuthorizers operation.
/// </summary>
public sealed record ListAuthorizersRequest
{
    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    [Minimum(1)]
    [Maximum(250)]
    public int? PageSize { get; init; }

    /// <summary>
    /// A marker used to get the next set of results.
    /// </summary>
    [MaxLength(1024)]
    [RegularExpression("[A-Za-z0-9+/]+={0,2}")]
    public string? Marker { get; init; }

    /// <summary>
    /// Return the list of authorizers in ascending alphabetical order.
    /// </summary>
    public bool? IsAscendingOrder { get; init; }

    /// <summary>
    /// The status of the list authorizers request.
    /// </summary>
    public StatusAwsIoTAuthorizersApi? Status { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
