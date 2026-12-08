using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record ClientProperties
{
    [JsonExtensionData]
    public AdditionalProperties<string> AdditionalProperties { get; init; } = [];
}
