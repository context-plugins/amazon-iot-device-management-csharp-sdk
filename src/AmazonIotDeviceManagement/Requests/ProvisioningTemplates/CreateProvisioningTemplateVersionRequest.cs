using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.ProvisioningTemplates;

/// <summary>
/// The inputs of the CreateProvisioningTemplateVersion operation.
/// </summary>
public sealed record CreateProvisioningTemplateVersionRequest
{
    /// <summary>
    /// The name of the provisioning template.
    /// </summary>
    [StringLength(36, MinimumLength = 1)]
    [RegularExpression("^[0-9A-Za-z_-]+$")]
    public required string TemplateName { get; init; }

    /// <summary>
    /// Sets a fleet provision template version as the default version.
    /// </summary>
    public bool? SetAsDefault { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required ProvisioningTemplatesVersionsRequest Body { get; init; }
}
