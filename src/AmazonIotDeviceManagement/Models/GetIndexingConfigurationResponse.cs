using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record GetIndexingConfigurationResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingIndexingConfiguration")]
    public ThingIndexingConfigurationGetIndexingConfigurationResponse? ThingIndexingConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupIndexingConfiguration")]
    public ThingGroupIndexingConfigurationGetIndexingConfigurationResponse? ThingGroupIndexingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
