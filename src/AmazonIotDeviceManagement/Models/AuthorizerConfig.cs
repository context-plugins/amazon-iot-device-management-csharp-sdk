using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// An object that specifies the authorization service for a domain.
/// </summary>
public record AuthorizerConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultAuthorizerName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[\\w=,@-]+")]
    public string? DefaultAuthorizerName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowAuthorizerOverride")]
    public bool? AllowAuthorizerOverride { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
