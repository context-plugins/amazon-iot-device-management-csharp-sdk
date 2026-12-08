using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Requests.CertificatesOutGoing;

/// <summary>
/// The inputs of the ListOutgoingCertificates operation.
/// </summary>
public sealed record ListOutgoingCertificatesRequest
{
    /// <summary>
    /// The result page size.
    /// </summary>
    [Minimum(1)]
    [Maximum(250)]
    public int? PageSize { get; init; }

    /// <summary>
    /// The marker for the next set of results.
    /// </summary>
    [MaxLength(1024)]
    [RegularExpression("[A-Za-z0-9+/]+={0,2}")]
    public string? Marker { get; init; }

    /// <summary>
    /// Specifies the order for results. If True, the results are returned in ascending order, based on the creation date.
    /// </summary>
    public bool? IsAscendingOrder { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
