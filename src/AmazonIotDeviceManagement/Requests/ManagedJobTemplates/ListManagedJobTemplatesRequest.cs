using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Requests.ManagedJobTemplates;

/// <summary>
/// The inputs of the ListManagedJobTemplates operation.
/// </summary>
public sealed record ListManagedJobTemplatesRequest
{
    /// <summary>
    /// An optional parameter for template name. If specified, only the versions of the managed job templates that have the specified template name will be returned.
    /// </summary>
    [StringLength(64, MinimumLength = 1)]
    public string? TemplateName { get; init; }

    /// <summary>
    /// Maximum number of entries that can be returned.
    /// </summary>
    [Minimum(1)]
    [Maximum(250)]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
