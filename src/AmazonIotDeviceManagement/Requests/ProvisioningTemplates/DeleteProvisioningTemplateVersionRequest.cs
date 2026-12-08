using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.ProvisioningTemplates;

/// <summary>
/// The inputs of the DeleteProvisioningTemplateVersion operation.
/// </summary>
public sealed record DeleteProvisioningTemplateVersionRequest
{
    /// <summary>
    /// The name of the provisioning template version to delete.
    /// </summary>
    [StringLength(36, MinimumLength = 1)]
    [RegularExpression("^[0-9A-Za-z_-]+$")]
    public required string TemplateName { get; init; }

    /// <summary>
    /// The provisioning template version ID to delete.
    /// </summary>
    public required int VersionId { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
