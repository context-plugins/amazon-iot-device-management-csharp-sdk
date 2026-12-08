using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// Thing group properties.
/// </summary>
public record ThingGroupProperties
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupDescription")]
    [MaxLength(2028)]
    [RegularExpression("[\\p{Graph}\\x20]*")]
    public string? ThingGroupDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributePayload")]
    public AttributePayloadThingGroupProperties? AttributePayload { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
