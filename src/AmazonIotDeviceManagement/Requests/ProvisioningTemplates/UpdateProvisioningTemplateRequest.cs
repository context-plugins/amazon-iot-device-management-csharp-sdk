using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.ProvisioningTemplates;

/// <summary>
/// The inputs of the UpdateProvisioningTemplate operation.
/// </summary>
public sealed record UpdateProvisioningTemplateRequest
{
    /// <summary>
    /// The name of the provisioning template.
    /// </summary>
    [StringLength(36, MinimumLength = 1)]
    [RegularExpression("^[0-9A-Za-z_-]+$")]
    public required string TemplateName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required ProvisioningTemplatesRequestUpdateProvisioningTemplate Body { get; init; }
}
