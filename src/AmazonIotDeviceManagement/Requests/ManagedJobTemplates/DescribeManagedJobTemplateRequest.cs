using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.ManagedJobTemplates;

/// <summary>
/// The inputs of the DescribeManagedJobTemplate operation.
/// </summary>
public sealed record DescribeManagedJobTemplateRequest
{
    /// <summary>
    /// The unique name of a managed job template, which is required.
    /// </summary>
    [StringLength(64, MinimumLength = 1)]
    public required string TemplateName { get; init; }

    /// <summary>
    /// An optional parameter to specify version of a managed template. If not specified, the pre-defined default version is returned.
    /// </summary>
    [RegularExpression("^[1-9]+.[0-9]+")]
    public string? TemplateVersion { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
