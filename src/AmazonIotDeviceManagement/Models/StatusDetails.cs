using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record StatusDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detailsMap")]
    public DetailsMap? DetailsMap { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
