using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.DomainConfigurations;

/// <summary>
/// The inputs of the UpdateDomainConfiguration operation.
/// </summary>
public sealed record UpdateDomainConfigurationRequest
{
    /// <summary>
    /// The name of the domain configuration to be updated.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[\\w.:-]+")]
    public required string DomainConfigurationName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required DomainConfigurationsRequestUpdateDomainConfiguration Body { get; init; }
}
