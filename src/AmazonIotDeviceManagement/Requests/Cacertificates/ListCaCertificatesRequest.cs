using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Requests.Cacertificates;

/// <summary>
/// The inputs of the ListCaCertificates operation.
/// </summary>
public sealed record ListCaCertificatesRequest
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
    /// Determines the order of the results.
    /// </summary>
    public bool? IsAscendingOrder { get; init; }

    /// <summary>
    /// The name of the provisioning template.
    /// </summary>
    [StringLength(36, MinimumLength = 1)]
    [RegularExpression("^[0-9A-Za-z_-]+$")]
    public string? TemplateName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
