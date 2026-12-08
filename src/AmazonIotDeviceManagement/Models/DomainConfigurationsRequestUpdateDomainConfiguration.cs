using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record DomainConfigurationsRequestUpdateDomainConfiguration
{
    /// <summary>
    /// An object that specifies the authorization service for a domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizerConfig")]
    public AuthorizerConfig? AuthorizerConfig { get; init; }

    /// <summary>
    /// The status to which the domain configuration should be updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainConfigurationStatus")]
    public DomainConfigurationStatusDomainConfigurationsRequest? DomainConfigurationStatus { get; init; }

    /// <summary>
    /// Removes the authorization configuration from a domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("removeAuthorizerConfig")]
    public bool? RemoveAuthorizerConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
