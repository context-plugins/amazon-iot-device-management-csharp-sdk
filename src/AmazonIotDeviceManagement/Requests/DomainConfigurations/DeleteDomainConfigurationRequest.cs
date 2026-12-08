using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.DomainConfigurations;

/// <summary>
/// The inputs of the DeleteDomainConfiguration operation.
/// </summary>
public sealed record DeleteDomainConfigurationRequest
{
    /// <summary>
    /// The name of the domain configuration to be deleted.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[\\w.-]+")]
    public required string DomainConfigurationName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
